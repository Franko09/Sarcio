using Microsoft.AspNetCore.Http.HttpResults;
using Sarcio.Api.Endpoints;
using Sarcio.Domain.Assets;
using Sarcio.Domain.Roles;
using Sarcio.Domain.Users;
using Sarcio.Domain.WorkRequests;

namespace Sarcio.Api.WorkRequests;

/// <summary>GET /api/requests/{number}: one request, by its number in any letter case, e.g. WR-1042.</summary>
public sealed class GetWorkRequest : IEndpoint
{
    /// <summary>The route's name, for links to a request, e.g. after creating it.</summary>
    public const string RouteName = "GetWorkRequest";

    public static void Map(IEndpointRouteBuilder group) =>
        group.MapGet("/{number}", HandleAsync).WithName(RouteName).RequirePermission(Permission.ViewRequests);

    private static async Task<Results<Ok<WorkRequestResponse>, ProblemHttpResult>> HandleAsync(
        string number,
        IWorkRequestRepository repository,
        IAssetRepository assets,
        IUserRepository users,
        TimeProvider clock,
        CancellationToken cancellationToken)
    {
        if (WorkRequestNumber.TryParse(number, out var parsed)
            && await repository.FindByNumberAsync(parsed, cancellationToken) is { } request)
        {
            return TypedResults.Ok(await WorkRequestResponse.FromAsync(request, assets, users, clock.GetUtcNow(), cancellationToken));
        }

        return WorkRequestLookup.NotFound(number);
    }
}
