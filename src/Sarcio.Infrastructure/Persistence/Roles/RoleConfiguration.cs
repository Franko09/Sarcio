using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Sarcio.Domain.Roles;

namespace Sarcio.Infrastructure.Persistence.Roles;

/// <summary>How a role is stored. Lengths come from the domain so they're defined once.</summary>
internal sealed class RoleConfiguration : IEntityTypeConfiguration<Role>
{
    private const int PermissionMaxLength = 50;

    public void Configure(EntityTypeBuilder<Role> builder)
    {
        builder.HasKey(role => role.Id);
        builder.Property(role => role.Id).ValueGeneratedNever();

        builder.Property(role => role.Name).HasMaxLength(Role.NameMaxLength);
        builder.Property(role => role.Description).HasMaxLength(Role.DescriptionMaxLength);

        // One role per name. The default collation ignores case.
        builder.HasIndex(role => role.Name).IsUnique();

        // A JSON list of names, e.g. ["ViewRequests","TakeRepairs"], so the data reads well and survives reordering.
        builder.PrimitiveCollection<List<Permission>>("permissions")
            .HasColumnName("Permissions")
            .ElementType(element => element.HasConversion<string>().HasMaxLength(PermissionMaxLength));

        builder.Property(role => role.Version).IsRowVersion();
    }
}
