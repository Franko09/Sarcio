using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Sarcio.Domain.Settings;

namespace Sarcio.Infrastructure.Persistence.Settings;

/// <summary>How the one sign-in settings record is stored.</summary>
internal sealed class SignInSettingsConfiguration : IEntityTypeConfiguration<SignInSettings>
{
    private const int RequirementMaxLength = 20;

    public void Configure(EntityTypeBuilder<SignInSettings> builder)
    {
        builder.HasKey(settings => settings.Id);
        builder.Property(settings => settings.Id).ValueGeneratedNever();
        builder.Property(settings => settings.MfaRequirement).HasConversion<string>().HasMaxLength(RequirementMaxLength);

        // A JSON list of role ids, empty unless MFA is required for chosen roles.
        builder.PrimitiveCollection<List<Guid>>("mfaRoleIds").HasColumnName("MfaRoleIds");

        builder.Property(settings => settings.Version).IsRowVersion();

        // A new database starts with the one record: nobody has to use MFA.
        builder.HasData(new { Id = SignInSettings.SingletonId, MfaRequirement = MfaRequirement.Nobody, mfaRoleIds = new List<Guid>() });
    }
}
