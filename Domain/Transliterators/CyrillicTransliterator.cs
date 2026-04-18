using ArchaicLinguistics.TheTransliterator.Domain.Languages.Cyrillic;
using ArchaicLinguistics.TheTransliterator.Domain.Utilities;

namespace ArchaicLinguistics.TheTransliterator.Domain.Transliterators
{
    public class CyrillicTransliterator
    {
        public static List<string> Transliterate(string text)
        {
            return CyrillicTransliterator.TransliterateToUnicode(text);
        }
        

        public static List<string> TransliterateToUnicode(string text)
        {
            var result = new List<string>();
            var i = 0;
            text = text.ToLower();
            while (i < text.Length)
            {

                // Try 1-letter match
                if (i + 1 <= text.Length)
                {
                    var one = text.Substring(i, 1);
                    if (CyrillicDictionary.UnicodeMap.ContainsKey(one))
                    {
                        SyllableHelper.TryGetValue(CyrillicDictionary.UnicodeMap, one, out string unicodeChar);

                        result.Add(unicodeChar);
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

        public static List<string> TransliterateFromUnicodeToLatinEnglish(string text)
        {
            var result = new List<string>();
            var i = 0;
            text = text.ToLower();
            while (i < text.Length)
            {
                var one = text.Substring(i, 1);
                if (CyrillicDictionary.ReverseUnicodeMap.TryGetValue(one, out string latinChar))
                {
                    result.Add(latinChar);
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