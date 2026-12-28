using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Sarcio.Domain.WorkRequests;
using Sarcio.Infrastructure.Persistence.Assets;
using Sarcio.Infrastructure.Persistence.WorkRequests;

namespace Sarcio.Infrastructure.Persistence;

/// <summary>
/// Gets a development database ready: applies pending migrations, then adds sample assets and
/// sample requests (linked to the assets) to whichever is empty. Not for production, where migrations are a deployment step.
/// </summary>
internal sealed class DatabaseInitializer(
    SarcioDbContext db,
    IWorkRequestNumberGenerator numbers,
    TimeProvider clock,
    ILogger<DatabaseInitializer> logger)
{
    public async Task InitializeAsync(CancellationToken cancellationToken = default)
    {
        await db.Database.MigrateAsync(cancellationToken);

        // Each kind is seeded on its own, so a database that already has requests still gets assets.
        if (!await db.Assets.AnyAsync(cancellationToken))
        {
            var assets = SampleAssets.Create();
            db.Assets.AddRange(assets);
            await db.SaveChangesAsync(cancellationToken);
            logger.LogInformation("Added {Count} sample assets.", assets.Count);
        }

        if (!await db.WorkRequests.AnyAsync(cancellationToken))
        {
            var assets = await db.Assets.AsNoTracking().ToListAsync(cancellationToken);
            var requests = await SampleWorkRequests.CreateAsync(numbers, assets, clock.GetUtcNow(), cancellationToken);
            db.WorkRequests.AddRange(requests);
            await db.SaveChangesAsync(cancellationToken);
            logger.LogInformation("Added {Count} sample work requests.", requests.Count);
        }
    }
}
