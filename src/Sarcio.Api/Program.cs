using System.Text.Json.Serialization;
using Sarcio.Api.Requests;
using Sarcio.Domain.WorkRequests;

var builder = WebApplication.CreateBuilder(args);

builder.Services.ConfigureHttpJsonOptions(options =>
    options.SerializerOptions.Converters.Add(new JsonStringEnumConverter()));

builder.Services.AddSingleton(TimeProvider.System);
builder.Services.AddSingleton<IWorkRequestRepository, InMemoryWorkRequestRepository>();

var app = builder.Build();

app.MapWorkRequestEndpoints();

app.Run();
