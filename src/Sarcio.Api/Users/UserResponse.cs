using Sarcio.Domain.Users;
using Sarcio.Domain.WorkRequests;

namespace Sarcio.Api.Users;

/// <summary>A user as the front end receives it, with whether they can sign in and how many requests they reported and are assigned.</summary>
public sealed record UserResponse(
    Guid Id,
    string Name,
    UserRole Role,
    string? Email,
    string? Phone,
    string? Team,
    UserStatus Status,
    DateTimeOffset? DeactivatedAt,
    UserAccess Access,
    RequestCounts Reported,
    RequestCounts Assigned,
    byte[] Version)
{
    public static UserResponse From(User user, RequestCounts reported, RequestCounts assigned) => new(
        user.Id,
        user.Name,
        user.Role,
        user.Email,
        user.Phone,
        user.Team,
        user.Status,
        user.DeactivatedAt,
        user.Access,
        reported,
        assigned,
        user.Version);

    /// <summary>The response for one user, counting the requests they reported and are assigned.</summary>
    public static async Task<UserResponse> FromAsync(
        User user, IWorkRequestRepository requests, CancellationToken cancellationToken) =>
        From(
            user,
            await requests.CountForReporterAsync(user.Id, cancellationToken),
            await requests.CountForTechnicianAsync(user.Id, cancellationToken));
}
