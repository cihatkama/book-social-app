using BookSocial.Catalog.Search;

namespace BookSocial.Catalog.Tests;

public class IsbnTests
{
    [Theory]
    [InlineData("978-0-306-40615-7", "9780306406157")]
    [InlineData("0-306-40615-2", "9780306406157")]
    [InlineData("080442957X", "9780804429573")]
    [InlineData("9780306406158", null)]
    [InlineData("0306406153", null)]
    [InlineData("1234567890123", null)]
    [InlineData("tutunamayanlar", null)]
    public void Converts_valid_isbns_only(string text, string? expected) =>
        Assert.Equal(expected, Isbn.ToIsbn13(text));
}
