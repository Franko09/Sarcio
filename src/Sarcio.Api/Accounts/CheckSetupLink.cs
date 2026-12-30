using Microsoft.AspNetCore.Http.HttpResults;
using Sarcio.Api.Endpoints;
using Sarcio.Domain.Users;
using Sarcio.Infrastructure.Accounts;

namespace Sarcio.Api.Accounts;

/// <summary>
/// POST /api/account/setup-link: whether a setup link still works, and for whom, so the setup page can
/// greet them or explain at once. 409 (code "setup-link-invalid") when it doesn't.
/// </summary>
public sealed class CheckSetupLink : IEndpoint
{
    public static void Map(IEndpointRouteBuilder group) => group.MapPost("/setup-link", HandleAsync).AllowAnonymous();

    private static async Task<Ok<CurrentUserResponse>> HandleAsync(
        Body body, IUserRepository users, IAccountService accounts, CancellationToken cancellationToken) =>
        TypedResults.Ok(CurrentUserResponse.From(
            await SetupLinkLookup.FindWaitingUserAsync(users, accounts, body.User, body.Token, cancellationToken)));

    /// <summary>The link's values: the user's id and their token.</summary>
    public sealed record Body(string? User, string? Token);
}
