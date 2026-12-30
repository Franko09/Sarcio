using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using Sarcio.Api.Endpoints;
using Sarcio.Domain.Assets;
using Sarcio.Domain.Common;
using Sarcio.Domain.Roles;
using Sarcio.Domain.WorkRequests;

namespace Sarcio.Api.Assets;

/// <summary>
/// DELETE /api/equipment/{tag}: deletes equipment no request ever used. 409 "Retire it instead" when
/// requests use it, or if the version is out of date. The version comes in the body, as for the other actions.
/// </summary>
public sealed class DeleteAsset : IEndpoint
{
    public static void Map(IEndpointRouteBuilder group) =>
        group.MapDelete("/{tag}", HandleAsync).RequireVersion().RequirePermission(Permission.ManageEquipment);

    private static async Task<Results<NoContent, ProblemHttpResult>> HandleAsync(
        string tag,
        [FromBody] VersionBody body,
        IAssetRepository repository,
        IWorkRequestRepository requests,
        IUnitOfWork unitOfWork,
        CancellationToken cancellationToken)
    {
        if (await AssetLookup.FindForUpdateAsync(repository, tag, body.CheckedVersion(), cancellationToken) is not { } asset)
        {
            return AssetLookup.NotFound(tag);
        }

        var counts = await requests.CountForAssetAsync(asset.Id, cancellationToken);
        asset.EnsureCanBeDeleted(counts.Total);
        repository.Remove(asset);
        await unitOfWork.SaveChangesAsync(cancellationToken);

        return TypedResults.NoContent();
    }
}
