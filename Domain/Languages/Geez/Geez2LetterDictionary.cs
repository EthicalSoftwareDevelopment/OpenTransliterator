namespace ArchaicLinguistics.TheTransliterator.Domain.Languages.Geez;

public class Geez2LetterDictionary
{
    private static readonly Geez2LetterDictionary Instance = new Geez2LetterDictionary();
    public static readonly Dictionary<string, string> UnicodeMap = new Dictionary<string, string>
    {
        {"aa", "\u1203"},
        {"da", "\u12F3"},
        {"de", "\u12F5"},
        {"di", "\u12F4"},
        {"do", "\u12F6"},
        {"du", "\u12F2"},
        {"ee", "\u1204"},
        {"fa", "\u134B"},
        {"fe", "\u134D"},
        {"fi", "\u134C"},
        {"fo", "\u134E"},
        {"fu", "\u134A"},
        {"ga", "\u1308"},
        {"ge", "\u130A"},
        {"gi", "\u1309"},
        {"go", "\u130C"},
        {"gu", "\u1307"},
        {"ha", "\u120C"},
        {"he", "\u1211"},
        {"hi", "\u120E"},
        {"ho", "\u1206"},
        {"hu", "\u120D"},
        {"la", "\u1212"},
        {"le", "\u1217"},
        {"li", "\u1214"},
        {"lo", "\u1216"},
        {"lu", "\u1213"},
        {"pa", "\u1353"},
        {"pe", "\u1354"},
        {"pi", "\u1351"},
        {"po", "\u1356"},
        {"pu", "\u1350"},
        {"ta", "\u1273"},
        {"te", "\u1275"},
        {"ti", "\u1274"},
        {"to", "\u1276"},
        {"tu", "\u1272"},
        {"wa", "\u1206"},
        {"we", "\u120B"},
        {"wi", "\u1208"},
        {"wo", "\u12CE"},
        {"wu", "\u1207"}
    };

    public static readonly Dictionary<string, string> ReverseUnicodeMap = CreateReverseUnicodeMap();

    private static Dictionary<string, string> CreateReverseUnicodeMap()
    {
        var reverse = new Dictionary<string, string>();

        foreach (var kvp in UnicodeMap)
        {
            reverse.TryAdd(kvp.Value, kvp.Key);
        }

        return reverse;
    }

    private Geez2LetterDictionary()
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
