using Microsoft.AspNetCore.Http.HttpResults;
using Sarcio.Api.Endpoints;
using Sarcio.Domain.Assets;
using Sarcio.Domain.Common;
using Sarcio.Domain.Roles;
using Sarcio.Domain.WorkRequests;

namespace Sarcio.Api.Assets;

/// <summary>
/// POST /api/equipment: creates a piece of equipment. Broken rules, including a tag already used, become
/// 400 through <see cref="ErrorHandling.ProblemDetailsExceptionHandler"/>.
/// </summary>
public sealed class CreateAsset : IEndpoint
{
    public static void Map(IEndpointRouteBuilder group) =>
        group.MapPost("/", HandleAsync).RequirePermission(Permission.ManageEquipment);

    private static async Task<CreatedAtRoute<AssetResponse>> HandleAsync(
        Body body,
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
            GetAsset.RouteName,
            new { tag = asset.AssetTag.Value });
    }

    /// <summary>The new equipment. Text is nullable so a missing field is reported by the domain rules.</summary>
    public sealed record Body(
        string? AssetTag,
        string? Name,
        AssetCategory? Category,
        string? Location,
        string? Manufacturer,
        string? Model,
        string? SerialNumber,
        string? Notes);
}
