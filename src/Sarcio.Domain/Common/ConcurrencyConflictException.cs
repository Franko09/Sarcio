namespace Sarcio.Domain.Common;

/// <summary>Thrown when saving changes made to a copy that someone else has saved over since it was read.</summary>
public sealed class ConcurrencyConflictException(Exception? innerException = null)
    : ConflictException(
        "Changed by someone else",
        "Someone else saved changes first. Reload to see them, then make your changes again.",
        ConflictCode,
        innerException)
{
    public const string ConflictCode = "concurrency";
}
