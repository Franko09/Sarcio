using Microsoft.AspNetCore.Http.HttpResults;
using Sarcio.Api.Endpoints;
using Sarcio.Domain.Common;
using Sarcio.Domain.Users;
using Sarcio.Domain.WorkRequests;
using Sarcio.Infrastructure.Accounts;

namespace Sarcio.Api.Users;

/// <summary>
/// POST /api/users/{id}/give-access (administrators only): makes a one-time setup link, valid 48 hours,
/// for the user to choose their password. Giving access again replaces the link and ends their sessions,
/// e.g. when someone forgot their password. 409 for a deactivated user or one without an email.
/// </summary>
public sealed class GiveUserAccess : IEndpoint
{
    public static void Map(IEndpointRouteBuilder group) =>
        group.MapPost("/{id}/give-access", HandleAsync).RequireVersion().RequireAuthorization(Administrators.Policy);

    private static async Task<Results<Ok<AccessGivenResponse>, ProblemHttpResult>> HandleAsync(
        string id,
        VersionBody body,
        IUserRepository repository,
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

        user.GiveAccess(clock.GetUtcNow());
        await unitOfWork.SaveChangesAsync(cancellationToken);
        var token = await accounts.CreateSetupTokenAsync(user.Id);

        return TypedResults.Ok(new AccessGivenResponse(
            await UserResponse.FromAsync(user, requests, cancellationToken), SetupLinks.PathFor(user.Id, token)));
    }
}
