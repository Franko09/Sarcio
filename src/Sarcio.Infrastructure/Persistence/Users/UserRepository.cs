using Microsoft.EntityFrameworkCore;
using Sarcio.Domain.Users;

namespace Sarcio.Infrastructure.Persistence.Users;

internal sealed class UserRepository(SarcioDbContext db) : IUserRepository
{
    public async Task<IReadOnlyList<User>> GetAllAsync(CancellationToken cancellationToken = default) =>
        await db.Users.AsNoTracking().OrderBy(u => u.Name).ToListAsync(cancellationToken);

    public Task<User?> FindByIdAsync(Guid id, CancellationToken cancellationToken = default) =>
        db.Users.AsNoTracking().SingleOrDefaultAsync(u => u.Id == id, cancellationToken);

    public async Task<User?> FindForUpdateAsync(Guid id, byte[] expectedVersion, CancellationToken cancellationToken = default)
    {
        var user = await db.Users.SingleOrDefaultAsync(u => u.Id == id, cancellationToken);
        if (user is not null)
        {
            // EF updates "WHERE Version = <original>", so using the caller's version refuses a save over
            // changes they never saw.
            db.Entry(user).Property(u => u.Version).OriginalValue = expectedVersion;
        }

        return user;
    }

    /// <remarks>Compared in SQL, whose default collation ignores case, like the unique index.</remarks>
    public Task<bool> EmailExistsAsync(string email, Guid? excludingId = null, CancellationToken cancellationToken = default) =>
        db.Users.AnyAsync(u => u.Email == email && u.Id != excludingId, cancellationToken);

    public void Add(User user) => db.Users.Add(user);
}
