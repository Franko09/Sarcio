namespace Sarcio.Domain.Common;

/// <summary>Thrown when an action isn't allowed in the current state, e.g. editing a closed request.</summary>
public class ConflictException(string title, string message, string? code = null, Exception? innerException = null)
    : Exception(message, innerException)
{
    /// <summary>The code when something can't be deleted because others refer to it, e.g. requests to equipment.</summary>
    public const string InUseCode = "in-use";

    /// <summary>A short summary for people, e.g. "Request can't be edited".</summary>
    public string Title { get; } = title;

    /// <summary>A stable code clients can react to, or null when the title is enough.</summary>
    public string? Code { get; } = code;
}
