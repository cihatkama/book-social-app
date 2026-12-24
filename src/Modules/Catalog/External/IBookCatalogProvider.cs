namespace BookSocial.Catalog.External;

/// <summary>An outside source of book data. Implementations throw when the source cannot answer.</summary>
public interface IBookCatalogProvider
{
    string Source { get; }

    /// <param name="query">Free text, or an ISBN-13.</param>
    /// <param name="language">Two-letter language whose editions are preferred.</param>
    Task<IReadOnlyList<ExternalWork>> SearchAsync(string query, string language, CancellationToken ct);
}

public sealed record ExternalWork(
    string Id,
    string Title,
    int? FirstPublishYear,
    int EditionCount,
    IReadOnlyList<ExternalAuthor> Authors,
    ExternalEdition? Edition);

public sealed record ExternalAuthor(string Id, string Name);

public sealed record ExternalEdition(
    string Id,
    string Title,
    string? Language,
    string? Isbn13,
    string? Publisher,
    string? CoverUrl);
