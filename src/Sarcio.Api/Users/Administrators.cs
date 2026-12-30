using System.Security.Claims;
using Microsoft.AspNetCore.Http.HttpResults;
using Sarcio.Domain.Users;

namespace Sarcio.Api.Users;

/// <summary>
/// What only administrators can do: give and remove access, make someone an administrator, and change an
/// administrator. Without it anyone signed in could make themselves one.
/// </summary>
internal static class Administrators
{
    /// <summary>The authorization policy of the administrator-only endpoints.</summary>
    public const string Policy = nameof(UserRole.Administrator);

    /// <summary>Whether <paramref name="actor"/> may make a change touching these roles: the user's role now and the one asked for.</summary>
    public static bool MayChange(ClaimsPrincipal actor, params ReadOnlySpan<UserRole?> roles) =>
        actor.IsInRole(nameof(UserRole.Administrator)) || !roles.Contains(UserRole.Administrator);

    /// <summary>403 for someone who isn't an administrator changing one, or making someone one.</summary>
    public static ProblemHttpResult Forbidden() => TypedResults.Problem(
        statusCode: StatusCodes.Status403Forbidden,
        title: "Administrators only",
        detail: "Only an administrator can make someone an administrator or change one.");
}
