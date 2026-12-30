using System.Security.Claims;
using Microsoft.AspNetCore.Http.HttpResults;
using Sarcio.Api.Endpoints;
using Sarcio.Domain.Roles;
using Sarcio.Domain.Users;
using Sarcio.Infrastructure.Accounts;

namespace Sarcio.Api.Accounts;

/// <summary>GET /api/account: who is signed in. 401 when nobody is, which is how the web knows to show the sign-in page.</summary>
public sealed class GetCurrentUser : IEndpoint
{
    public static void Map(IEndpointRouteBuilder group) => group.MapGet("/", HandleAsync);

    private static async Task<Results<Ok<CurrentUserResponse>, UnauthorizedHttpResult>> HandleAsync(
        ClaimsPrincipal principal,
        IUserRepository users,
        IRoleRepository roles,
        IAccountService accounts,
        CancellationToken cancellationToken) =>
        principal.UserId() is { } id && await users.FindByIdAsync(id, cancellationToken) is { } user
            ? TypedResults.Ok(await CurrentUserResponse.FromAsync(user, roles, accounts, cancellationToken))
            : TypedResults.Unauthorized();
}
