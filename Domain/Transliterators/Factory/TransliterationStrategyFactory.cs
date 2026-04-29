using ArchaicLinguistics.TheTransliterator.Domain.Enums;
using ArchaicLinguistics.TheTransliterator.Domain.Transliterators.StrategyPatterns;

namespace ArchaicLinguistics.TheTransliterator.Domain.Transliterators.Factory
{

    public interface ITransliterationStrategyFactory
    {
        ITransliterationStrategy GetStrategy(UnicodeAlphabets alphabet);
    }

    public class TransliterationStrategyFactory : ITransliterationStrategyFactory
    {
        private readonly IServiceProvider _provider;
        private readonly Dictionary<UnicodeAlphabets, Type> _map;
        private readonly string _defaultStrategyKey;

        public TransliterationStrategyFactory(IServiceProvider provider, string defaultStrategyKey)
        {
            _provider = provider;
            _defaultStrategyKey = defaultStrategyKey;
            _map = new Dictionary<UnicodeAlphabets, Type>
            {
                { UnicodeAlphabets.BabylonianAkkadianCuneiform, typeof(CuneiformTransliterationStrategy) },
                { UnicodeAlphabets.Cyrillic, typeof(CyrillicTransliterationStrategy) },
                { UnicodeAlphabets.Greek, typeof(GreekTransliterationStrategy) },
                { UnicodeAlphabets.Geez , typeof(GeezTransliterationStrategy) },
                { UnicodeAlphabets.Kana, typeof(KanaTransliterationStrategy) },
                { UnicodeAlphabets.Phoenician, typeof(PhoenicianTransliterationStrategy) },
                { UnicodeAlphabets.LinearB, typeof(LinearBTransliterationStrategy) },
            };
        }

        public ITransliterationStrategy GetStrategy(UnicodeAlphabets alphabet)
        {
            System.Diagnostics.Debug.WriteLine($"GetStrategy called with: {alphabet} ({alphabet.GetType()})");
            foreach (var key in _map.Keys)
            {
                System.Diagnostics.Debug.WriteLine($"Map key: {key} ({key.GetType()})");
            }
            if (_map.TryGetValue(alphabet, out var type))
                return (ITransliterationStrategy)_provider.GetService(type)!;
            // fallback to default
            foreach (var kvp in _map)
            {
                if (kvp.Value.Name.StartsWith(_defaultStrategyKey, StringComparison.OrdinalIgnoreCase))
                    return (ITransliterationStrategy)_provider.GetService(kvp.Value)!;
            }
            throw new InvalidOperationException("No transliteration strategy found.");
        }
    }
}