using System.Security.Claims;
using Microsoft.AspNetCore.Http.HttpResults;
using Sarcio.Api.Endpoints;
using Sarcio.Domain.Common;
using Sarcio.Domain.Settings;
using Sarcio.Domain.Users;
using Sarcio.Infrastructure.Accounts;

namespace Sarcio.Api.Accounts;

/// <summary>
/// POST /api/account/mfa/turn-off: turns MFA off for the signed-in user. Refused (409, code "mfa-required")
/// while their role requires it.
/// </summary>
public sealed class TurnOffMfa : IEndpoint
{
    /// <summary>The code of a change refused because the user's role requires MFA.</summary>
    public const string RequiredCode = "mfa-required";

    public static void Map(IEndpointRouteBuilder group) => group.MapPost("/mfa/turn-off", HandleAsync);

    private static async Task<Results<Ok<MfaResponse>, UnauthorizedHttpResult>> HandleAsync(
        ClaimsPrincipal principal,
        IUserRepository users,
        ISignInSettingsRepository signInSettings,
        IAccountService accounts,
        CancellationToken cancellationToken)
    {
        if (principal.UserId() is not { } id || await users.FindByIdAsync(id, cancellationToken) is not { } user)
        {
            return TypedResults.Unauthorized();
        }

        if ((await signInSettings.GetAsync(cancellationToken)).RequiresMfa(user.RoleId))
        {
            throw new ConflictException(
                "MFA is required", "Your role requires MFA, so it stays on. Ask an administrator if you need it off.", RequiredCode);
        }

        await accounts.TurnOffMfaAsync(user.Id);
        return TypedResults.Ok((await MfaResponse.ForAsync(principal, users, signInSettings, accounts, cancellationToken))!);
    }
}
