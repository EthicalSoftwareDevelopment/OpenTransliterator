namespace SumeroAkkadian.CuneiformGenerator.Domain.Languages.Phoenician;

public class PhoenicianDictionary
{
    private static readonly PhoenicianDictionary Instance = new PhoenicianDictionary();
    public static PhoenicianDictionary InstanceAccessor => Instance;
    public readonly Dictionary<string, string> UnicodeMap;

    private PhoenicianDictionary()
    {
        UnicodeMap = new Dictionary<string, string>
        {
            {"a", "\U00010900"}, // Aleph
            {"b", "\U00010901"}, // Beth
            {"g", "\U00010902"}, // Gimel
            {"d", "\U00010903"}, // Daleth
            {"h", "\U00010904"}, // He
            {"w", "\U00010905"}, // Waw
            {"z", "\U00010906"}, // Zayin
            {"x", "\U00010907"}, // Heth
            {"t", "\U00010908"}, // Teth
            {"y", "\U00010909"}, // Yodh
            {"k", "\U0001090A"}, // Kaph
            {"l", "\U0001090B"}, // Lamedh
            {"m", "\U0001090C"}, // Mem
            {"n", "\U0001090D"}, // Nun
            {"s", "\U0001090E"}, // Samekh
            {"ayin", "\U0001090F"}, // Ayin
            {"p", "\U00010910"}, // Pe
            {"ts", "\U00010911"}, // Tsade
            {"q", "\U00010912"}, // Qoph
            {"r", "\U00010913"}, // Resh
            {"sh", "\U00010914"}, // Shin
            {"th", "\U00010915"}  // Taw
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