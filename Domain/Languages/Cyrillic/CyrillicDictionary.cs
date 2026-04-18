namespace ArchaicLinguistics.TheTransliterator.Domain.Languages.Cyrillic;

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
            
            {"a", "\u0430"}, {"b", "\u0431"}, {"v", "\u0432"}, {"g", "\u0433"}, {"d", "\u0434"},
            {"e", "\u0435"}, {"yo", "\u0451"}, {"zh", "\u0436"}, {"z", "\u0437"}, {"i", "\u0438"},
            {"j", "\u0439"}, {"k", "\u043A"}, {"l", "\u043B"}, {"m", "\u043C"}, {"n", "\u043D"},
            {"o", "\u043E"}, {"p", "\u043F"}, {"r", "\u0440"}, {"s", "\u0441"}, {"t", "\u0442"},
            {"u", "\u0443"}, {"f", "\u0444"}, {"h", "\u0445"}, {"c", "\u0446"}, {"ch", "\u0447"},
            {"sh", "\u0448"}, {"shch", "\u0449"}, {"y", "\u044B"}, {"'", "\u044C"}, 
            {"e'", "\u044D"}, {"yu", "\u044E"}, {"ya", "\u044F"}
        };
    }
}

