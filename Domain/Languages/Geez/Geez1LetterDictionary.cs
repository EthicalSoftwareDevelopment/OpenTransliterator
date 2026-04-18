namespace ArchaicLinguistics.TheTransliterator.Domain.Languages.Geez;

public class Geez1LetterDictionary
{
    private static readonly Geez1LetterDictionary Instance = new Geez1LetterDictionary();
    public static Geez1LetterDictionary InstanceAccessor => Instance;
    public readonly Dictionary<string, string> UnicodeMap;

    private Geez1LetterDictionary()
    {
        UnicodeMap = new Dictionary<string, string>
        {
            {"a", "\u1200"},
            {"e", "\u1205"},
            {"i", "\u1202"},
            {"o", "\u1206"},
            {"u", "\u1201"}
        };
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

