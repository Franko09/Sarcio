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
    /// Checks the password and opens a session. Wrong passwords count towards a lockout; while locked,
    /// even the right password is refused.
    /// </summary>
    /// <param name="user">The user with the email typed in, or null if there is none.</param>
    /// <returns>Whether they are signed in. Why not is never told, so nobody can learn which emails exist.</returns>
    Task<bool> SignInAsync(User? user, string password, bool keepSignedIn);

    /// <summary>Opens a session for a user who just set up their access.</summary>
    Task SignInAfterSetupAsync(User user);

    Task SignOutAsync();
}
