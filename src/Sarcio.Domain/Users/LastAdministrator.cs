using Sarcio.Domain.Common;
using Sarcio.Domain.Roles;

namespace Sarcio.Domain.Users;

/// <summary>
/// Someone must always be able to sign in as an administrator, so users, roles and sign-in settings stay
/// reachable: the last such administrator can't be deactivated, deleted, given another role or removed from sign-in.
/// </summary>
public static class LastAdministrator
{
    /// <summary>The code of a change refused because it would leave no administrator who can sign in.</summary>
    public const string Code = "last-administrator";

    /// <summary>
    /// Refuses a change to <paramref name="user"/> when they are the only administrator who can sign in.
    /// Changes to anyone else, or to an administrator who can't sign in anyway, pass.
    /// </summary>
    /// <param name="change">What the change does to them, for the message, e.g. "deactivated".</param>
    /// <exception cref="ConflictException">They are the last administrator who can sign in.</exception>
    public static async Task EnsureOthersRemainAsync(
        User user, IUserRepository users, IRoleRepository roles, string change, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(user);
        ArgumentNullException.ThrowIfNull(users);
        ArgumentNullException.ThrowIfNull(roles);
        if (!user.CanSignIn)
        {
            return;
        }

        var administrator = await roles.GetAdministratorAsync(cancellationToken);
        if (user.RoleId != administrator.Id
            || await users.CountWhoCanSignInWithRoleAsync(administrator.Id, user.Id, cancellationToken) > 0)
        {
            return;
        }

        throw new ConflictException(
            "Last administrator",
            $"{user.Name} is the only administrator who can sign in, so they can't be {change}. Give someone else the {administrator.Name} role and sign-in access first.",
            Code);
    }
}
