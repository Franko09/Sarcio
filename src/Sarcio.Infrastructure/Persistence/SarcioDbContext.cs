using Microsoft.EntityFrameworkCore;
using Sarcio.Domain;
using Sarcio.Domain.WorkRequests;

namespace Sarcio.Infrastructure.Persistence;

/// <summary>The Sarcio database. Also the unit of work: changes are saved together.</summary>
public sealed class SarcioDbContext(DbContextOptions<SarcioDbContext> options) : DbContext(options), IUnitOfWork
{
    /// <summary>The SQL Server sequence that hands out request numbers.</summary>
    internal const string WorkRequestNumberSequence = "WorkRequestNumbers";

    public DbSet<WorkRequest> WorkRequests => Set<WorkRequest>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.HasSequence<int>(WorkRequestNumberSequence).StartsAt(1001);
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(SarcioDbContext).Assembly);
    }
}
