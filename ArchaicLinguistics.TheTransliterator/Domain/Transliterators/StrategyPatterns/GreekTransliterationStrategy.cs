namespace ArchaicLinguistics.TheTransliterator.Domain.Transliterators.StrategyPatterns
{
    public class GreekTransliterationStrategy : ITransliterationStrategy
    {
        public IEnumerable<string> TransliterateFromLatinEnglishToUnicode(string input)
        {
            return GreekTransliterator.TransliterateToUnicode(input);
        }

        public IEnumerable<string> TransliterateFromUnicodeToLatinEnglish(string input)
        {
            return GreekTransliterator.TransliterateFromUnicodeToLatinEnglish(input);
        }
    }
}
