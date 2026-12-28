using Microsoft.AspNetCore.Http.HttpResults;
using Sarcio.Api.Endpoints;
using Sarcio.Domain.Assets;
using Sarcio.Domain.WorkRequests;

namespace Sarcio.Api.Assets;

/// <summary>GET /api/equipment: all the equipment, active and retired, with request counts.</summary>
public sealed class GetAssets : IEndpoint
{
    public static void Map(IEndpointRouteBuilder group) => group.MapGet("/", HandleAsync);

    private static async Task<Ok<IEnumerable<AssetResponse>>> HandleAsync(
        IAssetRepository repository,
        IWorkRequestRepository requests,
        CancellationToken cancellationToken)
    {
        var assets = await repository.GetAllAsync(cancellationToken);
        var counts = await requests.CountByAssetAsync(cancellationToken);
        return TypedResults.Ok(assets.Select(asset => AssetResponse.From(asset, counts.GetValueOrDefault(asset.Id, RequestCounts.None))));
    }
}
