namespace Sarcio.Infrastructure.Accounts;

/// <summary>What an authenticator app needs to add the account: the key, and the same as a link for a QR code.</summary>
public sealed record MfaSetup(string Key, string AuthenticatorUri);
