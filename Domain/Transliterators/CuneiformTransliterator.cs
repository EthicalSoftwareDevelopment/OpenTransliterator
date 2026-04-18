using System.Collections.Generic;
using SumeroAkkadian.CuneiformGenerator.Cuneiform;
using SumeroAkkadian.CuneiformGenerator.Domain.Interpreters;

namespace SumeroAkkadian.CuneiformGenerator.Domain.Transliterators
{
    internal class CuneiformTransliterator
    {
        public static List<string> Transliterate(string text)
        {
            return CuneiformTransliterator.TransliterateToUnicode(text);
        }

        // New method: Extracts syllables by matching 3-letter, then 2-letter keys
        public static List<string> GetCuneiformSyllables(string text)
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
                    if (CuneiformDictionary.InstanceAccessor.ThreeLetter.UnicodeMap.ContainsKey(three))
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
                    if (CuneiformDictionary.InstanceAccessor.TwoLetter.UnicodeMap.ContainsKey(two))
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
            var syllables = GetCuneiformSyllables(text);
            var unicodeList = new List<string>();
            foreach (var syllable in syllables)
            {
                string unicodeChar;
                if (syllable.Length == 3)
                {
                    CuneiformDictionary.InstanceAccessor.ThreeLetter.TryGetValue(syllable, out unicodeChar);
                }
                else if (syllable.Length == 2)
                {
                    CuneiformDictionary.InstanceAccessor.TwoLetter.TryGetValue(syllable, out unicodeChar);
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