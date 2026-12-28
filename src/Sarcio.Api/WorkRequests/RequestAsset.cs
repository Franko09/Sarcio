namespace Sarcio.Api.WorkRequests;

/// <summary>The equipment a request is about, as much as a list of requests shows.</summary>
public sealed record RequestAsset(string AssetTag, string Name);
