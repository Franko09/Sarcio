using System.Text.Json.Serialization;
using Sarcio.Api.Assets;
using Sarcio.Api.ErrorHandling;
using Sarcio.Api.WorkRequests;
using Sarcio.Infrastructure;

var builder = WebApplication.CreateBuilder(args);

builder.Services.ConfigureHttpJsonOptions(options =>
    options.SerializerOptions.Converters.Add(new JsonStringEnumConverter()));

builder.Services.AddErrorHandling();
builder.Services.AddSingleton(TimeProvider.System);
builder.Services.AddInfrastructure(builder.Configuration);

var app = builder.Build();

app.UseErrorHandling();

if (app.Environment.IsDevelopment())
{
    await app.Services.InitializeDatabaseAsync();
}

app.MapWorkRequestEndpoints();
app.MapAssetEndpoints();

app.Run();
