namespace Sarcio.Domain.WorkRequests;

/// <summary>How many requests a piece of equipment has: still open, and in total.</summary>
public sealed record RequestCounts(int Open, int Total)
{
    public static readonly RequestCounts None = new(0, 0);
}
