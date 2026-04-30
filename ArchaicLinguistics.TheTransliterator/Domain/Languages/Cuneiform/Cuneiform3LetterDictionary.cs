using ArchaicLinguistics.TheTransliterator.Domain.Utilities;

namespace ArchaicLinguistics.TheTransliterator.Domain.Languages.Cuneiform;

// Singleton for 3-letter keys
public class Cuneiform3LetterDictionary
{
    private static readonly Cuneiform3LetterDictionary Instance = new Cuneiform3LetterDictionary();
    public static Cuneiform3LetterDictionary InstanceAccessor => Instance;
    public static readonly Dictionary<string, string> UnicodeMap = new Dictionary<string, string>
    {
        { "ash", "\U00012010" },
        { "bad", "\U00012013" },
        { "bal", "\U00012015" },
        { "bar", "\U00012017" },
        { "but", "\U00012038" }, // Placeholder: CUNEIFORM SIGN BA (review)
        { "dab", "\U000120B8" }, // CUNEIFORM SIGN DAB
        { "dim", "\U000120C8" }, // CUNEIFORM SIGN DIM
        { "dug", "\U000120E2" },
        { "esh", "\U000120F6" }, // CUNEIFORM SIGN ESH
        { "gal", "\U00012089" },
        { "gan", "\U0001208B" },
        { "gar", "\U0001208D" },
        { "gir", "\U00012093" },
        { "gur", "\U000120A3" },
        { "ibg", "\U000120B0" }, // CUNEIFORM SIGN IB (variant, if used)
        { "idg", "\U000120B2" }, // CUNEIFORM SIGN ID (variant, if used)
        { "ikg", "\U000120B4" }, // CUNEIFORM SIGN IK (variant, if used)
        { "ilm", "\U000120B6" }, // CUNEIFORM SIGN IL (variant, if used)
        { "imm", "\U000120B7" }, // CUNEIFORM SIGN IM (variant, if used)
        { "inn", "\U000120B9" }, // CUNEIFORM SIGN IN (variant, if used)
        { "ing", "\U000120B9" }, // CUNEIFORM SIGN IN (variant, if used)
        { "irr", "\U000120BB" }, // CUNEIFORM SIGN IR (variant, if used)
        { "ish", "\U000120BD" },
        { "kal", "\U000121AB" },
        { "kan", "\U000121AD" },
        { "kar", "\U000121AF" },
        { "kur", "\U000121C4" },
        { "lif", "\U000121A8" }, // Placeholder: CUNEIFORM SIGN LI (review)
        { "nin", "\U00012243" },
        { "nun", "\U0001221A" }, // CUNEIFORM SIGN NUN
        { "sag", "\U0001230D" }, // CUNEIFORM SIGN SAG (if not already present)
        { "sig", "\U0001231B" }, // CUNEIFORM SIGN SIG (if not already present)
        { "suk", "\U0001232A" }, // CUNEIFORM SIGN SUK (if not already present)
        { "ton", "\U0001200A" }, // Placeholder: CUNEIFORM SIGN AN (review)
        { "tug", "\U0001236A" }, // CUNEIFORM SIGN TUG (if not already present)
        { "weir", "\U000120BB" }, // Placeholder: CUNEIFORM SIGN IR (review, truncated to 3 letters if needed)
    };

    public static readonly Dictionary<string, string> ReverseUnicodeMap =
        ReverseUnicodeMapBuilder.Build(UnicodeMap, valuesToSkip: new[] { "?" });

    private Cuneiform3LetterDictionary()
    {
    }

    public bool TryGetValue(string syllable, out string unicodeChar)
    {
        if (UnicodeMap.TryGetValue(syllable, out var result))
        {
            unicodeChar = result;
            return true;
        }
        unicodeChar = "?";
        return false;
    }
}