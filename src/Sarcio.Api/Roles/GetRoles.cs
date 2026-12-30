using Microsoft.AspNetCore.Http.HttpResults;
using Sarcio.Api.Endpoints;
using Sarcio.Domain.Roles;
using Sarcio.Domain.Users;

namespace Sarcio.Api.Roles;

/// <summary>GET /api/roles: every role, by name, with how many users have it.</summary>
public sealed class GetRoles : IEndpoint
{
    public static void Map(IEndpointRouteBuilder group) =>
        group.MapGet("/", HandleAsync).RequirePermission(Permission.ViewUsers, Permission.ManageRoles);

    private static async Task<Ok<IEnumerable<RoleResponse>>> HandleAsync(
        IRoleRepository repository, IUserRepository users, CancellationToken cancellationToken)
    {
        var roles = await repository.GetAllAsync(cancellationToken);
        var counts = await users.CountByRoleAsync(cancellationToken);
        return TypedResults.Ok(roles.Select(role => RoleResponse.From(role, counts.GetValueOrDefault(role.Id))));
    }
}
