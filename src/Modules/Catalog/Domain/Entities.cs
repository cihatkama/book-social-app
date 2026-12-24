namespace BookSocial.Catalog.Domain;

/// <summary>A book independent of language and publisher ("eser").</summary>
public sealed class Work
{
    public Guid Id { get; init; } = Guid.CreateVersion7();
    public required string OriginalTitle { get; set; }
    public int? FirstPublishYear { get; set; }

    /// <summary>Edition count reported by the source; only used to rank search results.</summary>
    public int SourceEditionCount { get; set; }

    /// <summary>Normalized titles and author names, matched by search.</summary>
    public string SearchText { get; set; } = "";

    public List<Edition> Editions { get; } = [];
    public List<WorkAuthor> Authors { get; } = [];
}

/// <summary>A specific publication of a work in one language ("baskı").</summary>
public sealed class Edition
{
    public Guid Id { get; init; } = Guid.CreateVersion7();
    public Guid WorkId { get; init; }
    public required string Title { get; set; }
    public string? Language { get; set; }
    public string? Isbn13 { get; set; }
    public string? Publisher { get; set; }
    public string? CoverUrl { get; set; }
    public string SearchTitle { get; set; } = "";
}

public sealed class Author
{
    public Guid Id { get; init; } = Guid.CreateVersion7();
    public required string Name { get; set; }
    public string SearchName { get; set; } = "";
    public List<WorkAuthor> Works { get; } = [];
}

public sealed class WorkAuthor
{
    public Guid WorkId { get; init; }
    public Work Work { get; init; } = null!;
    public Guid AuthorId { get; init; }
    public Author Author { get; init; } = null!;
    public int Position { get; init; }
}

public enum ExternalEntityType { Work, Edition, Author }

/// <summary>Links our record to its id in an outside source, so it is imported only once.</summary>
public sealed class ExternalRef
{
    public required string Source { get; init; }
    public required string ExternalId { get; init; }
    public required ExternalEntityType EntityType { get; init; }
    public required Guid EntityId { get; init; }
}

/// <summary>Remembers that a query was already sent to an outside source.</summary>
public sealed class ExternalSearch
{
    public required string Source { get; init; }
    public required string Query { get; init; }
    public required string Language { get; init; }
    public DateTimeOffset SearchedAt { get; set; }
}
