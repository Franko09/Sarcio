namespace Sarcio.Api.ErrorHandling;

/// <summary>Messages for problems the API checks itself, before the domain sees the values.</summary>
internal static class ValidationMessages
{
    /// <summary>An update came without the version the client edited, so a lost update can't be detected.</summary>
    public const string VersionMissing = "The version you saw is missing.";
}
