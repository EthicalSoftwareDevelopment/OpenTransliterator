namespace ArchaicLinguistics.TheTransliterator.Domain.Transliterators.StrategyPatterns
{
    public class PhoenicianTransliterationStrategy : ITransliterationStrategy
    {
        public IEnumerable<string> Transliterate(string input)
        {
            return PhoenicianTransliterator.TransliterateToUnicode(input);
        }
    }
}

