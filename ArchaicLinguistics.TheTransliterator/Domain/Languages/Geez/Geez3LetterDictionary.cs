using ArchaicLinguistics.TheTransliterator.Domain.Utilities;

namespace ArchaicLinguistics.TheTransliterator.Domain.Languages.Geez;

public class Geez3LetterDictionary
{
    private static readonly Geez3LetterDictionary Instance = new Geez3LetterDictionary();
    public static readonly Dictionary<string, string> UnicodeMap = new Dictionary<string, string>
    {
        {"daa", "\u12DB"}, // ዛ (closest for long 'a')
        {"dee", "\u12DC"}, // ዜ (closest for long 'e')
        {"faa", "\u134F"}, // ፏ (closest for long 'a')
        {"fee", "\u1350"}, // ፐ (closest for long 'e')
        {"gaa", "\u130B"}, // ጋ (closest for long 'a')
        {"gee", "\u130C"}, // ጌ (closest for long 'e')
        {"haa", "\u120F"},
        {"hee", "\u1210"},
        {"laa", "\u1215"},
        {"lee", "\u1216"},
        {"paa", "\u1353"}, // ፓ (closest for long 'a')
        {"pee", "\u1354"}, // ፔ (closest for long 'e')
        {"taa", "\u1277"}, // ቷ (closest for long 'a')
        {"tee", "\u1278"}, // ቸ (closest for long 'e')
        {"waa", "\u1209"},
        {"wee", "\u120A"}
    };

    public static readonly Dictionary<string, string> ReverseUnicodeMap = ReverseUnicodeMapBuilder.Build(UnicodeMap);

    private Geez3LetterDictionary()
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
