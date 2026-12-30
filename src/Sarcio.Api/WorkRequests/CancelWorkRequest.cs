using Microsoft.AspNetCore.Http.HttpResults;
using Sarcio.Api.Endpoints;
using Sarcio.Domain.Assets;
using Sarcio.Domain.Common;
using Sarcio.Domain.Roles;
using Sarcio.Domain.Users;
using Sarcio.Domain.WorkRequests;

namespace Sarcio.Api.WorkRequests;

/// <summary>
/// POST /api/requests/{number}/cancel: cancels a request with a reason; it keeps its data and stays in the
/// history. A change of state, not a removal, so it is a POST action: there is no DELETE. 409 if it is no
/// longer open or if someone else saved it after the version the client saw.
/// </summary>
public sealed class CancelWorkRequest : IEndpoint
{
    public static void Map(IEndpointRouteBuilder group) =>
        group.MapPost("/{number}/cancel", HandleAsync).RequireVersion().RequirePermission(Permission.CancelRequests);

    private static async Task<Results<Ok<WorkRequestResponse>, ProblemHttpResult>> HandleAsync(
        string number,
        Body body,
        IWorkRequestRepository repository,
        IAssetRepository assets,
        IUserRepository users,
        IUnitOfWork unitOfWork,
        TimeProvider clock,
        CancellationToken cancellationToken)
    {
        if (await WorkRequestLookup.FindForUpdateAsync(repository, number, body.CheckedVersion(), cancellationToken) is not { } request)
        {
            return WorkRequestLookup.NotFound(number);
        }

        var now = clock.GetUtcNow();
        request.Cancel(body.Reason, now);
        await unitOfWork.SaveChangesAsync(cancellationToken);

        return TypedResults.Ok(await WorkRequestResponse.FromAsync(request, assets, users, now, cancellationToken));
    }

    /// <summary>Why no repair is needed (required), and the version the user saw when deciding to cancel.</summary>
    public sealed record Body(string? Reason, byte[]? Version) : IVersionedBody;
}
