namespace Sarcio.Domain.Common;

/// <summary>Thrown when values break a domain rule. Holds every problem found, keyed by field name.</summary>
public sealed class DomainValidationException(IReadOnlyDictionary<string, string[]> errors)
    : Exception("One or more values are not valid.")
{
    /// <summary>The messages for each field, e.g. "title" → ["Title is required."].</summary>
    public IReadOnlyDictionary<string, string[]> Errors { get; } = errors;
}
