namespace ArchaicLinguistics.TheTransliterator.Domain.Transliterators.StrategyPatterns
{
    public interface ITransliterationStrategy
    {
        IEnumerable<string> Transliterate(string input);
    }
}
