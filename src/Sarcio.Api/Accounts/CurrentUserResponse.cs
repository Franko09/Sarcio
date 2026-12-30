using Sarcio.Api.Roles;
using Sarcio.Domain.Roles;
using Sarcio.Domain.Users;

namespace Sarcio.Api.Accounts;

/// <summary>Who is signed in, their role and what it allows, for the top bar, the actions shown and the defaults of new forms.</summary>
public sealed record CurrentUserResponse(Guid Id, string Name, string RoleName, string? Email, IReadOnlyList<Permission> Permissions)
{
    public static async Task<CurrentUserResponse> FromAsync(User user, IRoleRepository roles, CancellationToken cancellationToken)
    {
        var role = await RoleLookup.GetForAsync(roles, user, cancellationToken);
        return new(user.Id, user.Name, role.Name, user.Email, [.. role.Permissions.Order()]);
    }
}
