namespace Sarcio.Domain.Roles;

/// <summary>
/// Something the app lets people do. A role is a set of these; <see cref="PermissionCatalogue"/> lists them by area.
/// Stored by name, so never rename one: add a new one and migrate. Keep in step with the web's roles/types.ts.
/// </summary>
public enum Permission
{
    ViewRequests,
    ReportRequests,
    EditRequests,
    AssignRequests,
    CancelRequests,
    TakeRepairs,
    ViewEquipment,
    ManageEquipment,
    ViewUsers,
    ManageUsers,
    ManageAccess,
    ManageRoles,
    ManageSignInSettings,
}
