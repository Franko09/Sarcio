using Microsoft.AspNetCore.Http.HttpResults;
using Sarcio.Api.Endpoints;
using Sarcio.Domain.Common;
using Sarcio.Domain.Roles;
using Sarcio.Domain.Users;
using Sarcio.Infrastructure.Accounts;

namespace Sarcio.Api.Accounts;

/// <summary>
/// POST /api/account/sign-in/code: the second step for someone who uses MFA, after a right password. Takes
/// a code from their authenticator app or a recovery code, and opens the session. Wrong codes count towards
/// the lockout; after <see cref="MfaRules.CodeStepDuration"/>, they start over with their password.
/// </summary>
public sealed class SignInWithCode : IEndpoint
{
    /// <summary>The code of a code step that took too long, or wasn't started: the password comes first again.</summary>
    public const string ExpiredCode = "code-step-expired";

    public static void Map(IEndpointRouteBuilder group) => group.MapPost("/sign-in/code", HandleAsync).AllowAnonymous();

    private static async Task<Results<Ok<SignInResponse>, ProblemHttpResult>> HandleAsync(
        Body body,
        IUserRepository users,
        IRoleRepository roles,
        IAccountService accounts,
        CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(body.Code))
        {
            throw new DomainValidationException(new Dictionary<string, string[]> { ["code"] = ["Enter the code from your app."] });
        }

        if (await accounts.GetUserWaitingForCodeAsync() is not { } id || await users.FindByIdAsync(id, cancellationToken) is not { } user)
        {
            return TypedResults.Problem(
                statusCode: StatusCodes.Status400BadRequest,
                title: "Sign-in timed out",
                detail: "That took too long. Enter your email and password again.",
                extensions: new Dictionary<string, object?> { ["code"] = ExpiredCode });
        }

        return await accounts.SignInWithCodeAsync(user, body.Code, body.RememberDevice)
            ? TypedResults.Ok(new SignInResponse(false, await CurrentUserResponse.FromAsync(user, roles, accounts, cancellationToken)))
            : SignIn.Failed(MfaRules.WrongCodeMessage);
    }

    /// <param name="Code">Six digits from the app, or a recovery code.</param>
    /// <param name="RememberDevice">Skip the code on this browser for 30 days.</param>
    public sealed record Body(string? Code, bool RememberDevice);
}
