using System.Security.Claims;
using Microsoft.AspNetCore.Http.HttpResults;
using Sarcio.Api.Endpoints;
using Sarcio.Domain.Settings;
using Sarcio.Domain.Users;
using Sarcio.Infrastructure.Accounts;

namespace Sarcio.Api.Accounts;

/// <summary>GET /api/account/mfa: whether the signed-in user uses MFA, whether their role requires it, and how many recovery codes are left.</summary>
public sealed class GetMfa : IEndpoint
{
    public static void Map(IEndpointRouteBuilder group) => group.MapGet("/mfa", HandleAsync);

    private static async Task<Results<Ok<MfaResponse>, UnauthorizedHttpResult>> HandleAsync(
        ClaimsPrincipal principal,
        IUserRepository users,
        ISignInSettingsRepository signInSettings,
        IAccountService accounts,
        CancellationToken cancellationToken) =>
        await MfaResponse.ForAsync(principal, users, signInSettings, accounts, cancellationToken) is { } response
            ? TypedResults.Ok(response)
            : TypedResults.Unauthorized();
}
