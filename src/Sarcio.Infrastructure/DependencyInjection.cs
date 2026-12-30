using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Sarcio.Domain.Assets;
using Sarcio.Domain.Common;
using Sarcio.Domain.Roles;
using Sarcio.Domain.Users;
using Sarcio.Domain.WorkRequests;
using Sarcio.Infrastructure.Accounts;
using Sarcio.Infrastructure.Persistence;
using Sarcio.Infrastructure.Persistence.Accounts;
using Sarcio.Infrastructure.Persistence.Assets;
using Sarcio.Infrastructure.Persistence.Roles;
using Sarcio.Infrastructure.Persistence.Users;
using Sarcio.Infrastructure.Persistence.WorkRequests;

namespace Sarcio.Infrastructure;

public static class DependencyInjection
{
    /// <summary>The name of the connection string in configuration (ConnectionStrings:Sarcio).</summary>
    public const string ConnectionStringName = "Sarcio";

    /// <summary>The name of the session cookie.</summary>
    public const string SessionCookieName = "Sarcio.Session";

    /// <summary>Registers the database and the repositories. The only place that knows about EF Core and SQL Server.</summary>
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString(ConnectionStringName)
            ?? throw new InvalidOperationException(
                $"The connection string '{ConnectionStringName}' is missing. Set ConnectionStrings:{ConnectionStringName} " +
                "in appsettings, user secrets or an environment variable.");

        services.AddDbContext<SarcioDbContext>(options => options.UseSqlServer(connectionString));
        services.AddScoped<IUnitOfWork>(provider => provider.GetRequiredService<SarcioDbContext>());
        services.AddScoped<IWorkRequestRepository, WorkRequestRepository>();
        services.AddScoped<IWorkRequestNumberGenerator, WorkRequestNumberGenerator>();
        services.AddScoped<IAssetRepository, AssetRepository>();
        services.AddScoped<IUserRepository, UserRepository>();
        services.AddScoped<IRoleRepository, RoleRepository>();
        services.AddScoped<DatabaseInitializer>();

        return services.AddAccounts(configuration);
    }

    /// <summary>Applies migrations and adds sample data. Call in Development only.</summary>
    public static async Task InitializeDatabaseAsync(this IServiceProvider services, CancellationToken cancellationToken = default)
    {
        await using var scope = services.CreateAsyncScope();
        await scope.ServiceProvider.GetRequiredService<DatabaseInitializer>().InitializeAsync(cancellationToken);
    }

    /// <summary>Gives the configured first administrator a setup link when no administrator can sign in. Call at every start.</summary>
    public static async Task EnsureFirstAdministratorAsync(this IServiceProvider services, CancellationToken cancellationToken = default)
    {
        await using var scope = services.CreateAsyncScope();
        await scope.ServiceProvider.GetRequiredService<FirstAdministrator>().EnsureAsync(cancellationToken);
    }

    /// <summary>
    /// Sign-in with ASP.NET Core Identity: accounts stored next to the users, and a secure, HTTP-only session
    /// cookie checked against the user on every request (<see cref="SessionClaims"/>). The API answers 401 and
    /// 403 itself instead of redirecting to a sign-in page.
    /// </summary>
    private static IServiceCollection AddAccounts(this IServiceCollection services, IConfiguration configuration)
    {
        services.Configure<AccountOptions>(configuration.GetSection(AccountOptions.SectionName));

        services.AddAuthentication(IdentityConstants.ApplicationScheme).AddIdentityCookies();
        services.AddIdentityCore<Account>(options =>
            {
                options.Password.RequiredLength = SignInRules.PasswordMinLength;
                options.Password.RequiredUniqueChars = 1;
                options.Password.RequireDigit = false;
                options.Password.RequireLowercase = false;
                options.Password.RequireUppercase = false;
                options.Password.RequireNonAlphanumeric = false;
                options.Lockout.AllowedForNewUsers = true;
                options.Lockout.MaxFailedAccessAttempts = SignInRules.MaxFailedTries;
                options.Lockout.DefaultLockoutTimeSpan = SignInRules.LockoutDuration;
            })
            .AddSignInManager()
            .AddDefaultTokenProviders();
        // The store is registered by hand: the Sarcio context holds the account tables without deriving from Identity's.
        services.AddScoped<IUserStore<Account>, UserOnlyStore<Account, SarcioDbContext, Guid>>();
        services.Configure<DataProtectionTokenProviderOptions>(options => options.TokenLifespan = SetupLinks.Lifetime);

        services.ConfigureApplicationCookie(options =>
        {
            options.Cookie.Name = SessionCookieName;
            options.Cookie.HttpOnly = true;
            options.Cookie.SameSite = SameSiteMode.Strict;
            options.Cookie.SecurePolicy = CookieSecurePolicy.SameAsRequest;
            options.ExpireTimeSpan = TimeSpan.FromDays(14);
            options.SlidingExpiration = true;
            options.Events = new CookieAuthenticationEvents
            {
                OnValidatePrincipal = SessionClaims.ValidateAsync,
                OnRedirectToLogin = context => Answer(context.Response, StatusCodes.Status401Unauthorized),
                OnRedirectToAccessDenied = context => Answer(context.Response, StatusCodes.Status403Forbidden),
            };
        });

        services.AddScoped<IAccountService, AccountService>();
        services.AddScoped<FirstAdministrator>();
        return services;

        static Task Answer(HttpResponse response, int status)
        {
            response.StatusCode = status;
            return Task.CompletedTask;
        }
    }

}
