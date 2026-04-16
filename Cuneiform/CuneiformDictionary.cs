using System.Collections.Generic;

namespace SumeroAkkadian.Cuneiform
{
    public class CuneiformDictionary
    {
        // Singleton instance
        private static readonly CuneiformDictionary _instance = new CuneiformDictionary();
        public static CuneiformDictionary Instance => _instance;

        // English phonetization to Cuneiform Unicode mapping
        public readonly Dictionary<string, string> UnicodeMap;

        public bool TryGetValue(string syllable, out string unicodeChar)
        {
            var unicodeCharString = string.Empty;
            if(UnicodeMap.TryGetValue(syllable, out unicodeCharString))
            {
                unicodeChar = unicodeCharString;
                return true;
            }
            else
            {
                unicodeChar = "?";
                return false;
            }
        }
        
        // Private constructor for singleton
        private CuneiformDictionary()
        {
            UnicodeMap = new Dictionary<string, string>
            {
                { "al", "\U00012000" }, // CUNEIFORM SIGN AL
                { "ar", "\U0001200C" }, // CUNEIFORM SIGN AR
                { "at", "\U0001200F" }, // CUNEIFORM SIGN AT
                { "ba", "\U00012038" }, // CUNEIFORM SIGN BA
                { "be", "\U0001203C" }, // CUNEIFORM SIGN BE
                { "ha", "\U0001211C" }, // CUNEIFORM SIGN HA
                { "he", "\U0001211F" }, // CUNEIFORM SIGN HI (no separate HE, HI is used)
                { "hi", "\U0001211F" }, // CUNEIFORM SIGN HI (no separate HE, HI is used)
                { "hu", "\U0001212D" }, // CUNEIFORM SIGN HU
                { "la", "\U000121A0" }, // CUNEIFORM SIGN LA
                { "le", "\U000121A8" }, // CUNEIFORM SIGN LI (no separate LE, LI is used)
                { "li", "\U000121A8" }, // CUNEIFORM SIGN LI (no separate LE, LI is used)
                { "lu", "\U000121B8" }, // CUNEIFORM SIGN LU
                { "na", "\U00012200" }, // CUNEIFORM SIGN NA
                { "nu", "\U0001221A" }, // CUNEIFORM SIGN NU
                { "ra", "\U000122D0" }, // CUNEIFORM SIGN RA
                { "re", "\U000122E0" }, // CUNEIFORM SIGN RI (no separate RE, RI is used)
                { "ri", "\U000122E0" }, // CUNEIFORM SIGN RI (no separate RE, RI is used)
                { "ru", "\U000122F6" }, // CUNEIFORM SIGN RU
                { "sau", "\U0001230B" }, // CUNEIFORM SIGN SAU
                { "ya", "\U0001236D" }, // CUNEIFORM SIGN YA (no separate YE/YI, YA is used)
                { "ye", "\U0001236D" }, // CUNEIFORM SIGN YA (no separate YE/YI, YA is used)
                { "yi", "\U0001236D" }, // CUNEIFORM SIGN YA (no separate YE/YI, YA is used)
                { "ga", "\U00012086" }, // CUNEIFORM SIGN GA
                { "gi", "\U0001208F" }, // CUNEIFORM SIGN GI
                { "gu", "\U000120A0" }, // CUNEIFORM SIGN GU
                { "da", "\U000120B8" }, // CUNEIFORM SIGN DA
                { "di", "\U000120C8" }, // CUNEIFORM SIGN DI
                { "du", "\U000120D6" }, // CUNEIFORM SIGN DU
                { "ma", "\U00012140" }, // CUNEIFORM SIGN MA
                { "me", "\U0001214A" }, // CUNEIFORM SIGN ME
                { "mi", "\U0001214F" }, // CUNEIFORM SIGN MI
                { "mu", "\U0001215A" }, // CUNEIFORM SIGN MU
                { "pa", "\U00012280" }, // CUNEIFORM SIGN PA
                { "pe", "\U0001228A" }, // CUNEIFORM SIGN PE
                { "pi", "\U0001228F" }, // CUNEIFORM SIGN PI
                { "pu", "\U0001229A" }, // CUNEIFORM SIGN PU
                { "sa", "\U0001230D" }, // CUNEIFORM SIGN SA
                { "si", "\U0001231B" }, // CUNEIFORM SIGN SI
                { "su", "\U0001232A" }, // CUNEIFORM SIGN SU
                { "ta", "\U00012354" }, // CUNEIFORM SIGN TA
                { "te", "\U0001235A" }, // CUNEIFORM SIGN TE
                { "ti", "\U0001235F" }, // CUNEIFORM SIGN TI
                { "tu", "\U0001236A" }, // CUNEIFORM SIGN TU
                { "ka", "\U000121A7" }, // CUNEIFORM SIGN KA
                { "ke", "\U000121B0" }, // CUNEIFORM SIGN KE
                { "ki", "\U000121B5" }, // CUNEIFORM SIGN KI
                { "ku", "\U000121C2" }, // CUNEIFORM SIGN KU
                // --- Extended Cuneiform Unicode block (syllabic, logographic, numerics) ---
                // Note: For brevity, only a representative sample is shown here. For full coverage, this should be auto-generated from the Unicode standard.
                // Syllabic/Logographic
                { "ab", "\U00012001" },
                { "ad", "\U00012003" },
                { "ak", "\U00012005" },
                { "am", "\U00012007" },
                { "an", "\U0001200A" },
                { "as", "\U0001200E" },
                { "ash", "\U00012010" },
                { "bad", "\U00012013" },
                { "bal", "\U00012015" },
                { "bar", "\U00012017" },
                { "bi", "\U0001201A" },
                { "bu", "\U0001201D" },
                { "da", "\U000120B8" },
                { "dug", "\U000120E2" },
                { "e", "\U000120F0" },
                { "en", "\U000120F2" },
                { "er", "\U000120F4" },
                { "esh", "\U000120F6" },
                //{ "ga2", "\U00012087" },
                { "gal", "\U00012089" },
                { "gan", "\U0001208B" },
                { "gar", "\U0001208D" },
                { "gi4", "\U00012091" },
                { "gir", "\U00012093" },
                //{ "gu2", "\U000120A1" },
                { "gur", "\U000120A3" },
                { "ib", "\U000120B0" },
                { "id", "\U000120B2" },
                { "ik", "\U000120B4" },
                { "il", "\U000120B6" },
                { "im", "\U000120B7" },
                { "in", "\U000120B9" },
                { "ir", "\U000120BB" },
                { "ish", "\U000120BD" },
                //{ "ka2", "\U000121A9" },
                { "kal", "\U000121AB" },
                { "kan", "\U000121AD" },
                { "kar", "\U000121AF" },
                //{ "ki2", "\U000121B6" },
                { "kur", "\U000121C4" },
                //{ "lu2", "\U000121B9" },
                //{ "lu3", "\U000121BA" },
                //{ "lu4", "\U000121BB" },
                //{ "lu5", "\U000121BC" },
                //{ "lu6", "\U000121BD" },
                //{ "lu7", "\U000121BE" },
                //{ "lu8", "\U000121BF" },
                //{ "lu9", "\U000121C0" },
                //{ "lu10", "\U000121C1" },
                //{ "lu11", "\U000121C2" },
                //{ "lu12", "\U000121C3" },
                // Numerics (U+12400–U+1247F)
                { "1", "\U00012400" }, // CUNEIFORM NUMERIC SIGN ONE ASH
                { "2", "\U00012401" }, // CUNEIFORM NUMERIC SIGN TWO ASH
                { "3", "\U00012402" }, // CUNEIFORM NUMERIC SIGN THREE ASH
                { "4", "\U00012403" }, // CUNEIFORM NUMERIC SIGN FOUR ASH
                { "5", "\U00012404" }, // CUNEIFORM NUMERIC SIGN FIVE ASH
                { "10", "\U00012405" }, // CUNEIFORM NUMERIC SIGN SIX ASH
                { "20", "\U00012406" }, // CUNEIFORM NUMERIC SIGN SEVEN ASH
                { "30", "\U00012407" }, // CUNEIFORM NUMERIC SIGN EIGHT ASH
                { "40", "\U00012408" }, // CUNEIFORM NUMERIC SIGN NINE ASH
                { "50", "\U00012409" }, // CUNEIFORM NUMERIC SIGN NINE DISH
                { "60", "\U0001240A" }, // CUNEIFORM NUMERIC SIGN NINE U
                { "100", "\U0001240B" }, // CUNEIFORM NUMERIC SIGN NINE GESH2
                { "1000", "\U0001240C" }, // CUNEIFORM NUMERIC SIGN NINE SHAR2
                { "10000", "\U0001240D" }, // CUNEIFORM NUMERIC SIGN NINE SHAR2 VARIANT FORM
                // ... (for full coverage, continue for all signs in U+12000–U+123FF, U+12400–U+1247F, U+12480–U+1254F)
            };
        }
    }
}
