namespace ArchaicLinguistics.TheTransliterator.Domain.Transliterators.StrategyPatterns;

public class CyrillicTransliterationStrategy : ITransliterationStrategy
{
    public IEnumerable<string> TransliterateFromLatinEnglishToUnicode(string input)
    {
        return CyrillicTransliterator.TransliterateToUnicode(input);
    }

    public IEnumerable<string> TransliterateFromUnicodeToLatinEnglish(string input)
    {
        return CyrillicTransliterator.TransliterateFromUnicodeToLatinEnglish(input);
    }
}