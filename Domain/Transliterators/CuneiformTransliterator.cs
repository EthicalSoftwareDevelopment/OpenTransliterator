using NAudio.Wave;
using System.Media;
using System.Speech.Synthesis;
using NAudio.CoreAudioApi;
using SumeroAkkadian.Cuneiform;
using static System.Net.Mime.MediaTypeNames;
using SumeroAkkadian.CuneiformGenerator.Domain.Utilities;
using SumeroAkkadian.CuneiformGenerator.Domain.Interpreters;

namespace SumeroAkkadian.CuneiformGenerator.Domain.Transliterators
{
    internal class CuneiformTransliterator
    {

        public CuneiformTransliterator()
        {
        }
        

        public static List<string> Transliterate(string text)
        {
            return CuneiformTransliterator.TransliterateToUnicode(text);
        }
        
        public static List<string> TransliterateToUnicode(string text)
        {
            var syllables = SyllableProcessor.GetSyllables(text);
            var unicodeList = new List<string>();
            foreach (var syllable in syllables)
            {
                if (CuneiformDictionary.Instance.TryGetValue(syllable.ToLower(), out string unicodeChar))
                {
                    unicodeList.Add(unicodeChar);
                }
                else
                {
                    unicodeList.Add("?"); // or handle missing syllable as needed
                }
            }
            return unicodeList;
        }
    }
}