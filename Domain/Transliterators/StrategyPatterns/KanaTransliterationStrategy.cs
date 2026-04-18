namespace ArchaicLinguistics.TheTransliterator.Domain.Transliterators.StrategyPatterns
{
    public class KanaTransliterationStrategy : ITransliterationStrategy
    {
        public IEnumerable<string> Transliterate(string input)
        {
            return KanaTransliterator.TransliterateToUnicode(input);
        }
    }
}

