using Sarcio.Domain.Users;
using Sarcio.Domain.WorkRequests;

namespace Sarcio.Api.Users;

/// <summary>A user as the front end receives it, with how many requests they reported.</summary>
public sealed record UserResponse(
    Guid Id,
    string Name,
    UserRole Role,
    string? Email,
    string? Phone,
    string? Team,
    UserStatus Status,
    DateTimeOffset? DeactivatedAt,
    RequestCounts Reported,
    byte[] Version)
{
    public static UserResponse From(User user, RequestCounts reported) => new(
        user.Id,
        user.Name,
        user.Role,
        user.Email,
        user.Phone,
        user.Team,
        user.Status,
        user.DeactivatedAt,
        reported,
        user.Version);

    /// <summary>The response for one user, counting the requests they reported.</summary>
    public static async Task<UserResponse> FromAsync(
        User user, IWorkRequestRepository requests, CancellationToken cancellationToken) =>
        From(user, await requests.CountForReporterAsync(user.Id, cancellationToken));
}
