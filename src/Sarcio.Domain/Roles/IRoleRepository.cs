namespace Sarcio.Domain.Roles;

/// <summary>Where roles are kept. Infrastructure provides the implementation.</summary>
public interface IRoleRepository
{
    Task<IReadOnlyList<Role>> GetAllAsync(CancellationToken cancellationToken = default);

    /// <returns>The role with this id, or <see langword="null"/> if there is none.</returns>
    Task<Role?> FindByIdAsync(Guid id, CancellationToken cancellationToken = default);

    /// <returns>The built-in Administrator role.</returns>
    Task<Role> GetAdministratorAsync(CancellationToken cancellationToken = default);

    /// <returns>The role to change, tracked, with <paramref name="expectedVersion"/> as the version to save over; or null if there is none.</returns>
    Task<Role?> FindForUpdateAsync(Guid id, byte[] expectedVersion, CancellationToken cancellationToken = default);

    /// <summary>Whether a role, other than <paramref name="excludingId"/>, already has this name, ignoring letter case.</summary>
    Task<bool> NameExistsAsync(string name, Guid? excludingId = null, CancellationToken cancellationToken = default);

    /// <summary>Adds a new role; it is saved with the unit of work.</summary>
    void Add(Role role);

    /// <summary>Deletes a role loaded with <see cref="FindForUpdateAsync"/>. It goes when the unit of work saves.</summary>
    void Remove(Role role);
}
