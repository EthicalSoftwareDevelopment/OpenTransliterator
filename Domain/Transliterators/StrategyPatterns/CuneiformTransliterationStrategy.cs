namespace ArchaicLinguistics.TheTransliterator.Domain.Transliterators.StrategyPatterns
{
    public class CuneiformTransliterationStrategy : ITransliterationStrategy
    {
        public IEnumerable<string> Transliterate(string input)
        {
            return CuneiformTransliterator.TransliterateToUnicode(input);
        }
    }
}

