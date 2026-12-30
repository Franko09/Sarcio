namespace Sarcio.Infrastructure.Accounts;

/// <summary>How a password sign-in went.</summary>
public enum SignInOutcome
{
    /// <summary>Refused, for a reason never told.</summary>
    Refused,

    /// <summary>A session is open.</summary>
    SignedIn,

    /// <summary>The password is right; a code from their authenticator app or a recovery code comes next.</summary>
    CodeNeeded,
}
