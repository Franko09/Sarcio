namespace Sarcio.Domain.Assets;

/// <summary>Where asset is kept. Infrastructure provides the implementation.</summary>
public interface IAssetRepository
{
    Task<IReadOnlyList<Asset>> GetAllAsync(CancellationToken cancellationToken = default);

    /// <returns>The asset with this tag, or <see langword="null"/> if there is none.</returns>
    Task<Asset?> FindByTagAsync(AssetTag tag, CancellationToken cancellationToken = default);
}
