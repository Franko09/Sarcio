using Sarcio.Domain.Roles;

namespace Sarcio.Domain.Tests.Roles;

/// <summary>An in-memory register of roles holding the four starting roles of <see cref="TestRoles"/>.</summary>
internal sealed class FakeRoleRepository : IRoleRepository
{
    private readonly List<Role> roles = [TestRoles.Administrator, TestRoles.Supervisor, TestRoles.Technician, TestRoles.Operator];

    public Task<IReadOnlyList<Role>> GetAllAsync(CancellationToken cancellationToken = default) =>
        Task.FromResult<IReadOnlyList<Role>>(roles);

    public Task<Role?> FindByIdAsync(Guid id, CancellationToken cancellationToken = default) =>
        Task.FromResult(roles.SingleOrDefault(role => role.Id == id));

    public Task<Role> GetAdministratorAsync(CancellationToken cancellationToken = default) =>
        Task.FromResult(roles.Single(role => role.IsAdministrator));

    /// <summary>Versions aren't checked here; the database does that.</summary>
    public Task<Role?> FindForUpdateAsync(Guid id, byte[] expectedVersion, CancellationToken cancellationToken = default) =>
        FindByIdAsync(id, cancellationToken);

    /// <summary>Ignores case, like the database's collation.</summary>
    public Task<bool> NameExistsAsync(string name, Guid? excludingId = null, CancellationToken cancellationToken = default) =>
        Task.FromResult(roles.Any(role =>
            role.Id != excludingId && string.Equals(role.Name, name, StringComparison.OrdinalIgnoreCase)));

    public void Add(Role role) => roles.Add(role);

    public void Remove(Role role) => roles.Remove(role);
}
