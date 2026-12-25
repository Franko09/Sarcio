using System.Diagnostics.CodeAnalysis;
using System.Globalization;

namespace Sarcio.Domain.WorkRequests;

/// <summary>The sequential number people use to refer to a work request, written "WR-1042".</summary>
public sealed record WorkRequestNumber
{
    private const string Prefix = "WR-";

    public WorkRequestNumber(int value)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(value);
        Value = value;
    }

    public int Value { get; }

    /// <summary>Reads a number written as "WR-1042" (any letter case).</summary>
    /// <returns><see langword="false"/> when the text isn't a valid work request number.</returns>
    public static bool TryParse(string? text, [NotNullWhen(true)] out WorkRequestNumber? number)
    {
        number = null;
        if (text is null || !text.StartsWith(Prefix, StringComparison.OrdinalIgnoreCase))
        {
            return false;
        }

        if (!int.TryParse(text.AsSpan(Prefix.Length), NumberStyles.None, CultureInfo.InvariantCulture, out var value)
            || value <= 0)
        {
            return false;
        }

        number = new WorkRequestNumber(value);
        return true;
    }

    public override string ToString() => $"{Prefix}{Value}";
}
