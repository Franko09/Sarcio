using Sarcio.Domain.Tests.Roles;
using Sarcio.Domain.Users;

namespace Sarcio.Domain.Tests.Users;

/// <summary>An in-memory register of users that counts how often an email was looked up.</summary>
internal sealed class FakeUserRepository(params string[] existingEmails) : IUserRepository
{
    private readonly List<User> users = [.. existingEmails.Select(email => new User("Existing", TestRoles.Operator.Id, email, null, null))];

    public int EmailLookups { get; private set; }

    public Task<IReadOnlyList<User>> GetAllAsync(CancellationToken cancellationToken = default) =>
        Task.FromResult<IReadOnlyList<User>>(users);

    public Task<User?> FindByIdAsync(Guid id, CancellationToken cancellationToken = default) =>
        Task.FromResult(users.SingleOrDefault(user => user.Id == id));

    public Task<User?> FindByEmailAsync(string email, CancellationToken cancellationToken = default) =>
        Task.FromResult(users.SingleOrDefault(user => string.Equals(user.Email, email, StringComparison.OrdinalIgnoreCase)));

    /// <summary>The user with this email, for a test to arrange or check.</summary>
    public User Get(string email) => users.Single(user => user.Email == email);

    /// <summary>Versions aren't checked here; the database does that.</summary>
    public Task<User?> FindForUpdateAsync(Guid id, byte[] expectedVersion, CancellationToken cancellationToken = default) =>
        FindByIdAsync(id, cancellationToken);

    /// <summary>Ignores case, like the database's collation.</summary>
    public Task<bool> EmailExistsAsync(string email, Guid? excludingId = null, CancellationToken cancellationToken = default)
    {
        EmailLookups++;
        return Task.FromResult(users.Any(user =>
            user.Id != excludingId && string.Equals(user.Email, email, StringComparison.OrdinalIgnoreCase)));
    }

    public Task<IReadOnlyDictionary<Guid, int>> CountByRoleAsync(CancellationToken cancellationToken = default) =>
        Task.FromResult<IReadOnlyDictionary<Guid, int>>(
            users.GroupBy(user => user.RoleId).ToDictionary(group => group.Key, group => group.Count()));

    public Task<int> CountWithRoleAsync(Guid roleId, CancellationToken cancellationToken = default) =>
        Task.FromResult(users.Count(user => user.RoleId == roleId));

    public Task<int> CountWhoCanSignInWithRoleAsync(Guid roleId, Guid excludingId, CancellationToken cancellationToken = default) =>
        Task.FromResult(users.Count(user => user.RoleId == roleId && user.Id != excludingId && user.CanSignIn));

    public void Add(User user) => users.Add(user);

    public void Remove(User user) => users.Remove(user);
}
