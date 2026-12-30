using Sarcio.Domain.Common;
using Sarcio.Domain.Users;

namespace Sarcio.Infrastructure.Accounts;

/// <summary>What users sign in with: passwords, setup links and sessions.</summary>
public interface IAccountService
{
    /// <summary>
    /// Makes a one-time token for the user to choose their password, valid <see cref="SetupLinks.Lifetime"/>.
    /// Any older link stops working.
    /// </summary>
    Task<string> CreateSetupTokenAsync(Guid userId);

    /// <summary>Whether the token still works for this user: not expired, not used, not replaced by a newer link.</summary>
    Task<bool> IsSetupTokenValidAsync(Guid userId, string? token);

    /// <summary>Sets the user's password with their setup token, which then stops working.</summary>
    /// <exception cref="DomainValidationException">The password breaks a rule.</exception>
    /// <exception cref="ConflictException">The token doesn't work (code <see cref="SetupLinks.InvalidCode"/>).</exception>
    Task SetPasswordAsync(Guid userId, string? token, string? password);

    /// <summary>
    /// Checks the password and opens a session, or, when they use MFA on a device not remembered, keeps
    /// them waiting for a code (<see cref="SignInWithCodeAsync"/>) for <see cref="MfaRules.CodeStepDuration"/>.
    /// Wrong passwords count towards a lockout; while locked, even the right password is refused.
    /// </summary>
    /// <param name="user">The user with the email typed in, or null if there is none.</param>
    /// <returns>How it went. Why it was refused is never told, so nobody can learn which emails exist.</returns>
    Task<SignInOutcome> SignInAsync(User? user, string password, bool keepSignedIn);

    /// <returns>The user whose password was right and who is now to enter a code, or null if nobody is (or it took too long).</returns>
    Task<Guid?> GetUserWaitingForCodeAsync();

    /// <summary>
    /// Opens the session of the user waiting for a code, given a code from their app or an unused recovery
    /// code, which is then used up. Wrong codes count towards the lockout.
    /// </summary>
    /// <param name="rememberDevice">Skip the code on this browser for <see cref="MfaRules.RememberDeviceDuration"/>.</param>
    /// <returns>Whether they are signed in.</returns>
    Task<bool> SignInWithCodeAsync(User user, string code, bool rememberDevice);

    /// <summary>
    /// Whether <paramref name="user"/> must turn on MFA before doing anything else: their role requires it
    /// (<see cref="Domain.Settings.SignInSettings.RequiresMfa"/>) and they haven't.
    /// </summary>
    Task<bool> MustSetUpMfaAsync(User user, CancellationToken cancellationToken = default);

    Task<MfaStatus> GetMfaStatusAsync(Guid userId);

    /// <returns>The users who have turned on MFA.</returns>
    Task<IReadOnlySet<Guid>> GetUsersWithMfaAsync(CancellationToken cancellationToken = default);

    /// <summary>Makes a new authenticator key for the user to add to their app; MFA is on once they confirm a code.</summary>
    /// <exception cref="ConflictException">MFA is already on.</exception>
    Task<MfaSetup> StartMfaSetupAsync(User user);

    /// <summary>Turns MFA on once the user enters a code from the key of <see cref="StartMfaSetupAsync"/>.</summary>
    /// <returns>Their recovery codes, shown only now.</returns>
    /// <exception cref="DomainValidationException">The code doesn't match (on the "code" field).</exception>
    /// <exception cref="ConflictException">MFA is already on, or setup wasn't started.</exception>
    Task<IReadOnlyList<string>> ConfirmMfaSetupAsync(Guid userId, string? code);

    /// <summary>Replaces the user's recovery codes: the old ones stop working.</summary>
    /// <exception cref="ConflictException">MFA is off.</exception>
    Task<IReadOnlyList<string>> CreateRecoveryCodesAsync(Guid userId);

    /// <summary>
    /// Turns MFA off: the key and recovery codes stop working and remembered devices are forgotten, so
    /// turning it on again starts afresh with a new key.
    /// </summary>
    Task TurnOffMfaAsync(Guid userId);

    /// <summary>Opens a session for a user who just set up their access.</summary>
    Task SignInAfterSetupAsync(User user);

    Task SignOutAsync();
}
