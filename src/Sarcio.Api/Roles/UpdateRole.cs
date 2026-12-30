using System.Security.Claims;
using Microsoft.AspNetCore.Http.HttpResults;
using Sarcio.Api.Endpoints;
using Sarcio.Domain.Common;
using Sarcio.Domain.Roles;
using Sarcio.Domain.Users;

namespace Sarcio.Api.Roles;

/// <summary>
/// PUT /api/roles/{id}: changes a role's name, description and permissions. 403 unless the signed-in user
/// holds every permission the role has now and every one asked for; 409 if someone else saved it meanwhile.
/// </summary>
public sealed class UpdateRole : IEndpoint
{
    public static void Map(IEndpointRouteBuilder group) =>
        group.MapPut("/{id}", HandleAsync).RequireVersion().RequirePermission(Permission.ManageRoles);

    private static async Task<Results<Ok<RoleResponse>, ProblemHttpResult>> HandleAsync(
        string id,
        ClaimsPrincipal principal,
        Body body,
        IRoleRepository repository,
        IUserRepository users,
        IUnitOfWork unitOfWork,
        CancellationToken cancellationToken)
    {
        if (await RoleLookup.FindForUpdateAsync(repository, id, body.CheckedVersion(), cancellationToken) is not { } role)
        {
            return RoleLookup.NotFound(id);
        }

        if (!Grants.MayGive(principal, role.Permissions.Concat(body.Permissions ?? [])))
        {
            return Grants.Forbidden();
        }

        await role.UpdateDetailsAsync(repository, body.Name, body.Description, body.Permissions, cancellationToken);
        await unitOfWork.SaveChangesAsync(cancellationToken);

        return TypedResults.Ok(RoleResponse.From(role, await users.CountWithRoleAsync(role.Id, cancellationToken)));
    }

    /// <summary>The new details, and the version they were edited from.</summary>
    public sealed record Body(string? Name, string? Description, IReadOnlyList<Permission>? Permissions, byte[]? Version)
        : IVersionedBody;
}
