namespace Sarcio.Domain.Users;

/// <summary>Where users are kept. Infrastructure provides the implementation.</summary>
public interface IUserRepository
{
    Task<IReadOnlyList<User>> GetAllAsync(CancellationToken cancellationToken = default);
}
