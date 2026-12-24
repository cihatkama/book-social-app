using System.Collections.Concurrent;
using BookSocial.Catalog.Data;
using BookSocial.Catalog.External;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.TestHost;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Testcontainers.PostgreSql;

namespace BookSocial.Catalog.Tests;

/// <summary>The real API on a real PostgreSQL, with a fake outside book source.</summary>
public sealed class CatalogApp : WebApplicationFactory<Program>, IAsyncLifetime
{
    private readonly PostgreSqlContainer _db = new PostgreSqlBuilder("postgres:18-alpine").Build();

    public FakeProvider Provider { get; } = new();

    public async ValueTask InitializeAsync() => await _db.StartAsync();

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.UseEnvironment("Development"); // applies migrations at startup
        builder.UseSetting("ConnectionStrings:Database", _db.GetConnectionString());
        builder.ConfigureTestServices(services =>
        {
            services.RemoveAll<IBookCatalogProvider>();
            services.AddSingleton<IBookCatalogProvider>(Provider);
        });
    }

    /// <summary>Empties the catalog and the fake source.</summary>
    public async Task ResetAsync()
    {
        Provider.Reset();
        await using var scope = Services.CreateAsyncScope();
        await scope.ServiceProvider.GetRequiredService<CatalogDbContext>().Database.ExecuteSqlRawAsync(
            "truncate catalog.works, catalog.editions, catalog.authors, catalog.work_authors, catalog.external_refs, catalog.external_searches");
    }

    public override async ValueTask DisposeAsync()
    {
        await base.DisposeAsync();
        await _db.DisposeAsync();
    }
}

public sealed class FakeProvider : IBookCatalogProvider
{
    public string Source => "fake";
    public ConcurrentQueue<string> Queries { get; } = new();
    public List<ExternalWork> Works { get; } = [];
    public Exception? Failure { get; set; }

    public Task<IReadOnlyList<ExternalWork>> SearchAsync(string query, string language, CancellationToken ct)
    {
        Queries.Enqueue(query);
        return Failure is null ? Task.FromResult<IReadOnlyList<ExternalWork>>([.. Works]) : throw Failure;
    }

    public void Reset()
    {
        Queries.Clear();
        Works.Clear();
        Failure = null;
    }
}
