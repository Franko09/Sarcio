using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Sarcio.Domain.Assets;
using Sarcio.Domain.Common;
using Sarcio.Domain.Roles;
using Sarcio.Domain.Settings;
using Sarcio.Domain.Users;
using Sarcio.Domain.WorkRequests;

namespace Sarcio.Infrastructure.Persistence;

/// <summary>The Sarcio database. Also the unit of work: changes are saved together.</summary>
public sealed class SarcioDbContext(DbContextOptions<SarcioDbContext> options) : DbContext(options), IUnitOfWork
{
    /// <summary>The SQL Server sequence that hands out request numbers.</summary>
    internal const string WorkRequestNumberSequence = "WorkRequestNumbers";

    // SQL Server errors for a row that breaks a unique index or constraint.
    private const int DuplicateKeyRow = 2601;
    private const int DuplicateKeyIndex = 2627;
    private const int ReferenceConstraint = 547;

    public DbSet<WorkRequest> WorkRequests => Set<WorkRequest>();

    public DbSet<Asset> Assets => Set<Asset>();

    public DbSet<User> Users => Set<User>();

    public DbSet<Role> Roles => Set<Role>();

    public DbSet<SignInSettings> SignInSettings => Set<SignInSettings>();

    /// <exception cref="ConcurrencyConflictException">Someone else saved a changed entity first.</exception>
    /// <exception cref="ConflictException">
    /// A unique value, such as an asset tag, was saved by someone else between the check and this save;
    /// or a delete was refused because something now refers to the row (code <see cref="ConflictException.InUseCode"/>).
    /// </exception>
    public override async Task<int> SaveChangesAsync(
        bool acceptAllChangesOnSuccess, CancellationToken cancellationToken = default)
    {
        try
        {
            return await base.SaveChangesAsync(acceptAllChangesOnSuccess, cancellationToken);
        }
        catch (DbUpdateConcurrencyException exception)
        {
            throw new ConcurrencyConflictException(exception);
        }
        catch (DbUpdateException exception) when (exception.InnerException is SqlException { Number: DuplicateKeyRow or DuplicateKeyIndex })
        {
            throw new ConflictException(
                "Already saved",
                "Someone else just saved the same thing. Reload to see it, then try again.",
                code: "duplicate",
                innerException: exception);
        }
        catch (DbUpdateException exception) when (exception.InnerException is SqlException { Number: ReferenceConstraint })
        {
            // A delete raced with a new reference, e.g. a request created for equipment being deleted.
            throw new ConflictException(
                "Still in use",
                "Something now refers to it, so it can't be deleted. Reload to see the latest, then try again.",
                code: ConflictException.InUseCode,
                innerException: exception);
        }
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.HasSequence<int>(WorkRequestNumberSequence).StartsAt(1001);
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(SarcioDbContext).Assembly);
    }
}
