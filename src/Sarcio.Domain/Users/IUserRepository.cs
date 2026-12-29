namespace Sarcio.Domain.Users;

/// <summary>Where users are kept. Infrastructure provides the implementation.</summary>
public interface IUserRepository
{
    Task<IReadOnlyList<User>> GetAllAsync(CancellationToken cancellationToken = default);

    /// <returns>The user with this id, or <see langword="null"/> if there is none.</returns>
    Task<User?> FindByIdAsync(Guid id, CancellationToken cancellationToken = default);

    /// <summary>Whether a user already has this email, ignoring letter case.</summary>
    Task<bool> EmailExistsAsync(string email, CancellationToken cancellationToken = default);

    /// <summary>Adds a new user; it is saved with the unit of work.</summary>
    void Add(User user);
}
