namespace Sarcio.Domain.Assets;

/// <summary>Whether an asset is in use. A retired asset keeps its history but takes no new requests.</summary>
public enum AssetStatus
{
    Active,
    Retired,
}
