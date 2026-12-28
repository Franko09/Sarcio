using Sarcio.Domain.Common;

namespace Sarcio.Domain.WorkRequests;

/// <summary>A maintenance request: a broken machine reported on the shop floor.</summary>
/// <remarks>
/// A new request is created with <see cref="CreateAsync"/>; its details change with <see cref="UpdateDetails"/>
/// and it is called off with <see cref="Cancel"/>. Other status changes (assign, start, finish, close)
/// come in later stories.
/// </remarks>
public sealed class WorkRequest
{
    public const int TitleMaxLength = 120;
    public const int MachineMaxLength = 100;
    public const int PersonNameMaxLength = 100;
    public const int DescriptionMaxLength = 2000;
    public const int CancellationReasonMaxLength = 500;

    /// <summary>
    /// Creates a request in any open or finished state, e.g. for sample data. Use <see cref="CreateAsync"/>
    /// for a new one. A cancelled request needs a reason, so create it open and then <see cref="Cancel"/> it.
    /// </summary>
    /// <exception cref="DomainValidationException">A value breaks a rule.</exception>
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
        : this(number, Validate(title, machine, description, priority, status, reportedBy, assignedTo), reportedAt)
    {
    }

    private WorkRequest(WorkRequestNumber number, ValidDetails details, DateTimeOffset reportedAt)
    {
        ArgumentNullException.ThrowIfNull(number);

        Id = Guid.NewGuid();
        Number = number;
        Title = details.Title;
        Machine = details.Machine;
        Description = details.Description;
        Priority = details.Priority;
        Status = details.Status;
        ReportedBy = details.ReportedBy;
        AssignedTo = details.AssignedTo;
        ReportedAt = reportedAt;
        DueAt = reportedAt + details.Priority.TimeToDue();
    }

    /// <summary>Used only when loading a saved request; its values come from storage.</summary>
    private WorkRequest()
    {
        Number = null!;
        Title = null!;
        Machine = null!;
        ReportedBy = null!;
        Version = null!;
    }

    public Guid Id { get; }

    public WorkRequestNumber Number { get; }

    public string Title { get; private set; }

    public string Machine { get; private set; }

    /// <summary>Details of the problem: symptoms, what was tried. Optional.</summary>
    public string? Description { get; private set; }

    public Priority Priority { get; private set; }

    public WorkRequestStatus Status { get; private set; }

    public string ReportedBy { get; }

    /// <summary>The technician working on it, or null while unassigned.</summary>
    public string? AssignedTo { get; }

    public DateTimeOffset ReportedAt { get; }

    /// <summary>When the repair is due, worked out from the priority and the time it was reported.</summary>
    public DateTimeOffset DueAt { get; private set; }

    /// <summary>
    /// Changes every time the request is saved. A client sends back the version it read, so an edit
    /// made to an out-of-date copy is refused instead of silently overwriting someone else's changes.
    /// </summary>
    public byte[] Version { get; private set; } = [];

    /// <summary>When it was cancelled, or null if it wasn't.</summary>
    public DateTimeOffset? CancelledAt { get; private set; }

    /// <summary>Why it was cancelled, or null if it wasn't.</summary>
    public string? CancellationReason { get; private set; }

    /// <summary>Whether its details can still be changed: only while the request is open.</summary>
    public bool IsEditable => Status.IsOpen();

    /// <summary>Whether it can be cancelled: only while the repair is still to be done.</summary>
    public bool CanCancel => Status.IsOpen();

    /// <summary>
    /// Creates the request for a broken machine just reported: status Reported, no technician yet,
    /// the next number, and a due date set from the priority.
    /// </summary>
    /// <exception cref="DomainValidationException">A value breaks a rule; no number is used up.</exception>
    public static async Task<WorkRequest> CreateAsync(
        IWorkRequestNumberGenerator numbers,
        string? title,
        string? machine,
        string? description,
        Priority priority,
        string? reportedBy,
        DateTimeOffset reportedAt,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(numbers);

        // Check the values before taking a number, so a rejected report leaves no gap in the numbering.
        var details = Validate(title, machine, description, priority, WorkRequestStatus.Reported, reportedBy, assignedTo: null);
        var number = await numbers.NextAsync(cancellationToken);

        return new WorkRequest(number, details, reportedAt);
    }

    /// <summary>
    /// Corrects the title, machine, description and priority. A new priority moves the due date,
    /// counted from when the request was reported.
    /// </summary>
    /// <exception cref="ConflictException">The request is done, closed or cancelled.</exception>
    /// <exception cref="DomainValidationException">A value breaks a rule.</exception>
    public void UpdateDetails(string? title, string? machine, string? description, Priority priority)
    {
        if (!IsEditable)
        {
            throw NotOpen("Request can't be edited", "its details can no longer be changed");
        }

        var details = Validate(title, machine, description, priority, Status, ReportedBy, AssignedTo);
        Title = details.Title;
        Machine = details.Machine;
        Description = details.Description;
        Priority = details.Priority;
        DueAt = ReportedAt + details.Priority.TimeToDue();
    }

    /// <summary>
    /// Calls the request off because no repair is needed. It stays in the history with status
    /// Cancelled, the reason and the time; nothing is deleted.
    /// </summary>
    /// <exception cref="ConflictException">The request is already done, closed or cancelled.</exception>
    /// <exception cref="DomainValidationException">The reason is missing or too long.</exception>
    public void Cancel(string? reason, DateTimeOffset now)
    {
        if (!CanCancel)
        {
            const string title = "Request can't be cancelled";
            throw Status == WorkRequestStatus.Cancelled
                ? new ConflictException(title, $"{Number} is already cancelled.")
                : NotOpen(title, "it can no longer be cancelled");
        }

        var errors = new ValidationErrors();
        var validReason = errors.Required(reason, CancellationReasonMaxLength, "Reason");
        errors.ThrowIfAny();

        Status = WorkRequestStatus.Cancelled;
        CancelledAt = now;
        CancellationReason = validReason;
    }

    /// <summary>Whether the request is still open after its due date.</summary>
    public bool IsOverdue(DateTimeOffset now) => Status.IsOpen() && now > DueAt;

    private static ValidDetails Validate(
        string? title,
        string? machine,
        string? description,
        Priority priority,
        WorkRequestStatus status,
        string? reportedBy,
        string? assignedTo)
    {
        var errors = new ValidationErrors();
        var details = new ValidDetails(
            errors.Required(title, TitleMaxLength, "Title"),
            errors.Required(machine, MachineMaxLength, "Machine"),
            errors.Optional(description, DescriptionMaxLength, "Description"),
            priority,
            status,
            errors.Required(reportedBy, PersonNameMaxLength, "Reported by"),
            errors.Optional(assignedTo, PersonNameMaxLength, "Assigned to"));
        errors.Defined(priority, "Choose a priority.");
        errors.Defined(status, "Choose a status.");
        if (status == WorkRequestStatus.Cancelled)
        {
            errors.Add(nameof(status), "A request is cancelled with a reason: create it open, then cancel it.");
        }

        errors.ThrowIfAny();

        return details;
    }

    /// <summary>Refuses a change to a request that is done, closed or cancelled.</summary>
    /// <param name="consequence">What can't happen, e.g. "it can no longer be cancelled".</param>
    private ConflictException NotOpen(string title, string consequence) =>
        new(title, $"{Number} is {Status.ToString().ToLowerInvariant()}, so {consequence}.");

    /// <summary>Values that passed <see cref="Validate"/>, trimmed and ready to store.</summary>
    private sealed record ValidDetails(
        string Title,
        string Machine,
        string? Description,
        Priority Priority,
        WorkRequestStatus Status,
        string ReportedBy,
        string? AssignedTo);
}
