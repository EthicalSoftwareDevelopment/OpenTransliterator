using ArchaicLinguistics.TheTransliterator.Domain.Utilities;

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

    public static readonly Dictionary<string, string> ReverseUnicodeMap =
        ReverseUnicodeMapBuilder.Build(
            UnicodeMap,
            new Dictionary<string, string>
            {
                { "\U00010905", "w" },
                { "\U00010909", "y" }
            },
            new[] { "\u0387" });

    private Phoenician1LetterDictionary()
    {
    }
}