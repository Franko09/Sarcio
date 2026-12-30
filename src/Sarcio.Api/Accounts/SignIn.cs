using Microsoft.AspNetCore.Http.HttpResults;
using Sarcio.Api.Endpoints;
using Sarcio.Domain.Common;
using Sarcio.Domain.Roles;
using Sarcio.Domain.Users;
using Sarcio.Infrastructure.Accounts;

namespace Sarcio.Api.Accounts;

/// <summary>
/// POST /api/account/sign-in: checks the email and password and opens a session (a secure, HTTP-only
/// cookie), or, for someone who uses MFA, answers that a code comes next (<see cref="SignInWithCode"/>).
/// A refusal gets one message whatever the reason (unknown email, wrong password, no access, paused after
/// too many tries), so nobody can learn which emails exist.
/// </summary>
public sealed class SignIn : IEndpoint
{
    /// <summary>The code of a refused sign-in.</summary>
    public const string FailedCode = "sign-in-failed";

    public static void Map(IEndpointRouteBuilder group) => group.MapPost("/sign-in", HandleAsync).AllowAnonymous();

    /// <summary>The answer to a refused sign-in, with <see cref="FailedCode"/>.</summary>
    internal static ProblemHttpResult Failed(string message) => TypedResults.Problem(
        statusCode: StatusCodes.Status400BadRequest,
        title: "Sign-in failed",
        detail: message,
        extensions: new Dictionary<string, object?> { ["code"] = FailedCode });

    private static async Task<Results<Ok<SignInResponse>, ProblemHttpResult>> HandleAsync(
        Body body,
        IUserRepository users,
        IRoleRepository roles,
        IAccountService accounts,
        CancellationToken cancellationToken)
    {
        var errors = new Dictionary<string, string[]>();
        if (string.IsNullOrWhiteSpace(body.Email))
        {
            errors["email"] = ["Enter your email."];
        }

        if (string.IsNullOrEmpty(body.Password))
        {
            errors["password"] = ["Enter your password."];
        }

        if (errors.Count > 0)
        {
            throw new DomainValidationException(errors);
        }

        var user = await users.FindByEmailAsync(body.Email!.Trim(), cancellationToken);
        return await accounts.SignInAsync(user, body.Password!, body.KeepSignedIn) switch
        {
            SignInOutcome.SignedIn => TypedResults.Ok(
                new SignInResponse(false, await CurrentUserResponse.FromAsync(user!, roles, accounts, cancellationToken))),
            SignInOutcome.CodeNeeded => TypedResults.Ok(new SignInResponse(true, null)),
            _ => Failed(SignInRules.FailedMessage),
        };
    }

    /// <param name="KeepSignedIn">Keep the session after the browser closes, for up to 14 days of no use.</param>
    public sealed record Body(string? Email, string? Password, bool KeepSignedIn);
}
