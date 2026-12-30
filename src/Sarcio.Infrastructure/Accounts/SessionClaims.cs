using System.Globalization;
using System.Security.Claims;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.Extensions.DependencyInjection;
using Sarcio.Domain.Users;

namespace Sarcio.Infrastructure.Accounts;

/// <summary>
/// What a session cookie says about who signed in, and the check made on every request, so a change to the
/// user (deactivated, access removed, a new setup link, a new role) applies at once, not when the cookie expires.
/// </summary>
public static class SessionClaims
{
    /// <summary>When the user set up the access this session was opened with; a new setup ends older sessions.</summary>
    internal const string AccessSetUpAtType = "sarcio:access-set-up-at";

    /// <returns>The signed-in user's id, or null if nobody is signed in.</returns>
    public static Guid? UserId(this ClaimsPrincipal principal) =>
        Guid.TryParse(principal.FindFirstValue(ClaimTypes.NameIdentifier), out var id) ? id : null;

    /// <summary>The claim tying a new session to the user's current access.</summary>
    internal static Claim AccessSetUpAt(User user) =>
        new(AccessSetUpAtType, AccessSetUpAtValue(user));

    /// <summary>
    /// Ends the session unless its user can still sign in with the access it was opened with; otherwise
    /// gives this request the user's current role.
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

        var identity = new ClaimsIdentity(
            context.Principal!.Claims.Where(claim => claim.Type != ClaimTypes.Role),
            context.Principal.Identity?.AuthenticationType,
            ClaimTypes.Name,
            ClaimTypes.Role);
        identity.AddClaim(new Claim(ClaimTypes.Role, user.Role.ToString()));
        context.ReplacePrincipal(new ClaimsPrincipal(identity));
    }

    private static string AccessSetUpAtValue(User user) =>
        user.AccessSetUpAt?.UtcTicks.ToString(CultureInfo.InvariantCulture) ?? string.Empty;
}
