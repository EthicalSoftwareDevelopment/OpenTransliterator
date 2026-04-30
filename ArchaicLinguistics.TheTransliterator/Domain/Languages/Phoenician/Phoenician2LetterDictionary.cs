using ArchaicLinguistics.TheTransliterator.Domain.Utilities;

namespace ArchaicLinguistics.TheTransliterator.Domain.Languages.Phoenician;

public class Phoenician2LetterDictionary
{
    private static readonly Phoenician2LetterDictionary Instance = new Phoenician2LetterDictionary();
    public static Phoenician2LetterDictionary InstanceAccessor => Instance;
    public static readonly Dictionary<string, string> UnicodeMap = new Dictionary<string, string>
    {
        {"ts", "\U00010911"}, // Tsade
        {"sh", "\U00010914"}, // Shin
        {"th", "\U00010915"}  // Taw
    };

    public static readonly Dictionary<string, string> ReverseUnicodeMap = ReverseUnicodeMapBuilder.Build(UnicodeMap);

    private Phoenician2LetterDictionary()
    {
    }
}
