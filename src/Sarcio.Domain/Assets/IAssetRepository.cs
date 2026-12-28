namespace Sarcio.Domain.Assets;

/// <summary>Where assets are kept. Infrastructure provides the implementation.</summary>
public interface IAssetRepository
{
    Task<IReadOnlyList<Asset>> GetAllAsync(CancellationToken cancellationToken = default);

    /// <returns>The asset with this tag, or <see langword="null"/> if there is none.</returns>
    Task<Asset?> FindByTagAsync(AssetTag tag, CancellationToken cancellationToken = default);

    /// <returns><see langword="true"/> if an asset, active or retired, has this tag.</returns>
    Task<bool> TagExistsAsync(AssetTag tag, CancellationToken cancellationToken = default);

    /// <summary>Adds a new asset. It is stored when the unit of work saves.</summary>
    void Add(Asset asset);
}
