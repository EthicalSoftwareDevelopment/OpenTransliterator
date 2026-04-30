using ArchaicLinguistics.TheTransliterator.Domain.Utilities;

namespace ArchaicLinguistics.TheTransliterator.Domain.Languages.Kana;

public static class Kana2LetterDictionary
{
    public static readonly Dictionary<string, string> UnicodeMap = new Dictionary<string, string>
    {
        // K row
        {"ka", "か"}, {"ki", "き"}, {"ku", "く"}, {"ke", "け"}, {"ko", "こ"},
        // S row
        {"sa", "さ"}, {"shi", "し"}, {"su", "す"}, {"se", "せ"}, {"so", "そ"},
        // T row
        {"ta", "た"}, {"chi", "ち"}, {"tsu", "つ"}, {"te", "て"}, {"to", "と"},
        // N row
        {"na", "な"}, {"ni", "に"}, {"nu", "ぬ"}, {"ne", "ね"}, {"no", "の"},
        // H row
        {"ha", "は"}, {"hi", "ひ"}, {"fu", "ふ"}, {"he", "へ"}, {"ho", "ほ"},
        // M row
        {"ma", "ま"}, {"mi", "み"}, {"mu", "む"}, {"me", "め"}, {"mo", "も"},
        // Y row
        {"ya", "や"}, {"yu", "ゆ"}, {"yo", "よ"},
        // R row
        {"ra", "ら"}, {"ri", "り"}, {"ru", "る"}, {"re", "れ"}, {"ro", "ろ"},
        // W row
        {"wa", "わ"}, {"wo", "を"},
        // Voiced G row
        {"ga", "が"}, {"gi", "ぎ"}, {"gu", "ぐ"}, {"ge", "げ"}, {"go", "ご"},
        // Voiced Z row
        {"za", "ざ"}, {"ji", "じ"}, {"zu", "ず"}, {"ze", "ぜ"}, {"zo", "ぞ"},
        // Voiced D row
        {"da", "だ"}, {"di", "ぢ"}, {"du", "づ"}, {"de", "で"}, {"do", "ど"},
        // Voiced B row
        {"ba", "ば"}, {"bi", "び"}, {"bu", "ぶ"}, {"be", "べ"}, {"bo", "ぼ"},
        // Voiced P row
        {"pa", "ぱ"}, {"pi", "ぴ"}, {"pu", "ぷ"}, {"pe", "ぺ"}, {"po", "ぽ"}
    };

    public static readonly Dictionary<string, string> ReverseUnicodeMap = ReverseUnicodeMapBuilder.Build(UnicodeMap);
}
