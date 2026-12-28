using Sarcio.Domain.Assets;

namespace Sarcio.Api.Assets;

/// <summary>The body of POST /api/equipment. Text is nullable so a missing field is reported by the domain rules.</summary>
public sealed record RegisterAsset(
    string? AssetTag,
    string? Name,
    AssetCategory? Category,
    string? Location,
    string? Manufacturer,
    string? Model,
    string? SerialNumber,
    string? Notes);
