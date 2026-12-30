using Microsoft.EntityFrameworkCore;
using Sarcio.Domain.Settings;

namespace Sarcio.Infrastructure.Persistence.Settings;

/// <remarks>The record comes from the AddSignInSettings migration, so it is always there.</remarks>
internal sealed class SignInSettingsRepository(SarcioDbContext db) : ISignInSettingsRepository
{
    public Task<SignInSettings> GetAsync(CancellationToken cancellationToken = default) =>
        db.SignInSettings.AsNoTracking().SingleAsync(cancellationToken);

    public async Task<SignInSettings> GetForUpdateAsync(byte[]? expectedVersion, CancellationToken cancellationToken = default)
    {
        var settings = await db.SignInSettings.SingleAsync(cancellationToken);
        if (expectedVersion is not null)
        {
            ExpectedVersion.Hold(db, settings, s => s.Version, expectedVersion);
        }

        return settings;
    }
}
