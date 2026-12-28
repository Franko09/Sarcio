namespace Sarcio.Api.Endpoints;

/// <summary>
/// The body of an action that needs nothing but the version the user saw when deciding, e.g. retiring
/// equipment, so an action on an out-of-date copy is refused.
/// </summary>
public sealed record VersionBody(byte[]? Version) : IVersionedBody;
