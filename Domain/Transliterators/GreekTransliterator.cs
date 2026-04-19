using ArchaicLinguistics.TheTransliterator.Domain.Languages.Greek;
using ArchaicLinguistics.TheTransliterator.Domain.Utilities;

namespace ArchaicLinguistics.TheTransliterator.Domain.Transliterators
{
    public class GreekTransliterator
    {
        public static List<string> Transliterate(string text)
        {
            return GreekTransliterator.TransliterateToUnicode(text);
        }

        // New method: Extracts syllables by matching 3-letter, then 2-letter keys
        private static List<string> GetGreekSyllables(string text)
        {
            var result = new List<string>();
            var i = 0;
            text = text.ToLower();
            while (i < text.Length)
            {
                // Try 2-letter match
                if (i + 2 <= text.Length)
                {
                    var two = text.Substring(i, 2);
                    if (GreekDictionary.UnicodeMap.ContainsKey(two))
                    {
                        result.Add(two);
                        i += 2;
                        continue;
                    }
                }

                // Try 1-letter match
                if (i + 1 <= text.Length)
                {
                    var one = text.Substring(i, 1);
                    if (GreekDictionary.UnicodeMap.ContainsKey(one))
                    {
                        result.Add(one);
                        i += 1;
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
            var syllables = GetGreekSyllables(text);
            var unicodeList = new List<string>();
            foreach (var syllable in syllables)
            {
                string unicodeChar;
                if (syllable.Length == 1)
                {
                    SyllableHelper.TryGetValue(GreekDictionary.UnicodeMap,syllable, out unicodeChar);
                }
                else
                {
                    unicodeChar = "?";
                }

                unicodeList.Add(unicodeChar);
            }

            return unicodeList;
        }

        public static List<string> TransliterateFromUnicodeToLatinEnglish(string text)
        {
            var result = new List<string>();
            var i = 0;
            while (i < text.Length)
            {
                // Try 2-letter match
                if (i + 2 <= text.Length)
                {
                    var two = text.Substring(i, 2);
                    if (GreekDictionary.ReverseUnicodeMap.TryGetValue(two, out string latin2))
                    {
                        result.Add(latin2);
                        i += 2;
                        continue;
                    }
                }
                // Try 1-letter match
                var one = text.Substring(i, 1);
                if (GreekDictionary.ReverseUnicodeMap.TryGetValue(one, out string latin1))
                {
                    result.Add(latin1);
                }
                else
                {
                    result.Add(one);
                }
                i += 1;
            }
            return result;
        }
    }
}