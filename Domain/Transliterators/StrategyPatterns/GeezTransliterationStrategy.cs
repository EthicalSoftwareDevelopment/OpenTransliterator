namespace ArchaicLinguistics.TheTransliterator.Domain.Transliterators.StrategyPatterns
{
    public class GeezTransliterationStrategy : ITransliterationStrategy
    {
        public IEnumerable<string> TransliterateFromLatinEnglishToUnicode(string input)
        {
            return GeezTransliterator.TransliterateToUnicode(input);
        }

        public IEnumerable<string> TransliterateFromUnicodeToLatinEnglish(string input)
        {
            return GeezTransliterator.TransliterateFromUnicodeToEnglishLatin(input);
        }
    }
}

