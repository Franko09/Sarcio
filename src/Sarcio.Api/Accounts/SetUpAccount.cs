using Microsoft.AspNetCore.Http.HttpResults;
using Sarcio.Api.Endpoints;
using Sarcio.Domain.Common;
using Sarcio.Domain.Roles;
using Sarcio.Domain.Users;
using Sarcio.Infrastructure.Accounts;

namespace Sarcio.Api.Accounts;

/// <summary>
/// POST /api/account/setup: the user chooses their password with their setup link, which then stops
/// working, and is signed in. 400 for a password that breaks a rule; 409 (code "setup-link-invalid") for a
/// link that doesn't work.
/// </summary>
public sealed class SetUpAccount : IEndpoint
{
    public static void Map(IEndpointRouteBuilder group) => group.MapPost("/setup", HandleAsync).AllowAnonymous();

    private static async Task<Ok<CurrentUserResponse>> HandleAsync(
        Body body,
        IUserRepository users,
        IRoleRepository roles,
        IAccountService accounts,
        IUnitOfWork unitOfWork,
        TimeProvider clock,
        CancellationToken cancellationToken)
    {
        var found = await SetupLinkLookup.FindWaitingUserAsync(users, accounts, body.User, body.Token, cancellationToken);

        await accounts.SetPasswordAsync(found.Id, body.Token, body.Password);
        var user = await users.FindForUpdateAsync(found.Id, found.Version, cancellationToken)
            ?? throw SetupLinks.Invalid();
        user.CompleteAccessSetup(clock.GetUtcNow());
        await unitOfWork.SaveChangesAsync(cancellationToken);

        await accounts.SignInAfterSetupAsync(user);
        return TypedResults.Ok(await CurrentUserResponse.FromAsync(user, roles, accounts, cancellationToken));
    }

    /// <summary>The link's values, and the password they chose.</summary>
    public sealed record Body(string? User, string? Token, string? Password);
}
