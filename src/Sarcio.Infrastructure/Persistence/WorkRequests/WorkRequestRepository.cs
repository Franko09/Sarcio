using Microsoft.EntityFrameworkCore;
using Sarcio.Domain.WorkRequests;

namespace Sarcio.Infrastructure.Persistence.WorkRequests;

internal sealed class WorkRequestRepository(SarcioDbContext db) : IWorkRequestRepository
{
    public async Task<IReadOnlyList<WorkRequest>> GetAllAsync(CancellationToken cancellationToken = default) =>
        await db.WorkRequests.AsNoTracking().ToListAsync(cancellationToken);

    public Task<WorkRequest?> FindByNumberAsync(WorkRequestNumber number, CancellationToken cancellationToken = default) =>
        db.WorkRequests.AsNoTracking().SingleOrDefaultAsync(r => r.Number == number, cancellationToken);

    public async Task<WorkRequest?> FindForUpdateAsync(
        WorkRequestNumber number, byte[] expectedVersion, CancellationToken cancellationToken = default)
    {
        var request = await db.WorkRequests.SingleOrDefaultAsync(r => r.Number == number, cancellationToken);
        if (request is not null)
        {
            // EF updates "WHERE Version = <original>", so using the caller's version refuses a save over
            // changes they never saw, whether those came before they loaded the form or just now.
            db.Entry(request).Property(r => r.Version).OriginalValue = expectedVersion;
        }

        return request;
    }

    public async Task<IReadOnlyDictionary<Guid, RequestCounts>> CountByAssetAsync(CancellationToken cancellationToken = default) =>
        await CountAsync(db.WorkRequests, cancellationToken);

    public async Task<RequestCounts> CountForAssetAsync(Guid assetId, CancellationToken cancellationToken = default) =>
        (await CountAsync(db.WorkRequests.Where(r => r.AssetId == assetId), cancellationToken))
            .GetValueOrDefault(assetId, RequestCounts.None);

    public void Add(WorkRequest request) => db.WorkRequests.Add(request);

    /// <summary>
    /// Counts by equipment and status in the database, then adds up the open ones here, so which
    /// statuses are open stays defined once, in <see cref="WorkRequestStatusExtensions.IsOpen"/>.
    /// </summary>
    private static async Task<Dictionary<Guid, RequestCounts>> CountAsync(
        IQueryable<WorkRequest> requests, CancellationToken cancellationToken)
    {
        var rows = await requests
            .GroupBy(r => new { r.AssetId, r.Status })
            .Select(g => new { g.Key.AssetId, g.Key.Status, Count = g.Count() })
            .ToListAsync(cancellationToken);

        return rows
            .GroupBy(row => row.AssetId)
            .ToDictionary(
                g => g.Key,
                g => new RequestCounts(g.Where(row => row.Status.IsOpen()).Sum(row => row.Count), g.Sum(row => row.Count)));
    }
}
