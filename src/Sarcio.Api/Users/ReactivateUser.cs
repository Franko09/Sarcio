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
/// POST /api/users/{id}/reactivate: makes a deactivated user active again, so new requests can choose them.
/// 409 if they are already active or someone else saved them after the version the client saw.
/// </summary>
public sealed class ReactivateUser : IEndpoint
{
    public static void Map(IEndpointRouteBuilder group) =>
        group.MapPost("/{id}/reactivate", HandleAsync).RequireVersion().RequirePermission(Permission.ManageUsers);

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

        user.Reactivate();
        await unitOfWork.SaveChangesAsync(cancellationToken);

        return TypedResults.Ok(await UserResponse.FromAsync(user, roles, requests, accounts, cancellationToken));
    }
}
