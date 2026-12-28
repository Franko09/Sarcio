using Sarcio.Domain.Assets;
using Sarcio.Domain.WorkRequests;

namespace Sarcio.Api.WorkRequests;

/// <summary>A work request as the front end receives it, with the tag and name of its equipment.</summary>
public sealed record WorkRequestResponse(
    Guid Id,
    string Number,
    string Title,
    RequestAsset Asset,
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
    /// <param name="asset">The equipment it is about, <see cref="WorkRequest.AssetId"/>.</param>
    /// <param name="now">The time the response is built, to work out whether it is overdue.</param>
    public static WorkRequestResponse From(WorkRequest request, Asset asset, DateTimeOffset now) => new(
        request.Id,
        request.Number.ToString(),
        request.Title,
        new RequestAsset(asset.AssetTag.Value, asset.Name),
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

    /// <summary>The response for one request, looking up its equipment.</summary>
    public static async Task<WorkRequestResponse> FromAsync(
        WorkRequest request, IAssetRepository assets, DateTimeOffset now, CancellationToken cancellationToken)
    {
        // The foreign key guarantees the equipment exists.
        var asset = await assets.FindByIdAsync(request.AssetId, cancellationToken)
            ?? throw new InvalidOperationException($"{request.Number} refers to equipment that doesn't exist.");
        return From(request, asset, now);
    }
}
