using System.Security.Claims;
using Microsoft.AspNetCore.Http.HttpResults;
using Sarcio.Api.Endpoints;
using Sarcio.Domain.Common;
using Sarcio.Domain.Users;
using Sarcio.Domain.WorkRequests;

namespace Sarcio.Api.Users;

/// <summary>
/// PUT /api/users/{id}: corrects a user's details. 409 if someone else saved them after the version the
/// client edited (see <see cref="ErrorHandling.ProblemDetailsExceptionHandler"/>).
/// </summary>
public sealed class UpdateUser : IEndpoint
{
    public static void Map(IEndpointRouteBuilder group) => group.MapPut("/{id}", HandleAsync).RequireVersion();

    private static async Task<Results<Ok<UserResponse>, ProblemHttpResult>> HandleAsync(
        string id,
        ClaimsPrincipal principal,
        Body body,
        IUserRepository repository,
        IWorkRequestRepository requests,
        IUnitOfWork unitOfWork,
        CancellationToken cancellationToken)
    {
        if (await UserLookup.FindForUpdateAsync(repository, id, body.CheckedVersion(), cancellationToken) is not { } user)
        {
            return UserLookup.NotFound(id);
        }

        if (!Administrators.MayChange(principal, user.Role, body.Role))
        {
            return Administrators.Forbidden();
        }

        await user.UpdateDetailsAsync(
            repository, body.Name, body.Role, body.Email, body.Phone, body.Team, cancellationToken);
        await unitOfWork.SaveChangesAsync(cancellationToken);

        return TypedResults.Ok(await UserResponse.FromAsync(user, requests, cancellationToken));
    }

    /// <summary>The new details, and the version they were edited from.</summary>
    public sealed record Body(
        string? Name, UserRole? Role, string? Email, string? Phone, string? Team, byte[]? Version) : IVersionedBody;
}
