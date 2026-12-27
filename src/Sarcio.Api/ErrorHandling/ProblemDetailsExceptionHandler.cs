using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Sarcio.Domain.Common;

namespace Sarcio.Api.ErrorHandling;

/// <summary>
/// Answers the exceptions the API expects with Problem Details (RFC 9457). Anything else is left to
/// the default handler and becomes a 500.
/// </summary>
internal sealed class ProblemDetailsExceptionHandler(IProblemDetailsService problemDetails) : IExceptionHandler
{
    public async ValueTask<bool> TryHandleAsync(HttpContext httpContext, Exception exception, CancellationToken cancellationToken)
    {
        if (ToProblem(exception) is not { Status: { } status } problem)
        {
            return false;
        }

        httpContext.Response.StatusCode = status;
        return await problemDetails.TryWriteAsync(new ProblemDetailsContext
        {
            HttpContext = httpContext,
            Exception = exception,
            ProblemDetails = problem,
        });
    }

    /// <returns>The answer for an expected exception, or null for any other.</returns>
    private static ProblemDetails? ToProblem(Exception exception) => exception switch
    {
        // A broken domain rule: 400 with the errors for each field, shown under the form's inputs.
        DomainValidationException validation => new HttpValidationProblemDetails(
            validation.Errors.ToDictionary(e => e.Key, e => e.Value))
        {
            Status = StatusCodes.Status400BadRequest,
        },

        // An action the current state doesn't allow, or a save over someone else's: 409, plus a code to react to.
        ConflictException conflict => new ProblemDetails
        {
            Status = StatusCodes.Status409Conflict,
            Title = conflict.Title,
            Detail = conflict.Message,
            Extensions = conflict.Code is { } code ? new Dictionary<string, object?> { ["code"] = code } : [],
        },

        // A body the API couldn't read (bad JSON, missing body). Its message names framework internals,
        // so callers get a plain explanation instead.
        BadHttpRequestException badRequest => new ProblemDetails
        {
            Status = badRequest.StatusCode,
            Detail = "The request couldn't be read. Send a JSON body with the expected fields.",
        },

        _ => null,
    };
}
