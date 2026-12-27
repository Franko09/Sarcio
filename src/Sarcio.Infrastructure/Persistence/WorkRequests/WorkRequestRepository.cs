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

    public void Add(WorkRequest request) => db.WorkRequests.Add(request);
}
