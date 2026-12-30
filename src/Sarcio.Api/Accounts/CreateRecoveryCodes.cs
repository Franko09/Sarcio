using System.Security.Claims;
using Microsoft.AspNetCore.Http.HttpResults;
using Sarcio.Api.Endpoints;
using Sarcio.Infrastructure.Accounts;

namespace Sarcio.Api.Accounts;

/// <summary>POST /api/account/mfa/recovery-codes: new recovery codes for the signed-in user; the old ones stop working. 409 if MFA is off.</summary>
public sealed class CreateRecoveryCodes : IEndpoint
{
    public static void Map(IEndpointRouteBuilder group) => group.MapPost("/mfa/recovery-codes", HandleAsync);

    private static async Task<Results<Ok<RecoveryCodesResponse>, UnauthorizedHttpResult>> HandleAsync(
        ClaimsPrincipal principal, IAccountService accounts) =>
        principal.UserId() is { } id
            ? TypedResults.Ok(new RecoveryCodesResponse(await accounts.CreateRecoveryCodesAsync(id)))
            : TypedResults.Unauthorized();
}
