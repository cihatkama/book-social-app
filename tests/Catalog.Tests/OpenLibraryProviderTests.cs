using System.Net;
using BookSocial.Catalog.External;

namespace BookSocial.Catalog.Tests;

public class OpenLibraryProviderTests
{
    [Fact]
    public async Task Reads_a_recorded_response()
    {
        var handler = new RecordedResponse(File.ReadAllText("Fixtures/openlibrary-search.json"));
        await using var limiter = new OpenLibraryRateLimiter();
        var provider = new OpenLibraryProvider(
            new HttpClient(handler) { BaseAddress = new Uri("https://openlibrary.org/") }, limiter);

        var works = await provider.SearchAsync("satranc zweig", "tr", default);

        Assert.Contains("lang=tr", handler.RequestedUri!.Query);
        var work = works[0];
        Assert.Equal("Schachnovelle", work.Title);
        Assert.StartsWith("OL", work.Id);
        Assert.Equal("Stefan Zweig", work.Authors[0].Name);
        Assert.Equal("tr", work.Edition!.Language);
        Assert.StartsWith("https://covers.openlibrary.org/b/id/", work.Edition.CoverUrl);
    }

    private sealed class RecordedResponse(string json) : HttpMessageHandler
    {
        public Uri? RequestedUri { get; private set; }

        protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken ct)
        {
            RequestedUri = request.RequestUri;
            return Task.FromResult(new HttpResponseMessage(HttpStatusCode.OK) { Content = new StringContent(json) });
        }
    }
}
