using Microsoft.AspNetCore.Http.HttpResults;
using Sarcio.Api.Endpoints;
using Sarcio.Domain.Assets;
using Sarcio.Domain.Roles;
using Sarcio.Domain.WorkRequests;

namespace Sarcio.Api.Assets;

/// <summary>GET /api/equipment/{tag}: one piece of equipment, by its tag in any letter case.</summary>
public sealed class GetAsset : IEndpoint
{
    /// <summary>The route's name, for links to a piece of equipment, e.g. after creating it.</summary>
    public const string RouteName = "GetAsset";

    public static void Map(IEndpointRouteBuilder group) =>
        group.MapGet("/{tag}", HandleAsync).WithName(RouteName).RequirePermission(Permission.ViewEquipment);

    private static async Task<Results<Ok<AssetResponse>, ProblemHttpResult>> HandleAsync(
        string tag,
        IAssetRepository repository,
        IWorkRequestRepository requests,
        CancellationToken cancellationToken)
    {
        if (AssetTag.TryParse(tag, out var parsed)
            && await repository.FindByTagAsync(parsed, cancellationToken) is { } asset)
        {
            return TypedResults.Ok(await AssetResponse.FromAsync(asset, requests, cancellationToken));
        }

        return AssetLookup.NotFound(tag);
    }
}
