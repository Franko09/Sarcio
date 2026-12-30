namespace Sarcio.Infrastructure.Persistence.Roles;

/// <summary>
/// The ids of the four roles the AddRoles migration creates, so sample users can be given them. The
/// migration writes the same ids itself: a migration never changes once shipped.
/// </summary>
internal static class SeededRoles
{
    public static readonly Guid Administrator = new("7d1f4e2a-1c3b-4a5e-9f00-000000000001");
    public static readonly Guid Supervisor = new("7d1f4e2a-1c3b-4a5e-9f00-000000000002");
    public static readonly Guid Technician = new("7d1f4e2a-1c3b-4a5e-9f00-000000000003");
    public static readonly Guid Operator = new("7d1f4e2a-1c3b-4a5e-9f00-000000000004");
}
