using Microsoft.AspNetCore.Diagnostics;
using Sarcio.Domain;

namespace Sarcio.Api;

/// <summary>Answers an action the current state doesn't allow with 409 Conflict, plus a code clients can react to.</summary>
internal sealed class ConflictExceptionHandler(IProblemDetailsService problemDetails) : IExceptionHandler
{
    public async ValueTask<bool> TryHandleAsync(HttpContext httpContext, Exception exception, CancellationToken cancellationToken)
    {
        if (exception is not ConflictException conflict)
        {
            return false;
        }

        httpContext.Response.StatusCode = StatusCodes.Status409Conflict;
        var context = new ProblemDetailsContext
        {
            HttpContext = httpContext,
            Exception = exception,
            ProblemDetails =
            {
                Status = StatusCodes.Status409Conflict,
                Title = conflict.Title,
                Detail = conflict.Message,
            },
        };
        if (conflict.Code is { } code)
        {
            context.ProblemDetails.Extensions["code"] = code;
        }

        return await problemDetails.TryWriteAsync(context);
    }
}
