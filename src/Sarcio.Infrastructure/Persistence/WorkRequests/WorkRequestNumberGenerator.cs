using Microsoft.EntityFrameworkCore;
using Sarcio.Domain.WorkRequests;

namespace Sarcio.Infrastructure.Persistence.WorkRequests;

/// <summary>Takes the next value from a SQL Server sequence, which never hands out the same number twice.</summary>
internal sealed class WorkRequestNumberGenerator(SarcioDbContext db) : IWorkRequestNumberGenerator
{
    // Fixed text, no user input. SQL Server doesn't allow NEXT VALUE FOR inside a subquery,
    // so the result is read as a list rather than composed with Single().
    private const string NextValueSql =
        "SELECT NEXT VALUE FOR [" + SarcioDbContext.WorkRequestNumberSequence + "] AS [Value]";

    public async Task<WorkRequestNumber> NextAsync(CancellationToken cancellationToken = default)
    {
        var values = await db.Database.SqlQueryRaw<int>(NextValueSql).ToListAsync(cancellationToken);
        return new WorkRequestNumber(values.Single());
    }
}
