using Microsoft.AspNetCore.Http.HttpResults;
using Sarcio.Domain;
using Sarcio.Domain.WorkRequests;

namespace Sarcio.Api.Requests;

public static class WorkRequestEndpoints
{
    private const string GetByNumberRoute = "GetWorkRequest";

    public static IEndpointRouteBuilder MapWorkRequestEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/requests");

        group.MapGet("/", async (IWorkRequestRepository repository, TimeProvider clock, CancellationToken cancellationToken) =>
        {
            var requests = await repository.GetAllAsync(cancellationToken);
            var now = clock.GetUtcNow();
            return requests.Select(request => WorkRequestResponse.From(request, now));
        });

        group.MapGet("/{number}", GetByNumberAsync).WithName(GetByNumberRoute);
        group.MapPost("/", ReportAsync);
        group.MapPut("/{number}", UpdateAsync);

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

        return RequestNotFound(number);
    }

    /// <summary>Reports a broken machine. Broken rules become 400 through <see cref="DomainValidationExceptionHandler"/>.</summary>
    private static async Task<CreatedAtRoute<WorkRequestResponse>> ReportAsync(
        ReportWorkRequest body,
        IWorkRequestNumberGenerator numbers,
        IWorkRequestRepository repository,
        IUnitOfWork unitOfWork,
        TimeProvider clock,
        CancellationToken cancellationToken)
    {
        var now = clock.GetUtcNow();
        var request = await WorkRequest.ReportAsync(
            numbers,
            body.Title,
            body.Machine,
            body.Description,
            body.Priority ?? Priority.Normal,
            body.ReportedBy,
            now,
            cancellationToken);

        repository.Add(request);
        await unitOfWork.SaveChangesAsync(cancellationToken);

        return TypedResults.CreatedAtRoute(
            WorkRequestResponse.From(request, now),
            GetByNumberRoute,
            new { number = request.Number.ToString() });
    }

    /// <summary>
    /// Corrects a request's details. 409 if it is done, closed or cancelled, or if someone else
    /// saved it after the version the client edited (see <see cref="ConflictExceptionHandler"/>).
    /// </summary>
    private static async Task<Results<Ok<WorkRequestResponse>, ValidationProblem, ProblemHttpResult>> UpdateAsync(
        string number,
        UpdateWorkRequest body,
        IWorkRequestRepository repository,
        IUnitOfWork unitOfWork,
        TimeProvider clock,
        CancellationToken cancellationToken)
    {
        if (body is not { Priority: { } priority, Version: { } version })
        {
            var missing = new Dictionary<string, string[]>();
            if (body.Priority is null) missing["priority"] = ["Choose a priority."];
            if (body.Version is null) missing["version"] = ["The version you edited is missing."];
            return TypedResults.ValidationProblem(missing);
        }

        if (!WorkRequestNumber.TryParse(number, out var parsed)
            || await repository.FindForUpdateAsync(parsed, version, cancellationToken) is not { } request)
        {
            return RequestNotFound(number);
        }

        request.UpdateDetails(body.Title, body.Machine, body.Description, priority);
        await unitOfWork.SaveChangesAsync(cancellationToken);

        return TypedResults.Ok(WorkRequestResponse.From(request, clock.GetUtcNow()));
    }

    private static ProblemHttpResult RequestNotFound(string number) => TypedResults.Problem(
        statusCode: StatusCodes.Status404NotFound,
        title: "Request not found",
        detail: $"There is no work request {number}.");
}
