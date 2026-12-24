using Sarcio.Domain.WorkRequests;

namespace Sarcio.Api.Requests;

/// <summary>A work request as the front end receives it.</summary>
public sealed record WorkRequestResponse(
    Guid Id,
    string Number,
    string Title,
    string Machine,
    Priority Priority,
    WorkRequestStatus Status,
    string ReportedBy,
    string? AssignedTo,
    DateTimeOffset ReportedAt,
    DateTimeOffset DueAt)
{
    public static WorkRequestResponse From(WorkRequest request) => new(
        request.Id,
        request.Number.ToString(),
        request.Title,
        request.Machine,
        request.Priority,
        request.Status,
        request.ReportedBy,
        request.AssignedTo,
        request.ReportedAt,
        request.DueAt);
}
