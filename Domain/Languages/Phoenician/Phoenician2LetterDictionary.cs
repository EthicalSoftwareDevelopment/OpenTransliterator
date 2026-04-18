namespace ArchaicLinguistics.TheTransliterator.Domain.Languages.Phoenician;

public class Phoenician2LetterDictionary
{
    private static readonly Phoenician2LetterDictionary Instance = new Phoenician2LetterDictionary();
    public static Phoenician2LetterDictionary InstanceAccessor => Instance;
    public readonly Dictionary<string, string> UnicodeMap;

    private Phoenician2LetterDictionary()
    {
        UnicodeMap = new Dictionary<string, string>
        {
            {"ts", "\U00010911"}, // Tsade
            {"sh", "\U00010914"}, // Shin
            {"th", "\U00010915"}  // Taw
        };
    }
}

