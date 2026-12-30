using System.Security.Claims;
using Microsoft.AspNetCore.Http.HttpResults;
using Sarcio.Api.Endpoints;
using Sarcio.Domain.Users;
using Sarcio.Infrastructure.Accounts;

namespace Sarcio.Api.Accounts;

/// <summary>
/// POST /api/account/mfa/setup: a new authenticator key for the signed-in user, as text and as a link for a QR
/// code. MFA is on only once they confirm a code from it (<see cref="ConfirmMfaSetup"/>). 409 if it's already on.
/// </summary>
public sealed class StartMfaSetup : IEndpoint
{
    public static void Map(IEndpointRouteBuilder group) => group.MapPost("/mfa/setup", HandleAsync);

    private static async Task<Results<Ok<MfaSetup>, UnauthorizedHttpResult>> HandleAsync(
        ClaimsPrincipal principal, IUserRepository users, IAccountService accounts, CancellationToken cancellationToken) =>
        principal.UserId() is { } id && await users.FindByIdAsync(id, cancellationToken) is { } user
            ? TypedResults.Ok(await accounts.StartMfaSetupAsync(user))
            : TypedResults.Unauthorized();
}
