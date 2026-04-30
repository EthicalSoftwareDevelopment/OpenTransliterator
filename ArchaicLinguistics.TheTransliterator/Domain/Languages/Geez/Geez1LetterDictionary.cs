using ArchaicLinguistics.TheTransliterator.Domain.Utilities;

namespace ArchaicLinguistics.TheTransliterator.Domain.Languages.Geez;

public class Geez1LetterDictionary
{
    private static readonly Geez1LetterDictionary Instance = new Geez1LetterDictionary();

    public static readonly Dictionary<string, string> UnicodeMap = new Dictionary<string, string>
    {
        {"a", "\u1200"},
        {"e", "\u1205"},
        {"i", "\u1202"},
        {"o", "\u1206"},
        {"u", "\u1201"}
    };

    public static readonly Dictionary<string, string> ReverseUnicodeMap = ReverseUnicodeMapBuilder.Build(UnicodeMap);

    private Geez1LetterDictionary()
    {
    }

    public bool TryGetValue(string syllable, out string unicodeChar)
    {
        if (UnicodeMap.TryGetValue(syllable, out var result))
        {
            unicodeChar = result;
            return true;
        }

        unicodeChar = "?";
        return false;
    }
}
