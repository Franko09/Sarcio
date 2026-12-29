using Sarcio.Domain.Users;

namespace Sarcio.Api.WorkRequests;

/// <summary>A person on a request, as the front end shows them: their id, for a link, and name.</summary>
public sealed record RequestUser(Guid Id, string Name)
{
    public static RequestUser From(User user) => new(user.Id, user.Name);
}
