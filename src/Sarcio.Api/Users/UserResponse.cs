using Sarcio.Api.Roles;
using Sarcio.Domain.Roles;
using Sarcio.Domain.Users;
using Sarcio.Domain.WorkRequests;

namespace Sarcio.Api.Users;

/// <summary>
/// A user as the front end receives it, with their role's name, whether it can be assigned repairs, whether
/// they can sign in and how many requests they reported and are assigned.
/// </summary>
public sealed record UserResponse(
    Guid Id,
    string Name,
    Guid RoleId,
    string RoleName,
    bool TakesRepairs,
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
    public static UserResponse From(User user, Role role, RequestCounts reported, RequestCounts assigned) => new(
        user.Id,
        user.Name,
        role.Id,
        role.Name,
        role.Allows(Permission.TakeRepairs),
        user.Email,
        user.Phone,
        user.Team,
        user.Status,
        user.DeactivatedAt,
        user.Access,
        reported,
        assigned,
        user.Version);

    /// <summary>The response for one user, with their role and the requests they reported and are assigned.</summary>
    public static async Task<UserResponse> FromAsync(
        User user, IRoleRepository roles, IWorkRequestRepository requests, CancellationToken cancellationToken) =>
        From(
            user,
            await RoleLookup.GetForAsync(roles, user, cancellationToken),
            await requests.CountForReporterAsync(user.Id, cancellationToken),
            await requests.CountForTechnicianAsync(user.Id, cancellationToken));
}
