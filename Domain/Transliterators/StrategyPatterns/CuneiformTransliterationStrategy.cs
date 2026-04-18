namespace ArchaicLinguistics.TheTransliterator.Domain.Transliterators.StrategyPatterns
{
    public class CuneiformTransliterationStrategy : ITransliterationStrategy
    {
        public IEnumerable<string> TransliterateFromLatinEnglishToUnicode(string input)
        {
            return CuneiformTransliterator.TransliterateToUnicode(input);
        }

        public IEnumerable<string> TransliterateFromUnicodeToLatinEnglish(string input)
        {
            return CuneiformTransliterator.TransliterateToUnicode(input);
        }
    }
}

