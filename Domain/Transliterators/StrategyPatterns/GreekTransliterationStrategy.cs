namespace SumeroAkkadian.CuneiformGenerator.Domain.Transliterators.StrategyPatterns
{
    public class GreekTransliterationStrategy : ITransliterationStrategy
    {
        public IEnumerable<string> Transliterate(string input)
        {
            return GreekTransliterator.TransliterateToUnicode(input);
        }
    }
}

