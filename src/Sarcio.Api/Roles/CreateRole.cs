using System.Security.Claims;
using Microsoft.AspNetCore.Http.HttpResults;
using Sarcio.Api.Endpoints;
using Sarcio.Domain.Common;
using Sarcio.Domain.Roles;

namespace Sarcio.Api.Roles;

/// <summary>
/// POST /api/roles: adds a role. Broken rules, including a name already used, become 400; 403 if it would
/// give permissions the signed-in user doesn't have (see <see cref="Grants"/>).
/// </summary>
public sealed class CreateRole : IEndpoint
{
    public static void Map(IEndpointRouteBuilder group) =>
        group.MapPost("/", HandleAsync).RequirePermission(Permission.ManageRoles);

    private static async Task<Results<CreatedAtRoute<RoleResponse>, ProblemHttpResult>> HandleAsync(
        Body body,
        ClaimsPrincipal principal,
        IRoleRepository repository,
        IUnitOfWork unitOfWork,
        CancellationToken cancellationToken)
    {
        if (!Grants.MayGive(principal, body.Permissions ?? []))
        {
            return Grants.Forbidden();
        }

        var role = await Role.CreateAsync(repository, body.Name, body.Description, body.Permissions, cancellationToken);
        repository.Add(role);
        await unitOfWork.SaveChangesAsync(cancellationToken);

        return TypedResults.CreatedAtRoute(RoleResponse.From(role, userCount: 0), GetRole.RouteName, new { id = role.Id });
    }

    /// <summary>The new role. Values are nullable so a missing field is reported by the domain rules.</summary>
    public sealed record Body(string? Name, string? Description, IReadOnlyList<Permission>? Permissions);
}
