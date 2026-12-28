using Sarcio.Domain.Common;

namespace Sarcio.Domain.Assets;

/// <summary>Where assets are kept. Infrastructure provides the implementation.</summary>
public interface IAssetRepository
{
    Task<IReadOnlyList<Asset>> GetAllAsync(CancellationToken cancellationToken = default);

    /// <returns>The asset with this id, or <see langword="null"/> if there is none.</returns>
    Task<Asset?> FindByIdAsync(Guid id, CancellationToken cancellationToken = default);

    /// <returns>The asset with this tag, or <see langword="null"/> if there is none.</returns>
    Task<Asset?> FindByTagAsync(AssetTag tag, CancellationToken cancellationToken = default);

    /// <summary>
    /// Loads an asset to change it. Saving fails with <see cref="ConcurrencyConflictException"/>
    /// if it no longer has <paramref name="expectedVersion"/>, i.e. someone else saved it since.
    /// </summary>
    /// <returns>The asset with this tag, or <see langword="null"/> if there is none.</returns>
    Task<Asset?> FindForUpdateAsync(AssetTag tag, byte[] expectedVersion, CancellationToken cancellationToken = default);

    /// <returns><see langword="true"/> if an asset, active or retired, has this tag.</returns>
    Task<bool> TagExistsAsync(AssetTag tag, CancellationToken cancellationToken = default);

    /// <summary>Adds a new asset. It is stored when the unit of work saves.</summary>
    void Add(Asset asset);

    /// <summary>Deletes an asset loaded with <see cref="FindForUpdateAsync"/>. It goes when the unit of work saves.</summary>
    void Remove(Asset asset);
}
