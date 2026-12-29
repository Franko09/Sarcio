using Sarcio.Domain.Users;

namespace Sarcio.Domain.Tests.Users;

/// <summary>An in-memory register of users that counts how often an email was looked up.</summary>
internal sealed class FakeUserRepository(params string[] existingEmails) : IUserRepository
{
    private readonly List<User> users = [.. existingEmails.Select(email => new User("Existing", UserRole.Operator, email, null, null))];

    public int EmailLookups { get; private set; }

    public Task<IReadOnlyList<User>> GetAllAsync(CancellationToken cancellationToken = default) =>
        Task.FromResult<IReadOnlyList<User>>(users);

    public Task<User?> FindByIdAsync(Guid id, CancellationToken cancellationToken = default) =>
        Task.FromResult(users.SingleOrDefault(user => user.Id == id));

    /// <summary>Ignores case, like the database's collation.</summary>
    public Task<bool> EmailExistsAsync(string email, CancellationToken cancellationToken = default)
    {
        EmailLookups++;
        return Task.FromResult(users.Any(user => string.Equals(user.Email, email, StringComparison.OrdinalIgnoreCase)));
    }

    public void Add(User user) => users.Add(user);
}
