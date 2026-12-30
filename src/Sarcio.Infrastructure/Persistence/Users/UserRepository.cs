using Microsoft.EntityFrameworkCore;
using Sarcio.Domain.Users;

namespace Sarcio.Infrastructure.Persistence.Users;

internal sealed class UserRepository(SarcioDbContext db) : IUserRepository
{
    public async Task<IReadOnlyList<User>> GetAllAsync(CancellationToken cancellationToken = default) =>
        await db.Users.AsNoTracking().OrderBy(u => u.Name).ToListAsync(cancellationToken);

    public Task<User?> FindByIdAsync(Guid id, CancellationToken cancellationToken = default) =>
        db.Users.AsNoTracking().SingleOrDefaultAsync(u => u.Id == id, cancellationToken);

    /// <remarks>Compared in SQL, whose default collation ignores case, like the unique index.</remarks>
    public Task<User?> FindByEmailAsync(string email, CancellationToken cancellationToken = default) =>
        db.Users.AsNoTracking().SingleOrDefaultAsync(u => u.Email == email, cancellationToken);

    public async Task<User?> FindForUpdateAsync(Guid id, byte[] expectedVersion, CancellationToken cancellationToken = default)
    {
        var user = await db.Users.SingleOrDefaultAsync(u => u.Id == id, cancellationToken);
        if (user is not null)
        {
            ExpectedVersion.Hold(db, user, u => u.Version, expectedVersion);
        }

        return user;
    }

    /// <remarks>Compared in SQL, whose default collation ignores case, like the unique index.</remarks>
    public Task<bool> EmailExistsAsync(string email, Guid? excludingId = null, CancellationToken cancellationToken = default) =>
        db.Users.AnyAsync(u => u.Email == email && u.Id != excludingId, cancellationToken);

    public async Task<IReadOnlyDictionary<Guid, int>> CountByRoleAsync(CancellationToken cancellationToken = default) =>
        await db.Users.GroupBy(u => u.RoleId).Select(g => new { g.Key, Count = g.Count() })
            .ToDictionaryAsync(g => g.Key, g => g.Count, cancellationToken);

    public Task<int> CountWithRoleAsync(Guid roleId, CancellationToken cancellationToken = default) =>
        db.Users.CountAsync(u => u.RoleId == roleId, cancellationToken);

    /// <remarks>Mirrors <see cref="User.CanSignIn"/>: active, with access given and set up.</remarks>
    public Task<int> CountWhoCanSignInWithRoleAsync(Guid roleId, Guid excludingId, CancellationToken cancellationToken = default) =>
        db.Users.CountAsync(
            u => u.RoleId == roleId && u.Id != excludingId && u.DeactivatedAt == null && u.AccessGivenAt != null && u.AccessSetUpAt != null,
            cancellationToken);

    public void Add(User user) => db.Users.Add(user);

    public void Remove(User user) => db.Users.Remove(user);
}
