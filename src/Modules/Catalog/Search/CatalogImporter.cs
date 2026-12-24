using BookSocial.Catalog.Data;
using BookSocial.Catalog.Domain;
using BookSocial.Catalog.External;
using Microsoft.EntityFrameworkCore;

namespace BookSocial.Catalog.Search;

/// <summary>
/// Saves outside results to our catalog. A work is matched by its outside id. Otherwise it needs an
/// author with the same normalized name, and either the same edition ISBN or the same normalized title.
/// Anything less certain stays a separate work.
/// </summary>
public sealed class CatalogImporter(CatalogDbContext db, TimeProvider clock)
{
    public async Task ImportAsync(
        string source, string query, string language, IReadOnlyList<ExternalWork> found, CancellationToken ct)
    {
        await using var transaction = await db.Database.BeginTransactionAsync(ct);
        // One import at a time, so that two searches cannot insert the same book twice.
        await db.Database.ExecuteSqlAsync($"select pg_advisory_xact_lock(hashtext('catalog-import'))", ct);

        foreach (var item in found)
        {
            await ImportWorkAsync(source, item, ct);
            await db.SaveChangesAsync(ct);
        }

        var search = await db.ExternalSearches.FindAsync([source, query, language], ct);
        if (search is null)
            db.Add(search = new ExternalSearch { Source = source, Query = query, Language = language });
        search.SearchedAt = clock.GetUtcNow();

        await db.SaveChangesAsync(ct);
        await transaction.CommitAsync(ct);
    }

    private async Task ImportWorkAsync(string source, ExternalWork item, CancellationToken ct)
    {
        var work = await FindWorkAsync(source, item, ct);
        if (work is null)
        {
            work = new Work { OriginalTitle = item.Title, FirstPublishYear = item.FirstPublishYear };
            db.Add(work);
            foreach (var (external, position) in item.Authors.Select((a, i) => (a, i)))
            {
                var author = await GetOrAddAuthorAsync(source, external, ct);
                work.Authors.Add(new WorkAuthor { Work = work, Author = author, Position = position });
            }
        }

        await AddRefAsync(source, item.Id, ExternalEntityType.Work, work.Id, ct);
        if (item.EditionCount > work.SourceEditionCount)
        {
            // Of several records of one book, the one with the most editions has the best title and year.
            work.SourceEditionCount = item.EditionCount;
            work.OriginalTitle = item.Title;
            work.FirstPublishYear = item.FirstPublishYear ?? work.FirstPublishYear;
        }

        if (item.Edition is { } edition && !await RefExistsAsync(source, edition.Id, ExternalEntityType.Edition, ct))
            await AddEditionAsync(source, work, edition, ct);

        work.SearchText = string.Join(' ', work.Editions.Select(e => e.SearchTitle)
            .Prepend(TextNormalizer.Normalize(work.OriginalTitle))
            .Concat(work.Authors.OrderBy(a => a.Position).Select(a => a.Author.SearchName))
            .Distinct());
    }

    private async Task<Work?> FindWorkAsync(string source, ExternalWork item, CancellationToken ct)
    {
        var id = await db.ExternalRefs
            .Where(r => r.Source == source && r.EntityType == ExternalEntityType.Work && r.ExternalId == item.Id)
            .Select(r => (Guid?)r.EntityId)
            .SingleOrDefaultAsync(ct);
        if (id is not null)
            return await LoadWorkAsync(id.Value, ct);

        var isbn = item.Edition?.Isbn13;
        var title = TextNormalizer.Normalize(item.Title);
        var editionTitle = TextNormalizer.Normalize(item.Edition?.Title ?? item.Title);
        var names = item.Authors.Select(a => TextNormalizer.Normalize(a.Name)).ToList();

        id = await db.Editions
            .Where(e => (isbn != null && e.Isbn13 == isbn) || e.SearchTitle == title || e.SearchTitle == editionTitle)
            .Where(e => db.WorkAuthors.Any(a => a.WorkId == e.WorkId && names.Contains(a.Author.SearchName)))
            .OrderByDescending(e => isbn != null && e.Isbn13 == isbn).ThenBy(e => e.WorkId)
            .Select(e => (Guid?)e.WorkId)
            .FirstOrDefaultAsync(ct);
        return id is null ? null : await LoadWorkAsync(id.Value, ct);
    }

    private Task<Work> LoadWorkAsync(Guid id, CancellationToken ct) =>
        db.Works.Include(w => w.Editions).Include(w => w.Authors).ThenInclude(a => a.Author)
            .AsSplitQuery().SingleAsync(w => w.Id == id, ct);

    private async Task<Author> GetOrAddAuthorAsync(string source, ExternalAuthor external, CancellationToken ct)
    {
        var existing = await db.ExternalRefs.FindAsync([source, ExternalEntityType.Author, external.Id], ct);
        if (existing is not null)
            return (await db.Authors.FindAsync([existing.EntityId], ct))!;

        var author = new Author { Name = external.Name, SearchName = TextNormalizer.Normalize(external.Name) };
        db.Add(author);
        await AddRefAsync(source, external.Id, ExternalEntityType.Author, author.Id, ct);
        return author;
    }

    private async Task AddEditionAsync(string source, Work work, ExternalEdition external, CancellationToken ct)
    {
        // An ISBN is unique in our catalog. If another record already has it, keep the edition without one.
        var isbnTaken = external.Isbn13 is not null && await db.Editions.AnyAsync(e => e.Isbn13 == external.Isbn13, ct);
        if (isbnTaken && work.Editions.Any(e => e.Isbn13 == external.Isbn13))
            return;

        var edition = new Edition
        {
            WorkId = work.Id,
            Title = external.Title,
            Language = external.Language,
            Isbn13 = isbnTaken ? null : external.Isbn13,
            Publisher = external.Publisher,
            CoverUrl = external.CoverUrl,
            SearchTitle = TextNormalizer.Normalize(external.Title),
        };
        db.Add(edition);
        await AddRefAsync(source, external.Id, ExternalEntityType.Edition, edition.Id, ct);
    }

    private async Task<bool> RefExistsAsync(string source, string id, ExternalEntityType type, CancellationToken ct) =>
        await db.ExternalRefs.FindAsync([source, type, id], ct) is not null;

    private async Task AddRefAsync(string source, string id, ExternalEntityType type, Guid entityId, CancellationToken ct)
    {
        if (!await RefExistsAsync(source, id, type, ct))
            db.Add(new ExternalRef { Source = source, ExternalId = id, EntityType = type, EntityId = entityId });
    }
}
