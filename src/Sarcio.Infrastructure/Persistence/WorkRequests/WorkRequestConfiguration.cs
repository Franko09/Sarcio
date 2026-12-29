using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Sarcio.Domain.Assets;
using Sarcio.Domain.Users;
using Sarcio.Domain.WorkRequests;

namespace Sarcio.Infrastructure.Persistence.WorkRequests;

/// <summary>How a work request is stored. Lengths come from the domain so they're defined once.</summary>
internal sealed class WorkRequestConfiguration : IEntityTypeConfiguration<WorkRequest>
{
    private const int EnumMaxLength = 30;

    public void Configure(EntityTypeBuilder<WorkRequest> builder)
    {
        builder.HasKey(request => request.Id);
        builder.Property(request => request.Id).ValueGeneratedNever();

        builder.Property(request => request.Number)
            .HasConversion(number => number.Value, value => new WorkRequestNumber(value));
        builder.HasIndex(request => request.Number).IsUnique();

        builder.Property(request => request.Title).HasMaxLength(WorkRequest.TitleMaxLength);
        builder.Property(request => request.Description).HasMaxLength(WorkRequest.DescriptionMaxLength);
        builder.Property(request => request.CancellationReason).HasMaxLength(WorkRequest.CancellationReasonMaxLength);

        // Equipment with requests can't be deleted; it is retired instead.
        builder.HasOne<Asset>().WithMany().HasForeignKey(request => request.AssetId).OnDelete(DeleteBehavior.Restrict);

        // Users who reported or are assigned requests can't be deleted either; they are deactivated.
        builder.HasOne<User>().WithMany().HasForeignKey(request => request.ReportedById).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne<User>().WithMany().HasForeignKey(request => request.AssignedToId).OnDelete(DeleteBehavior.Restrict);

        // Properties without a setter or other settings must be named, or EF leaves them out.
        builder.Property(request => request.ReportedById);
        builder.Property(request => request.AssignedToId);
        builder.Property(request => request.ReportedAt);
        builder.Property(request => request.DueAt);

        // Stored as text ("InProgress", "Critical") so the data reads well and survives reordering.
        builder.Property(request => request.Priority).HasConversion<string>().HasMaxLength(EnumMaxLength);
        builder.Property(request => request.Status).HasConversion<string>().HasMaxLength(EnumMaxLength);

        // SQL Server rowversion: set by the database on every save and checked on update.
        builder.Property(request => request.Version).IsRowVersion();
    }
}
