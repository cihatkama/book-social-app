using BookSocial.Catalog.Data;
using BookSocial.Catalog.Search;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Routing;
using Microsoft.EntityFrameworkCore;

namespace BookSocial.Catalog.Endpoints;

public static class CatalogEndpoints
{
    private const string DefaultLanguage = "en";
    private const int MaxQueryLength = 200;
    private const int MaxLimit = 50;

    public static void MapCatalog(this IEndpointRouteBuilder api)
    {
        api.MapGet("/search/works", SearchWorks).WithName("SearchWorks");
        api.MapGet("/search/authors", SearchAuthors).WithName("SearchAuthors");
        api.MapGet("/works/{id:guid}", GetWork).WithName("GetWork");
        api.MapGet("/authors/{id:guid}", GetAuthor).WithName("GetAuthor");
    }

    private static async Task<Results<Ok<WorkSearchResponse>, ProblemHttpResult>> SearchWorks(
        string q, CatalogSearch search, CancellationToken ct, string lang = DefaultLanguage, int limit = 20)
    {
        if (Validate(q, lang) is { } problem)
            return problem;
        var hits = await search.WorksAsync(q, lang, Math.Clamp(limit, 1, MaxLimit), ct);
        return TypedResults.Ok(new WorkSearchResponse(
            [.. hits.Items.Select(w => WorkSummaryDto.From(w, lang))], hits.IsPartial));
    }

    private static async Task<Results<Ok<AuthorSearchResponse>, ProblemHttpResult>> SearchAuthors(
        string q, CatalogSearch search, CancellationToken ct, string lang = DefaultLanguage, int limit = 20)
    {
        if (Validate(q, lang) is { } problem)
            return problem;
        var hits = await search.AuthorsAsync(q, lang, Math.Clamp(limit, 1, MaxLimit), ct);
        return TypedResults.Ok(new AuthorSearchResponse([.. hits.Items.Select(AuthorDto.From)], hits.IsPartial));
    }

    private static async Task<Results<Ok<WorkDetailDto>, ProblemHttpResult>> GetWork(
        Guid id, CatalogDbContext db, CancellationToken ct, string lang = DefaultLanguage)
    {
        var work = await db.Works.AsNoTracking().AsSplitQuery()
            .Include(w => w.Editions)
            .Include(w => w.Authors).ThenInclude(a => a.Author)
            .SingleOrDefaultAsync(w => w.Id == id, ct);
        return work is null ? NotFound("work_not_found") : TypedResults.Ok(WorkDetailDto.From(work, lang));
    }

    private static async Task<Results<Ok<AuthorDetailDto>, ProblemHttpResult>> GetAuthor(
        Guid id, CatalogDbContext db, CancellationToken ct, string lang = DefaultLanguage)
    {
        var author = await db.Authors.AsNoTracking().SingleOrDefaultAsync(a => a.Id == id, ct);
        if (author is null)
            return NotFound("author_not_found");

        var works = await db.Works.AsNoTracking().AsSplitQuery()
            .Include(w => w.Editions)
            .Include(w => w.Authors).ThenInclude(a => a.Author)
            .Where(w => w.Authors.Any(a => a.AuthorId == id))
            .OrderByDescending(w => w.SourceEditionCount).ThenBy(w => w.Id)
            .Take(100)
            .ToListAsync(ct);
        return TypedResults.Ok(new AuthorDetailDto(
            author.Id, author.Name, [.. works.Select(w => WorkSummaryDto.From(w, lang))]));
    }

    private static ProblemHttpResult? Validate(string q, string lang) =>
        q.Length > MaxQueryLength ? Problem(StatusCodes.Status400BadRequest, "query_too_long")
        : TextNormalizer.Normalize(q).Length < 2 ? Problem(StatusCodes.Status400BadRequest, "query_too_short")
        : lang.Length != 2 || !lang.All(char.IsAsciiLetterLower) ? Problem(StatusCodes.Status400BadRequest, "invalid_language")
        : null;

    private static ProblemHttpResult NotFound(string code) => Problem(StatusCodes.Status404NotFound, code);

    /// <summary>Clients translate the stable <c>code</c>; the API returns no user-facing text.</summary>
    private static ProblemHttpResult Problem(int status, string code) =>
        TypedResults.Problem(statusCode: status, extensions: new Dictionary<string, object?> { ["code"] = code });
}
