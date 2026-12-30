using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Sarcio.Domain.Roles;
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
    IRoleRepository roles,
    IAccountService accounts,
    IOptions<AccountOptions> options,
    TimeProvider clock,
    ILogger<FirstAdministrator> logger)
{
    public async Task EnsureAsync(CancellationToken cancellationToken = default)
    {
        var administratorRole = await roles.GetAdministratorAsync(cancellationToken);
        if (await db.Users.AnyAsync(
                user => user.RoleId == administratorRole.Id && user.DeactivatedAt == null && user.AccessSetUpAt != null,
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
            administrator = new User(name, administratorRole.Id, email, phone: null, team: null);
            users.Add(administrator);
        }
        else
        {
            if (administrator.Status == UserStatus.Deactivated)
            {
                administrator.Reactivate();
            }

            await administrator.UpdateDetailsAsync(
                users, roles, administrator.Name, administratorRole.Id, administrator.Email, administrator.Phone,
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
