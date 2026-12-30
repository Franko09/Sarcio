using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Identity;
using Sarcio.Domain.Common;
using Sarcio.Domain.Users;
using Sarcio.Infrastructure.Persistence.Accounts;

namespace Sarcio.Infrastructure.Accounts;

/// <summary>
/// Passwords, setup links and sign-in, through ASP.NET Core Identity. Who may sign in is the user's rule
/// (<see cref="User.CanSignIn"/>); this keeps what they sign in with.
/// </summary>
internal sealed class AccountService(
    UserManager<Account> accounts, SignInManager<Account> signInManager, IPasswordHasher<Account> passwordHasher) : IAccountService
{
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

    public async Task<bool> SignInAsync(User? user, string password, bool keepSignedIn)
    {
        if (user is not { CanSignIn: true } || await FindAsync(user.Id) is not { } account)
        {
            // Hash anyway, so the answer takes as long as for a real account.
            passwordHasher.HashPassword(new Account(), password);
            return false;
        }

        var result = await signInManager.CheckPasswordSignInAsync(account, password, lockoutOnFailure: true);
        if (!result.Succeeded)
        {
            return false;
        }

        await OpenSessionAsync(account, user, keepSignedIn);
        return true;
    }

    public async Task SignInAfterSetupAsync(User user)
    {
        var account = await FindAsync(user.Id) ?? throw new InvalidOperationException($"User {user.Id} has no account.");
        await OpenSessionAsync(account, user, keepSignedIn: false);
    }

    public Task SignOutAsync() => signInManager.SignOutAsync();

    private Task<Account?> FindAsync(Guid userId) => accounts.FindByIdAsync(userId.ToString());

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
