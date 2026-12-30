using System.Security.Claims;
using Microsoft.AspNetCore.Http.HttpResults;
using Sarcio.Api.Endpoints;
using Sarcio.Api.Roles;
using Sarcio.Domain.Common;
using Sarcio.Domain.Roles;
using Sarcio.Domain.Users;
using Sarcio.Domain.WorkRequests;
using Sarcio.Infrastructure.Accounts;

namespace Sarcio.Api.Users;

/// <summary>
/// POST /api/users/{id}/remove-access: needs the ManageAccess permission, and every permission of the user's role (see <see cref="Grants"/>); stops the user from signing in and ends their
/// sessions; they stay a user, on their requests. 409 if they have no access.
/// </summary>
public sealed class RemoveUserAccess : IEndpoint
{
    public static void Map(IEndpointRouteBuilder group) =>
        group.MapPost("/{id}/remove-access", HandleAsync).RequireVersion().RequirePermission(Permission.ManageAccess);

    private static async Task<Results<Ok<UserResponse>, ProblemHttpResult>> HandleAsync(
        string id,
        ClaimsPrincipal principal,
        VersionBody body,
        IUserRepository repository,
        IRoleRepository roles,
        IWorkRequestRepository requests,
        IAccountService accounts,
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

        await LastAdministrator.EnsureOthersRemainAsync(user, repository, roles, "removed from sign-in", cancellationToken);
        user.RemoveAccess();
        await unitOfWork.SaveChangesAsync(cancellationToken);

        return TypedResults.Ok(await UserResponse.FromAsync(user, roles, requests, accounts, cancellationToken));
    }
}
