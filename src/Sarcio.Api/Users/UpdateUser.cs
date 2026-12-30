using System.Security.Claims;
using Microsoft.AspNetCore.Http.HttpResults;
using Sarcio.Api.Endpoints;
using Sarcio.Api.Roles;
using Sarcio.Domain.Common;
using Sarcio.Domain.Roles;
using Sarcio.Domain.Users;
using Sarcio.Domain.WorkRequests;
using Sarcio.Infrastructure.Accounts;

namespace Sarcio.Api.Users;

/// <summary>
/// PUT /api/users/{id}: corrects a user's details. 409 if someone else saved them after the version the
/// client edited (see <see cref="ErrorHandling.ProblemDetailsExceptionHandler"/>).
/// </summary>
public sealed class UpdateUser : IEndpoint
{
    public static void Map(IEndpointRouteBuilder group) =>
        group.MapPut("/{id}", HandleAsync).RequireVersion().RequirePermission(Permission.ManageUsers);

    private static async Task<Results<Ok<UserResponse>, ProblemHttpResult>> HandleAsync(
        string id,
        ClaimsPrincipal principal,
        Body body,
        IUserRepository repository,
        IRoleRepository roles,
        IWorkRequestRepository requests,
        IAccountService accounts,
        IUnitOfWork unitOfWork,
        CancellationToken cancellationToken)
    {
        if (await UserLookup.FindForUpdateAsync(repository, id, body.CheckedVersion(), cancellationToken) is not { } user)
        {
            return UserLookup.NotFound(id);
        }

        if (!await Grants.MayGiveAsync(principal, roles, [user.RoleId, body.RoleId], cancellationToken))
        {
            return Grants.Forbidden();
        }

        if (body.RoleId is { } roleId && roleId != user.RoleId)
        {
            await LastAdministrator.EnsureOthersRemainAsync(user, repository, roles, "given another role", cancellationToken);
        }

        await user.UpdateDetailsAsync(
            repository, roles, body.Name, body.RoleId, body.Email, body.Phone, body.Team, cancellationToken);
        await unitOfWork.SaveChangesAsync(cancellationToken);

        return TypedResults.Ok(await UserResponse.FromAsync(user, roles, requests, accounts, cancellationToken));
    }

    /// <summary>The new details, and the version they were edited from.</summary>
    public sealed record Body(
        string? Name, Guid? RoleId, string? Email, string? Phone, string? Team, byte[]? Version) : IVersionedBody;
}
