namespace Sarcio.Domain.WorkRequests;

/// <summary>A maintenance request: a broken machine reported on the shop floor.</summary>
/// <remarks>
/// Status changes (assign, start, finish, close, cancel) and their rules come in later stories.
/// For now the status and technician are set when the request is created.
/// </remarks>
public sealed class WorkRequest
{
    public WorkRequest(
        WorkRequestNumber number,
        string title,
        string machine,
        Priority priority,
        WorkRequestStatus status,
        string reportedBy,
        string? assignedTo,
        DateTimeOffset reportedAt)
    {
        ArgumentNullException.ThrowIfNull(number);
        ArgumentException.ThrowIfNullOrWhiteSpace(title);
        ArgumentException.ThrowIfNullOrWhiteSpace(machine);
        ArgumentException.ThrowIfNullOrWhiteSpace(reportedBy);

        Id = Guid.NewGuid();
        Number = number;
        Title = title;
        Machine = machine;
        Priority = priority;
        Status = status;
        ReportedBy = reportedBy;
        AssignedTo = assignedTo;
        ReportedAt = reportedAt;
        DueAt = reportedAt + priority.TimeToDue();
    }

    public Guid Id { get; }

    public WorkRequestNumber Number { get; }

    public string Title { get; }

    public string Machine { get; }

    public Priority Priority { get; }

    public WorkRequestStatus Status { get; }

    public string ReportedBy { get; }

    /// <summary>The technician working on it, or null while unassigned.</summary>
    public string? AssignedTo { get; }

    public DateTimeOffset ReportedAt { get; }

    /// <summary>When the repair is due, set from the priority when reported.</summary>
    public DateTimeOffset DueAt { get; }

    /// <summary>Whether the request is still open after its due date.</summary>
    public bool IsOverdue(DateTimeOffset now) => Status.IsOpen() && now > DueAt;
}
