using Sarcio.Domain.Roles;
using static Sarcio.Domain.Roles.Permission;

namespace Sarcio.Domain.Tests.Roles;

/// <summary>The four starting roles, with the permissions the AddRoles migration gives them.</summary>
internal static class TestRoles
{
    public static readonly Role Administrator = Role.CreateAdministrator(Guid.NewGuid(), "Administrator", null);

    public static readonly Role Supervisor = new(
        "Supervisor",
        null,
        [ViewRequests, ReportRequests, EditRequests, AssignRequests, CancelRequests, ViewEquipment, ManageEquipment, ViewUsers, ManageUsers]);

    public static readonly Role Technician = new(
        "Technician", null, [ViewRequests, ReportRequests, EditRequests, TakeRepairs, ViewEquipment, ViewUsers]);

    public static readonly Role Operator = new("Operator", null, [ViewRequests, ReportRequests, ViewEquipment, ViewUsers]);
}
