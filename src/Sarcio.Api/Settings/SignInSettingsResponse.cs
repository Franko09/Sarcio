using Sarcio.Domain.Settings;

namespace Sarcio.Api.Settings;

/// <summary>The sign-in settings as the Sign-in settings page edits them.</summary>
public sealed record SignInSettingsResponse(MfaRequirement MfaRequirement, IReadOnlyList<Guid> MfaRoleIds, byte[] Version)
{
    public static SignInSettingsResponse From(SignInSettings settings) =>
        new(settings.MfaRequirement, settings.MfaRoleIds, settings.Version);
}
