using Microsoft.AspNetCore.Http.HttpResults;
using Sarcio.Api.Endpoints;
using Sarcio.Domain.Assets;
using Sarcio.Domain.Common;
using Sarcio.Domain.Roles;
using Sarcio.Domain.WorkRequests;

namespace Sarcio.Api.Assets;

/// <summary>
/// PUT /api/equipment/{tag}: corrects a piece of equipment's details. 409 if someone else saved it after
/// the version the client edited (see <see cref="ErrorHandling.ProblemDetailsExceptionHandler"/>).
/// </summary>
public sealed class UpdateAsset : IEndpoint
{
    public static void Map(IEndpointRouteBuilder group) =>
        group.MapPut("/{tag}", HandleAsync).RequireVersion().RequirePermission(Permission.ManageEquipment);

    private static async Task<Results<Ok<AssetResponse>, ProblemHttpResult>> HandleAsync(
        string tag,
        Body body,
        IAssetRepository repository,
        IWorkRequestRepository requests,
        IUnitOfWork unitOfWork,
        CancellationToken cancellationToken)
    {
        if (await AssetLookup.FindForUpdateAsync(repository, tag, body.CheckedVersion(), cancellationToken) is not { } asset)
        {
            return AssetLookup.NotFound(tag);
        }

        asset.UpdateDetails(body.Name, body.Category, body.Location, body.Manufacturer, body.Model, body.SerialNumber, body.Notes);
        await unitOfWork.SaveChangesAsync(cancellationToken);

        return TypedResults.Ok(await AssetResponse.FromAsync(asset, requests, cancellationToken));
    }

    /// <summary>The new details, and the version they were edited from. The tag never changes.</summary>
    public sealed record Body(
        string? Name,
        AssetCategory? Category,
        string? Location,
        string? Manufacturer,
        string? Model,
        string? SerialNumber,
        string? Notes,
        byte[]? Version) : IVersionedBody;
}
