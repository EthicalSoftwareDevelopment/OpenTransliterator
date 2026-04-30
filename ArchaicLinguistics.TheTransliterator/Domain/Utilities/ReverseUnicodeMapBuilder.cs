namespace ArchaicLinguistics.TheTransliterator.Domain.Utilities;

public static class ReverseUnicodeMapBuilder
{
    public static Dictionary<string, string> Build(
        IReadOnlyDictionary<string, string> unicodeMap,
        IReadOnlyDictionary<string, string>? canonicalOverrides = null,
        IEnumerable<string>? valuesToSkip = null)
    {
        var skipValues = valuesToSkip is null ? null : new HashSet<string>(valuesToSkip);
        var reverse = new Dictionary<string, string>();

        foreach (var kvp in unicodeMap)
        {
            if (skipValues?.Contains(kvp.Value) == true)
            {
                continue;
            }

            reverse.TryAdd(kvp.Value, kvp.Key);
        }

        if (canonicalOverrides is null)
        {
            return reverse;
        }

        foreach (var kvp in canonicalOverrides)
        {
            if (skipValues?.Contains(kvp.Key) == true)
            {
                continue;
            }

            reverse[kvp.Key] = kvp.Value;
        }

        return reverse;
    }
}

