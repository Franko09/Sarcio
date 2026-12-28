using System.Runtime.CompilerServices;

namespace Sarcio.Domain.Common;

/// <summary>
/// Collects every rule a set of values breaks, then throws them together, so a form can show
/// all its problems at once instead of one per try. Field names are the parameter names
/// (e.g. "reportedBy"), which match the API's JSON property names.
/// </summary>
internal sealed class ValidationErrors
{
    private readonly Dictionary<string, List<string>> errors = [];

    /// <summary>Trims the text and checks it is present and not too long.</summary>
    /// <returns>The trimmed text; meaningless if a rule was broken.</returns>
    public string Required(
        string? value, int maxLength, string label, [CallerArgumentExpression(nameof(value))] string field = "")
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            Add(field, $"{label} is required.");
            return string.Empty;
        }

        return WithinLength(value.Trim(), maxLength, label, field);
    }

    /// <summary>Trims the text and checks it is not too long. Blank text becomes null.</summary>
    public string? Optional(
        string? value, int maxLength, string label, [CallerArgumentExpression(nameof(value))] string field = "") =>
        string.IsNullOrWhiteSpace(value) ? null : WithinLength(value.Trim(), maxLength, label, field);

    /// <summary>Checks an enum holds one of its named values, not an arbitrary number.</summary>
    public void Defined<TEnum>(
        TEnum value, string message, [CallerArgumentExpression(nameof(value))] string field = "")
        where TEnum : struct, Enum
    {
        if (!Enum.IsDefined(value))
        {
            Add(field, message);
        }
    }

    /// <summary>Checks an optional enum was given and holds one of its named values.</summary>
    public void Defined<TEnum>(
        TEnum? value, string message, [CallerArgumentExpression(nameof(value))] string field = "")
        where TEnum : struct, Enum
    {
        if (value is not { } given || !Enum.IsDefined(given))
        {
            Add(field, message);
        }
    }

    public void ThrowIfAny()
    {
        if (errors.Count > 0)
        {
            throw new DomainValidationException(errors.ToDictionary(e => e.Key, e => e.Value.ToArray()));
        }
    }

    /// <summary>Records a broken rule that the other checks don't cover.</summary>
    public void Add(string field, string message)
    {
        if (!errors.TryGetValue(field, out var messages))
        {
            errors[field] = messages = [];
        }

        messages.Add(message);
    }

    private string WithinLength(string value, int maxLength, string label, string field)
    {
        if (value.Length > maxLength)
        {
            Add(field, $"{label} can't be longer than {maxLength} characters.");
        }

        return value;
    }
}
