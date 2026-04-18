namespace SumeroAkkadian.CuneiformGenerator.Cyrillic;

// Singleton for 2-letter keys
public class CyrillicDictionary
{
    private static readonly CyrillicDictionary Instance = new CyrillicDictionary();
    public static CyrillicDictionary InstanceAccessor => Instance;
    public readonly Dictionary<string, string> UnicodeMap;

    private CyrillicDictionary()
    {
        UnicodeMap = new Dictionary<string, string>
        {
            
            { "a ", "\U00012000" },
            { "b ", "\U00012038" },
            { "c ", "\U000121A7" },
            { "d ", "\U000120B8" },
            { "e ", "\U000120F0" },
            { "f ", "\U00012001" }, // CUNEIFORM SIGN AB (closest for 'f')
            { "g ", "\U000120F0" }, // CUNEIFORM SIGN E (approximate for 'g')
            { "h ", "\U0001200C" }, // CUNEIFORM SIGN AR (closest for 'h')
            { "i ", "\U0001201A" },
            { "j ", "?" }, // unknown
            { "k ", "\U000121A7" },
            { "l ", "\U00012000" }, // CUNEIFORM SIGN AL (approximate for 'l')
            { "m ", "\U00012007" },
            { "n ", "\U0001200A" },
            { "o ", "\U00012038" }, // CUNEIFORM SIGN BA (for 'o')
            { "p ", "\U0001203C" },
            { "q ", "\U000121A7" }, // CUNEIFORM SIGN KA (for 'q')
            { "r ", "\U0001200C" },
            { "s ", "\U0001200E" },
            { "t ", "\U0001200F" },
            { "u ", "\U0001201D" },
            { "v ", "\U00012001" }, // CUNEIFORM SIGN AB (closest for 'v')
            { "w ", "\U0001236D" }, // CUNEIFORM SIGN YA (approximate for 'w')
            { "x ", "\U000121A7" }, // CUNEIFORM SIGN KA (for 'x')
            { "y ", "\U0001236D" }, // CUNEIFORM SIGN YA (approximate for 'y')
            { "z ", "\U00012001" }  // CUNEIFORM SIGN AB (closest for 'z')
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

