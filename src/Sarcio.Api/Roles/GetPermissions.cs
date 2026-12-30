using Microsoft.AspNetCore.Http.HttpResults;
using Sarcio.Api.Endpoints;
using Sarcio.Domain.Roles;

namespace Sarcio.Api.Roles;

/// <summary>GET /api/roles/permissions: the permission catalogue, by area, for the role form's ticked list.</summary>
public sealed class GetPermissions : IEndpoint
{
    public static void Map(IEndpointRouteBuilder group) =>
        group.MapGet("/permissions", Handle).RequirePermission(Permission.ViewUsers, Permission.ManageRoles);

    private static Ok<IReadOnlyList<PermissionInfo>> Handle() => TypedResults.Ok(PermissionCatalogue.All);
}
