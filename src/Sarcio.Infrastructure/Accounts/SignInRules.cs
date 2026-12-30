using Sarcio.Domain.Common;

namespace Sarcio.Infrastructure.Accounts;

/// <summary>
/// The password and lockout rules. Passwords follow current guidance (NIST SP 800-63B): long enough, with
/// any characters, and no rules about mixing letters, digits and symbols, which make passwords harder to
/// remember, not to guess. Keep in step with the web's accounts/rules.ts.
/// </summary>
public static class SignInRules
{
    public const int PasswordMinLength = 12;

    /// <summary>A limit well above any real password, so a huge one can't be used to slow the server down.</summary>
    public const int PasswordMaxLength = 128;

    /// <summary>Wrong passwords in a row before sign-in is paused for <see cref="LockoutDuration"/>.</summary>
    public const int MaxFailedTries = 5;

    public static readonly TimeSpan LockoutDuration = TimeSpan.FromMinutes(15);

    /// <summary>The one answer to a refused sign-in, whatever the reason, so nobody can learn which emails exist.</summary>
    public static readonly string FailedMessage =
        $"That email and password don't match. After {MaxFailedTries} wrong tries, sign-in is paused for {LockoutDuration.TotalMinutes} minutes.";

    /// <exception cref="DomainValidationException">The password breaks a rule; the error is on the "password" field.</exception>
    public static void ValidatePassword(string? password)
    {
        var message = string.IsNullOrEmpty(password) ? "Choose a password."
            : password.Length < PasswordMinLength ? $"Use at least {PasswordMinLength} characters."
            : password.Length > PasswordMaxLength ? $"Use at most {PasswordMaxLength} characters."
            : null;
        if (message is not null)
        {
            throw new DomainValidationException(new Dictionary<string, string[]> { ["password"] = [message] });
        }
    }
}
