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
/// POST /api/users/{id}/give-access: needs the ManageAccess permission, and every permission of the user's role (see <see cref="Grants"/>); makes a one-time setup link, valid 48 hours,
/// for the user to choose their password. Giving access again replaces the link and ends their sessions,
/// e.g. when someone forgot their password. 409 for a deactivated user or one without an email.
/// </summary>
public sealed class GiveUserAccess : IEndpoint
{
    public static void Map(IEndpointRouteBuilder group) =>
        group.MapPost("/{id}/give-access", HandleAsync).RequireVersion().RequirePermission(Permission.ManageAccess);

    private static async Task<Results<Ok<AccessGivenResponse>, ProblemHttpResult>> HandleAsync(
        string id,
        ClaimsPrincipal principal,
        VersionBody body,
        IUserRepository repository,
        IRoleRepository roles,
        IWorkRequestRepository requests,
        IAccountService accounts,
        IUnitOfWork unitOfWork,
        TimeProvider clock,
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

        user.GiveAccess(clock.GetUtcNow());
        await unitOfWork.SaveChangesAsync(cancellationToken);
        var token = await accounts.CreateSetupTokenAsync(user.Id);

        return TypedResults.Ok(new AccessGivenResponse(
            await UserResponse.FromAsync(user, roles, requests, accounts, cancellationToken), SetupLinks.PathFor(user.Id, token)));
    }
}
