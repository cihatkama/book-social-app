using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using BookSocial.Catalog.Endpoints;
using BookSocial.Catalog.External;

namespace BookSocial.Catalog.Tests;

public sealed class CatalogApiTests(CatalogApp app) : IClassFixture<CatalogApp>, IAsyncLifetime
{
    private readonly HttpClient _http = app.CreateClient();

    public async ValueTask InitializeAsync() => await app.ResetAsync();
    public ValueTask DisposeAsync() => ValueTask.CompletedTask;

    private static readonly ExternalWork CrimeAndPunishment = Book(
        "W1", "Преступление и наказание", "Fyodor Dostoyevsky", 900, "Suç ve Ceza", "tr", "9789750739606");

    [Theory]
    [InlineData("suc ve ceza")]
    [InlineData("SUÇ VE CEZA")]
    [InlineData("suç ceza dostoyevsky")]
    [InlineData("suc ve cesa")]
    public async Task Finds_a_book_regardless_of_accents_case_and_small_typos(string query)
    {
        app.Provider.Works.Add(CrimeAndPunishment);

        var work = Assert.Single((await SearchAsync(query)).Items);

        Assert.Equal("Suç ve Ceza", work.Title);
        Assert.Equal("Преступление и наказание", work.OriginalTitle);
        Assert.Equal("Fyodor Dostoyevsky", Assert.Single(work.Authors).Name);
    }

    [Theory]
    [InlineData("978-975-07-3960-6")]
    [InlineData("9789750739606")]
    public async Task Finds_a_book_by_isbn(string isbn)
    {
        app.Provider.Works.Add(CrimeAndPunishment);
        Assert.Single((await SearchAsync(isbn)).Items);
    }

    [Fact]
    public async Task Shows_the_original_title_when_no_edition_is_in_the_readers_language()
    {
        app.Provider.Works.Add(CrimeAndPunishment);
        Assert.Equal("Преступление и наказание", Assert.Single((await SearchAsync("suc ve ceza", "es")).Items).Title);
    }

    [Fact]
    public async Task Repeated_and_overlapping_searches_do_not_duplicate_books()
    {
        app.Provider.Works.Add(CrimeAndPunishment);

        await SearchAsync("suc ve ceza");
        await SearchAsync("suc ve ceza");
        Assert.Single(app.Provider.Queries);

        await Task.WhenAll(SearchAsync("ceza"), SearchAsync("dostoyevsky"), SearchAsync("suc"));
        Assert.Single((await SearchAsync("suc ve ceza")).Items);
    }

    [Fact]
    public async Task Merges_a_second_source_record_when_isbn_and_author_match()
    {
        app.Provider.Works.Add(CrimeAndPunishment);
        app.Provider.Works.Add(CrimeAndPunishment with { Id = "W2" });
        Assert.Single((await SearchAsync("suc ve ceza")).Items);
    }

    [Fact]
    public async Task Keeps_books_apart_when_only_the_isbn_matches()
    {
        app.Provider.Works.Add(CrimeAndPunishment);
        app.Provider.Works.Add(Book("W2", "Suç ve Ceza Rehberi", "Someone Else", 1, "Suç ve Ceza Rehberi", "tr", "9789750739606"));
        Assert.Equal(2, (await SearchAsync("suc ve ceza")).Items.Count);
    }

    [Fact]
    public async Task Merges_records_with_the_same_title_and_author_and_keeps_the_best_known_original_title()
    {
        app.Provider.Works.Add(Book("W1", "Satranç", "Stefan Zweig", 1, "Satranç", "tr", null));
        app.Provider.Works.Add(Book("W2", "Schachnovelle", "Stefan Zweig", 245, "SATRANC", "tr", "9789758717873"));

        var work = Assert.Single((await SearchAsync("satranç")).Items);

        Assert.Equal("Schachnovelle", work.OriginalTitle);
    }

    [Fact]
    public async Task Keeps_books_apart_when_only_the_title_matches()
    {
        app.Provider.Works.Add(Book("W1", "Huzursuzluk", "Zülfü Livaneli", 1, "Huzursuzluk", "tr", null));
        app.Provider.Works.Add(Book("W2", "Huzursuzluk", "Someone Else", 1, "Huzursuzluk", "tr", null));
        Assert.Equal(2, (await SearchAsync("huzursuzluk")).Items.Count);
    }

    [Fact]
    public async Task Puts_the_exact_title_first()
    {
        app.Provider.Works.Add(Book("W2", "Osmanlı esnafında suç ve ceza", "Mehmet Demirtaş", 2000, "Osmanlı esnafında suç ve ceza", "tr", null));
        app.Provider.Works.Add(CrimeAndPunishment);
        Assert.Equal("Suç ve Ceza", (await SearchAsync("suc ve ceza")).Items[0].Title);
    }

    [Fact]
    public async Task Keeps_working_when_the_source_fails_and_asks_again_later()
    {
        app.Provider.Works.Add(CrimeAndPunishment);
        await SearchAsync("suc ve ceza");

        app.Provider.Failure = new HttpRequestException("down");
        var duringOutage = await SearchAsync("ceza");
        Assert.True(duringOutage.IsPartial);
        Assert.Single(duringOutage.Items);

        app.Provider.Failure = null;
        Assert.False((await SearchAsync("ceza")).IsPartial);
        Assert.Equal(3, app.Provider.Queries.Count);
    }

    [Fact]
    public async Task Opens_the_book_and_author_pages()
    {
        app.Provider.Works.Add(CrimeAndPunishment);
        var found = Assert.Single((await SearchAsync("suc ve ceza")).Items);

        var work = await _http.GetFromJsonAsync<WorkDetailDto>($"/api/v1/works/{found.Id}?lang=tr");
        Assert.Equal("9789750739606", Assert.Single(work!.Editions).Isbn13);

        var author = await _http.GetFromJsonAsync<AuthorDetailDto>($"/api/v1/authors/{work.Authors[0].Id}?lang=tr");
        Assert.Equal("Suç ve Ceza", Assert.Single(author!.Works).Title);
    }

    [Fact]
    public async Task Finds_an_author()
    {
        app.Provider.Works.Add(CrimeAndPunishment);
        var response = await _http.GetFromJsonAsync<AuthorSearchResponse>("/api/v1/search/authors?q=dostoyevski&lang=tr");
        Assert.Equal("Fyodor Dostoyevsky", Assert.Single(response!.Items).Name);
    }

    [Theory]
    [InlineData("/api/v1/search/works?q=a", HttpStatusCode.BadRequest, "query_too_short")]
    [InlineData("/api/v1/search/works?q=%25%25%25", HttpStatusCode.BadRequest, "query_too_short")]
    [InlineData("/api/v1/search/works?q=abc&lang=x", HttpStatusCode.BadRequest, "invalid_language")]
    [InlineData("/api/v1/works/00000000-0000-0000-0000-000000000000", HttpStatusCode.NotFound, "work_not_found")]
    [InlineData("/api/v1/authors/00000000-0000-0000-0000-000000000000", HttpStatusCode.NotFound, "author_not_found")]
    public async Task Errors_carry_a_stable_code(string url, HttpStatusCode status, string code)
    {
        var response = await _http.GetAsync(url);
        Assert.Equal(status, response.StatusCode);
        Assert.Equal("application/problem+json", response.Content.Headers.ContentType?.MediaType);
        Assert.Equal(code, (await response.Content.ReadFromJsonAsync<JsonElement>()).GetProperty("code").GetString());
    }

    private async Task<WorkSearchResponse> SearchAsync(string query, string language = "tr") =>
        (await _http.GetFromJsonAsync<WorkSearchResponse>($"/api/v1/search/works?q={Uri.EscapeDataString(query)}&lang={language}"))!;

    private static ExternalWork Book(
        string id, string title, string author, int editionCount, string editionTitle, string language, string? isbn) =>
        new(id, title, 1866, editionCount, [new($"A-{author}", author)],
            new($"E-{id}", editionTitle, language, isbn, "Can", null));
}
