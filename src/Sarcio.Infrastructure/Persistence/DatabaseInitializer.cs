using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Sarcio.Domain.WorkRequests;

namespace Sarcio.Infrastructure.Persistence;

/// <summary>
/// Gets a development database ready: applies pending migrations, then adds sample requests
/// if there are none. Not for production, where migrations are a deployment step.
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

        if (await db.WorkRequests.AnyAsync(cancellationToken))
        {
            return;
        }

        var samples = await SampleWorkRequests.CreateAsync(numbers, clock.GetUtcNow(), cancellationToken);
        db.WorkRequests.AddRange(samples);
        await db.SaveChangesAsync(cancellationToken);
        logger.LogInformation("Added {Count} sample work requests.", samples.Count);
    }
}
