using System.Runtime.CompilerServices;

namespace Sarcio.Domain.WorkRequests;

/// <summary>A maintenance request: a broken machine reported on the shop floor.</summary>
/// <remarks>
/// Status changes (assign, start, finish, close, cancel) and their rules come in later stories.
/// For now the status and technician are set when the request is created.
/// </remarks>
public sealed class WorkRequest
{
    public const int TitleMaxLength = 120;
    public const int MachineMaxLength = 100;
    public const int PersonNameMaxLength = 100;
    public const int DescriptionMaxLength = 2000;

    public WorkRequest(
        WorkRequestNumber number,
        string title,
        string machine,
        string? description,
        Priority priority,
        WorkRequestStatus status,
        string reportedBy,
        string? assignedTo,
        DateTimeOffset reportedAt)
    {
        ArgumentNullException.ThrowIfNull(number);

        Id = Guid.NewGuid();
        Number = number;
        Title = Required(title, TitleMaxLength);
        Machine = Required(machine, MachineMaxLength);
        Description = Optional(description, DescriptionMaxLength);
        Priority = priority;
        Status = status;
        ReportedBy = Required(reportedBy, PersonNameMaxLength);
        AssignedTo = Optional(assignedTo, PersonNameMaxLength);
        ReportedAt = reportedAt;
        DueAt = reportedAt + priority.TimeToDue();
    }

    /// <summary>Used only when loading a saved request; its values come from storage.</summary>
    private WorkRequest()
    {
        Number = null!;
        Title = null!;
        Machine = null!;
        ReportedBy = null!;
    }

    public Guid Id { get; }

    public WorkRequestNumber Number { get; }

    public string Title { get; }

    public string Machine { get; }

    /// <summary>Details of the problem: symptoms, what was tried. Optional.</summary>
    public string? Description { get; }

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

    private static string Required(
        string value, int maxLength, [CallerArgumentExpression(nameof(value))] string? name = null)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(value, name);
        return WithinLength(value.Trim(), maxLength, name);
    }

    private static string? Optional(
        string? value, int maxLength, [CallerArgumentExpression(nameof(value))] string? name = null) =>
        string.IsNullOrWhiteSpace(value) ? null : WithinLength(value.Trim(), maxLength, name);

    private static string WithinLength(string value, int maxLength, string? name)
    {
        ArgumentOutOfRangeException.ThrowIfGreaterThan(value.Length, maxLength, name);
        return value;
    }
}
