using Microsoft.AspNetCore.Http.HttpResults;
using Sarcio.Api.Endpoints;
using Sarcio.Domain.Users;

namespace Sarcio.Api.Users;

/// <summary>GET /api/users: every user, active and deactivated, by name.</summary>
public sealed class GetUsers : IEndpoint
{
    public static void Map(IEndpointRouteBuilder group) => group.MapGet("/", HandleAsync);

    private static async Task<Ok<IEnumerable<UserResponse>>> HandleAsync(
        IUserRepository repository,
        CancellationToken cancellationToken)
    {
        var users = await repository.GetAllAsync(cancellationToken);
        return TypedResults.Ok(users.Select(UserResponse.From));
    }
}
