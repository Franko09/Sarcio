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

    public override string ToString() => $"{Prefix}{Value}";
}
