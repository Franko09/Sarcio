using Microsoft.AspNetCore.Identity;

namespace Sarcio.Infrastructure.Persistence.Accounts;

/// <summary>
/// What a user signs in with: their password hash, failed tries and lockout, kept apart from the
/// <see cref="Domain.Users.User"/> it belongs to, with the same id. The user's email is the sign-in
/// name, so it is stored once, on the user; the account's user name is the id.
/// </summary>
internal sealed class Account : IdentityUser<Guid>;
