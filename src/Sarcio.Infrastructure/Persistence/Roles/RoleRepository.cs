using Microsoft.EntityFrameworkCore;
using Sarcio.Domain.Roles;

namespace Sarcio.Infrastructure.Persistence.Roles;

internal sealed class RoleRepository(SarcioDbContext db) : IRoleRepository
{
    public async Task<IReadOnlyList<Role>> GetAllAsync(CancellationToken cancellationToken = default) =>
        await db.Roles.AsNoTracking().OrderBy(r => r.Name).ToListAsync(cancellationToken);

    public Task<Role?> FindByIdAsync(Guid id, CancellationToken cancellationToken = default) =>
        db.Roles.AsNoTracking().SingleOrDefaultAsync(r => r.Id == id, cancellationToken);

    /// <exception cref="InvalidOperationException">The database has no Administrator role: its migration wasn't applied.</exception>
    public Task<Role> GetAdministratorAsync(CancellationToken cancellationToken = default) =>
        db.Roles.AsNoTracking().SingleAsync(r => r.IsAdministrator, cancellationToken);

    public async Task<Role?> FindForUpdateAsync(Guid id, byte[] expectedVersion, CancellationToken cancellationToken = default)
    {
        var role = await db.Roles.SingleOrDefaultAsync(r => r.Id == id, cancellationToken);
        if (role is not null)
        {
            ExpectedVersion.Hold(db, role, r => r.Version, expectedVersion);
        }

        return role;
    }

    /// <remarks>Compared in SQL, whose default collation ignores case, like the unique index.</remarks>
    public Task<bool> NameExistsAsync(string name, Guid? excludingId = null, CancellationToken cancellationToken = default) =>
        db.Roles.AnyAsync(r => r.Name == name && r.Id != excludingId, cancellationToken);

    public void Add(Role role) => db.Roles.Add(role);

    public void Remove(Role role) => db.Roles.Remove(role);
}
