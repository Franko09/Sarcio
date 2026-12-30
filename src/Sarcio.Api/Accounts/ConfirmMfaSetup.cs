using System.Security.Claims;
using Microsoft.AspNetCore.Http.HttpResults;
using Sarcio.Api.Endpoints;
using Sarcio.Infrastructure.Accounts;

namespace Sarcio.Api.Accounts;

/// <summary>
/// POST /api/account/mfa/confirm: turns MFA on for the signed-in user once they enter a code from their new
/// key, and gives their recovery codes, shown only this once. 400 on the "code" field if it doesn't match.
/// </summary>
public sealed class ConfirmMfaSetup : IEndpoint
{
    public static void Map(IEndpointRouteBuilder group) => group.MapPost("/mfa/confirm", HandleAsync);

    private static async Task<Results<Ok<RecoveryCodesResponse>, UnauthorizedHttpResult>> HandleAsync(
        ClaimsPrincipal principal, Body body, IAccountService accounts) =>
        principal.UserId() is { } id
            ? TypedResults.Ok(new RecoveryCodesResponse(await accounts.ConfirmMfaSetupAsync(id, body.Code)))
            : TypedResults.Unauthorized();

    public sealed record Body(string? Code);
}
