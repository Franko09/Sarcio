namespace Sarcio.Api.WorkRequests;

/// <summary>The body of POST /api/requests/{number}/cancel.</summary>
/// <param name="Reason">Why no repair is needed. Required.</param>
/// <param name="Version">The version the user saw when deciding to cancel, as the API sent it.</param>
public sealed record CancelWorkRequest(string? Reason, byte[]? Version);
