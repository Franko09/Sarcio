using Microsoft.EntityFrameworkCore;
using Sarcio.Domain.WorkRequests;

namespace Sarcio.Infrastructure.Persistence;

internal sealed class EfWorkRequestRepository(SarcioDbContext db) : IWorkRequestRepository
{
    public async Task<IReadOnlyList<WorkRequest>> GetAllAsync(CancellationToken cancellationToken = default) =>
        await db.WorkRequests.AsNoTracking().ToListAsync(cancellationToken);

    public Task<WorkRequest?> FindByNumberAsync(WorkRequestNumber number, CancellationToken cancellationToken = default) =>
        db.WorkRequests.AsNoTracking().SingleOrDefaultAsync(r => r.Number == number, cancellationToken);

    public void Add(WorkRequest request) => db.WorkRequests.Add(request);
}
