using Microsoft.AspNetCore.Http.HttpResults;
using Sarcio.Api.ErrorHandling;
using Sarcio.Domain.Assets;
using Sarcio.Domain.Common;
using Sarcio.Domain.WorkRequests;

namespace Sarcio.Api.Assets;

public static class AssetEndpoints
{
    private const string GetByTagRoute = "GetAsset";

    public static IEndpointRouteBuilder MapAssetEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/equipment");

        group.MapGet("/", GetAllAsync);
        group.MapGet("/{tag}", GetByTagAsync).WithName(GetByTagRoute);
        group.MapPost("/", CreateAsync);
        group.MapPut("/{tag}", UpdateAsync);

        return app;
    }

    private static async Task<Ok<IEnumerable<AssetResponse>>> GetAllAsync(
        IAssetRepository repository,
        IWorkRequestRepository requests,
        CancellationToken cancellationToken)
    {
        var assets = await repository.GetAllAsync(cancellationToken);
        var counts = await requests.CountByAssetAsync(cancellationToken);
        return TypedResults.Ok(assets.Select(asset => AssetResponse.From(asset, counts.GetValueOrDefault(asset.Id, RequestCounts.None))));
    }

    private static async Task<Results<Ok<AssetResponse>, ProblemHttpResult>> GetByTagAsync(
        string tag,
        IAssetRepository repository,
        IWorkRequestRepository requests,
        CancellationToken cancellationToken)
    {
        // A malformed tag can't match any asset, so it is "not found" too.
        if (AssetTag.TryParse(tag, out var parsed)
            && await repository.FindByTagAsync(parsed, cancellationToken) is { } asset)
        {
            return TypedResults.Ok(AssetResponse.From(asset, await requests.CountForAssetAsync(asset.Id, cancellationToken)));
        }

        return AssetNotFound(tag);
    }

    /// <summary>
    /// Creates a piece of equipment. Broken rules, including a tag already used, become 400 through
    /// <see cref="ErrorHandling.ProblemDetailsExceptionHandler"/>.
    /// </summary>
    private static async Task<CreatedAtRoute<AssetResponse>> CreateAsync(
        CreateAsset body,
        IAssetRepository repository,
        IUnitOfWork unitOfWork,
        CancellationToken cancellationToken)
    {
        var asset = await Asset.CreateAsync(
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
            AssetResponse.From(asset, RequestCounts.None),
            GetByTagRoute,
            new { tag = asset.AssetTag.Value });
    }

    /// <summary>
    /// Corrects a piece of equipment's details. 409 if someone else saved it after the version the client
    /// edited (see <see cref="ErrorHandling.ProblemDetailsExceptionHandler"/>).
    /// </summary>
    private static async Task<Results<Ok<AssetResponse>, ValidationProblem, ProblemHttpResult>> UpdateAsync(
        string tag,
        UpdateAsset body,
        IAssetRepository repository,
        IWorkRequestRepository requests,
        IUnitOfWork unitOfWork,
        CancellationToken cancellationToken)
    {
        if (body.Version is not { } version)
        {
            return TypedResults.ValidationProblem(
                new Dictionary<string, string[]> { ["version"] = [ValidationMessages.VersionMissing] });
        }

        // A malformed tag can't match any asset, so it is "not found" too.
        if (!AssetTag.TryParse(tag, out var parsed)
            || await repository.FindForUpdateAsync(parsed, version, cancellationToken) is not { } asset)
        {
            return AssetNotFound(tag);
        }

        asset.UpdateDetails(body.Name, body.Category, body.Location, body.Manufacturer, body.Model, body.SerialNumber, body.Notes);
        await unitOfWork.SaveChangesAsync(cancellationToken);

        return TypedResults.Ok(AssetResponse.From(asset, await requests.CountForAssetAsync(asset.Id, cancellationToken)));
    }

    private static ProblemHttpResult AssetNotFound(string tag) => TypedResults.Problem(
        statusCode: StatusCodes.Status404NotFound,
        title: "Equipment not found",
        detail: $"There is no equipment {tag}.");
}
