namespace ArchaicLinguistics.TheTransliterator.Domain.Languages.Phoenician;

public class Phoenician1LetterDictionary
{
    private static readonly Phoenician1LetterDictionary Instance = new Phoenician1LetterDictionary();
    public static Phoenician1LetterDictionary InstanceAccessor => Instance;
    public static readonly Dictionary<string, string> UnicodeMap = new Dictionary<string, string>
    {
        {" ", "\u0387" }, // ανο τελια in absence of Phoenecian equivalent
        {"a", "\U00010900"}, // Aleph
        {"b", "\U00010901"}, // Beth
        {"c", "\U00010911"}, // Tsade (ṣ)
        {"d", "\U00010903"}, // Daleth
        {"e", "\U0001090F"}, // Ayin (ʿ)
        {"g", "\U00010902"}, // Gimel
        {"h", "\U00010904"}, // He
        {"i", "\U00010909"}, // I as Yodh
        {"j", "\U00010909"}, // J as Yodh
        {"k", "\U0001090A"}, // Kaph
        {"l", "\U0001090B"}, // Lamedh
        {"m", "\U0001090C"}, // Mem
        {"n", "\U0001090D"}, // Nun
        {"p", "\U00010910"}, // Pe
        {"q", "\U00010912"}, // Qoph
        {"r", "\U00010913"}, // Resh
        {"s", "\U0001090E"}, // Samekh
        {"t", "\U00010908"}, // Teth
        {"u", "\U00010905"}, // U as Waw
        {"w", "\U00010905"}, // W as Waw
        {"x", "\U00010907"}, // Heth
        {"y", "\U00010909"}, // Yodh
        {"z", "\U00010906"}  // Zayin
    };

    public static readonly Dictionary<string, string> ReverseUnicodeMap = new Dictionary<string, string>
    {
        { "\U00010900", "a" },
        { "\U00010901", "b" },
        { "\U00010902", "g" },
        { "\U00010903", "d" },
        { "\U00010904", "h" },
        { "\U00010905", "w" }, // canonical reverse form; "u" remains a forward alias
        { "\U00010906", "z" },
        { "\U00010907", "x" },
        { "\U00010908", "t" },
        { "\U00010909", "y" }, // canonical reverse form; "j" remains a forward alias
        { "\U0001090A", "k" },
        { "\U0001090B", "l" },
        { "\U0001090C", "m" },
        { "\U0001090D", "n" },
        { "\U0001090E", "s" },
        { "\U0001090F", "e" },
        { "\U00010910", "p" },
        { "\U00010911", "c" },
        { "\U00010912", "q" },
        { "\U00010913", "r" }
    };

    private Phoenician1LetterDictionary()
    {
    }
}