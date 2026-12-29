using Sarcio.Domain.Assets;
using Sarcio.Domain.Users;
using Sarcio.Domain.WorkRequests;

namespace Sarcio.Api.WorkRequests;

/// <summary>A work request as the front end receives it, with its equipment's tag and name and its people's names.</summary>
public sealed record WorkRequestResponse(
    Guid Id,
    string Number,
    string Title,
    RequestAsset Asset,
    string? Description,
    Priority Priority,
    WorkRequestStatus Status,
    RequestUser ReportedBy,
    RequestUser? AssignedTo,
    DateTimeOffset ReportedAt,
    DateTimeOffset DueAt,
    bool IsOverdue,
    bool IsEditable,
    bool CanAssign,
    bool CanCancel,
    DateTimeOffset? CancelledAt,
    string? CancellationReason,
    byte[] Version)
{
    /// <param name="request">The request to send.</param>
    /// <param name="asset">The equipment it is about, <see cref="WorkRequest.AssetId"/>.</param>
    /// <param name="reporter">Who reported it, <see cref="WorkRequest.ReportedById"/>.</param>
    /// <param name="technician">Who it is assigned to, <see cref="WorkRequest.AssignedToId"/>, or null.</param>
    /// <param name="now">The time the response is built, to work out whether it is overdue.</param>
    public static WorkRequestResponse From(
        WorkRequest request, Asset asset, User reporter, User? technician, DateTimeOffset now) => new(
        request.Id,
        request.Number.ToString(),
        request.Title,
        new RequestAsset(asset.AssetTag.Value, asset.Name),
        request.Description,
        request.Priority,
        request.Status,
        RequestUser.From(reporter),
        technician is null ? null : RequestUser.From(technician),
        request.ReportedAt,
        request.DueAt,
        request.IsOverdue(now),
        request.IsEditable,
        request.CanAssign,
        request.CanCancel,
        request.CancelledAt,
        request.CancellationReason,
        request.Version);

    /// <summary>The response for one request, looking up its equipment and people.</summary>
    public static async Task<WorkRequestResponse> FromAsync(
        WorkRequest request,
        IAssetRepository assets,
        IUserRepository users,
        DateTimeOffset now,
        CancellationToken cancellationToken)
    {
        // The foreign keys guarantee they exist.
        var asset = await assets.FindByIdAsync(request.AssetId, cancellationToken)
            ?? throw Missing(request, "equipment");
        var reporter = await users.FindByIdAsync(request.ReportedById, cancellationToken)
            ?? throw Missing(request, "a reporter");
        var technician = request.AssignedToId is { } technicianId
            ? await users.FindByIdAsync(technicianId, cancellationToken) ?? throw Missing(request, "a technician")
            : null;
        return From(request, asset, reporter, technician, now);
    }

    private static InvalidOperationException Missing(WorkRequest request, string what) =>
        new($"{request.Number} refers to {what} that doesn't exist.");
}
