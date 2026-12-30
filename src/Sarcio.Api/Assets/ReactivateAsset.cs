using Microsoft.AspNetCore.Http.HttpResults;
using Sarcio.Api.Endpoints;
using Sarcio.Domain.Assets;
using Sarcio.Domain.Common;
using Sarcio.Domain.Roles;
using Sarcio.Domain.WorkRequests;

namespace Sarcio.Api.Assets;

/// <summary>
/// POST /api/equipment/{tag}/reactivate: puts retired equipment back in use. 409 if it is already in use
/// or the version is out of date.
/// </summary>
public sealed class ReactivateAsset : IEndpoint
{
    public static void Map(IEndpointRouteBuilder group) =>
        group.MapPost("/{tag}/reactivate", HandleAsync).RequireVersion().RequirePermission(Permission.ManageEquipment);

    private static async Task<Results<Ok<AssetResponse>, ProblemHttpResult>> HandleAsync(
        string tag,
        VersionBody body,
        IAssetRepository repository,
        IWorkRequestRepository requests,
        IUnitOfWork unitOfWork,
        CancellationToken cancellationToken)
    {
        if (await AssetLookup.FindForUpdateAsync(repository, tag, body.CheckedVersion(), cancellationToken) is not { } asset)
        {
            return AssetLookup.NotFound(tag);
        }

        asset.Reactivate();
        await unitOfWork.SaveChangesAsync(cancellationToken);

        return TypedResults.Ok(await AssetResponse.FromAsync(asset, requests, cancellationToken));
    }
}
