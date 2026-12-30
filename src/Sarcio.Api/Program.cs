using System.Text.Json.Serialization;
using Microsoft.AspNetCore.Authorization;
using Sarcio.Api.Users;
using Sarcio.Domain.Users;
using Sarcio.Api.Endpoints;
using Sarcio.Api.ErrorHandling;
using Sarcio.Infrastructure;

var builder = WebApplication.CreateBuilder(args);

builder.Services.ConfigureHttpJsonOptions(options =>
    options.SerializerOptions.Converters.Add(new JsonStringEnumConverter()));

builder.Services.AddErrorHandling();
builder.Services.AddSingleton(TimeProvider.System);
builder.Services.AddInfrastructure(builder.Configuration);

// Every endpoint needs a signed-in user unless it says otherwise (sign-in and account setup).
builder.Services.AddAuthorizationBuilder()
    .SetFallbackPolicy(new AuthorizationPolicyBuilder().RequireAuthenticatedUser().Build())
    .AddPolicy(Administrators.Policy, policy => policy.RequireRole(nameof(UserRole.Administrator)));

var app = builder.Build();

app.UseErrorHandling();
app.UseAuthentication();
app.UseAuthorization();

if (app.Environment.IsDevelopment())
{
    await app.Services.InitializeDatabaseAsync();
}

await app.Services.EnsureFirstAdministratorAsync();

app.MapEndpoints();

app.Run();
