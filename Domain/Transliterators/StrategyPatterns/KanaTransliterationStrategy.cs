namespace ArchaicLinguistics.TheTransliterator.Domain.Transliterators.StrategyPatterns
{
    public class KanaTransliterationStrategy : ITransliterationStrategy
    {
        public IEnumerable<string> TransliterateFromLatinEnglishToUnicode(string input)
        {
            return KanaTransliterator.TransliterateToUnicode(input);
        }

        public IEnumerable<string> TransliterateFromUnicodeToLatinEnglish(string input)
        {
            return KanaTransliterator.TransliterateFromUnicodeToLatinEnglish(input);
        }
    }
}
