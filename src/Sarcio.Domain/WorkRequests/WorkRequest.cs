namespace Sarcio.Domain.WorkRequests;

/// <summary>A maintenance request: a broken machine reported on the shop floor.</summary>
/// <remarks>
/// Status changes (assign, start, finish, close, cancel) and their rules come in later stories.
/// A new request is created with <see cref="ReportAsync"/>; its details change with <see cref="UpdateDetails"/>.
/// </remarks>
public sealed class WorkRequest
{
    public const int TitleMaxLength = 120;
    public const int MachineMaxLength = 100;
    public const int PersonNameMaxLength = 100;
    public const int DescriptionMaxLength = 2000;

    /// <summary>Creates a request in any state, e.g. for sample data. Use <see cref="ReportAsync"/> for a new one.</summary>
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

    public WorkRequestStatus Status { get; }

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

    /// <summary>Whether its details can still be changed: only while the request is open.</summary>
    public bool IsEditable => Status.IsOpen();

    /// <summary>
    /// Reports a broken machine: a new request with status Reported, no technician yet,
    /// the next number, and a due date set from the priority.
    /// </summary>
    /// <exception cref="DomainValidationException">A value breaks a rule; no number is used up.</exception>
    public static async Task<WorkRequest> ReportAsync(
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
            throw new ConflictException(
                "Request can't be edited",
                $"{Number} is {Status.ToString().ToLowerInvariant()}, so its details can no longer be changed.");
        }

        var details = Validate(title, machine, description, priority, Status, ReportedBy, AssignedTo);
        Title = details.Title;
        Machine = details.Machine;
        Description = details.Description;
        Priority = details.Priority;
        DueAt = ReportedAt + details.Priority.TimeToDue();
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
        errors.ThrowIfAny();

        return details;
    }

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
