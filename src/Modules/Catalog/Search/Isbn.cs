namespace BookSocial.Catalog.Search;

public static class Isbn
{
    /// <summary>Returns the ISBN-13 form of a valid ISBN-10 or ISBN-13, otherwise null.</summary>
    public static string? ToIsbn13(string text)
    {
        var s = text.Replace("-", "").Replace(" ", "").ToUpperInvariant();

        if (s.Length == 13 && s.All(char.IsAsciiDigit) && (s.StartsWith("978") || s.StartsWith("979")))
            return CheckDigit13(s) == s[12] ? s : null;

        if (s.Length != 10 || !s[..9].All(char.IsAsciiDigit) || !(char.IsAsciiDigit(s[9]) || s[9] == 'X'))
            return null;

        var sum = s.Select((c, i) => (c == 'X' ? 10 : c - '0') * (10 - i)).Sum();
        if (sum % 11 != 0)
            return null;

        var isbn = "978" + s[..9];
        return isbn + CheckDigit13(isbn);
    }

    private static char CheckDigit13(string s)
    {
        var sum = 0;
        for (var i = 0; i < 12; i++)
            sum += (s[i] - '0') * (i % 2 == 0 ? 1 : 3);
        return (char)('0' + (10 - sum % 10) % 10);
    }
}
