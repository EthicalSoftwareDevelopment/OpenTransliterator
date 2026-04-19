using System.Collections.Generic;
using System.Linq;

namespace ArchaicLinguistics.TheTransliterator.Domain.Languages.LinearB;

public class LinearB1LetterDictionary
{
    private static readonly LinearB1LetterDictionary Instance = new LinearB1LetterDictionary();
    public static LinearB1LetterDictionary InstanceAccessor => Instance;
    public static readonly Dictionary<string, string> UnicodeMap = new Dictionary<string, string>
    {
        {"a", "\U00010000"}, // Linear B Syllable B008 A
        {"e", "\U00010001"}, // Linear B Syllable B038 E
        {"i", "\U00010002"}, // Linear B Syllable B028 I
        {"o", "\U00010003"}, // Linear B Syllable B036 O
        {"u", "\U00010004"}  // Linear B Syllable B032 U
    };

    public static readonly Dictionary<string, string> ReverseUnicodeMap = UnicodeMap.ToDictionary(kvp => kvp.Value, kvp => kvp.Key);

    private LinearB1LetterDictionary()
    {
    }

    public bool TryGetValue(Dictionary<string,string> unicodeMap, string syllable, out string unicodeChar)
    {
        if (unicodeMap.TryGetValue(syllable, out var result))
        {
            unicodeChar = result;
            return true;
        }

        unicodeChar = "?";
        return false;
    }
}
