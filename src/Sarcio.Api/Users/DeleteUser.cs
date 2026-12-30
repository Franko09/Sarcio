using System.Security.Claims;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using Sarcio.Api.Endpoints;
using Sarcio.Api.Roles;
using Sarcio.Domain.Common;
using Sarcio.Domain.Roles;
using Sarcio.Domain.Users;
using Sarcio.Domain.WorkRequests;

namespace Sarcio.Api.Users;

/// <summary>
/// DELETE /api/users/{id}: deletes a user no request names. 409 "Deactivate them instead" when requests
/// name them, or if the version is out of date. The version comes in the body, as for the other actions.
/// </summary>
public sealed class DeleteUser : IEndpoint
{
    public static void Map(IEndpointRouteBuilder group) =>
        group.MapDelete("/{id}", HandleAsync).RequireVersion().RequirePermission(Permission.ManageUsers);

    private static async Task<Results<NoContent, ProblemHttpResult>> HandleAsync(
        string id,
        ClaimsPrincipal principal,
        [FromBody] VersionBody body,
        IUserRepository repository,
        IRoleRepository roles,
        IWorkRequestRepository requests,
        IUnitOfWork unitOfWork,
        CancellationToken cancellationToken)
    {
        if (await UserLookup.FindForUpdateAsync(repository, id, body.CheckedVersion(), cancellationToken) is not { } user)
        {
            return UserLookup.NotFound(id);
        }

        if (!await Grants.MayGiveAsync(principal, roles, [user.RoleId], cancellationToken))
        {
            return Grants.Forbidden();
        }

        await LastAdministrator.EnsureOthersRemainAsync(user, repository, roles, "deleted", cancellationToken);
        user.EnsureCanBeDeleted(await requests.CountNamingAsync(user.Id, cancellationToken));
        repository.Remove(user);
        await unitOfWork.SaveChangesAsync(cancellationToken);

        return TypedResults.NoContent();
    }
}
