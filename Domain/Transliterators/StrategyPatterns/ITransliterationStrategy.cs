namespace SumeroAkkadian.CuneiformGenerator.Domain.Transliterators.StrategyPatterns
{
    public interface ITransliterationStrategy
    {
        IEnumerable<string> Transliterate(string input);
    }
}
