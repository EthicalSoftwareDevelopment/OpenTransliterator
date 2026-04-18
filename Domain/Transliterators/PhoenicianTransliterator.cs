using SumeroAkkadian.CuneiformGenerator.Domain.Languages.Phoenician;

namespace SumeroAkkadian.CuneiformGenerator.Domain.Transliterators
{
    internal class PhoenicianTransliterator
    {
        public static List<string> Transliterate(string text)
        {
            return PhoenicianTransliterator.TransliterateToUnicode(text);
        }

        // New method: Extracts syllables by matching 3-letter, then 2-letter keys
        private static List<string> GetPhoenicianSyllables(string text)
        {
            var result = new List<string>();
            var i = 0;
            text = text.ToLower();
            while (i < text.Length)
            {
                // Try 3-letter match
                if (i + 3 <= text.Length)
                {
                    var three = text.Substring(i, 3);
                    if (PhoenicianDictionary.InstanceAccessor.UnicodeMap.ContainsKey(three))
                    {
                        result.Add(three);
                        i += 3;
                        continue;
                    }
                }

                // Try 2-letter match
                if (i + 2 <= text.Length)
                {
                    var two = text.Substring(i, 2);
                    if (PhoenicianDictionary.InstanceAccessor.UnicodeMap.ContainsKey(two))
                    {
                        result.Add(two);
                        i += 2;
                        continue;
                    }
                }

                // No match, skip 1 character (or handle as needed)
                result.Add(text.Substring(i, 1));
                i += 1;
            }

            return result;
        }

        public static List<string> TransliterateToUnicode(string text)
        {
            var syllables = GetPhoenicianSyllables(text);
            var unicodeList = new List<string>();
            foreach (var syllable in syllables)
            {
                string unicodeChar;
                if (syllable.Length == 3)
                {
                    PhoenicianDictionary.InstanceAccessor.TryGetValue(syllable, out unicodeChar);
                }
                else if (syllable.Length == 2)
                {
                    PhoenicianDictionary.InstanceAccessor.TryGetValue(syllable, out unicodeChar);
                }
                else
                {
                    unicodeChar = "?";
                }

                unicodeList.Add(unicodeChar);
            }

            return unicodeList;
        }
    }
}