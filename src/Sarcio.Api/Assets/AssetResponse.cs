using Sarcio.Domain.Assets;

namespace Sarcio.Api.Assets;

/// <summary>An asset as the front end receives it.</summary>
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
    byte[] Version)
{
    public static AssetResponse From(Asset asset) => new(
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
        asset.Version);
}
