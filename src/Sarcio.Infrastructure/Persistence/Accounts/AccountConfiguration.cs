using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Sarcio.Domain.Users;

namespace Sarcio.Infrastructure.Persistence.Accounts;

/// <summary>
/// How accounts are stored: ASP.NET Core Identity's user tables, named after accounts. An account goes
/// with its user when the user is deleted.
/// </summary>
internal sealed class AccountConfiguration : IEntityTypeConfiguration<Account>
{
    private const int TextMaxLength = 256;

    public void Configure(EntityTypeBuilder<Account> builder)
    {
        builder.ToTable("Accounts");
        builder.HasKey(account => account.Id);
        builder.Property(account => account.Id).ValueGeneratedNever();
        builder.HasOne<User>().WithOne().HasForeignKey<Account>(account => account.Id).OnDelete(DeleteBehavior.Cascade);

        builder.Property(account => account.UserName).HasMaxLength(TextMaxLength);
        builder.Property(account => account.NormalizedUserName).HasMaxLength(TextMaxLength);
        builder.HasIndex(account => account.NormalizedUserName).IsUnique();
        builder.Property(account => account.Email).HasMaxLength(TextMaxLength);
        builder.Property(account => account.NormalizedEmail).HasMaxLength(TextMaxLength);
        builder.Property(account => account.ConcurrencyStamp).IsConcurrencyToken();
    }
}

/// <summary>Claims added to an account, which Identity reads when signing in.</summary>
internal sealed class AccountClaimConfiguration : IEntityTypeConfiguration<IdentityUserClaim<Guid>>
{
    public void Configure(EntityTypeBuilder<IdentityUserClaim<Guid>> builder)
    {
        builder.ToTable("AccountClaims");
        builder.HasKey(claim => claim.Id);
        builder.HasOne<Account>().WithMany().HasForeignKey(claim => claim.UserId).OnDelete(DeleteBehavior.Cascade);
    }
}

/// <summary>Sign-ins through another provider, such as Microsoft or Google, linked to an account.</summary>
internal sealed class AccountLoginConfiguration : IEntityTypeConfiguration<IdentityUserLogin<Guid>>
{
    private const int KeyMaxLength = 128;

    public void Configure(EntityTypeBuilder<IdentityUserLogin<Guid>> builder)
    {
        builder.ToTable("AccountLogins");
        builder.HasKey(login => new { login.LoginProvider, login.ProviderKey });
        builder.Property(login => login.LoginProvider).HasMaxLength(KeyMaxLength);
        builder.Property(login => login.ProviderKey).HasMaxLength(KeyMaxLength);
        builder.HasOne<Account>().WithMany().HasForeignKey(login => login.UserId).OnDelete(DeleteBehavior.Cascade);
    }
}

/// <summary>Values kept for an account, such as an authenticator key.</summary>
internal sealed class AccountTokenConfiguration : IEntityTypeConfiguration<IdentityUserToken<Guid>>
{
    private const int KeyMaxLength = 128;

    public void Configure(EntityTypeBuilder<IdentityUserToken<Guid>> builder)
    {
        builder.ToTable("AccountTokens");
        builder.HasKey(token => new { token.UserId, token.LoginProvider, token.Name });
        builder.Property(token => token.LoginProvider).HasMaxLength(KeyMaxLength);
        builder.Property(token => token.Name).HasMaxLength(KeyMaxLength);
        builder.HasOne<Account>().WithMany().HasForeignKey(token => token.UserId).OnDelete(DeleteBehavior.Cascade);
    }
}
