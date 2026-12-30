using System.Net.Http.Json;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Sarcio.Domain.Common;
using Sarcio.Domain.Roles;
using Sarcio.Domain.Users;
using Sarcio.Infrastructure.Accounts;

[assembly: AssemblyFixture(typeof(Sarcio.Api.Tests.ApiFactory))]

namespace Sarcio.Api.Tests;

/// <summary>
/// The real API, hosted in memory on a database of its own, created for the test run (migrations and sample
/// data, as in Development) and dropped after it. The SQL Server comes from SARCIO_TEST_SQL, without a
/// database name; the default is the local Jarvis server.
/// </summary>
public sealed class ApiFactory : WebApplicationFactory<Program>, IAsyncLifetime
{
    public const string Password = "api-tests-password-1";

    private const string DefaultServer = "Server=Jarvis;Trusted_Connection=True;TrustServerCertificate=True";

    private readonly string databaseName = $"Sarcio_ApiTests_{Guid.NewGuid():N}";

    public ApiFactory()
    {
        // Environment variables outrank appsettings.Development.json and user secrets, and are read when the
        // host is built, so the API never sees the developer's own database.
        Environment.SetEnvironmentVariable("ConnectionStrings__Sarcio", ConnectionString);
    }

    private string ConnectionString => new SqlConnectionStringBuilder(
        Environment.GetEnvironmentVariable("SARCIO_TEST_SQL") ?? DefaultServer) { InitialCatalog = databaseName }.ConnectionString;

    /// <summary>
    /// Starts the API once, before any test: the factory starts it on first use otherwise, which isn't safe
    /// when tests run in parallel (two hosts would migrate the same database at once).
    /// </summary>
    public ValueTask InitializeAsync()
    {
        _ = Server;
        return ValueTask.CompletedTask;
    }

    /// <summary>
    /// A client signed in as a new user whose role has exactly <paramref name="permissions"/>, through the
    /// same setup link and session cookie as everyone else.
    /// </summary>
    public async Task<HttpClient> SignInAsync(params Permission[] permissions) =>
        await SignInAsync(roles => Task.FromResult(new Role($"Role {Guid.NewGuid():N}", null, permissions)), addRole: true);

    /// <summary>A client signed in as a new user with the built-in Administrator role, and that user's id.</summary>
    public async Task<(HttpClient Client, Guid UserId)> SignInAsAdministratorAsync()
    {
        Guid userId = default;
        var client = await SignInAsync(roles => roles.GetAdministratorAsync(), addRole: false, id => userId = id);
        return (client, userId);
    }

    public override async ValueTask DisposeAsync()
    {
        await base.DisposeAsync();
        SqlConnection.ClearAllPools();
        await using var connection = new SqlConnection(new SqlConnectionStringBuilder(ConnectionString) { InitialCatalog = "master" }.ConnectionString);
        await connection.OpenAsync();
        await using var drop = connection.CreateCommand();
        drop.CommandText = $"IF DB_ID('{databaseName}') IS NOT NULL BEGIN ALTER DATABASE [{databaseName}] SET SINGLE_USER WITH ROLLBACK IMMEDIATE; DROP DATABASE [{databaseName}]; END";
        await drop.ExecuteNonQueryAsync();
    }

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        // Development creates the database, applies migrations and adds the sample data at startup.
        builder.UseEnvironment("Development");
        // Also added last, for hosts that read configuration later.
        builder.ConfigureAppConfiguration(configuration => configuration.AddInMemoryCollection(
            new Dictionary<string, string?> { ["ConnectionStrings:Sarcio"] = ConnectionString }));
        builder.ConfigureLogging(logging => logging.ClearProviders());
    }

    private async Task<HttpClient> SignInAsync(
        Func<IRoleRepository, Task<Role>> roleFor, bool addRole, Action<Guid>? onUser = null)
    {
        Guid userId;
        string token;
        await using (var scope = Services.CreateAsyncScope())
        {
            var roles = scope.ServiceProvider.GetRequiredService<IRoleRepository>();
            var users = scope.ServiceProvider.GetRequiredService<IUserRepository>();
            var role = await roleFor(roles);
            if (addRole)
            {
                roles.Add(role);
            }

            var name = $"Tester {Guid.NewGuid():N}"[..20];
            var user = new User(name, role.Id, $"{Guid.NewGuid():N}@sarcio.example", phone: null, team: null);
            user.GiveAccess(DateTimeOffset.UtcNow);
            users.Add(user);
            await scope.ServiceProvider.GetRequiredService<IUnitOfWork>().SaveChangesAsync();
            token = await scope.ServiceProvider.GetRequiredService<IAccountService>().CreateSetupTokenAsync(user.Id);
            userId = user.Id;
        }

        var client = CreateClient();
        var response = await client.PostAsJsonAsync("/api/account/setup", new { user = userId.ToString(), token, password = Password });
        response.EnsureSuccessStatusCode();
        onUser?.Invoke(userId);
        return client;
    }
}
