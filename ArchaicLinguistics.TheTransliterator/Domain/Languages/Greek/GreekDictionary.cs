using ArchaicLinguistics.TheTransliterator.Domain.Utilities;

namespace ArchaicLinguistics.TheTransliterator.Domain.Languages.Greek;

public class GreekDictionary
{
    private static readonly GreekDictionary Instance = new GreekDictionary();
    public static GreekDictionary InstanceAccessor => Instance;
    public static readonly Dictionary<string, string> UnicodeMap = new Dictionary<string, string>
    {
        { " ", "\u0387" }, // ανο τελια
        { "a", "\u03B1" }, // α
        { "b", "\u03B2" }, // β
        { "g", "\u03B3" }, // γ
        { "d", "\u03B4" }, // δ
        { "e", "\u03B5" }, // ε
        { "z", "\u03B6" }, // ζ
        { "h", "\u03B7" }, // η
        { "q", "\u03B8" }, // θ
        { "i", "\u03B9" }, // ι
        { "k", "\u03BA" }, // κ
        { "l", "\u03BB" }, // λ
        { "m", "\u03BC" }, // μ
        { "n", "\u03BD" }, // ν
        { "x", "\u03BE" }, // ξ
        { "o", "\u03BF" }, // ο
        { "p", "\u03C0" }, // π
        { "r", "\u03C1" }, // ρ
        { "s", "\u03C3" }, // σ
        { "t", "\u03C4" }, // τ
        { "u", "\u03C5" }, // υ
        { "f", "\u03C6" }, // φ
        { "c", "\u03C7" }, // χ
        { "y", "\u03C8" }, // ψ
        { "w", "\u03C9" }  // ω
    };

    public static readonly Dictionary<string, string> ReverseUnicodeMap = ReverseUnicodeMapBuilder.Build(UnicodeMap);

    private GreekDictionary()
    {
    }

    public bool TryGetValue(Dictionary<string,string> unicodeMap, string syllable, out string unicodeChar)
    {
        if (unicodeMap.TryGetValue(syllable, out var result))
        {
            unicodeChar = result;
            return true;
        }

        unicodeChar = "?";
        return false;
    }
}
