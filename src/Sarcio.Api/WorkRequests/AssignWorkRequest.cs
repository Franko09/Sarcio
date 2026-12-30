using Microsoft.AspNetCore.Http.HttpResults;
using Sarcio.Api.Endpoints;
using Sarcio.Domain.Assets;
using Sarcio.Domain.Common;
using Sarcio.Domain.Roles;
using Sarcio.Domain.Users;
using Sarcio.Domain.WorkRequests;

namespace Sarcio.Api.WorkRequests;

/// <summary>
/// POST /api/requests/{number}/assign: gives the request to an active technician, or to another one.
/// 400 with a field error if the technician can't take it; 409 if the request is no longer open or if
/// someone else saved it after the version the client saw.
/// </summary>
public sealed class AssignWorkRequest : IEndpoint
{
    public static void Map(IEndpointRouteBuilder group) =>
        group.MapPost("/{number}/assign", HandleAsync).RequireVersion().RequirePermission(Permission.AssignRequests);

    private static async Task<Results<Ok<WorkRequestResponse>, ProblemHttpResult>> HandleAsync(
        string number,
        Body body,
        IWorkRequestRepository repository,
        IAssetRepository assets,
        IUserRepository users,
        IRoleRepository roles,
        IUnitOfWork unitOfWork,
        TimeProvider clock,
        CancellationToken cancellationToken)
    {
        if (await WorkRequestLookup.FindForUpdateAsync(repository, number, body.CheckedVersion(), cancellationToken) is not { } request)
        {
            return WorkRequestLookup.NotFound(number);
        }

        await request.AssignAsync(users, roles, body.TechnicianId, cancellationToken);
        await unitOfWork.SaveChangesAsync(cancellationToken);

        return TypedResults.Ok(await WorkRequestResponse.FromAsync(request, assets, users, clock.GetUtcNow(), cancellationToken));
    }

    /// <summary>The technician's user id, and the version the user saw when choosing them.</summary>
    public sealed record Body(Guid? TechnicianId, byte[]? Version) : IVersionedBody;
}
