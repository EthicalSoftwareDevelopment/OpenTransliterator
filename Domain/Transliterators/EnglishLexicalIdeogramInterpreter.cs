using SumeroAkkadian.CuneiformGenerator.Domain.Interpreters;
using SumeroAkkadian.CuneiformGenerator.Domain.Utilities;
using System.Drawing.Text;

namespace SumeroAkkadian.CuneiformGenerator.Domain.Transliterators
{
    internal class LatinTransliterator
    {

        public LatinTransliterator()
        {
        }


        public static List<System.Drawing.Image> Transliterate(string text)
        {
            var syllables = SyllableBreaker.BreakIntoSyllables(text);
            var imageList = new List<System.Drawing.Image>();

            foreach (var syllable in syllables)
            {
                Console.Write(syllable + " ");
                var associatedImage = LatinPseudoLexicalIdeogramInterpreter.GetAssociatedImage(syllable);
                imageList.Add(associatedImage);
            }

            return imageList;
        }
    }
}