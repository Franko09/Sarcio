using Microsoft.AspNetCore.Http.HttpResults;

namespace Sarcio.Api.Users;

/// <summary>Finding a user by the id in a URL, shared by the user endpoints.</summary>
internal static class UserLookup
{
    /// <summary>404 for an id no user has; a malformed id can't match any, so it is "not found" too.</summary>
    public static ProblemHttpResult NotFound(string id) => TypedResults.Problem(
        statusCode: StatusCodes.Status404NotFound,
        title: "User not found",
        detail: $"There is no user {id}.");
}
