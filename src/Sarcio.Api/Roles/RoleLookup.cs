using Microsoft.AspNetCore.Http.HttpResults;
using Sarcio.Domain.Roles;
using Sarcio.Domain.Users;

namespace Sarcio.Api.Roles;

/// <summary>Finding a role by the id in a URL, or a user's role, shared by the role and user endpoints.</summary>
internal static class RoleLookup
{
    /// <returns>The role to change, at the version the client saw, or null if the id is malformed or unknown.</returns>
    public static async Task<Role?> FindForUpdateAsync(
        IRoleRepository repository, string id, byte[] version, CancellationToken cancellationToken) =>
        Guid.TryParse(id, out var parsed)
            ? await repository.FindForUpdateAsync(parsed, version, cancellationToken)
            : null;

    /// <returns>The user's role, which always exists: a role people have can't be deleted.</returns>
    public static async Task<Role> GetForAsync(IRoleRepository repository, User user, CancellationToken cancellationToken) =>
        await repository.FindByIdAsync(user.RoleId, cancellationToken)
        ?? throw new InvalidOperationException($"User {user.Id} has role {user.RoleId}, which doesn't exist.");

    /// <summary>404 for an id no role has; a malformed id can't match any, so it is "not found" too.</summary>
    public static ProblemHttpResult NotFound(string id) => TypedResults.Problem(
        statusCode: StatusCodes.Status404NotFound,
        title: "Role not found",
        detail: $"There is no role {id}.");
}
