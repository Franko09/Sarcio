using System.Diagnostics.CodeAnalysis;
using System.Text.RegularExpressions;

namespace Sarcio.Domain.Assets;

/// <summary>
/// The short code printed on a piece of equipment, e.g. "PRS-03". Upper case letters, digits and dashes;
/// people refer to an asset by it and it identifies the asset in URLs.
/// </summary>
public sealed partial record AssetTag
{
    public const int MaxLength = 20;

    private AssetTag(string value) => Value = value;

    public string Value { get; }

    /// <summary>Reads a tag in any letter case, ignoring surrounding spaces.</summary>
    /// <returns><see langword="false"/> when the text isn't a valid asset tag.</returns>
    public static bool TryParse(string? text, [NotNullWhen(true)] out AssetTag? tag)
    {
        var value = text?.Trim().ToUpperInvariant();
        tag = value is not null && Pattern().IsMatch(value) ? new AssetTag(value) : null;
        return tag is not null;
    }

    /// <exception cref="ArgumentException">The text isn't a valid asset tag.</exception>
    public static AssetTag Parse(string text) =>
        TryParse(text, out var tag) ? tag : throw new ArgumentException($"'{text}' is not a valid asset tag.", nameof(text));

    public override string ToString() => Value;

    /// <summary>Starts with a letter or digit, then up to 19 more letters, digits or dashes.</summary>
    [GeneratedRegex("^[A-Z0-9][A-Z0-9-]{0,19}$")]
    private static partial Regex Pattern();
}
