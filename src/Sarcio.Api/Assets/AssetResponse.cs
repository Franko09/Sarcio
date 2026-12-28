using Sarcio.Domain.Assets;
using Sarcio.Domain.WorkRequests;

namespace Sarcio.Api.Assets;

/// <summary>An asset as the front end receives it, with how many requests it has.</summary>
public sealed record AssetResponse(
    Guid Id,
    string AssetTag,
    string Name,
    AssetCategory Category,
    string? Location,
    string? Manufacturer,
    string? Model,
    string? SerialNumber,
    string? Notes,
    AssetStatus Status,
    DateTimeOffset? RetiredAt,
    RequestCounts Requests,
    byte[] Version)
{
    public static AssetResponse From(Asset asset, RequestCounts requests) => new(
        asset.Id,
        asset.AssetTag.Value,
        asset.Name,
        asset.Category,
        asset.Location,
        asset.Manufacturer,
        asset.Model,
        asset.SerialNumber,
        asset.Notes,
        asset.Status,
        asset.RetiredAt,
        requests,
        asset.Version);

    /// <summary>The response for one piece of equipment, counting its requests.</summary>
    public static async Task<AssetResponse> FromAsync(
        Asset asset, IWorkRequestRepository requests, CancellationToken cancellationToken) =>
        From(asset, await requests.CountForAssetAsync(asset.Id, cancellationToken));
}
