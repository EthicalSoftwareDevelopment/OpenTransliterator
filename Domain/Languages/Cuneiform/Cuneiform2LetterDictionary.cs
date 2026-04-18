namespace ArchaicLinguistics.TheTransliterator.Cuneiform;

// Singleton for 2-letter keys
public class Cuneiform2LetterDictionary
{
    private static readonly Cuneiform2LetterDictionary Instance = new Cuneiform2LetterDictionary();
    public static Cuneiform2LetterDictionary InstanceAccessor => Instance;
    public readonly Dictionary<string, string> UnicodeMap;

    private Cuneiform2LetterDictionary()
    {
        UnicodeMap = new Dictionary<string, string>
        {
            // 2-letter syllables, alphabetically ordered, no duplicates
            { "a ", "\U00012000" },
            { "aa", "\U00012000" }, // CUNEIFORM SIGN AL (approximate, double 'a')
            { "ab", "\U00012001" },
            { "ac", "\U00012001" }, // CUNEIFORM SIGN AB (closest for 'ac')
            { "ad", "\U00012003" },
            { "af", "\U00012001" }, // CUNEIFORM SIGN AB (closest for 'af')
            { "aj", "?" }, // unknown
            { "ak", "\U00012005" },
            { "al", "\U00012000" },
            { "am", "\U00012007" },
            { "an", "\U0001200A" },
            { "ar", "\U0001200C" },
            { "as", "\U0001200E" },
            { "at", "\U0001200F" },
            { "az", "\U00012001" }, // CUNEIFORM SIGN AB (closest for 'az')
            { "ay", "\U0001236D" }, // CUNEIFORM SIGN YA (approximate)
            { "b ", "\U00012038" }, // CUNEIFORM SIGN BA (for 'b')
            { "ba", "\U00012038" },
            { "bc", "\U00012038" }, // CUNEIFORM SIGN BA (for 'b' + 'c')
            { "be", "\U0001203C" },
            { "bi", "\U0001201A" },
            { "bj", "?" }, // unknown
            { "bu", "\U0001201D" },
            { "bz", "\U00012038" }, // CUNEIFORM SIGN BA (for 'b' + 'z')
            { "c ", "\U000121A7" }, // CUNEIFORM SIGN KA (for 'c')
            { "ck", "\U000121A7" },
            { "cj", "?" }, // unknown
            { "cz", "\U000121A7" }, // CUNEIFORM SIGN KA (for 'c' + 'z')
            { "d ", "\U000120B8" }, // CUNEIFORM SIGN DA (for 'd')
            { "da", "\U000120B8" },
            { "di", "\U000120C8" },
            { "dj", "?" }, // unknown
            { "do", "\U00012038" },
            { "du", "\U000120D6" },
            { "ds", "\U000120B8" },
            { "dz", "\U000120B8" }, // CUNEIFORM SIGN DA (for 'd' + 'z')
            { "e ", "\U000120F0" },
            { "eb", "\U000120F0" },
            { "eg", "\U000120F0" },
            { "ej", "?" }, // unknown
            { "el", "\U000120F0" },
            { "em", "\U000120F0" },
            { "en", "\U000120F2" },
            { "er", "\U000120F4" },
            { "es", "\U000120F6" },
            { "et", "\U000120F0" }, // CUNEIFORM SIGN E (approximate)
            { "ez", "\U000120F0" }, // CUNEIFORM SIGN E (for 'e' + 'z')
            { "fe", "\U000121A8" },
            { "fi", "\U0001208F" },
            { "fj", "?" }, // unknown
            { "fr", "\U0001201A" },
            { "fz", "\U000121A8" }, // CUNEIFORM SIGN LI (for 'f' + 'z')
            { "ga", "\U00012086" },
            { "g ", "\U00012086" },
            { "gi", "\U0001208F" },
            { "gj", "?" }, // unknown
            { "go", "\U00012086" },
            { "gs", "\U0001201A" },
            { "gu", "\U000120A0" },
            { "gz", "\U00012086" }, // CUNEIFORM SIGN GA (for 'g' + 'z')
            { "ha", "\U0001211C" },
            { "h ", "\U0001211C" }, // CUNEIFORM SIGN HA (for 'h')
            { "he", "\U0001211F" },
            { "hi", "\U0001211F" },
            { "hj", "?" }, // unknown
            { "ho", "\U0001211C" },
            { "hu", "\U0001212D" },
            { "hz", "\U0001211C" }, // CUNEIFORM SIGN HA (for 'h' + 'z')
            { "i ", "\U000120F0" },
            { "ie", "\U000121A8" },
            { "ij", "?" }, // unknown
            { "il", "\U000120B6" },
            { "im", "\U000120B7" },
            { "in", "\U000120B9" },
            { "ir", "\U000120BB" },
            { "is", "\U000120BD" },
            { "iv", "\U000120BD" },
            { "iz", "\U000120F0" }, // CUNEIFORM SIGN E (for 'i' + 'z')
            { "j ", "?" }, // unknown
            { "ja", "?" }, // unknown
            { "je", "?" }, // unknown
            { "ji", "?" }, // unknown
            { "jo", "?" }, // unknown
            { "ju", "?" }, // unknown
            { "ka", "\U000121A7" },
            { "ke", "\U000121B0" },
            { "ki", "\U000121B5" },
            { "kj", "?" }, // unknown
            { "ku", "\U000121C2" },
            { "k ", "\U000121A7" }, // CUNEIFORM SIGN KA (for 'k')
            { "la", "\U000121A0" },
            { "le", "\U000121A8" },
            { "li", "\U000121A8" },
            { "lj", "?" }, // unknown
            { "ll", "\U00012000" },
            { "l ", "\U000121A0" },
            { "lu", "\U000121B8" },
            { "ma", "\U00012140" },
            { "m ", "\U00012140" }, // CUNEIFORM SIGN MA (for 'm')
            { "me", "\U0001214A" },
            { "mi", "\U0001214F" },
            { "mj", "?" }, // unknown
            { "mu", "\U0001215A" },
            { "my", "\U00012140" },
            { "na", "\U00012200" },
            { "nd", "\U000122D0" },
            { "ne", "\U000121A8" },
            { "ng", "\U0001208B" },
            { "ni", "\U00012200" },
            { "nj", "?" }, // unknown
            { "no", "\U00012200" },
            { "nu", "\U0001221A" },
            { "n ", "\U00012200" }, // CUNEIFORM SIGN NA (for 'n')
            { "nz", "\U00012200" }, // CUNEIFORM SIGN NA (for 'n' + 'z')
            { "o ", "\U000120F0" },
            { "od", "\U00012003" },
            { "on", "\U0001200A" },
            { "op", "\U00012280" }, // CUNEIFORM SIGN PA (p sound)
            { "os", "\U0001200E" },
            { "ot", "\U0001200F" },
            { "ou", "\U000120F0" }, // CUNEIFORM SIGN E (approximate for vowel)
            { "pa", "\U00012280" },
            { "p ", "\U00012280" }, // CUNEIFORM SIGN PA (for 'p')
            { "pe", "\U0001228A" },
            { "pi", "\U0001228F" },
            { "pj", "?" }, // unknown
            { "pu", "\U0001229A" },
            { "q ", "?" }, // unknown
            { "ra", "\U000122D0" },
            { "re", "\U000122E0" },
            { "ri", "\U000122E0" },
            { "rs", "\U000122D0" }, // CUNEIFORM SIGN RA (r sound)
            { "rt", "\U000122D0" }, // CUNEIFORM SIGN RA (r sound)
            { "ru", "\U000122F6" },
            { "s?", "\U0001230D" },
            { "sa", "\U0001230D" },
            { "sb", "\U0001230D" }, // CUNEIFORM SIGN SA (s sound)
            { "si", "\U0001231B" },
            { "sj", "?" }, // unknown
            { "su", "\U0001232A" },
            { "sw", "\U0001232A" }, // CUNEIFORM SIGN SU (s sound)
            { "t ", "\U00012354" },
            { "ta", "\U00012354" },
            { "te", "\U0001235A" },
            { "th", "\U0001235A" },
            { "ti", "\U0001235F" },
            { "ts", "\U00012354" }, // CUNEIFORM SIGN TA (t sound)
            { "tt", "\U00012354" },
            { "tu", "\U0001236A" },
            { "u ", "\U000120F0" }, // CUNEIFORM SIGN E (approximate for vowel)
            { "ur", "\U000122F6" },
            { "ve", "\U000121A8" },
            { "v ", "\U000121A8" }, // CUNEIFORM SIGN VE (for 'v')
            { "wa", "\U0001236D" },
            { "we", "\U0001236D" },
            { "wh", "\U0001211C" }, // CUNEIFORM SIGN HA (h sound)
            { "wi", "\U0001236D" },
            { "wo", "\U0001236D" },
            { "wu", "\U0001236D" },
            { "x ", "?" }, // unknown
            { "y ", "\U0001236D" },
            { "ya", "\U0001236D" },
            { "ye", "\U0001236D" },
            { "yi", "\U0001236D" },
            { "yo", "\U0001236D" },
            { "z ", "?" }, // unknown
            { "za", "?" }, // unknown
            { "ze", "?" }, // unknown
            { "zi", "?" }, // unknown
            { "zo", "?" }, // unknown
            { "zu", "?" }, // unknown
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

