using Sarcio.Domain.Common;

namespace Sarcio.Infrastructure.Accounts;

/// <summary>The links a user opens to choose their password, made when an administrator gives them access.</summary>
public static class SetupLinks
{
    /// <summary>The code clients get when a setup link is out of date, used or unknown.</summary>
    public const string InvalidCode = "setup-link-invalid";

    /// <summary>How long a setup link works.</summary>
    public static readonly TimeSpan Lifetime = TimeSpan.FromHours(48);

    /// <summary>The web page's path, with the user and their token, e.g. "/setup?user=…&amp;token=…".</summary>
    public static string PathFor(Guid userId, string token) =>
        $"/setup?user={userId}&token={Uri.EscapeDataString(token)}";

    /// <summary>The refusal for a link that is out of date, used, replaced or unknown.</summary>
    public static ConflictException Invalid() => new(
        "Setup link doesn't work",
        "This setup link has expired or was already used. Ask an administrator for a new one.",
        code: InvalidCode);
}
