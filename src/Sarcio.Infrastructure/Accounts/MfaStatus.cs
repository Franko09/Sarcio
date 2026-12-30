namespace Sarcio.Infrastructure.Accounts;

/// <summary>Whether a user has turned on MFA, and how many of their recovery codes are left.</summary>
public sealed record MfaStatus(bool IsOn, int RecoveryCodesLeft);
