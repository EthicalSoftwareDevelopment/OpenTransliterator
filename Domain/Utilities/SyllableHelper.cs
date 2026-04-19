namespace ArchaicLinguistics.TheTransliterator.Domain.Utilities;

public class SyllableHelper
{
    public static bool TryGetValue(Dictionary<string,string> unicodeMap, string syllable, out string unicodeChar)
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