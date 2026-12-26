using Sarcio.Domain.WorkRequests;

namespace Sarcio.Api.Requests;

/// <summary>The body of POST /api/requests. Text is nullable so a missing field is reported by the domain rules.</summary>
public sealed record ReportWorkRequest(
    string? Title,
    string? Machine,
    string? Description,
    Priority? Priority,
    string? ReportedBy);
