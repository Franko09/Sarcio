using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Sarcio.Domain.Assets;
using Sarcio.Domain.Common;
using Sarcio.Domain.Users;
using Sarcio.Domain.WorkRequests;
using Sarcio.Infrastructure.Persistence;
using Sarcio.Infrastructure.Persistence.Assets;
using Sarcio.Infrastructure.Persistence.Users;
using Sarcio.Infrastructure.Persistence.WorkRequests;

namespace Sarcio.Infrastructure;

public static class DependencyInjection
{
    /// <summary>The name of the connection string in configuration (ConnectionStrings:Sarcio).</summary>
    public const string ConnectionStringName = "Sarcio";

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
        services.AddScoped<DatabaseInitializer>();

        return services;
    }

    /// <summary>Applies migrations and adds sample data. Call in Development only.</summary>
    public static async Task InitializeDatabaseAsync(this IServiceProvider services, CancellationToken cancellationToken = default)
    {
        await using var scope = services.CreateAsyncScope();
        await scope.ServiceProvider.GetRequiredService<DatabaseInitializer>().InitializeAsync(cancellationToken);
    }
}
