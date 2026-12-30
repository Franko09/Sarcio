namespace Sarcio.Infrastructure.Accounts;

/// <summary>Sign-in settings, from the "Accounts" configuration section.</summary>
public sealed class AccountOptions
{
    public const string SectionName = "Accounts";

    /// <summary>
    /// Where people open Sarcio, e.g. "https://sarcio.example.com", so the first administrator's setup link
    /// written to the log can be opened as is. Without it the log shows the link's path only.
    /// </summary>
    public string? AppUrl { get; set; }

    /// <summary>Who becomes the first administrator when nobody can sign in as one yet.</summary>
    public FirstAdministratorOptions? FirstAdministrator { get; set; }
}

/// <summary>The first administrator's name and email. Their password is chosen with their setup link, never configured.</summary>
public sealed class FirstAdministratorOptions
{
    public string? Name { get; set; }

    public string? Email { get; set; }
}
