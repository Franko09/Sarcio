namespace Sarcio.Domain.Common;

/// <summary>Counts in words for messages, e.g. "1 request" and "3 requests".</summary>
internal static class Plural
{
    /// <param name="noun">The singular, which takes an "s" for any other count.</param>
    public static string Of(int count, string noun) => count == 1 ? $"1 {noun}" : $"{count} {noun}s";
}
