using Microsoft.AspNetCore.Authorization;
using Sarcio.Domain.Roles;
using Sarcio.Infrastructure.Accounts;

namespace Sarcio.Api.Endpoints;

/// <summary>One authorization policy per <see cref="Permission"/>, met when the signed-in user's role has it.</summary>
public static class PermissionPolicies
{
    /// <summary>Adds a policy named after each permission, e.g. "ManageAccess".</summary>
    public static AuthorizationBuilder AddPermissionPolicies(this AuthorizationBuilder builder)
    {
        foreach (var permission in Enum.GetValues<Permission>())
        {
            builder.AddPolicy(permission.ToString(), policy => policy.RequireClaim(SessionClaims.PermissionType, permission.ToString()));
        }

        return builder;
    }

    /// <summary>Answers 403 unless the signed-in user's role has <paramref name="permission"/>.</summary>
    public static RouteHandlerBuilder RequirePermission(this RouteHandlerBuilder builder, Permission permission) =>
        builder.RequireAuthorization(permission.ToString());
}
