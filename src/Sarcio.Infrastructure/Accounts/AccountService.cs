using System.Security.Claims;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Sarcio.Domain.Common;
using Sarcio.Domain.Settings;
using Sarcio.Domain.Users;
using Sarcio.Infrastructure.Persistence.Accounts;

namespace Sarcio.Infrastructure.Accounts;

/// <summary>
/// Passwords, setup links and sign-in, through ASP.NET Core Identity. Who may sign in is the user's rule
/// (<see cref="User.CanSignIn"/>); this keeps what they sign in with.
/// </summary>
internal sealed class AccountService(
    UserManager<Account> accounts,
    SignInManager<Account> signInManager,
    IPasswordHasher<Account> passwordHasher,
    ISignInSettingsRepository signInSettings) : IAccountService
{
    // Kept with the code step, so the session opened after it lasts as asked with the password.
    private const string KeepSignedInType = "sarcio:keep-signed-in";

    public async Task<string> CreateSetupTokenAsync(Guid userId)
    {
        if (await FindAsync(userId) is { } account)
        {
            Check(await accounts.UpdateSecurityStampAsync(account));
        }
        else
        {
            account = new Account { Id = userId, UserName = userId.ToString() };
            Check(await accounts.CreateAsync(account));
        }

        return await accounts.GeneratePasswordResetTokenAsync(account);
    }

    public async Task<bool> IsSetupTokenValidAsync(Guid userId, string? token) =>
        !string.IsNullOrEmpty(token)
        && await FindAsync(userId) is { } account
        && await accounts.VerifyUserTokenAsync(
            account, accounts.Options.Tokens.PasswordResetTokenProvider, UserManager<Account>.ResetPasswordTokenPurpose, token);

    public async Task SetPasswordAsync(Guid userId, string? token, string? password)
    {
        SignInRules.ValidatePassword(password);
        if (string.IsNullOrEmpty(token) || await FindAsync(userId) is not { } account)
        {
            throw SetupLinks.Invalid();
        }

        var result = await accounts.ResetPasswordAsync(account, token, password!);
        if (result.Errors.Any(error => error.Code == nameof(IdentityErrorDescriber.InvalidToken)))
        {
            throw SetupLinks.Invalid();
        }

        Check(result);
        // A setup ends any lockout from before, so the person can sign in at once.
        await accounts.ResetAccessFailedCountAsync(account);
        await accounts.SetLockoutEndDateAsync(account, null);
    }

    public async Task<SignInOutcome> SignInAsync(User? user, string password, bool keepSignedIn)
    {
        if (user is not { CanSignIn: true } || await FindAsync(user.Id) is not { } account)
        {
            // Hash anyway, so the answer takes as long as for a real account.
            passwordHasher.HashPassword(new Account(), password);
            return SignInOutcome.Refused;
        }

        var result = await signInManager.CheckPasswordSignInAsync(account, password, lockoutOnFailure: true);
        if (!result.Succeeded)
        {
            return SignInOutcome.Refused;
        }

        if (account.TwoFactorEnabled && !await IsDeviceRememberedAsync(account))
        {
            await signInManager.Context.SignInAsync(
                IdentityConstants.TwoFactorUserIdScheme,
                new ClaimsPrincipal(new ClaimsIdentity(
                    [new Claim(ClaimTypes.Name, account.Id.ToString()), new Claim(KeepSignedInType, keepSignedIn.ToString())],
                    IdentityConstants.TwoFactorUserIdScheme)));
            return SignInOutcome.CodeNeeded;
        }

        await OpenSessionAsync(account, user, keepSignedIn);
        return SignInOutcome.SignedIn;
    }

    public async Task<Guid?> GetUserWaitingForCodeAsync() =>
        Guid.TryParse((await WaitingForCodeAsync())?.FindFirstValue(ClaimTypes.Name), out var id) ? id : null;

    public async Task<bool> SignInWithCodeAsync(User user, string code, bool rememberDevice)
    {
        var waiting = await WaitingForCodeAsync();
        if (!user.CanSignIn || waiting?.FindFirstValue(ClaimTypes.Name) != user.Id.ToString()
            || await FindAsync(user.Id) is not { TwoFactorEnabled: true } account
            || await accounts.IsLockedOutAsync(account))
        {
            return false;
        }

        var normalized = MfaRules.Normalize(code);
        var matches = MfaRules.IsAppCode(normalized)
            ? await accounts.VerifyTwoFactorTokenAsync(account, accounts.Options.Tokens.AuthenticatorTokenProvider, normalized)
            : (await accounts.RedeemTwoFactorRecoveryCodeAsync(account, normalized)).Succeeded;
        if (!matches)
        {
            await accounts.AccessFailedAsync(account);
            return false;
        }

        await accounts.ResetAccessFailedCountAsync(account);
        await signInManager.Context.SignOutAsync(IdentityConstants.TwoFactorUserIdScheme);
        if (rememberDevice)
        {
            await signInManager.RememberTwoFactorClientAsync(account);
        }

        await OpenSessionAsync(account, user, bool.TryParse(waiting.FindFirstValue(KeepSignedInType), out var keep) && keep);
        return true;
    }

    public async Task<bool> MustSetUpMfaAsync(User user, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(user);
        var settings = await signInSettings.GetAsync(cancellationToken);
        return settings.RequiresMfa(user.RoleId) && await FindAsync(user.Id) is not { TwoFactorEnabled: true };
    }

    public async Task<MfaStatus> GetMfaStatusAsync(Guid userId) =>
        await FindAsync(userId) is { TwoFactorEnabled: true } account
            ? new MfaStatus(true, await accounts.CountRecoveryCodesAsync(account))
            : new MfaStatus(false, 0);

    public async Task<IReadOnlySet<Guid>> GetUsersWithMfaAsync(CancellationToken cancellationToken = default) =>
        (await accounts.Users.Where(account => account.TwoFactorEnabled).Select(account => account.Id).ToListAsync(cancellationToken))
            .ToHashSet();

    public async Task<MfaSetup> StartMfaSetupAsync(User user)
    {
        ArgumentNullException.ThrowIfNull(user);
        var account = await GetAsync(user.Id);
        if (account.TwoFactorEnabled)
        {
            throw AlreadyOn();
        }

        Check(await accounts.ResetAuthenticatorKeyAsync(account));
        var key = await accounts.GetAuthenticatorKeyAsync(account)
            ?? throw new InvalidOperationException($"User {user.Id} has no authenticator key after a reset.");
        return new MfaSetup(MfaRules.FormatKey(key), MfaRules.AuthenticatorUri(user.Email ?? user.Name, key));
    }

    public async Task<IReadOnlyList<string>> ConfirmMfaSetupAsync(Guid userId, string? code)
    {
        var account = await GetAsync(userId);
        if (account.TwoFactorEnabled)
        {
            throw AlreadyOn();
        }

        if (await accounts.GetAuthenticatorKeyAsync(account) is null)
        {
            throw new ConflictException("MFA setup not started", "Start setting up MFA again to get a new key.");
        }

        var normalized = string.IsNullOrWhiteSpace(code) ? string.Empty : MfaRules.Normalize(code);
        if (!MfaRules.IsAppCode(normalized)
            || !await accounts.VerifyTwoFactorTokenAsync(account, accounts.Options.Tokens.AuthenticatorTokenProvider, normalized))
        {
            throw new DomainValidationException(new Dictionary<string, string[]>
            {
                ["code"] = [string.IsNullOrWhiteSpace(code) ? "Enter the code from your app." : MfaRules.SetupCodeMessage],
            });
        }

        Check(await accounts.SetTwoFactorEnabledAsync(account, true));
        return [.. await accounts.GenerateNewTwoFactorRecoveryCodesAsync(account, MfaRules.RecoveryCodeCount) ?? []];
    }

    public async Task<IReadOnlyList<string>> CreateRecoveryCodesAsync(Guid userId)
    {
        var account = await GetAsync(userId);
        if (!account.TwoFactorEnabled)
        {
            throw new ConflictException("MFA is off", "Turn on MFA first; recovery codes come with it.");
        }

        return [.. await accounts.GenerateNewTwoFactorRecoveryCodesAsync(account, MfaRules.RecoveryCodeCount) ?? []];
    }

    public async Task TurnOffMfaAsync(Guid userId)
    {
        if (await FindAsync(userId) is not { } account)
        {
            return;
        }

        Check(await accounts.SetTwoFactorEnabledAsync(account, false));
        Check(await accounts.ResetAuthenticatorKeyAsync(account));
        await accounts.GenerateNewTwoFactorRecoveryCodesAsync(account, 0);
        // A new stamp ends remembered devices (see IsDeviceRememberedAsync).
        Check(await accounts.UpdateSecurityStampAsync(account));
    }

    public async Task SignInAfterSetupAsync(User user)
    {
        var account = await FindAsync(user.Id) ?? throw new InvalidOperationException($"User {user.Id} has no account.");
        await OpenSessionAsync(account, user, keepSignedIn: false);
    }

    public Task SignOutAsync() => signInManager.SignOutAsync();

    private Task<Account?> FindAsync(Guid userId) => accounts.FindByIdAsync(userId.ToString());

    /// <exception cref="InvalidOperationException">The user has no account: they never had access.</exception>
    private async Task<Account> GetAsync(Guid userId) =>
        await FindAsync(userId) ?? throw new InvalidOperationException($"User {userId} has no account.");

    private async Task<ClaimsPrincipal?> WaitingForCodeAsync() =>
        (await signInManager.Context.AuthenticateAsync(IdentityConstants.TwoFactorUserIdScheme)).Principal;

    /// <summary>
    /// Whether this browser was remembered after a code, since MFA was last turned off or reset (which
    /// changes the security stamp the device cookie holds).
    /// </summary>
    private async Task<bool> IsDeviceRememberedAsync(Account account)
    {
        var device = (await signInManager.Context.AuthenticateAsync(IdentityConstants.TwoFactorRememberMeScheme)).Principal;
        return device?.FindFirstValue(ClaimTypes.Name) == account.Id.ToString()
            && device.FindFirstValue(accounts.Options.ClaimsIdentity.SecurityStampClaimType) is { } stamp
            && stamp == await accounts.GetSecurityStampAsync(account);
    }

    private static ConflictException AlreadyOn() =>
        new("MFA is already on", "MFA is already on. Turn it off first to set it up again with a new key.");

    private Task OpenSessionAsync(Account account, User user, bool keepSignedIn) =>
        signInManager.SignInWithClaimsAsync(
            account, new AuthenticationProperties { IsPersistent = keepSignedIn }, [SessionClaims.AccessSetUpAt(user)]);

    /// <exception cref="InvalidOperationException">Identity refused a change it is only ever given valid values for.</exception>
    private static void Check(IdentityResult result)
    {
        if (!result.Succeeded)
        {
            throw new InvalidOperationException(
                $"The account couldn't be saved: {string.Join(" ", result.Errors.Select(error => error.Description))}");
        }
    }
}
