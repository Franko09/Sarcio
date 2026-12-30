using System.Security.Claims;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using Sarcio.Api.Endpoints;
using Sarcio.Domain.Common;
using Sarcio.Domain.Roles;
using Sarcio.Domain.Settings;
using Sarcio.Domain.Users;

namespace Sarcio.Api.Roles;

/// <summary>
/// DELETE /api/roles/{id}: deletes a role nobody has. 409 for the Administrator role, a role people have,
/// or an out-of-date version; 403 if it has permissions the signed-in user lacks.
/// </summary>
public sealed class DeleteRole : IEndpoint
{
    public static void Map(IEndpointRouteBuilder group) =>
        group.MapDelete("/{id}", HandleAsync).RequireVersion().RequirePermission(Permission.ManageRoles);

    private static async Task<Results<NoContent, ProblemHttpResult>> HandleAsync(
        string id,
        ClaimsPrincipal principal,
        [FromBody] VersionBody body,
        IRoleRepository repository,
        IUserRepository users,
        ISignInSettingsRepository signInSettings,
        IUnitOfWork unitOfWork,
        CancellationToken cancellationToken)
    {
        if (await RoleLookup.FindForUpdateAsync(repository, id, body.CheckedVersion(), cancellationToken) is not { } role)
        {
            return RoleLookup.NotFound(id);
        }

        if (!Grants.MayGive(principal, role.Permissions))
        {
            return Grants.Forbidden();
        }

        role.EnsureCanBeDeleted(await users.CountWithRoleAsync(role.Id, cancellationToken));
        repository.Remove(role);
        // MFA required for that role is no longer required for anyone through it.
        (await signInSettings.GetForUpdateAsync(expectedVersion: null, cancellationToken)).ForgetRole(role.Id);
        await unitOfWork.SaveChangesAsync(cancellationToken);

        return TypedResults.NoContent();
    }
}
