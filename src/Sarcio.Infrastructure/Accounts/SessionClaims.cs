using System.Globalization;
using System.Security.Claims;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.Extensions.DependencyInjection;
using Sarcio.Domain.Roles;
using Sarcio.Domain.Users;

namespace Sarcio.Infrastructure.Accounts;

/// <summary>
/// What a session cookie says about who signed in, and the check made on every request, so a change to the
/// user or their role (deactivated, access removed, a new setup link, another role, new permissions, MFA now
/// required) applies at once, not when the cookie expires.
/// </summary>
public static class SessionClaims
{
    /// <summary>When the user set up the access this session was opened with; a new setup ends older sessions.</summary>
    internal const string AccessSetUpAtType = "sarcio:access-set-up-at";

    /// <summary>One claim per permission of the user's role, given to each request from the current role.</summary>
    public const string PermissionType = "sarcio:permission";

    /// <summary>
    /// Given instead of the permissions while the user's role requires MFA and they haven't turned it on:
    /// they can only reach their account until they do.
    /// </summary>
    public const string MfaSetupRequiredType = "sarcio:mfa-setup-required";

    /// <returns>The signed-in user's id, or null if nobody is signed in.</returns>
    public static Guid? UserId(this ClaimsPrincipal principal) =>
        Guid.TryParse(principal.FindFirstValue(ClaimTypes.NameIdentifier), out var id) ? id : null;

    /// <summary>Whether the signed-in user's role allows <paramref name="permission"/>.</summary>
    public static bool Has(this ClaimsPrincipal principal, Permission permission) =>
        principal.HasClaim(PermissionType, permission.ToString());

    /// <summary>Whether the signed-in user must turn on MFA before anything else.</summary>
    public static bool MustSetUpMfa(this ClaimsPrincipal principal) => principal.HasClaim(claim => claim.Type == MfaSetupRequiredType);

    /// <summary>What the signed-in user's role allows; nothing if nobody is signed in.</summary>
    public static IReadOnlySet<Permission> Permissions(this ClaimsPrincipal principal) =>
        principal.FindAll(PermissionType)
            .Select(claim => Enum.TryParse<Permission>(claim.Value, out var permission) ? permission : (Permission?)null)
            .OfType<Permission>()
            .ToHashSet();

    /// <summary>The claim tying a new session to the user's current access.</summary>
    internal static Claim AccessSetUpAt(User user) =>
        new(AccessSetUpAtType, AccessSetUpAtValue(user));

    /// <summary>
    /// Ends the session unless its user can still sign in with the access it was opened with; otherwise
    /// gives this request the permissions of the user's current role.
    /// </summary>
    internal static async Task ValidateAsync(CookieValidatePrincipalContext context)
    {
        var user = context.Principal?.UserId() is { } id
            ? await context.HttpContext.RequestServices.GetRequiredService<IUserRepository>()
                .FindByIdAsync(id, context.HttpContext.RequestAborted)
            : null;
        if (user is not { CanSignIn: true }
            || context.Principal!.FindFirstValue(AccessSetUpAtType) != AccessSetUpAtValue(user))
        {
            context.RejectPrincipal();
            await context.HttpContext.SignOutAsync(context.Scheme.Name);
            return;
        }

        var services = context.HttpContext.RequestServices;
        var identity = new ClaimsIdentity(
            context.Principal!.Claims.Where(claim => claim.Type is not PermissionType and not MfaSetupRequiredType),
            context.Principal.Identity?.AuthenticationType);
        if (await services.GetRequiredService<IAccountService>().MustSetUpMfaAsync(user, context.HttpContext.RequestAborted))
        {
            identity.AddClaim(new Claim(MfaSetupRequiredType, "true"));
        }
        else
        {
            var role = await services.GetRequiredService<IRoleRepository>().FindByIdAsync(user.RoleId, context.HttpContext.RequestAborted);
            identity.AddClaims((role?.Permissions ?? new HashSet<Permission>()).Order()
                .Select(permission => new Claim(PermissionType, permission.ToString())));
        }

        context.ReplacePrincipal(new ClaimsPrincipal(identity));
    }

    private static string AccessSetUpAtValue(User user) =>
        user.AccessSetUpAt?.UtcTicks.ToString(CultureInfo.InvariantCulture) ?? string.Empty;
}
