using Microsoft.AspNetCore.Http.HttpResults;
using Sarcio.Domain.Assets;

namespace Sarcio.Api.Assets;

public static class AssetEndpoints
{
    private const string GetByTagRoute = "GetAsset";

    public static IEndpointRouteBuilder MapAssetEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/equipment");

        group.MapGet("/", GetAllAsync);
        group.MapGet("/{tag}", GetByTagAsync).WithName(GetByTagRoute);

        return app;
    }

    private static async Task<Ok<IEnumerable<AssetResponse>>> GetAllAsync(
        IAssetRepository repository,
        CancellationToken cancellationToken)
    {
        var asset = await repository.GetAllAsync(cancellationToken);
        return TypedResults.Ok(asset.Select(AssetResponse.From));
    }

    private static async Task<Results<Ok<AssetResponse>, ProblemHttpResult>> GetByTagAsync(
        string tag,
        IAssetRepository repository,
        CancellationToken cancellationToken)
    {
        // A malformed tag can't match any asset, so it is "not found" too.
        if (AssetTag.TryParse(tag, out var parsed)
            && await repository.FindByTagAsync(parsed, cancellationToken) is { } asset)
        {
            return TypedResults.Ok(AssetResponse.From(asset));
        }

        return TypedResults.Problem(
            statusCode: StatusCodes.Status404NotFound,
            title: "Equipment not found",
            detail: $"There is no equipment {tag}.");
    }
}
