using Microsoft.AspNetCore.Http.HttpResults;
using Sarcio.Api.Endpoints;
using Sarcio.Domain.Assets;
using Sarcio.Domain.WorkRequests;

namespace Sarcio.Api.WorkRequests;

/// <summary>GET /api/requests: every request, with its equipment's tag and name.</summary>
public sealed class GetWorkRequests : IEndpoint
{
    public static void Map(IEndpointRouteBuilder group) => group.MapGet("/", HandleAsync);

    private static async Task<Ok<IEnumerable<WorkRequestResponse>>> HandleAsync(
        IWorkRequestRepository repository,
        IAssetRepository assets,
        TimeProvider clock,
        CancellationToken cancellationToken)
    {
        var requests = await repository.GetAllAsync(cancellationToken);
        var assetsById = (await assets.GetAllAsync(cancellationToken)).ToDictionary(asset => asset.Id);
        var now = clock.GetUtcNow();
        return TypedResults.Ok(requests.Select(request => WorkRequestResponse.From(request, assetsById[request.AssetId], now)));
    }
}
