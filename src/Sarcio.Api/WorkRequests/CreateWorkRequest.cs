using Microsoft.AspNetCore.Http.HttpResults;
using Sarcio.Api.Endpoints;
using Sarcio.Domain.Assets;
using Sarcio.Domain.Common;
using Sarcio.Domain.WorkRequests;

namespace Sarcio.Api.WorkRequests;

/// <summary>
/// POST /api/requests: creates a request for broken equipment. Broken rules become 400 through
/// <see cref="ErrorHandling.ProblemDetailsExceptionHandler"/>.
/// </summary>
public sealed class CreateWorkRequest : IEndpoint
{
    public static void Map(IEndpointRouteBuilder group) => group.MapPost("/", HandleAsync);

    private static async Task<CreatedAtRoute<WorkRequestResponse>> HandleAsync(
        Body body,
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
            await WorkRequestResponse.FromAsync(request, assets, now, cancellationToken),
            GetWorkRequest.RouteName,
            new { number = request.Number.ToString() });
    }

    /// <summary>The new request. Text is nullable so a missing field is reported by the domain rules.</summary>
    public sealed record Body(
        string? Title,
        string? AssetTag,
        string? Description,
        Priority? Priority,
        string? ReportedBy);
}
