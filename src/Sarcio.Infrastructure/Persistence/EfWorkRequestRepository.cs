using Microsoft.EntityFrameworkCore;
using Sarcio.Domain.WorkRequests;

namespace Sarcio.Infrastructure.Persistence;

internal sealed class EfWorkRequestRepository(SarcioDbContext db) : IWorkRequestRepository
{
    public async Task<IReadOnlyList<WorkRequest>> GetAllAsync(CancellationToken cancellationToken = default) =>
        await db.WorkRequests.AsNoTracking().ToListAsync(cancellationToken);
}
