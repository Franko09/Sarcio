using Microsoft.EntityFrameworkCore;
using Sarcio.Domain.Assets;

namespace Sarcio.Infrastructure.Persistence.Assets;

internal sealed class AssetRepository(SarcioDbContext db) : IAssetRepository
{
    public async Task<IReadOnlyList<Asset>> GetAllAsync(CancellationToken cancellationToken = default) =>
        await db.Assets.AsNoTracking().OrderBy(a => a.AssetTag).ToListAsync(cancellationToken);

    public Task<Asset?> FindByIdAsync(Guid id, CancellationToken cancellationToken = default) =>
        db.Assets.AsNoTracking().SingleOrDefaultAsync(a => a.Id == id, cancellationToken);

    public Task<Asset?> FindByTagAsync(AssetTag tag, CancellationToken cancellationToken = default) =>
        db.Assets.AsNoTracking().SingleOrDefaultAsync(a => a.AssetTag == tag, cancellationToken);

    public async Task<Asset?> FindForUpdateAsync(
        AssetTag tag, byte[] expectedVersion, CancellationToken cancellationToken = default)
    {
        var asset = await db.Assets.SingleOrDefaultAsync(a => a.AssetTag == tag, cancellationToken);
        if (asset is not null)
        {
            // EF updates "WHERE Version = <original>", so using the caller's version refuses a save over
            // changes they never saw.
            db.Entry(asset).Property(a => a.Version).OriginalValue = expectedVersion;
        }

        return asset;
    }

    public Task<bool> TagExistsAsync(AssetTag tag, CancellationToken cancellationToken = default) =>
        db.Assets.AnyAsync(a => a.AssetTag == tag, cancellationToken);

    public void Add(Asset asset) => db.Assets.Add(asset);

    public void Remove(Asset asset) => db.Assets.Remove(asset);
}
