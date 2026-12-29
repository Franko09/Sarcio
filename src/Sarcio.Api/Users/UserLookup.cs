using Microsoft.AspNetCore.Http.HttpResults;
using Sarcio.Domain.Users;

namespace Sarcio.Api.Users;

/// <summary>Finding a user by the id in a URL, shared by the user endpoints.</summary>
internal static class UserLookup
{
    /// <returns>The user to change, at the version the client saw, or null if the id is malformed or unknown.</returns>
    public static async Task<User?> FindForUpdateAsync(
        IUserRepository repository, string id, byte[] version, CancellationToken cancellationToken) =>
        Guid.TryParse(id, out var parsed)
            ? await repository.FindForUpdateAsync(parsed, version, cancellationToken)
            : null;

    /// <summary>404 for an id no user has; a malformed id can't match any, so it is "not found" too.</summary>
    public static ProblemHttpResult NotFound(string id) => TypedResults.Problem(
        statusCode: StatusCodes.Status404NotFound,
        title: "User not found",
        detail: $"There is no user {id}.");
}
