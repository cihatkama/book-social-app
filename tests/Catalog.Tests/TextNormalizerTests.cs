using BookSocial.Catalog.Search;

namespace BookSocial.Catalog.Tests;

public class TextNormalizerTests
{
    [Theory]
    [InlineData("Suç ve Ceza", "suc ve ceza")]
    [InlineData("SAATLERİ AYARLAMA ENSTİTÜSÜ", "saatleri ayarlama enstitusu")]
    [InlineData("ISTANBUL", "istanbul")]
    [InlineData("İstanbul", "istanbul")]
    [InlineData("ıstanbul", "istanbul")]
    [InlineData("Aşk-ı Memnu", "ask i memnu")]
    [InlineData("Aylâk Adam", "aylak adam")]
    [InlineData("  L'Étranger,  (roman). ", "letranger roman")]
    [InlineData("Преступление и наказание", "преступление и наказание")]
    [InlineData("红楼梦", "红楼梦")]
    [InlineData("100% _", "100")]
    [InlineData("?!", "")]
    public void Normalizes(string text, string expected) =>
        Assert.Equal(expected, TextNormalizer.Normalize(text));
}
