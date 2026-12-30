using Microsoft.AspNetCore.Http.HttpResults;
using Sarcio.Api.Endpoints;
using Sarcio.Infrastructure.Accounts;

namespace Sarcio.Api.Accounts;

/// <summary>POST /api/account/sign-out: ends the session. Harmless when nobody is signed in.</summary>
public sealed class SignOut : IEndpoint
{
    public static void Map(IEndpointRouteBuilder group) => group.MapPost("/sign-out", HandleAsync).AllowAnonymous();

    private static async Task<NoContent> HandleAsync(IAccountService accounts)
    {
        await accounts.SignOutAsync();
        return TypedResults.NoContent();
    }
}
