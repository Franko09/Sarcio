using System.Linq.Expressions;
using Sarcio.Domain.Common;

namespace Sarcio.Infrastructure.Persistence;

/// <summary>Holds a loaded aggregate to the version the client saw, for the repositories' <c>FindForUpdateAsync</c>.</summary>
internal static class ExpectedVersion
{
    /// <summary>
    /// Refuses at once if the aggregate was saved since the client read it, before any rule runs, so the
    /// client hears "changed by someone else" (and can reload) rather than a rule about a state it never saw.
    /// Also makes the save itself check that version, for a change made between this load and the save.
    /// </summary>
    /// <exception cref="ConcurrencyConflictException">The stored version isn't <paramref name="expected"/>.</exception>
    public static void Hold<TEntity>(
        SarcioDbContext db, TEntity entity, Expression<Func<TEntity, byte[]>> version, byte[] expected)
        where TEntity : class
    {
        var property = db.Entry(entity).Property(version);
        if (!property.CurrentValue.AsSpan().SequenceEqual(expected))
        {
            throw new ConcurrencyConflictException();
        }

        // EF updates "WHERE Version = <original>": a save after someone else's is refused too.
        property.OriginalValue = expected;
    }
}
