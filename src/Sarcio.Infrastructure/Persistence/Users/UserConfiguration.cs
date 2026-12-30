using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Sarcio.Domain.Roles;
using Sarcio.Domain.Users;

namespace Sarcio.Infrastructure.Persistence.Users;

/// <summary>How a user is stored. Lengths come from the domain so they're defined once.</summary>
internal sealed class UserConfiguration : IEntityTypeConfiguration<User>
{
    public void Configure(EntityTypeBuilder<User> builder)
    {
        builder.HasKey(user => user.Id);
        builder.Property(user => user.Id).ValueGeneratedNever();

        builder.Property(user => user.Name).HasMaxLength(User.NameMaxLength);
        builder.Property(user => user.Email).HasMaxLength(User.EmailMaxLength);
        builder.Property(user => user.Phone).HasMaxLength(User.PhoneMaxLength);
        builder.Property(user => user.Team).HasMaxLength(User.TeamMaxLength);

        // One user per email; many may have none. The default collation ignores case.
        builder.HasIndex(user => user.Email).IsUnique().HasFilter("[Email] IS NOT NULL");

        // Every user has a role; a role people have can't be deleted (see Role.EnsureCanBeDeleted).
        builder.HasOne<Role>().WithMany().HasForeignKey(user => user.RoleId).OnDelete(DeleteBehavior.Restrict);

        // SQL Server rowversion: set by the database on every save and checked on update.
        builder.Property(user => user.Version).IsRowVersion();
    }
}
