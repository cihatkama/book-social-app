using BookSocial.Catalog.Data;
using BookSocial.Catalog.Domain;
using BookSocial.Catalog.External;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace BookSocial.Catalog.Search;

public sealed record SearchHits<T>(IReadOnlyList<T> Items, bool IsPartial);

/// <summary>
/// Searches our own catalog and asks the outside source only when we have few results.
/// An outside failure never fails the search; it is reported as <c>IsPartial</c>.
/// </summary>
public sealed partial class CatalogSearch(
    CatalogDbContext db,
    IBookCatalogProvider provider,
    CatalogImporter importer,
    TimeProvider clock,
    ILogger<CatalogSearch> logger)
{
    private const int EnoughLocalResults = 10;
    private static readonly TimeSpan RepeatExternalSearchAfter = TimeSpan.FromDays(7);
    private static readonly TimeSpan ExternalTimeout = TimeSpan.FromSeconds(8);

    public async Task<SearchHits<Work>> WorksAsync(string text, string language, int limit, CancellationToken ct)
    {
        var query = TextNormalizer.Normalize(text);
        var isbn = Isbn.ToIsbn13(text);

        var works = await FindWorksAsync(query, isbn, limit, ct);
        var enough = isbn is not null ? works.Count > 0 : works.Count >= EnoughLocalResults;
        if (enough)
            return new(works, IsPartial: false);

        var outcome = await ImportFromSourceAsync(query, text, language, ct);
        if (outcome == ImportOutcome.Imported)
            works = await FindWorksAsync(query, isbn, limit, ct);
        return new(works, outcome == ImportOutcome.Failed);
    }

    public async Task<SearchHits<Author>> AuthorsAsync(string text, string language, int limit, CancellationToken ct)
    {
        var query = TextNormalizer.Normalize(text);

        var authors = await FindAuthorsAsync(query, limit, ct);
        if (authors.Count > 0)
            return new(authors, IsPartial: false);

        var outcome = await ImportFromSourceAsync(query, text, language, ct);
        if (outcome == ImportOutcome.Imported)
            authors = await FindAuthorsAsync(query, limit, ct);
        return new(authors, outcome == ImportOutcome.Failed);
    }

    private async Task<List<Work>> FindWorksAsync(string query, string? isbn, int limit, CancellationToken ct)
    {
        IQueryable<Work> matches;
        if (isbn is not null)
        {
            matches = db.Works.Where(w => w.Editions.Any(e => e.Isbn13 == isbn));
        }
        else
        {
            // Normalized text holds only letters, digits and spaces, so it needs no LIKE escaping.
            // "<%" tolerates typos. An exact title comes first, then closeness, then the better known work.
            var words = query.Split(' ').Select(word => $"%{word}%").ToArray();
            matches = db.Works.FromSql(
                $"""
                select w.* from catalog.works w
                where w.search_text like all ({words}) or {query} <% w.search_text
                order by
                    exists (select 1 from catalog.editions e where e.work_id = w.id and e.search_title = {query}) desc,
                    word_similarity({query}, w.search_text) desc,
                    w.source_edition_count desc,
                    w.id
                limit {limit}
                """);
        }

        var ids = await matches.Select(w => w.Id).ToListAsync(ct);
        var works = await db.Works.AsNoTracking().AsSplitQuery()
            .Include(w => w.Editions)
            .Include(w => w.Authors.OrderBy(a => a.Position)).ThenInclude(a => a.Author)
            .Where(w => ids.Contains(w.Id))
            .ToListAsync(ct);
        return [.. works.OrderBy(w => ids.IndexOf(w.Id))];
    }

    private Task<List<Author>> FindAuthorsAsync(string query, int limit, CancellationToken ct)
    {
        var words = query.Split(' ').Select(word => $"%{word}%").ToArray();
        return db.Authors.FromSql(
            $"""
            select a.* from catalog.authors a
            where a.search_name like all ({words}) or {query} <% a.search_name
            order by a.search_name = {query} desc, similarity({query}, a.search_name) desc, a.id
            limit {limit}
            """).AsNoTracking().ToListAsync(ct);
    }

    private enum ImportOutcome { Imported, AlreadyKnown, Failed }

    private async Task<ImportOutcome> ImportFromSourceAsync(string query, string text, string language, CancellationToken ct)
    {
        var freshAfter = clock.GetUtcNow() - RepeatExternalSearchAfter;
        var known = await db.ExternalSearches.AnyAsync(
            s => s.Source == provider.Source && s.Query == query && s.Language == language && s.SearchedAt > freshAfter, ct);
        if (known)
            return ImportOutcome.AlreadyKnown;

        IReadOnlyList<ExternalWork> found;
        using var timeout = CancellationTokenSource.CreateLinkedTokenSource(ct);
        timeout.CancelAfter(ExternalTimeout);
        try
        {
            found = await provider.SearchAsync(text.Trim(), language, timeout.Token);
        }
        catch (Exception e) when (!ct.IsCancellationRequested
            && e is HttpRequestException or OperationCanceledException or System.Text.Json.JsonException)
        {
            LogSourceFailed(e, provider.Source);
            return ImportOutcome.Failed;
        }

        await importer.ImportAsync(provider.Source, query, language, found, ct);
        return ImportOutcome.Imported;
    }

    [LoggerMessage(Level = LogLevel.Warning, Message = "Book source {Source} could not answer")]
    private partial void LogSourceFailed(Exception exception, string source);
}
