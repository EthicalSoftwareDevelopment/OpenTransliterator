namespace ArchaicLinguistics.TheTransliterator.Domain.Transliterators.StrategyPatterns;

public class CyrillicTransliterationStrategy : ITransliterationStrategy
{
    public IEnumerable<string> Transliterate(string input)
    {
        return CyrillicTransliterator.TransliterateToUnicode(input);
    }
}