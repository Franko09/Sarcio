using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Sarcio.Domain.Assets;

namespace Sarcio.Infrastructure.Persistence.Assets;

/// <summary>How asset is stored. Lengths come from the domain so they're defined once.</summary>
internal sealed class AssetConfiguration : IEntityTypeConfiguration<Asset>
{
    private const int EnumMaxLength = 30;

    public void Configure(EntityTypeBuilder<Asset> builder)
    {
        builder.HasKey(asset => asset.Id);
        builder.Property(asset => asset.Id).ValueGeneratedNever();

        builder.Property(asset => asset.AssetTag)
            .HasConversion(tag => tag.Value, value => AssetTag.Parse(value))
            .HasMaxLength(AssetTag.MaxLength);
        builder.HasIndex(asset => asset.AssetTag).IsUnique();

        builder.Property(asset => asset.Name).HasMaxLength(Asset.NameMaxLength);
        builder.Property(asset => asset.Location).HasMaxLength(Asset.DetailMaxLength);
        builder.Property(asset => asset.Manufacturer).HasMaxLength(Asset.DetailMaxLength);
        builder.Property(asset => asset.Model).HasMaxLength(Asset.DetailMaxLength);
        builder.Property(asset => asset.SerialNumber).HasMaxLength(Asset.DetailMaxLength);
        builder.Property(asset => asset.Notes).HasMaxLength(Asset.NotesMaxLength);

        // Stored as text ("Cnc", "Facility") so the data reads well and survives reordering.
        builder.Property(asset => asset.Category).HasConversion<string>().HasMaxLength(EnumMaxLength);

        // SQL Server rowversion: set by the database on every save and checked on update.
        builder.Property(asset => asset.Version).IsRowVersion();
    }
}
