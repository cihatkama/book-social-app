using System.Globalization;
using System.Text;

namespace BookSocial.Catalog.Search;

/// <summary>
/// Reduces text to the form that is stored for and compared by search, so that
/// "SUÇ VE CEZA", "Suç ve Ceza" and "suc ve ceza" are equal. It never depends on the
/// server culture: Turkish I, ı, İ and i all become "i".
/// </summary>
public static class TextNormalizer
{
    public static string Normalize(string text)
    {
        var result = new StringBuilder(text.Length);
        foreach (var c in text.Normalize(NormalizationForm.FormKD))
        {
            if (CharUnicodeInfo.GetUnicodeCategory(c) == UnicodeCategory.NonSpacingMark || c is '\'' or '’')
                continue;

            // Letters that Unicode does not decompose into a base letter and an accent.
            var replacement = char.ToLowerInvariant(c) switch
            {
                'ı' => "i",
                'ø' => "o",
                'ł' => "l",
                'đ' => "d",
                'ß' => "ss",
                'æ' => "ae",
                'œ' => "oe",
                _ => null,
            };

            if (replacement is not null)
                result.Append(replacement);
            else if (char.IsLetterOrDigit(c) || char.IsSurrogate(c))
                result.Append(char.ToLowerInvariant(c));
            else if (result.Length > 0 && result[^1] != ' ')
                result.Append(' ');
        }

        return result.ToString().TrimEnd();
    }
}
