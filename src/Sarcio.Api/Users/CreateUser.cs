using System.Security.Claims;
using Microsoft.AspNetCore.Http.HttpResults;
using Sarcio.Api.Endpoints;
using Sarcio.Api.Roles;
using Sarcio.Domain.Common;
using Sarcio.Domain.Roles;
using Sarcio.Domain.Users;
using Sarcio.Domain.WorkRequests;

namespace Sarcio.Api.Users;

/// <summary>
/// POST /api/users: creates a user. Broken rules, including an email already used, become 400 through
/// <see cref="ErrorHandling.ProblemDetailsExceptionHandler"/>; the same email saved by someone else
/// meanwhile becomes a 409.
/// </summary>
public sealed class CreateUser : IEndpoint
{
    public static void Map(IEndpointRouteBuilder group) =>
        group.MapPost("/", HandleAsync).RequirePermission(Permission.ManageUsers);

    private static async Task<Results<CreatedAtRoute<UserResponse>, ProblemHttpResult>> HandleAsync(
        Body body,
        ClaimsPrincipal principal,
        IUserRepository repository,
        IRoleRepository roles,
        IUnitOfWork unitOfWork,
        CancellationToken cancellationToken)
    {
        if (!await Grants.MayGiveAsync(principal, roles, [body.RoleId], cancellationToken))
        {
            return Grants.Forbidden();
        }

        var user = await User.CreateAsync(
            repository, roles, body.Name, body.RoleId, body.Email, body.Phone, body.Team, cancellationToken);

        repository.Add(user);
        await unitOfWork.SaveChangesAsync(cancellationToken);

        var response = UserResponse.From(
            user, await RoleLookup.GetForAsync(roles, user, cancellationToken), RequestCounts.None, RequestCounts.None, hasMfa: false);
        return TypedResults.CreatedAtRoute(response, GetUser.RouteName, new { id = user.Id });
    }

    /// <summary>The new user. Values are nullable so a missing field is reported by the domain rules.</summary>
    public sealed record Body(string? Name, Guid? RoleId, string? Email, string? Phone, string? Team);
}
