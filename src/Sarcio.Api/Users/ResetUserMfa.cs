using System.Security.Claims;
using Microsoft.AspNetCore.Http.HttpResults;
using Sarcio.Api.Endpoints;
using Sarcio.Api.Roles;
using Sarcio.Domain.Roles;
using Sarcio.Domain.Users;
using Sarcio.Domain.WorkRequests;
using Sarcio.Infrastructure.Accounts;

namespace Sarcio.Api.Users;

/// <summary>
/// POST /api/users/{id}/reset-mfa: needs the ManageAccess permission, and every permission of the user's role
/// (see <see cref="Grants"/>); turns their MFA off, e.g. when they lost their phone. Their key, recovery codes
/// and remembered devices stop working; if their role requires MFA, they set it up again at their next sign-in.
/// </summary>
public sealed class ResetUserMfa : IEndpoint
{
    public static void Map(IEndpointRouteBuilder group) =>
        group.MapPost("/{id}/reset-mfa", HandleAsync).RequirePermission(Permission.ManageAccess);

    private static async Task<Results<Ok<UserResponse>, ProblemHttpResult>> HandleAsync(
        string id,
        ClaimsPrincipal principal,
        IUserRepository repository,
        IRoleRepository roles,
        IWorkRequestRepository requests,
        IAccountService accounts,
        CancellationToken cancellationToken)
    {
        // The id is read as text, not a typed route value, so a malformed one is a 404 like an unknown one.
        if (!Guid.TryParse(id, out var parsed) || await repository.FindByIdAsync(parsed, cancellationToken) is not { } user)
        {
            return UserLookup.NotFound(id);
        }

        if (!await Grants.MayGiveAsync(principal, roles, [user.RoleId], cancellationToken))
        {
            return Grants.Forbidden();
        }

        await accounts.TurnOffMfaAsync(user.Id);
        return TypedResults.Ok(await UserResponse.FromAsync(user, roles, requests, accounts, cancellationToken));
    }
}
