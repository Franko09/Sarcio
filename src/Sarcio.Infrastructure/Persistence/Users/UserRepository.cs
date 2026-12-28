using Microsoft.EntityFrameworkCore;
using Sarcio.Domain.Users;

namespace Sarcio.Infrastructure.Persistence.Users;

internal sealed class UserRepository(SarcioDbContext db) : IUserRepository
{
    public async Task<IReadOnlyList<User>> GetAllAsync(CancellationToken cancellationToken = default) =>
        await db.Users.AsNoTracking().OrderBy(u => u.Name).ToListAsync(cancellationToken);

    public Task<User?> FindByIdAsync(Guid id, CancellationToken cancellationToken = default) =>
        db.Users.AsNoTracking().SingleOrDefaultAsync(u => u.Id == id, cancellationToken);
}
