using ArchaicLinguistics.TheTransliterator.Domain.Languages.Cuneiform;

namespace ArchaicLinguistics.TheTransliterator.Domain.Transliterators
{
    internal class CuneiformTransliterator
    {
        public static List<string> Transliterate(string text)
        {
            return CuneiformTransliterator.TransliterateToUnicode(text);
        }

        // New method: Extracts syllables by matching 3-letter, then 2-letter keys
        private static List<string> GetCuneiformSyllables(string text)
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
                    if (Cuneiform3LetterDictionary.UnicodeMap.ContainsKey(three))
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
                    if (Cuneiform2LetterDictionary.UnicodeMap.ContainsKey(two))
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
                else if (syllable == " ")
                {
                    unicodeChar = "\u0387";
                } else 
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
                // Try 3-char Unicode (surrogate pairs)
                if (i + 1 < text.Length && char.IsHighSurrogate(text[i]) && char.IsLowSurrogate(text[i + 1]))
                {
                    var unicodeStr = text.Substring(i, 2);
                    if (Cuneiform3LetterDictionary.ReverseUnicodeMap.TryGetValue(unicodeStr, out var three))
                    {
                        result.Add(three);
                        i += 2;
                        continue;
                    }
                    if (Cuneiform3LetterDictionary.ReverseUnicodeMap.TryGetValue(unicodeStr, out var two))
                    {
                        result.Add(two);
                        i += 2;
                        continue;
                    }
                }
                // Try 1-char Unicode
                var single = text.Substring(i, 1);
                if (Cuneiform3LetterDictionary.ReverseUnicodeMap.TryGetValue(single, out var twoLetter))
                {
                    result.Add(twoLetter);
                    i += 1;
                    continue;
                }
                if (Cuneiform3LetterDictionary.ReverseUnicodeMap.TryGetValue(single, out var threeLetter))
                {
                    result.Add(threeLetter);
                    i += 1;
                    continue;
                }
                // No match, add as is
                result.Add(single);
                i += 1;
            }
            return result;
        }
    }
}