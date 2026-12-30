using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Sarcio.Domain.Users;
using Sarcio.Infrastructure.Persistence;

namespace Sarcio.Infrastructure.Accounts;

/// <summary>
/// Makes sure someone can manage access: when no administrator can sign in, the configured first
/// administrator is created (or made one), given access, and their setup link is written to the log.
/// Runs at every start, so restarting is also how to get back in after locking every administrator out.
/// </summary>
internal sealed class FirstAdministrator(
    SarcioDbContext db,
    IUserRepository users,
    IAccountService accounts,
    IOptions<AccountOptions> options,
    TimeProvider clock,
    ILogger<FirstAdministrator> logger)
{
    public async Task EnsureAsync(CancellationToken cancellationToken = default)
    {
        if (await db.Users.AnyAsync(
                user => user.Role == UserRole.Administrator && user.DeactivatedAt == null && user.AccessSetUpAt != null,
                cancellationToken))
        {
            return;
        }

        if (options.Value.FirstAdministrator is not { Name: { } name, Email: { } email })
        {
            logger.LogWarning(
                "No administrator can sign in. Set {Section}:FirstAdministrator:Name and :Email, then restart, to get a setup link.",
                AccountOptions.SectionName);
            return;
        }

        var administrator = await db.Users.SingleOrDefaultAsync(user => user.Email == email, cancellationToken);
        if (administrator is null)
        {
            administrator = new User(name, UserRole.Administrator, email, phone: null, team: null);
            users.Add(administrator);
        }
        else
        {
            if (administrator.Status == UserStatus.Deactivated)
            {
                administrator.Reactivate();
            }

            await administrator.UpdateDetailsAsync(
                users, administrator.Name, UserRole.Administrator, administrator.Email, administrator.Phone,
                administrator.Team, cancellationToken);
        }

        administrator.GiveAccess(clock.GetUtcNow());
        await db.SaveChangesAsync(cancellationToken);

        var token = await accounts.CreateSetupTokenAsync(administrator.Id);
        logger.LogWarning(
            "No administrator can sign in yet. {Name} can choose their password with this link, valid for {Hours} hours: {Link}",
            administrator.Name,
            SetupLinks.Lifetime.TotalHours,
            $"{options.Value.AppUrl?.TrimEnd('/')}{SetupLinks.PathFor(administrator.Id, token)}");
    }
}
