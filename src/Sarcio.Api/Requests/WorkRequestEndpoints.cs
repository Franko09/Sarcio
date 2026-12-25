using Microsoft.AspNetCore.Http.HttpResults;
using Sarcio.Domain.WorkRequests;

namespace Sarcio.Api.Requests;

public static class WorkRequestEndpoints
{
    public static IEndpointRouteBuilder MapWorkRequestEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/requests");

        group.MapGet("/", async (IWorkRequestRepository repository, TimeProvider clock, CancellationToken cancellationToken) =>
        {
            var requests = await repository.GetAllAsync(cancellationToken);
            var now = clock.GetUtcNow();
            return requests.Select(request => WorkRequestResponse.From(request, now));
        });

        group.MapGet("/{number}", GetByNumberAsync);

        return app;
    }

    private static async Task<Results<Ok<WorkRequestResponse>, ProblemHttpResult>> GetByNumberAsync(
        string number,
        IWorkRequestRepository repository,
        TimeProvider clock,
        CancellationToken cancellationToken)
    {
        // A malformed number can't match any request, so it is "not found" too.
        if (WorkRequestNumber.TryParse(number, out var parsed)
            && await repository.FindByNumberAsync(parsed, cancellationToken) is { } request)
        {
            return TypedResults.Ok(WorkRequestResponse.From(request, clock.GetUtcNow()));
        }

        return TypedResults.Problem(
            statusCode: StatusCodes.Status404NotFound,
            title: "Request not found",
            detail: $"There is no work request {number}.");
    }
}
