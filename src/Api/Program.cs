using System.Reflection;
using System.Text.Json.Serialization;
using BookSocial.Catalog;
using BookSocial.Catalog.Data;
using BookSocial.Catalog.Endpoints;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// The build starts the app once to write openapi.json. There is no database at that point.
var isGeneratingOpenApi = Assembly.GetEntryAssembly()?.GetName().Name == "GetDocument.Insider";

var connectionString = builder.Configuration.GetConnectionString("Database");
if (string.IsNullOrEmpty(connectionString) && !isGeneratingOpenApi)
    throw new InvalidOperationException("Set the connection string ConnectionStrings:Database.");

builder.Services.AddCatalogModule(connectionString ?? "");
builder.Services.AddProblemDetails();
builder.Services.AddOpenApi();
builder.Services.ConfigureHttpJsonOptions(json =>
    json.SerializerOptions.NumberHandling = JsonNumberHandling.Strict);

var app = builder.Build();

app.UseExceptionHandler();
app.UseStatusCodePages();

app.MapGroup("/api/v1").MapCatalog();
app.MapGet("/health", () => Results.Ok()).ExcludeFromDescription();

if (app.Environment.IsDevelopment() && !isGeneratingOpenApi)
{
    app.MapOpenApi();
    await using var scope = app.Services.CreateAsyncScope();
    await scope.ServiceProvider.GetRequiredService<CatalogDbContext>().Database.MigrateAsync();
}

app.Run();
