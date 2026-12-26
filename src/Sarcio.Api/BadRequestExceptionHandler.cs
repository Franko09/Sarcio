using Microsoft.AspNetCore.Diagnostics;

namespace Sarcio.Api;

/// <summary>Answers a request the API couldn't read (bad JSON, missing body) with its 4xx status as Problem Details.</summary>
internal sealed class BadRequestExceptionHandler(IProblemDetailsService problemDetails) : IExceptionHandler
{
    public async ValueTask<bool> TryHandleAsync(HttpContext httpContext, Exception exception, CancellationToken cancellationToken)
    {
        if (exception is not BadHttpRequestException badRequest)
        {
            return false;
        }

        httpContext.Response.StatusCode = badRequest.StatusCode;
        return await problemDetails.TryWriteAsync(new ProblemDetailsContext
        {
            HttpContext = httpContext,
            Exception = exception,
            // The exception's own message names framework internals, so callers get a plain explanation.
            ProblemDetails =
            {
                Status = badRequest.StatusCode,
                Detail = "The request couldn't be read. Send a JSON body with the expected fields.",
            },
        });
    }
}
