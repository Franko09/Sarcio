using Microsoft.EntityFrameworkCore;
using Sarcio.Domain.Assets;

namespace Sarcio.Infrastructure.Persistence.Assets;

internal sealed class AssetRepository(SarcioDbContext db) : IAssetRepository
{
    public async Task<IReadOnlyList<Asset>> GetAllAsync(CancellationToken cancellationToken = default) =>
        await db.Assets.AsNoTracking().OrderBy(a => a.AssetTag).ToListAsync(cancellationToken);

    public Task<Asset?> FindByTagAsync(AssetTag tag, CancellationToken cancellationToken = default) =>
        db.Assets.AsNoTracking().SingleOrDefaultAsync(a => a.AssetTag == tag, cancellationToken);
}
