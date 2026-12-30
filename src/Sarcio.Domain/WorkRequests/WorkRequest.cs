using Sarcio.Domain.Assets;
using Sarcio.Domain.Common;
using Sarcio.Domain.Roles;
using Sarcio.Domain.Users;

namespace Sarcio.Domain.WorkRequests;

/// <summary>
/// A maintenance request: a broken piece of equipment (an <see cref="Asset"/>) reported on the shop floor
/// by a <see cref="User"/>.
/// </summary>
/// <remarks>
/// A new request is created with <see cref="CreateAsync"/>; its details change with <see cref="UpdateDetailsAsync"/>,
/// a technician takes it with <see cref="AssignAsync"/>, and it is called off with <see cref="Cancel"/>. Other
/// status changes (start, finish, close) come in later stories.
/// </remarks>
public sealed class WorkRequest
{
    public const int TitleMaxLength = 120;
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
        Asset asset,
        string? description,
        Priority priority,
        WorkRequestStatus status,
        User reportedBy,
        User? assignedTo,
        DateTimeOffset reportedAt)
        : this(number, ValidateOrThrow(title, asset, description, priority, status), reportedBy?.Id, assignedTo?.Id, reportedAt)
    {
    }

    private WorkRequest(
        WorkRequestNumber number, ValidDetails details, Guid? reportedById, Guid? assignedToId, DateTimeOffset reportedAt)
    {
        ArgumentNullException.ThrowIfNull(number);
        ArgumentNullException.ThrowIfNull(reportedById);

        Id = Guid.NewGuid();
        Number = number;
        Title = details.Title;
        AssetId = details.AssetId;
        Description = details.Description;
        Priority = details.Priority;
        Status = details.Status;
        ReportedById = reportedById.Value;
        AssignedToId = assignedToId;
        ReportedAt = reportedAt;
        DueAt = reportedAt + details.Priority.TimeToDue();
    }

    /// <summary>Used only when loading a saved request; its values come from storage.</summary>
    private WorkRequest()
    {
        Number = null!;
        Title = null!;
        Version = null!;
    }

    public Guid Id { get; }

    public WorkRequestNumber Number { get; }

    public string Title { get; private set; }

    /// <summary>The equipment that needs repair: an <see cref="Asset"/>, referenced by its id.</summary>
    public Guid AssetId { get; private set; }

    /// <summary>Details of the problem: symptoms, what was tried. Optional.</summary>
    public string? Description { get; private set; }

    public Priority Priority { get; private set; }

    public WorkRequestStatus Status { get; private set; }

    /// <summary>Who reported it: a <see cref="User"/>, referenced by their id.</summary>
    public Guid ReportedById { get; private set; }

    /// <summary>The technician working on it, a <see cref="User"/> referenced by their id, or null while unassigned.</summary>
    public Guid? AssignedToId { get; private set; }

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

    /// <summary>Whether a technician can be given it, or another one: only while the repair is still to be done.</summary>
    public bool CanAssign => Status.IsOpen();

    /// <summary>Whether it can be cancelled: only while the repair is still to be done.</summary>
    public bool CanCancel => Status.IsOpen();

    /// <summary>
    /// Creates the request for broken equipment just reported: status Reported, no technician yet,
    /// the next number, and a due date set from the priority. The equipment must exist and be in use,
    /// and the reporter must be an active user.
    /// </summary>
    /// <exception cref="DomainValidationException">A value breaks a rule; no number is used up.</exception>
    public static async Task<WorkRequest> CreateAsync(
        IWorkRequestNumberGenerator numbers,
        IAssetRepository assets,
        IUserRepository users,
        string? title,
        string? assetTag,
        string? description,
        Priority priority,
        Guid? reportedById,
        DateTimeOffset reportedAt,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(numbers);
        ArgumentNullException.ThrowIfNull(assets);
        ArgumentNullException.ThrowIfNull(users);

        // Check the values before taking a number, so a rejected request leaves no gap in the numbering.
        var errors = new ValidationErrors();
        var asset = await FindAssetAsync(errors, assets, assetTag, allowedRetired: null, cancellationToken);
        var details = Validate(errors, title, asset, description, priority, WorkRequestStatus.Reported);
        var reporter = await FindReporterAsync(errors, users, reportedById, cancellationToken);
        errors.ThrowIfAny();
        var number = await numbers.NextAsync(cancellationToken);

        return new WorkRequest(number, details, reporter!.Id, assignedToId: null, reportedAt);
    }

    /// <summary>
    /// Corrects the title, equipment, description, priority and who reported it, and can give the request
    /// to a technician or another one. A new priority moves the due date, counted from when the request was
    /// reported. The equipment can be changed to any in use; equipment retired since it was linked may be kept.
    /// </summary>
    /// <param name="reportedById">
    /// Who reported it: an active user, as when creating; null, or the one it already has (even if since
    /// deactivated), keeps the reporter as it is.
    /// </param>
    /// <param name="technicianId">
    /// The technician to give it to, with the same rules as <see cref="AssignAsync"/>; null, or the one it
    /// already has, keeps the technician as it is.
    /// </param>
    /// <exception cref="ConflictException">The request is done, closed or cancelled.</exception>
    /// <exception cref="DomainValidationException">A value breaks a rule; nothing is changed.</exception>
    public async Task UpdateDetailsAsync(
        IAssetRepository assets,
        IUserRepository users,
        IRoleRepository roles,
        string? title,
        string? assetTag,
        string? description,
        Priority priority,
        Guid? reportedById,
        Guid? technicianId,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(assets);
        ArgumentNullException.ThrowIfNull(users);
        ArgumentNullException.ThrowIfNull(roles);
        if (!IsEditable)
        {
            throw NotOpen("Request can't be edited", "its details can no longer be changed");
        }

        var errors = new ValidationErrors();
        var asset = await FindAssetAsync(errors, assets, assetTag, allowedRetired: AssetId, cancellationToken);
        var details = Validate(errors, title, asset, description, priority, Status);
        var reporter = reportedById is { } reporterId && reporterId != ReportedById
            ? await FindReporterAsync(errors, users, reportedById, cancellationToken)
            : null;
        var technician = technicianId is { } id && id != AssignedToId
            ? await FindTechnicianAsync(errors, users, roles, technicianId, cancellationToken)
            : null;
        errors.ThrowIfAny();

        Title = details.Title;
        AssetId = details.AssetId;
        Description = details.Description;
        Priority = details.Priority;
        DueAt = ReportedAt + details.Priority.TimeToDue();
        ReportedById = reporter?.Id ?? ReportedById;
        if (technician is not null)
        {
            GiveTo(technician);
        }
    }

    /// <summary>
    /// Gives the request to a technician, or to another one. A just-reported request becomes Assigned; one
    /// already further along keeps its status. The technician must be an active user whose role can be assigned
    /// repairs (<see cref="Permission.TakeRepairs"/>).
    /// </summary>
    /// <remarks>
    /// A technician who is later deactivated or given another role keeps the requests already assigned to
    /// them until someone reassigns them.
    /// </remarks>
    /// <exception cref="ConflictException">The request is done, closed or cancelled.</exception>
    /// <exception cref="DomainValidationException">The technician can't be given it; nothing is changed.</exception>
    public async Task AssignAsync(
        IUserRepository users, IRoleRepository roles, Guid? technicianId, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(users);
        ArgumentNullException.ThrowIfNull(roles);
        if (!CanAssign)
        {
            throw NotOpen("Request can't be assigned", "it can no longer be assigned");
        }

        var errors = new ValidationErrors();
        var technician = await FindTechnicianAsync(errors, users, roles, technicianId, cancellationToken);
        if (technician is not null && technician.Id == AssignedToId)
        {
            errors.Add(nameof(technicianId), $"{technician.Name} is already assigned to it.");
        }

        errors.ThrowIfAny();
        GiveTo(technician!);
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

    /// <exception cref="DomainValidationException">A value breaks a rule.</exception>
    private static ValidDetails ValidateOrThrow(
        string? title,
        Asset asset,
        string? description,
        Priority priority,
        WorkRequestStatus status)
    {
        ArgumentNullException.ThrowIfNull(asset);

        var errors = new ValidationErrors();
        var details = Validate(errors, title, asset, description, priority, status);
        errors.ThrowIfAny();
        return details;
    }

    /// <summary>
    /// Finds the equipment by its tag, recording why it can't be used: missing, unknown, or retired.
    /// </summary>
    /// <param name="allowedRetired">The equipment the request already has, which may stay even if retired.</param>
    /// <returns>The equipment, or null if a rule was broken.</returns>
    private static async Task<Asset?> FindAssetAsync(
        ValidationErrors errors,
        IAssetRepository assets,
        string? assetTag,
        Guid? allowedRetired,
        CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(assetTag))
        {
            errors.Add(nameof(assetTag), "Choose an asset.");
            return null;
        }

        var asset = AssetTag.TryParse(assetTag, out var tag)
            ? await assets.FindByTagAsync(tag, cancellationToken)
            : null;
        if (asset is null)
        {
            errors.Add(nameof(assetTag), $"There is no asset {assetTag.Trim()}.");
            return null;
        }

        if (asset.Status == AssetStatus.Retired && asset.Id != allowedRetired)
        {
            errors.Add(nameof(assetTag), $"{asset.AssetTag} is retired. Choose an asset in use.");
            return null;
        }

        return asset;
    }

    /// <summary>Finds a person for the request, recording why they can't be used: missing, unknown, or deactivated.</summary>
    /// <param name="field">The field the errors go under, e.g. "reportedById".</param>
    /// <param name="missing">The error when no one was chosen, e.g. "Choose who reported it."</param>
    /// <param name="kind">Who is wanted, for "Choose an active {kind}.", e.g. "technician".</param>
    /// <returns>The user, or null if a rule was broken.</returns>
    private static async Task<User?> FindActiveUserAsync(
        ValidationErrors errors,
        IUserRepository users,
        Guid? userId,
        string field,
        string missing,
        string kind,
        CancellationToken cancellationToken)
    {
        if (userId is not { } id || id == Guid.Empty)
        {
            errors.Add(field, missing);
            return null;
        }

        var user = await users.FindByIdAsync(id, cancellationToken);
        if (user is null)
        {
            errors.Add(field, "There is no such user. Choose someone in the list.");
            return null;
        }

        if (user.Status == UserStatus.Deactivated)
        {
            errors.Add(field, $"{user.Name} is deactivated. Choose an active {kind}.");
            return null;
        }

        return user;
    }

    /// <summary>Finds who reported the request: any active user.</summary>
    /// <returns>The reporter, or null if a rule was broken.</returns>
    private static Task<User?> FindReporterAsync(
        ValidationErrors errors, IUserRepository users, Guid? reportedById, CancellationToken cancellationToken) =>
        FindActiveUserAsync(errors, users, reportedById, nameof(reportedById), "Choose who reported it.", "user", cancellationToken);

    /// <summary>Finds the technician to give the request to: an active user whose role can be assigned repairs.</summary>
    /// <returns>The technician, or null if a rule was broken.</returns>
    private static async Task<User?> FindTechnicianAsync(
        ValidationErrors errors,
        IUserRepository users,
        IRoleRepository roles,
        Guid? technicianId,
        CancellationToken cancellationToken)
    {
        var user = await FindActiveUserAsync(
            errors, users, technicianId, nameof(technicianId), "Choose a technician.", "technician", cancellationToken);
        if (user is null)
        {
            return null;
        }

        var role = await roles.FindByIdAsync(user.RoleId, cancellationToken);
        if (role is null || !role.Allows(Permission.TakeRepairs))
        {
            errors.Add(nameof(technicianId), $"{user.Name} can't be assigned repairs. Choose a technician.");
            return null;
        }

        return user;
    }

    /// <summary>Checks the values other than the equipment and people, which are looked up separately.</summary>
    /// <param name="asset">The equipment, or null if it broke a rule already recorded.</param>
    private static ValidDetails Validate(
        ValidationErrors errors,
        string? title,
        Asset? asset,
        string? description,
        Priority priority,
        WorkRequestStatus status)
    {
        var details = new ValidDetails(
            errors.Required(title, TitleMaxLength, "Title"),
            asset?.Id ?? Guid.Empty,
            errors.Optional(description, DescriptionMaxLength, "Description"),
            priority,
            status);
        errors.Defined(priority, "Choose a priority.");
        errors.Defined(status, "Choose a status.");
        if (status == WorkRequestStatus.Cancelled)
        {
            errors.Add(nameof(status), "A request is cancelled with a reason: create it open, then cancel it.");
        }

        return details;
    }

    /// <summary>Gives the request to a checked technician; a just-reported one becomes Assigned.</summary>
    private void GiveTo(User technician)
    {
        AssignedToId = technician.Id;
        if (Status == WorkRequestStatus.Reported)
        {
            Status = WorkRequestStatus.Assigned;
        }
    }

    /// <summary>Refuses a change to a request that is done, closed or cancelled.</summary>
    /// <param name="consequence">What can't happen, e.g. "it can no longer be cancelled".</param>
    private ConflictException NotOpen(string title, string consequence) =>
        new(title, $"{Number} is {Status.ToString().ToLowerInvariant()}, so {consequence}.");

    /// <summary>Values that passed <see cref="Validate"/>, trimmed and ready to store.</summary>
    private sealed record ValidDetails(
        string Title,
        Guid AssetId,
        string? Description,
        Priority Priority,
        WorkRequestStatus Status);
}
