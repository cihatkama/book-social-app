using System.Net.Http.Json;
using System.Text.Json.Serialization;
using System.Threading.RateLimiting;
using BookSocial.Catalog.Search;

namespace BookSocial.Catalog.External;

public sealed class OpenLibraryProvider(HttpClient http, OpenLibraryRateLimiter limiter) : IBookCatalogProvider
{
    private const string Fields =
        "key,title,author_key,author_name,first_publish_year,edition_count,cover_i,"
        + "editions,editions.key,editions.title,editions.language,editions.isbn,editions.publisher,editions.cover_i";

    public string Source => "openlibrary";

    public async Task<IReadOnlyList<ExternalWork>> SearchAsync(string query, string language, CancellationToken ct)
    {
        using var lease = await limiter.AcquireAsync(ct);
        if (!lease.IsAcquired)
            throw new HttpRequestException("Too many requests are waiting for Open Library.");

        var q = Isbn.ToIsbn13(query) is { } isbn ? $"isbn:{isbn}" : query;
        var url = $"search.json?q={Uri.EscapeDataString(q)}&fields={Fields}&limit=20&lang={Uri.EscapeDataString(language)}";
        var response = await http.GetFromJsonAsync<SearchResponse>(url, ct);
        return response?.Docs.Where(d => d.Key is not null && d.Title is not null).Select(Map).ToList() ?? [];
    }

    private static ExternalWork Map(Doc doc)
    {
        var keys = doc.AuthorKeys ?? [];
        var names = doc.AuthorNames ?? [];
        var edition = doc.Editions?.Docs.FirstOrDefault(e => e.Key is not null);

        return new ExternalWork(
            LastSegment(doc.Key!),
            doc.Title!,
            doc.FirstPublishYear,
            doc.EditionCount,
            [.. keys.Zip(names, (key, name) => new ExternalAuthor(key, name)).DistinctBy(a => a.Id)],
            edition is null ? null : new ExternalEdition(
                LastSegment(edition.Key!),
                edition.Title ?? doc.Title!,
                edition.Languages is [var language, ..] ? LanguageCodes.FromMarc(language) : null,
                edition.Isbns?.Select(Isbn.ToIsbn13).FirstOrDefault(x => x is not null),
                edition.Publishers?.FirstOrDefault(),
                CoverUrl(edition.CoverId ?? doc.CoverId)));
    }

    private static string? CoverUrl(long? id) =>
        id > 0 ? $"https://covers.openlibrary.org/b/id/{id}-M.jpg" : null;

    private static string LastSegment(string key) => key[(key.LastIndexOf('/') + 1)..];

    private sealed record SearchResponse([property: JsonPropertyName("docs")] List<Doc> Docs);

    private sealed record Doc(
        [property: JsonPropertyName("key")] string? Key,
        [property: JsonPropertyName("title")] string? Title,
        [property: JsonPropertyName("author_key")] List<string>? AuthorKeys,
        [property: JsonPropertyName("author_name")] List<string>? AuthorNames,
        [property: JsonPropertyName("first_publish_year")] int? FirstPublishYear,
        [property: JsonPropertyName("edition_count")] int EditionCount,
        [property: JsonPropertyName("cover_i")] long? CoverId,
        [property: JsonPropertyName("editions")] EditionList? Editions);

    private sealed record EditionList([property: JsonPropertyName("docs")] List<EditionDoc> Docs);

    private sealed record EditionDoc(
        [property: JsonPropertyName("key")] string? Key,
        [property: JsonPropertyName("title")] string? Title,
        [property: JsonPropertyName("language")] List<string>? Languages,
        [property: JsonPropertyName("isbn")] List<string>? Isbns,
        [property: JsonPropertyName("publisher")] List<string>? Publishers,
        [property: JsonPropertyName("cover_i")] long? CoverId);
}

/// <summary>Open Library allows one request per second from clients without contact details.</summary>
public sealed class OpenLibraryRateLimiter : IAsyncDisposable
{
    private readonly TokenBucketRateLimiter _limiter = new(new TokenBucketRateLimiterOptions
    {
        TokenLimit = 1,
        TokensPerPeriod = 1,
        ReplenishmentPeriod = TimeSpan.FromSeconds(1),
        QueueLimit = 3,
    });

    public ValueTask<RateLimitLease> AcquireAsync(CancellationToken ct) => _limiter.AcquireAsync(1, ct);

    public ValueTask DisposeAsync() => _limiter.DisposeAsync();
}
