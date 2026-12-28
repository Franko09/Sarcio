using Microsoft.AspNetCore.Http.HttpResults;
using Sarcio.Domain.Assets;
using Sarcio.Domain.Common;

namespace Sarcio.Api.Assets;

public static class AssetEndpoints
{
    private const string GetByTagRoute = "GetAsset";

    public static IEndpointRouteBuilder MapAssetEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/equipment");

        group.MapGet("/", GetAllAsync);
        group.MapGet("/{tag}", GetByTagAsync).WithName(GetByTagRoute);
        group.MapPost("/", RegisterAsync);

        return app;
    }

    private static async Task<Ok<IEnumerable<AssetResponse>>> GetAllAsync(
        IAssetRepository repository,
        CancellationToken cancellationToken)
    {
        var assets = await repository.GetAllAsync(cancellationToken);
        return TypedResults.Ok(assets.Select(AssetResponse.From));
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

    /// <summary>
    /// Adds a piece of equipment. Broken rules, including a tag already used, become 400 through
    /// <see cref="ErrorHandling.ProblemDetailsExceptionHandler"/>.
    /// </summary>
    private static async Task<CreatedAtRoute<AssetResponse>> RegisterAsync(
        RegisterAsset body,
        IAssetRepository repository,
        IUnitOfWork unitOfWork,
        CancellationToken cancellationToken)
    {
        var asset = await Asset.RegisterAsync(
            repository,
            body.AssetTag,
            body.Name,
            body.Category,
            body.Location,
            body.Manufacturer,
            body.Model,
            body.SerialNumber,
            body.Notes,
            cancellationToken);

        repository.Add(asset);
        await unitOfWork.SaveChangesAsync(cancellationToken);

        return TypedResults.CreatedAtRoute(
            AssetResponse.From(asset),
            GetByTagRoute,
            new { tag = asset.AssetTag.Value });
    }
}
