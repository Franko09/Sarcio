using Microsoft.AspNetCore.Http.HttpResults;
using Sarcio.Api.Endpoints;
using Sarcio.Domain.Assets;
using Sarcio.Domain.Roles;
using Sarcio.Domain.Users;
using Sarcio.Domain.WorkRequests;

namespace Sarcio.Api.WorkRequests;

/// <summary>GET /api/requests: every request, with its equipment's tag and name and its people's names.</summary>
public sealed class GetWorkRequests : IEndpoint
{
    public static void Map(IEndpointRouteBuilder group) =>
        group.MapGet("/", HandleAsync).RequirePermission(Permission.ViewRequests);

    private static async Task<Ok<IEnumerable<WorkRequestResponse>>> HandleAsync(
        IWorkRequestRepository repository,
        IAssetRepository assets,
        IUserRepository users,
        TimeProvider clock,
        CancellationToken cancellationToken)
    {
        var requests = await repository.GetAllAsync(cancellationToken);
        var assetsById = (await assets.GetAllAsync(cancellationToken)).ToDictionary(asset => asset.Id);
        var usersById = (await users.GetAllAsync(cancellationToken)).ToDictionary(user => user.Id);
        var now = clock.GetUtcNow();
        return TypedResults.Ok(requests.Select(request => WorkRequestResponse.From(
            request,
            assetsById[request.AssetId],
            usersById[request.ReportedById],
            request.AssignedToId is { } technicianId ? usersById[technicianId] : null,
            now)));
    }
}
