using Sarcio.Domain.WorkRequests;

namespace Sarcio.Api.WorkRequests;

/// <summary>The body of POST /api/requests. Text is nullable so a missing field is reported by the domain rules.</summary>
public sealed record CreateWorkRequest(
    string? Title,
    string? AssetTag,
    string? Description,
    Priority? Priority,
    string? ReportedBy);
