namespace Sarcio.Api.Accounts;

/// <summary>New recovery codes, each usable once to sign in without the app. They are never shown again.</summary>
public sealed record RecoveryCodesResponse(IReadOnlyList<string> RecoveryCodes);
