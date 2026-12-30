namespace Sarcio.Domain.Users;

/// <summary>Where users are kept. Infrastructure provides the implementation.</summary>
public interface IUserRepository
{
    Task<IReadOnlyList<User>> GetAllAsync(CancellationToken cancellationToken = default);

    /// <returns>The user with this id, or <see langword="null"/> if there is none.</returns>
    Task<User?> FindByIdAsync(Guid id, CancellationToken cancellationToken = default);

    /// <returns>The user with this email, ignoring letter case, or <see langword="null"/> if there is none.</returns>
    Task<User?> FindByEmailAsync(string email, CancellationToken cancellationToken = default);

    /// <returns>The user to change, tracked, with <paramref name="expectedVersion"/> as the version to save over; or null if there is none.</returns>
    Task<User?> FindForUpdateAsync(Guid id, byte[] expectedVersion, CancellationToken cancellationToken = default);

    /// <summary>Whether a user, other than <paramref name="excludingId"/>, already has this email, ignoring letter case.</summary>
    Task<bool> EmailExistsAsync(string email, Guid? excludingId = null, CancellationToken cancellationToken = default);

    /// <summary>How many users, active or not, have each role; roles nobody has are left out.</summary>
    Task<IReadOnlyDictionary<Guid, int>> CountByRoleAsync(CancellationToken cancellationToken = default);

    /// <summary>How many users, active or not, have this role.</summary>
    Task<int> CountWithRoleAsync(Guid roleId, CancellationToken cancellationToken = default);

    /// <summary>How many users with this role can sign in (active, access set up), leaving out <paramref name="excludingId"/>.</summary>
    Task<int> CountWhoCanSignInWithRoleAsync(Guid roleId, Guid excludingId, CancellationToken cancellationToken = default);

    /// <summary>Adds a new user; it is saved with the unit of work.</summary>
    void Add(User user);

    /// <summary>Deletes a user loaded with <see cref="FindForUpdateAsync"/>. They go when the unit of work saves.</summary>
    void Remove(User user);
}
