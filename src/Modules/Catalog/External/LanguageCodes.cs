namespace BookSocial.Catalog.External;

public static class LanguageCodes
{
    private static readonly Dictionary<string, string> Marc = new()
    {
        ["tur"] = "tr",
        ["eng"] = "en",
        ["spa"] = "es",
        ["fre"] = "fr",
        ["rus"] = "ru",
        ["chi"] = "zh",
        ["ger"] = "de",
        ["ita"] = "it",
        ["por"] = "pt",
        ["dut"] = "nl",
        ["ara"] = "ar",
        ["per"] = "fa",
        ["jpn"] = "ja",
        ["kor"] = "ko",
        ["pol"] = "pl",
        ["gre"] = "el",
        ["aze"] = "az",
        ["ukr"] = "uk",
        ["swe"] = "sv",
        ["dan"] = "da",
        ["nor"] = "no",
        ["fin"] = "fi",
        ["hun"] = "hu",
        ["cze"] = "cs",
        ["rum"] = "ro",
        ["bul"] = "bg",
        ["heb"] = "he",
        ["hin"] = "hi",
        ["cat"] = "ca",
        ["kur"] = "ku",
    };

    /// <summary>Three-letter library code to two-letter code. Unlisted codes are kept as they are.</summary>
    public static string? FromMarc(string code) =>
        code is "und" or "mul" or "zxx" ? null : Marc.GetValueOrDefault(code, code);
}
