using Microsoft.AspNetCore.Http.HttpResults;
using Sarcio.Api.Endpoints;
using Sarcio.Domain.Users;
using Sarcio.Domain.WorkRequests;

namespace Sarcio.Api.Users;

/// <summary>GET /api/users: every user, active and deactivated, by name, with how many requests they reported and are assigned.</summary>
public sealed class GetUsers : IEndpoint
{
    public static void Map(IEndpointRouteBuilder group) => group.MapGet("/", HandleAsync);

    private static async Task<Ok<IEnumerable<UserResponse>>> HandleAsync(
        IUserRepository repository,
        IWorkRequestRepository requests,
        CancellationToken cancellationToken)
    {
        var users = await repository.GetAllAsync(cancellationToken);
        var reported = await requests.CountByReporterAsync(cancellationToken);
        var assigned = await requests.CountByTechnicianAsync(cancellationToken);
        return TypedResults.Ok(users.Select(user => UserResponse.From(
            user,
            reported.GetValueOrDefault(user.Id, RequestCounts.None),
            assigned.GetValueOrDefault(user.Id, RequestCounts.None))));
    }
}
