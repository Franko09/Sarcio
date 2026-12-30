using Microsoft.AspNetCore.Http.HttpResults;
using Sarcio.Api.Endpoints;
using Sarcio.Domain.Assets;
using Sarcio.Domain.Common;
using Sarcio.Domain.Roles;
using Sarcio.Domain.WorkRequests;

namespace Sarcio.Api.Assets;

/// <summary>
/// POST /api/equipment/{tag}/retire: takes equipment out of use; it stays listed, with its requests.
/// 409 if it is already retired or someone else saved it after the version the client saw.
/// </summary>
public sealed class RetireAsset : IEndpoint
{
    public static void Map(IEndpointRouteBuilder group) =>
        group.MapPost("/{tag}/retire", HandleAsync).RequireVersion().RequirePermission(Permission.ManageEquipment);

    private static async Task<Results<Ok<AssetResponse>, ProblemHttpResult>> HandleAsync(
        string tag,
        VersionBody body,
        IAssetRepository repository,
        IWorkRequestRepository requests,
        IUnitOfWork unitOfWork,
        TimeProvider clock,
        CancellationToken cancellationToken)
    {
        if (await AssetLookup.FindForUpdateAsync(repository, tag, body.CheckedVersion(), cancellationToken) is not { } asset)
        {
            return AssetLookup.NotFound(tag);
        }

        asset.Retire(clock.GetUtcNow());
        await unitOfWork.SaveChangesAsync(cancellationToken);

        return TypedResults.Ok(await AssetResponse.FromAsync(asset, requests, cancellationToken));
    }
}
