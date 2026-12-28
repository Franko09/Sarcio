using Microsoft.AspNetCore.Http.HttpResults;
using Sarcio.Domain.WorkRequests;

namespace Sarcio.Api.WorkRequests;

/// <summary>Finding a request by the number in a URL, shared by the request endpoints.</summary>
internal static class WorkRequestLookup
{
    /// <returns>The request to change, at the version the client saw, or null if the number is malformed or unknown.</returns>
    public static async Task<WorkRequest?> FindForUpdateAsync(
        IWorkRequestRepository repository, string number, byte[] version, CancellationToken cancellationToken) =>
        WorkRequestNumber.TryParse(number, out var parsed)
            ? await repository.FindForUpdateAsync(parsed, version, cancellationToken)
            : null;

    /// <summary>404 for a number no request has; a malformed number can't match any, so it is "not found" too.</summary>
    public static ProblemHttpResult NotFound(string number) => TypedResults.Problem(
        statusCode: StatusCodes.Status404NotFound,
        title: "Request not found",
        detail: $"There is no work request {number}.");
}
