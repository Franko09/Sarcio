namespace Sarcio.Infrastructure.Accounts;

/// <summary>
/// Multi-factor authentication (MFA) with an authenticator app: six-digit codes that change every 30 seconds
/// (TOTP, RFC 6238), or one of the recovery codes given when it was turned on, each usable once. Wrong codes
/// count towards the same lockout as wrong passwords (<see cref="SignInRules"/>). Keep in step with the
/// web's accounts/mfaRules.ts.
/// </summary>
public static class MfaRules
{
    /// <summary>The name the authenticator app shows next to the codes.</summary>
    public const string Issuer = "Sarcio";

    public const int RecoveryCodeCount = 10;

    /// <summary>How long "remember this device" skips the code on that browser.</summary>
    public static readonly TimeSpan RememberDeviceDuration = TimeSpan.FromDays(30);

    /// <summary>How long after the password the code may be entered before starting over.</summary>
    public static readonly TimeSpan CodeStepDuration = TimeSpan.FromMinutes(5);

    public static readonly string WrongCodeMessage =
        $"That code doesn't match. After {SignInRules.MaxFailedTries} wrong tries, sign-in is paused for {SignInRules.LockoutDuration.TotalMinutes} minutes.";

    public const string SetupCodeMessage = "That code doesn't match. Check the time on your phone is right and enter the newest code.";

    /// <summary>
    /// Whether <paramref name="code"/> looks like an app code (six digits, spaces allowed) rather than a
    /// recovery code.
    /// </summary>
    public static bool IsAppCode(string code) => Normalize(code) is { Length: 6 } digits && digits.All(char.IsAsciiDigit);

    /// <summary>The code without spaces, in capitals, as stored.</summary>
    public static string Normalize(string code) => string.Concat(code.Where(c => !char.IsWhiteSpace(c))).ToUpperInvariant();

    /// <summary>The authenticator key in groups of four, easier to type by hand.</summary>
    public static string FormatKey(string key) =>
        string.Join(' ', key.ToLowerInvariant().Chunk(4).Select(chunk => new string(chunk)));

    /// <summary>The link a QR code carries for an authenticator app to add the account.</summary>
    public static string AuthenticatorUri(string accountName, string key) =>
        $"otpauth://totp/{Uri.EscapeDataString($"{Issuer}:{accountName}")}?secret={key}&issuer={Uri.EscapeDataString(Issuer)}&digits=6";
}
