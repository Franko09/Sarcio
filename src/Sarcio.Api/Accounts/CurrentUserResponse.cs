using Sarcio.Domain.Users;

namespace Sarcio.Api.Accounts;

/// <summary>Who is signed in, for the top bar and the defaults of new forms.</summary>
public sealed record CurrentUserResponse(Guid Id, string Name, UserRole Role, string? Email)
{
    public static CurrentUserResponse From(User user) => new(user.Id, user.Name, user.Role, user.Email);
}
