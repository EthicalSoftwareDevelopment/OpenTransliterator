using ArchaicLinguistics.TheTransliterator.Domain.Languages.Geez;

namespace ArchaicLinguistics.TheTransliterator.Domain.Transliterators
{
    internal class GeezTransliterator
    {
        public static List<string> Transliterate(string text)
        {
            return GeezTransliterator.TransliterateToUnicode(text);
        }

        // New method: Extracts syllables by matching 3-letter, then 2-letter keys
        private static List<string> GetGeezSyllables(string text)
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
                    if (Geez3LetterDictionary.UnicodeMap.ContainsKey(three))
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
                    if (Geez2LetterDictionary.UnicodeMap.ContainsKey(two))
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
                    if (Geez1LetterDictionary.UnicodeMap.ContainsKey(one))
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
            var syllables = GetGeezSyllables(text);
            var unicodeList = new List<string>();
            foreach (var syllable in syllables)
            {
                string unicodeChar;
                if (syllable.Length == 3)
                {
                    Geez3LetterDictionary.UnicodeMap.TryGetValue(syllable, out unicodeChar);
                }
                else if (syllable.Length == 2)
                {
                    Geez2LetterDictionary.UnicodeMap.TryGetValue(syllable, out unicodeChar);
                }
                else if (syllable.Length == 1)
                {
                    Geez1LetterDictionary.UnicodeMap.TryGetValue(syllable, out unicodeChar);
                }
                else
                {
                    unicodeChar = "?";
                }

                unicodeList.Add(unicodeChar);
            }

            return unicodeList;
        }

        public static List<string> TransliterateFromUnicodeToEnglishLatin(string text)
        {
            var result = new List<string>();
            var i = 0;
            while (i < text.Length)
            {
                // Try 3-char Unicode (surrogate pairs)
                if (i + 2 < text.Length && char.IsHighSurrogate(text[i]) && char.IsLowSurrogate(text[i + 1]))
                {
                    var unicode = char.ConvertToUtf32(text, i).ToString("X");
                    var codepoint = char.ConvertToUtf32(text, i);
                    var unicodeStr = char.ConvertFromUtf32(codepoint);
                    if (Geez3LetterDictionary.ReverseUnicodeMap.TryGetValue(unicodeStr, out var three))
                    {
                        result.Add(three);
                        i += unicodeStr.Length;
                        continue;
                    }
                    if (Geez2LetterDictionary.ReverseUnicodeMap.TryGetValue(unicodeStr, out var two))
                    {
                        result.Add(two);
                        i += unicodeStr.Length;
                        continue;
                    }
                    if (Geez1LetterDictionary.ReverseUnicodeMap.TryGetValue(unicodeStr, out var one))
                    {
                        result.Add(one);
                        i += unicodeStr.Length;
                        continue;
                    }
                }
                // Try 1-char Unicode
                var single = text.Substring(i, 1);
                if (Geez1LetterDictionary.ReverseUnicodeMap.TryGetValue(single, out var oneLetter))
                {
                    result.Add(oneLetter);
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