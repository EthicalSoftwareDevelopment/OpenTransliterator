namespace ArchaicLinguistics.TheTransliterator.Domain.Transliterators.StrategyPatterns
{
    public class PhoenicianTransliterationStrategy : ITransliterationStrategy
    {
        public IEnumerable<string> TransliterateFromLatinEnglishToUnicode(string input)
        {
            return PhoenicianTransliterator.TransliterateToUnicode(input);
        }

        public IEnumerable<string> TransliterateFromUnicodeToLatinEnglish(string input)
        {
            return PhoenicianTransliterator.TransliterateFromUnicodeToLatinEnglish(input);
        }
    }
}

