namespace ArchaicLinguistics.TheTransliterator.Domain.Transliterators.StrategyPatterns
{
    public interface ITransliterationStrategy
    {
        IEnumerable<string> TransliterateFromLatinEnglishToUnicode(string input);
        IEnumerable<string> TransliterateFromUnicodeToLatinEnglish(string input);
    }
}
