using Sarcio.Domain.Assets;

namespace Sarcio.Domain.Tests.Assets;

/// <summary>An in-memory register of assets that counts how often a tag was looked up.</summary>
internal sealed class FakeAssetRepository(params string[] existingTags) : IAssetRepository
{
    private readonly List<Asset> assets = [.. existingTags.Select(tag => new Asset(tag, "Existing", AssetCategory.Other, null, null, null, null, null))];

    public int TagLookups { get; private set; }

    /// <summary>The asset with this tag, for a test to arrange or check.</summary>
    public Asset Get(string tag) => assets.Single(asset => asset.AssetTag.Value == tag);

    public Task<IReadOnlyList<Asset>> GetAllAsync(CancellationToken cancellationToken = default) =>
        Task.FromResult<IReadOnlyList<Asset>>(assets);

    public Task<Asset?> FindByIdAsync(Guid id, CancellationToken cancellationToken = default) =>
        Task.FromResult(assets.SingleOrDefault(asset => asset.Id == id));

    public Task<Asset?> FindByTagAsync(AssetTag tag, CancellationToken cancellationToken = default) =>
        Task.FromResult(assets.SingleOrDefault(asset => asset.AssetTag == tag));

    /// <summary>Versions aren't checked here; the database does that.</summary>
    public Task<Asset?> FindForUpdateAsync(AssetTag tag, byte[] expectedVersion, CancellationToken cancellationToken = default) =>
        FindByTagAsync(tag, cancellationToken);

    public Task<bool> TagExistsAsync(AssetTag tag, CancellationToken cancellationToken = default)
    {
        TagLookups++;
        return Task.FromResult(assets.Any(asset => asset.AssetTag == tag));
    }

    public void Add(Asset asset) => assets.Add(asset);

    public void Remove(Asset asset) => assets.Remove(asset);
}
