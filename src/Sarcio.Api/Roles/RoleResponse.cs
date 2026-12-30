using Sarcio.Domain.Roles;

namespace Sarcio.Api.Roles;

/// <summary>A role as the front end receives it, with how many users, active or not, have it.</summary>
public sealed record RoleResponse(
    Guid Id,
    string Name,
    string? Description,
    bool IsAdministrator,
    IReadOnlyList<Permission> Permissions,
    int UserCount,
    byte[] Version)
{
    public static RoleResponse From(Role role, int userCount) => new(
        role.Id, role.Name, role.Description, role.IsAdministrator, [.. role.Permissions.Order()], userCount, role.Version);
}
