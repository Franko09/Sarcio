using Microsoft.AspNetCore.Http.HttpResults;
using Sarcio.Api.ErrorHandling;
using Sarcio.Domain.Assets;
using Sarcio.Domain.Common;
using Sarcio.Domain.WorkRequests;

namespace Sarcio.Api.WorkRequests;

public static class WorkRequestEndpoints
{
    private const string GetByNumberRoute = "GetWorkRequest";

    public static IEndpointRouteBuilder MapWorkRequestEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/requests");

        group.MapGet("/", GetAllAsync);
        group.MapGet("/{number}", GetByNumberAsync).WithName(GetByNumberRoute);
        group.MapPost("/", CreateAsync);
        group.MapPut("/{number}", UpdateAsync);
        group.MapPost("/{number}/cancel", CancelAsync);

        return app;
    }

    private static async Task<Ok<IEnumerable<WorkRequestResponse>>> GetAllAsync(
        IWorkRequestRepository repository,
        IAssetRepository assets,
        TimeProvider clock,
        CancellationToken cancellationToken)
    {
        var requests = await repository.GetAllAsync(cancellationToken);
        var assetsById = (await assets.GetAllAsync(cancellationToken)).ToDictionary(asset => asset.Id);
        var now = clock.GetUtcNow();
        return TypedResults.Ok(requests.Select(request => WorkRequestResponse.From(request, assetsById[request.AssetId], now)));
    }

    private static async Task<Results<Ok<WorkRequestResponse>, ProblemHttpResult>> GetByNumberAsync(
        string number,
        IWorkRequestRepository repository,
        IAssetRepository assets,
        TimeProvider clock,
        CancellationToken cancellationToken)
    {
        // A malformed number can't match any request, so it is "not found" too.
        if (WorkRequestNumber.TryParse(number, out var parsed)
            && await repository.FindByNumberAsync(parsed, cancellationToken) is { } request)
        {
            return TypedResults.Ok(await ToResponseAsync(request, assets, clock.GetUtcNow(), cancellationToken));
        }

        return RequestNotFound(number);
    }

    /// <summary>Creates a request for broken equipment. Broken rules become 400 through <see cref="ErrorHandling.ProblemDetailsExceptionHandler"/>.</summary>
    private static async Task<CreatedAtRoute<WorkRequestResponse>> CreateAsync(
        CreateWorkRequest body,
        IWorkRequestNumberGenerator numbers,
        IWorkRequestRepository repository,
        IAssetRepository assets,
        IUnitOfWork unitOfWork,
        TimeProvider clock,
        CancellationToken cancellationToken)
    {
        var now = clock.GetUtcNow();
        var request = await WorkRequest.CreateAsync(
            numbers,
            assets,
            body.Title,
            body.AssetTag,
            body.Description,
            body.Priority ?? Priority.Normal,
            body.ReportedBy,
            now,
            cancellationToken);

        repository.Add(request);
        await unitOfWork.SaveChangesAsync(cancellationToken);

        return TypedResults.CreatedAtRoute(
            await ToResponseAsync(request, assets, now, cancellationToken),
            GetByNumberRoute,
            new { number = request.Number.ToString() });
    }

    /// <summary>
    /// Corrects a request's details. 409 if it is done, closed or cancelled, or if someone else
    /// saved it after the version the client edited (see <see cref="ErrorHandling.ProblemDetailsExceptionHandler"/>).
    /// </summary>
    private static async Task<Results<Ok<WorkRequestResponse>, ValidationProblem, ProblemHttpResult>> UpdateAsync(
        string number,
        UpdateWorkRequest body,
        IWorkRequestRepository repository,
        IAssetRepository assets,
        IUnitOfWork unitOfWork,
        TimeProvider clock,
        CancellationToken cancellationToken)
    {
        if (body is not { Priority: { } priority, Version: { } version })
        {
            var missing = new Dictionary<string, string[]>();
            if (body.Priority is null) missing["priority"] = ["Choose a priority."];
            if (body.Version is null) missing["version"] = [ValidationMessages.VersionMissing];
            return TypedResults.ValidationProblem(missing);
        }

        if (await FindForUpdateAsync(repository, number, version, cancellationToken) is not { } request)
        {
            return RequestNotFound(number);
        }

        await request.UpdateDetailsAsync(assets, body.Title, body.AssetTag, body.Description, priority, cancellationToken);
        await unitOfWork.SaveChangesAsync(cancellationToken);

        return TypedResults.Ok(await ToResponseAsync(request, assets, clock.GetUtcNow(), cancellationToken));
    }

    /// <summary>
    /// Cancels a request with a reason; it keeps its data and stays in the history. A change of state,
    /// not a removal, so it is a POST action: there is no DELETE. 409 if it is no longer open or if
    /// someone else saved it after the version the client saw.
    /// </summary>
    private static async Task<Results<Ok<WorkRequestResponse>, ValidationProblem, ProblemHttpResult>> CancelAsync(
        string number,
        CancelWorkRequest body,
        IWorkRequestRepository repository,
        IAssetRepository assets,
        IUnitOfWork unitOfWork,
        TimeProvider clock,
        CancellationToken cancellationToken)
    {
        if (body.Version is not { } version)
        {
            return TypedResults.ValidationProblem(new Dictionary<string, string[]> { ["version"] = [ValidationMessages.VersionMissing] });
        }

        if (await FindForUpdateAsync(repository, number, version, cancellationToken) is not { } request)
        {
            return RequestNotFound(number);
        }

        var now = clock.GetUtcNow();
        request.Cancel(body.Reason, now);
        await unitOfWork.SaveChangesAsync(cancellationToken);

        return TypedResults.Ok(await ToResponseAsync(request, assets, now, cancellationToken));
    }

    /// <returns>The request to change, or null if the number is malformed or unknown.</returns>
    private static async Task<WorkRequest?> FindForUpdateAsync(
        IWorkRequestRepository repository, string number, byte[] version, CancellationToken cancellationToken) =>
        WorkRequestNumber.TryParse(number, out var parsed)
            ? await repository.FindForUpdateAsync(parsed, version, cancellationToken)
            : null;

    /// <summary>Builds the response for one request, looking up its equipment.</summary>
    private static async Task<WorkRequestResponse> ToResponseAsync(
        WorkRequest request, IAssetRepository assets, DateTimeOffset now, CancellationToken cancellationToken)
    {
        // The foreign key guarantees the equipment exists.
        var asset = await assets.FindByIdAsync(request.AssetId, cancellationToken)
            ?? throw new InvalidOperationException($"{request.Number} refers to equipment that doesn't exist.");
        return WorkRequestResponse.From(request, asset, now);
    }

    private static ProblemHttpResult RequestNotFound(string number) => TypedResults.Problem(
        statusCode: StatusCodes.Status404NotFound,
        title: "Request not found",
        detail: $"There is no work request {number}.");
}
