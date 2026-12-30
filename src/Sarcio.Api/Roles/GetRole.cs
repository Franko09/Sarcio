using Microsoft.AspNetCore.Http.HttpResults;
using Sarcio.Api.Endpoints;
using Sarcio.Domain.Roles;
using Sarcio.Domain.Users;

namespace Sarcio.Api.Roles;

/// <summary>GET /api/roles/{id}: one role, by id.</summary>
public sealed class GetRole : IEndpoint
{
    /// <summary>The route's name, for links to a role, e.g. after adding one.</summary>
    public const string RouteName = "GetRole";

    public static void Map(IEndpointRouteBuilder group) =>
        group.MapGet("/{id}", HandleAsync).WithName(RouteName).RequirePermission(Permission.ViewUsers, Permission.ManageRoles);

    private static async Task<Results<Ok<RoleResponse>, ProblemHttpResult>> HandleAsync(
        string id, IRoleRepository repository, IUserRepository users, CancellationToken cancellationToken)
    {
        // The id is read as text, not a typed route value, so a malformed one is a 404 like an unknown one.
        if (Guid.TryParse(id, out var parsed) && await repository.FindByIdAsync(parsed, cancellationToken) is { } role)
        {
            return TypedResults.Ok(RoleResponse.From(role, await users.CountWithRoleAsync(role.Id, cancellationToken)));
        }

        return RoleLookup.NotFound(id);
    }
}
