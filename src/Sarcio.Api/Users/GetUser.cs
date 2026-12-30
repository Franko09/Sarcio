using Microsoft.AspNetCore.Http.HttpResults;
using Sarcio.Api.Endpoints;
using Sarcio.Domain.Roles;
using Sarcio.Domain.Users;
using Sarcio.Domain.WorkRequests;
using Sarcio.Infrastructure.Accounts;

namespace Sarcio.Api.Users;

/// <summary>GET /api/users/{id}: one user, by id.</summary>
public sealed class GetUser : IEndpoint
{
    /// <summary>The route's name, for links to a user, e.g. after adding one.</summary>
    public const string RouteName = "GetUser";

    public static void Map(IEndpointRouteBuilder group) =>
        group.MapGet("/{id}", HandleAsync).WithName(RouteName).RequirePermission(Permission.ViewUsers);

    private static async Task<Results<Ok<UserResponse>, ProblemHttpResult>> HandleAsync(
        string id,
        IUserRepository repository,
        IRoleRepository roles,
        IWorkRequestRepository requests,
        IAccountService accounts,
        CancellationToken cancellationToken)
    {
        // The id is read as text, not a typed route value, so a malformed one is a 404 like an unknown one.
        if (Guid.TryParse(id, out var parsed) && await repository.FindByIdAsync(parsed, cancellationToken) is { } user)
        {
            return TypedResults.Ok(await UserResponse.FromAsync(user, roles, requests, accounts, cancellationToken));
        }

        return UserLookup.NotFound(id);
    }
}
