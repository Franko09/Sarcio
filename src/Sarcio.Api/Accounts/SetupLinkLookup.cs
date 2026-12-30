using Sarcio.Domain.Users;
using Sarcio.Infrastructure.Accounts;

namespace Sarcio.Api.Accounts;

/// <summary>Finding the user a setup link was made for, shared by the setup endpoints.</summary>
internal static class SetupLinkLookup
{
    /// <returns>The user waiting to set up their access, whose link still works.</returns>
    /// <exception cref="Domain.Common.ConflictException">
    /// The link doesn't work: malformed, unknown user, access removed or already set up, or an out-of-date token.
    /// </exception>
    public static async Task<User> FindWaitingUserAsync(
        IUserRepository users, IAccountService accounts, string? userId, string? token, CancellationToken cancellationToken)
    {
        if (Guid.TryParse(userId, out var id)
            && await users.FindByIdAsync(id, cancellationToken) is { Access: UserAccess.Pending, Status: UserStatus.Active } user
            && await accounts.IsSetupTokenValidAsync(id, token))
        {
            return user;
        }

        throw SetupLinks.Invalid();
    }
}
