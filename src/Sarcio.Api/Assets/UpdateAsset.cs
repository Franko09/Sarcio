using Sarcio.Domain.Assets;

namespace Sarcio.Api.Assets;

/// <summary>The body of PUT /api/equipment/{tag}: the new details, and the version they were edited from.</summary>
public sealed record UpdateAsset(
    string? Name,
    AssetCategory? Category,
    string? Location,
    string? Manufacturer,
    string? Model,
    string? SerialNumber,
    string? Notes,
    byte[]? Version);
