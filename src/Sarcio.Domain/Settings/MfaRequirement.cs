namespace Sarcio.Domain.Settings;

/// <summary>Who must use multi-factor authentication (MFA) to sign in with a password.</summary>
public enum MfaRequirement
{
    /// <summary>Nobody has to; anyone may turn it on.</summary>
    Nobody,

    /// <summary>Everyone who signs in with a password.</summary>
    Everyone,

    /// <summary>People whose role is one of <see cref="SignInSettings.MfaRoleIds"/>.</summary>
    ChosenRoles,
}
