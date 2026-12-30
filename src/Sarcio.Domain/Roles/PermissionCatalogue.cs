namespace Sarcio.Domain.Roles;

/// <summary>The permission catalogue: every <see cref="Permission"/>, its area and what it allows, in the order people read them.</summary>
public static class PermissionCatalogue
{
    /// <summary>Every permission, grouped by area.</summary>
    public static IReadOnlyList<PermissionInfo> All { get; } =
    [
        new(Permission.ViewRequests, "Requests", "See requests"),
        new(Permission.ReportRequests, "Requests", "Report broken equipment"),
        new(Permission.EditRequests, "Requests", "Edit requests"),
        new(Permission.AssignRequests, "Requests", "Assign requests to technicians"),
        new(Permission.CancelRequests, "Requests", "Cancel requests"),
        new(Permission.TakeRepairs, "Requests", "Be assigned repairs"),
        new(Permission.ViewEquipment, "Equipment", "See equipment"),
        new(Permission.ManageEquipment, "Equipment", "Add, edit, retire and delete equipment"),
        new(Permission.ViewUsers, "Users", "See users"),
        new(Permission.ManageUsers, "Users", "Add, edit, deactivate and delete users"),
        new(Permission.ManageAccess, "Users", "Give and remove sign-in access"),
        new(Permission.ManageRoles, "Roles", "Add, edit and delete roles"),
        new(Permission.ManageSignInSettings, "Sign-in settings", "Choose how people sign in"),
    ];

    /// <summary>Every permission, as the built-in Administrator role holds them.</summary>
    public static IReadOnlySet<Permission> Every { get; } = All.Select(info => info.Permission).ToHashSet();
}

/// <summary>A permission, the area it belongs to, and what it allows, in people's words.</summary>
public sealed record PermissionInfo(Permission Permission, string Area, string Label);
