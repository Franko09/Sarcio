using System.Security.Claims;
using Microsoft.AspNetCore.Http.HttpResults;
using Sarcio.Domain.Roles;
using Sarcio.Infrastructure.Accounts;

namespace Sarcio.Api.Roles;

/// <summary>
/// Nobody gives more than they have: a role can be given, or someone who has it changed, only by someone
/// holding every permission of that role, and a role can only be given permissions its editor holds.
/// Without it anyone who can edit users or roles could make themselves an administrator.
/// </summary>
internal static class Grants
{
    /// <summary>Whether <paramref name="actor"/> holds every one of <paramref name="permissions"/>.</summary>
    public static bool MayGive(ClaimsPrincipal actor, IEnumerable<Permission> permissions) =>
        permissions.All(actor.Permissions().Contains);

    /// <summary>
    /// Whether <paramref name="actor"/> holds every permission of these roles, e.g. a user's role now and the
    /// one asked for. Unknown ids are left to the domain rules, which report them.
    /// </summary>
    public static async Task<bool> MayGiveAsync(
        ClaimsPrincipal actor, IRoleRepository roles, IEnumerable<Guid?> roleIds, CancellationToken cancellationToken)
    {
        var held = actor.Permissions();
        foreach (var id in roleIds.OfType<Guid>().Distinct())
        {
            if (await roles.FindByIdAsync(id, cancellationToken) is { } role && !role.IsWithin(held))
            {
                return false;
            }
        }

        return true;
    }

    /// <summary>403 for a change that would give permissions the actor doesn't have.</summary>
    public static ProblemHttpResult Forbidden() => TypedResults.Problem(
        statusCode: StatusCodes.Status403Forbidden,
        title: "Permissions you don't have",
        detail: "You can only give permissions you have yourself, and only change people whose role has none you lack.");
}
