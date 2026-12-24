namespace Sarcio.Domain.WorkRequests;

/// <summary>How urgent a work request is. Sets its due date.</summary>
public enum Priority
{
    Low,
    Normal,
    High,
    Critical,
}

public static class PriorityExtensions
{
    /// <summary>How long after being reported a request of this priority is due.</summary>
    public static TimeSpan TimeToDue(this Priority priority) => priority switch
    {
        Priority.Critical => TimeSpan.FromHours(4),
        Priority.High => TimeSpan.FromDays(1),
        Priority.Normal => TimeSpan.FromDays(3),
        Priority.Low => TimeSpan.FromDays(5),
        _ => throw new ArgumentOutOfRangeException(nameof(priority), priority, null),
    };
}
