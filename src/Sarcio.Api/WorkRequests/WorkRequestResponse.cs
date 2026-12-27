using Sarcio.Domain.WorkRequests;

namespace Sarcio.Api.WorkRequests;

/// <summary>A work request as the front end receives it.</summary>
public sealed record WorkRequestResponse(
    Guid Id,
    string Number,
    string Title,
    string Machine,
    string? Description,
    Priority Priority,
    WorkRequestStatus Status,
    string ReportedBy,
    string? AssignedTo,
    DateTimeOffset ReportedAt,
    DateTimeOffset DueAt,
    bool IsOverdue,
    bool IsEditable,
    bool CanCancel,
    DateTimeOffset? CancelledAt,
    string? CancellationReason,
    byte[] Version)
{
    /// <param name="request">The request to send.</param>
    /// <param name="now">The time the response is built, to work out whether it is overdue.</param>
    public static WorkRequestResponse From(WorkRequest request, DateTimeOffset now) => new(
        request.Id,
        request.Number.ToString(),
        request.Title,
        request.Machine,
        request.Description,
        request.Priority,
        request.Status,
        request.ReportedBy,
        request.AssignedTo,
        request.ReportedAt,
        request.DueAt,
        request.IsOverdue(now),
        request.IsEditable,
        request.CanCancel,
        request.CancelledAt,
        request.CancellationReason,
        request.Version);
}
