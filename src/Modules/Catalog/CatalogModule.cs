using BookSocial.Catalog.Data;
using BookSocial.Catalog.External;
using BookSocial.Catalog.Search;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;

namespace BookSocial.Catalog;

public static class CatalogModule
{
    public static IServiceCollection AddCatalogModule(this IServiceCollection services, string connectionString)
    {
        services.AddDbContext<CatalogDbContext>(options => options
            .UseNpgsql(connectionString, npgsql =>
                npgsql.MigrationsHistoryTable("__ef_migrations_history", CatalogDbContext.Schema))
            .UseSnakeCaseNamingConvention());

        services.TryAddSingleton(TimeProvider.System);
        services.AddScoped<CatalogSearch>();
        services.AddScoped<CatalogImporter>();
        services.AddSingleton<OpenLibraryRateLimiter>();
        services.AddHttpClient<IBookCatalogProvider, OpenLibraryProvider>(http =>
        {
            http.BaseAddress = new Uri("https://openlibrary.org/");
            http.DefaultRequestHeaders.UserAgent.ParseAdd("BookSocialApp/0.1");
        });
        return services;
    }
}
