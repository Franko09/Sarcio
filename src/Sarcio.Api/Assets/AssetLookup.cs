using Microsoft.AspNetCore.Http.HttpResults;
using Sarcio.Domain.Assets;

namespace Sarcio.Api.Assets;

/// <summary>Finding equipment by the tag in a URL, shared by the equipment endpoints.</summary>
internal static class AssetLookup
{
    /// <returns>The asset to change, at the version the client saw, or null if the tag is malformed or unknown.</returns>
    public static async Task<Asset?> FindForUpdateAsync(
        IAssetRepository repository, string tag, byte[] version, CancellationToken cancellationToken) =>
        AssetTag.TryParse(tag, out var parsed)
            ? await repository.FindForUpdateAsync(parsed, version, cancellationToken)
            : null;

    /// <summary>404 for a tag no equipment has; a malformed tag can't match any, so it is "not found" too.</summary>
    public static ProblemHttpResult NotFound(string tag) => TypedResults.Problem(
        statusCode: StatusCodes.Status404NotFound,
        title: "Equipment not found",
        detail: $"There is no equipment {tag}.");
}
