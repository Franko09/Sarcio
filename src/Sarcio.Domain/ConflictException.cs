namespace Sarcio.Domain;

/// <summary>Thrown when an action isn't allowed in the current state, e.g. editing a closed request.</summary>
public class ConflictException(string title, string message, Exception? innerException = null)
    : Exception(message, innerException)
{
    /// <summary>A short summary for people, e.g. "Request can't be edited".</summary>
    public string Title { get; } = title;

    /// <summary>A stable code clients can react to, or null when the title is enough.</summary>
    public virtual string? Code => null;
}
