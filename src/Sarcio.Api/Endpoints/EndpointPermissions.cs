using Sarcio.Domain.Roles;
using Sarcio.Infrastructure.Accounts;

namespace Sarcio.Api.Endpoints;

/// <summary>What an endpoint needs from the signed-in user's role.</summary>
public static class EndpointPermissions
{
    /// <summary>
    /// Answers 403 unless the signed-in user's role has one of <paramref name="anyOf"/> (401 when nobody is
    /// signed in). The permissions come from the session, refreshed from the role on every request.
    /// </summary>
    public static RouteHandlerBuilder RequirePermission(this RouteHandlerBuilder builder, params Permission[] anyOf)
    {
        var names = anyOf.Select(permission => permission.ToString()).ToArray();
        return builder.RequireAuthorization(policy => policy.RequireClaim(SessionClaims.PermissionType, names));
    }
}
