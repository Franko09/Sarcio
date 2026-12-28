using Sarcio.Domain.Users;

namespace Sarcio.Api.Users;

/// <summary>A user as the front end receives it.</summary>
public sealed record UserResponse(
    Guid Id,
    string Name,
    UserRole Role,
    string? Email,
    string? Phone,
    string? Team,
    UserStatus Status,
    DateTimeOffset? DeactivatedAt,
    byte[] Version)
{
    public static UserResponse From(User user) => new(
        user.Id,
        user.Name,
        user.Role,
        user.Email,
        user.Phone,
        user.Team,
        user.Status,
        user.DeactivatedAt,
        user.Version);
}
