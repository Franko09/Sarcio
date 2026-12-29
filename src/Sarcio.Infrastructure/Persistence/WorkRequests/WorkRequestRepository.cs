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
            ExpectedVersion.Hold(db, request, r => r.Version, expectedVersion);
        }

        return request;
    }

    public async Task<IReadOnlyDictionary<Guid, RequestCounts>> CountByAssetAsync(CancellationToken cancellationToken = default) =>
        await CountAsync(db.WorkRequests.Select(r => new StatusRow { Key = r.AssetId, Status = r.Status }), cancellationToken);

    public async Task<RequestCounts> CountForAssetAsync(Guid assetId, CancellationToken cancellationToken = default) =>
        (await CountAsync(
            db.WorkRequests.Where(r => r.AssetId == assetId).Select(r => new StatusRow { Key = r.AssetId, Status = r.Status }),
            cancellationToken))
        .GetValueOrDefault(assetId, RequestCounts.None);

    public async Task<IReadOnlyDictionary<Guid, RequestCounts>> CountByReporterAsync(CancellationToken cancellationToken = default) =>
        await CountAsync(db.WorkRequests.Select(r => new StatusRow { Key = r.ReportedById, Status = r.Status }), cancellationToken);

    public async Task<RequestCounts> CountForReporterAsync(Guid userId, CancellationToken cancellationToken = default) =>
        (await CountAsync(
            db.WorkRequests.Where(r => r.ReportedById == userId).Select(r => new StatusRow { Key = r.ReportedById, Status = r.Status }),
            cancellationToken))
        .GetValueOrDefault(userId, RequestCounts.None);

    public async Task<IReadOnlyDictionary<Guid, RequestCounts>> CountByTechnicianAsync(CancellationToken cancellationToken = default) =>
        await CountAsync(
            db.WorkRequests.Where(r => r.AssignedToId != null).Select(r => new StatusRow { Key = r.AssignedToId!.Value, Status = r.Status }),
            cancellationToken);

    public async Task<RequestCounts> CountForTechnicianAsync(Guid userId, CancellationToken cancellationToken = default) =>
        (await CountAsync(
            db.WorkRequests.Where(r => r.AssignedToId == userId).Select(r => new StatusRow { Key = userId, Status = r.Status }),
            cancellationToken))
        .GetValueOrDefault(userId, RequestCounts.None);

    public Task<int> CountNamingAsync(Guid userId, CancellationToken cancellationToken = default) =>
        db.WorkRequests.CountAsync(r => r.ReportedById == userId || r.AssignedToId == userId, cancellationToken);

    public void Add(WorkRequest request) => db.WorkRequests.Add(request);

    /// <summary>
    /// Counts by key (equipment or reporter) and status in the database, then adds up the open ones here,
    /// so which statuses are open stays defined once, in <see cref="WorkRequestStatusExtensions.IsOpen"/>.
    /// </summary>
    private static async Task<Dictionary<Guid, RequestCounts>> CountAsync(
        IQueryable<StatusRow> requests, CancellationToken cancellationToken)
    {
        var rows = await requests
            .GroupBy(r => new { r.Key, r.Status })
            .Select(g => new { g.Key.Key, g.Key.Status, Count = g.Count() })
            .ToListAsync(cancellationToken);

        return rows
            .GroupBy(row => row.Key)
            .ToDictionary(
                g => g.Key,
                g => new RequestCounts(g.Where(row => row.Status.IsOpen()).Sum(row => row.Count), g.Sum(row => row.Count)));
    }

    /// <summary>A request reduced to what is counted: what it is grouped by, and its status.</summary>
    private sealed class StatusRow
    {
        public Guid Key { get; init; }

        public WorkRequestStatus Status { get; init; }
    }
}
