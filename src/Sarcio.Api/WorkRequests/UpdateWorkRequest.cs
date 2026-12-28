using Sarcio.Domain.WorkRequests;

namespace Sarcio.Api.WorkRequests;

/// <summary>The body of PUT /api/requests/{number}: the new details, and the version they were edited from.</summary>
public sealed record UpdateWorkRequest(
    string? Title,
    string? AssetTag,
    string? Description,
    Priority? Priority,
    byte[]? Version);
