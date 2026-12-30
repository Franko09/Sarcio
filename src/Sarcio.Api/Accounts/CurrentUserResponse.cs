using Sarcio.Api.Roles;
using Sarcio.Domain.Roles;
using Sarcio.Domain.Users;
using Sarcio.Infrastructure.Accounts;

namespace Sarcio.Api.Accounts;

/// <summary>
/// Who is signed in, their role and what it allows, for the top bar, the actions shown and the defaults of new
/// forms. While they must turn on MFA first (<see cref="MfaSetupRequired"/>), they are allowed nothing else.
/// </summary>
public sealed record CurrentUserResponse(
    Guid Id, string Name, string RoleName, string? Email, IReadOnlyList<Permission> Permissions, bool MfaSetupRequired)
{
    public static async Task<CurrentUserResponse> FromAsync(
        User user, IRoleRepository roles, IAccountService accounts, CancellationToken cancellationToken)
    {
        var role = await RoleLookup.GetForAsync(roles, user, cancellationToken);
        var mfaSetupRequired = await accounts.MustSetUpMfaAsync(user, cancellationToken);
        return new(user.Id, user.Name, role.Name, user.Email, mfaSetupRequired ? [] : [.. role.Permissions.Order()], mfaSetupRequired);
    }
}
