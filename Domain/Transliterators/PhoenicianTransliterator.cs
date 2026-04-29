using ArchaicLinguistics.TheTransliterator.Domain.Languages.Phoenician;
using ArchaicLinguistics.TheTransliterator.Domain.Utilities;

namespace ArchaicLinguistics.TheTransliterator.Domain.Transliterators
{
    public class PhoenicianTransliterator
    {
        public static List<string> Transliterate(string text)
        {
            return PhoenicianTransliterator.TransliterateToUnicode(text);
        }

        // New method: Extracts syllables by matching 2-letter, then 1-letter keys
        private static List<string> GetPhoenicianSyllables(string text)
        {
            var result = new List<string>();
            var i = 0;
            text = text.ToLower();
            while (i < text.Length)
            {
                // Try 2-letter match (if any in future)
                if (i + 2 <= text.Length)
                {
                    var two = text.Substring(i, 2);
                    if (Phoenician2LetterDictionary.UnicodeMap.ContainsKey(two))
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
                    if (Phoenician1LetterDictionary.UnicodeMap.ContainsKey(one))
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
            var syllables = GetPhoenicianSyllables(text);
            var unicodeList = new List<string>();
            foreach (var syllable in syllables)
            {
                string unicodeChar;
                if (syllable.Length >= 2)
                {
                    SyllableHelper.TryGetValue(Phoenician2LetterDictionary.UnicodeMap, syllable, out unicodeChar);
                }
                else if (syllable.Length == 1)
                {
                    SyllableHelper.TryGetValue(Phoenician1LetterDictionary.UnicodeMap, syllable, out unicodeChar);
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
                if (i + 1 < text.Length && char.IsHighSurrogate(text[i]) && char.IsLowSurrogate(text[i + 1]))
                {
                    var unicodeChar = text.Substring(i, 2);

                    if (Phoenician2LetterDictionary.ReverseUnicodeMap.TryGetValue(unicodeChar, out var latin))
                    {
                        result.Add(latin);
                        i += 2;
                        continue;
                    }

                    if (Phoenician1LetterDictionary.ReverseUnicodeMap.TryGetValue(unicodeChar, out var surrogateLatin1))
                    {
                        result.Add(surrogateLatin1);
                        i += 2;
                        continue;
                    }

                    result.Add(unicodeChar);
                    i += 2;
                    continue;
                }

                var one = text.Substring(i, 1);
                if (Phoenician1LetterDictionary.ReverseUnicodeMap.TryGetValue(one, out var latin1))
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