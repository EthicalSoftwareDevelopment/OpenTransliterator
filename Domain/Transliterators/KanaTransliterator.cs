using ArchaicLinguistics.TheTransliterator.Domain.Languages.Kana;

namespace ArchaicLinguistics.TheTransliterator.Domain.Transliterators
{
    public class KanaTransliterator
    {
        public static List<string> Transliterate(string text)
        {
            return KanaTransliterator.TransliterateToUnicode(text);
        }

        // New method: Extracts syllables by matching 3-letter, then 2-letter keys
        private static List<string> GetKanaSyllables(string text)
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
                    if (Kana3LetterDictionary.UnicodeMap.ContainsKey(three))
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
                    if (Kana2LetterDictionary.UnicodeMap.ContainsKey(two))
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
                    if (Kana1LetterDictionary.UnicodeMap.ContainsKey(one))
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
            var syllables = GetKanaSyllables(text);
            var unicodeList = new List<string>();
            foreach (var syllable in syllables)
            {
                var unicodeChar = "?";
                if (syllable.Length == 3)
                {
                    if (Kana3LetterDictionary.UnicodeMap.TryGetValue(syllable, out var mapped))
                    {
                        unicodeChar = mapped;
                    }
                }
                else if (syllable.Length == 2)
                {
                    if (Kana2LetterDictionary.UnicodeMap.TryGetValue(syllable, out var mapped))
                    {
                        unicodeChar = mapped;
                    }
                }
                else if (syllable.Length == 1)
                {
                    if (Kana1LetterDictionary.UnicodeMap.TryGetValue(syllable, out var mapped))
                    {
                        unicodeChar = mapped;
                    }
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
                // Try 2-character kana digraphs (e.g. きゃ)
                if (i + 2 <= text.Length)
                {
                    var twoCharKana = text.Substring(i, 2);
                    if (Kana3LetterDictionary.ReverseUnicodeMap.TryGetValue(twoCharKana, out var latin3))
                    {
                        result.Add(latin3);
                        i += 2;
                        continue;
                    }
                }

                var one = text.Substring(i, 1);

                if (Kana2LetterDictionary.ReverseUnicodeMap.TryGetValue(one, out var latin2))
                {
                    result.Add(latin2);
                }
                else if (Kana1LetterDictionary.ReverseUnicodeMap.TryGetValue(one, out var latin1))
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