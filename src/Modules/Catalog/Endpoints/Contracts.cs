using BookSocial.Catalog.Domain;

namespace BookSocial.Catalog.Endpoints;

public sealed record AuthorDto(Guid Id, string Name)
{
    public static AuthorDto From(Author author) => new(author.Id, author.Name);
}

public sealed record EditionDto(Guid Id, string Title, string? Language, string? Isbn13, string? Publisher, string? CoverUrl);

/// <summary>Title and cover come from an edition in the reader's language when there is one.</summary>
public record WorkSummaryDto(
    Guid Id, string Title, string OriginalTitle, int? FirstPublishYear, string? CoverUrl, IReadOnlyList<AuthorDto> Authors)
{
    public static WorkSummaryDto From(Work work, string language)
    {
        var edition = work.Editions.Where(e => e.Language == language).OrderBy(e => e.CoverUrl is null).FirstOrDefault();
        return new(
            work.Id,
            edition?.Title ?? work.OriginalTitle,
            work.OriginalTitle,
            work.FirstPublishYear,
            edition?.CoverUrl ?? work.Editions.FirstOrDefault(e => e.CoverUrl is not null)?.CoverUrl,
            [.. work.Authors.OrderBy(a => a.Position).Select(a => AuthorDto.From(a.Author))]);
    }
}

public sealed record WorkDetailDto(
    Guid Id, string Title, string OriginalTitle, int? FirstPublishYear, string? CoverUrl,
    IReadOnlyList<AuthorDto> Authors, IReadOnlyList<EditionDto> Editions)
{
    public static WorkDetailDto From(Work work, string language)
    {
        var s = WorkSummaryDto.From(work, language);
        return new(s.Id, s.Title, s.OriginalTitle, s.FirstPublishYear, s.CoverUrl, s.Authors,
            [.. work.Editions
                .OrderBy(e => e.Language != language).ThenBy(e => e.Language).ThenBy(e => e.Title)
                .Select(e => new EditionDto(e.Id, e.Title, e.Language, e.Isbn13, e.Publisher, e.CoverUrl))]);
    }
}

public sealed record AuthorDetailDto(Guid Id, string Name, IReadOnlyList<WorkSummaryDto> Works);

/// <param name="Items">Best match first.</param>
/// <param name="IsPartial">True when the outside book source did not answer, so results may be missing.</param>
public sealed record WorkSearchResponse(IReadOnlyList<WorkSummaryDto> Items, bool IsPartial);

/// <inheritdoc cref="WorkSearchResponse"/>
public sealed record AuthorSearchResponse(IReadOnlyList<AuthorDto> Items, bool IsPartial);
