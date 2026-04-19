namespace ArchaicLinguistics.TheTransliterator.Domain.Languages.Kana;

public static class Kana1LetterDictionary
{
    public static readonly Dictionary<string, string> UnicodeMap = new Dictionary<string, string>
    {
        {"a", "あ"}, {"i", "い"}, {"u", "う"}, {"e", "え"}, {"o", "お"},
        {"n", "ん"}
    };

    public static readonly Dictionary<string, string> ReverseUnicodeMap = UnicodeMap.ToDictionary(kvp => kvp.Value, kvp => kvp.Key);
}
