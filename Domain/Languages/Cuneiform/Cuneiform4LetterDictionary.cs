namespace ArchaicLinguistics.TheTransliterator.Cuneiform;

// Singleton for 3-letter keys
public class Cuneiform4LetterDictionary
{
    private static readonly Cuneiform4LetterDictionary Instance = new Cuneiform4LetterDictionary();
    public static Cuneiform4LetterDictionary InstanceAccessor => Instance;
    public readonly Dictionary<string, string> UnicodeMap;

    private Cuneiform4LetterDictionary()
    {
        UnicodeMap = new Dictionary<string, string>
        {
            { "weir", "\U000120BB" }, // Placeholder: CUNEIFORM SIGN IR (review, truncated to 3 letters if needed)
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