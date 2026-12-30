using Sarcio.Api.Roles;
using Sarcio.Domain.Roles;
using Sarcio.Domain.Users;
using Sarcio.Domain.WorkRequests;
using Sarcio.Infrastructure.Accounts;

namespace Sarcio.Api.Users;

/// <summary>
/// A user as the front end receives it, with their role's name, whether it can be assigned repairs, whether
/// they can sign in and use MFA, and how many requests they reported and are assigned.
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
    bool HasMfa,
    RequestCounts Reported,
    RequestCounts Assigned,
    byte[] Version)
{
    public static UserResponse From(User user, Role role, RequestCounts reported, RequestCounts assigned, bool hasMfa) => new(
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
        hasMfa,
        reported,
        assigned,
        user.Version);

    /// <summary>The response for one user, with their role, the requests they reported and are assigned, and whether they use MFA.</summary>
    public static async Task<UserResponse> FromAsync(
        User user, IRoleRepository roles, IWorkRequestRepository requests, IAccountService accounts, CancellationToken cancellationToken) =>
        From(
            user,
            await RoleLookup.GetForAsync(roles, user, cancellationToken),
            await requests.CountForReporterAsync(user.Id, cancellationToken),
            await requests.CountForTechnicianAsync(user.Id, cancellationToken),
            (await accounts.GetMfaStatusAsync(user.Id)).IsOn);
}
