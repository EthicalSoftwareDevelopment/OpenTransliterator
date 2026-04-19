using ArchaicLinguistics.TheTransliterator.Domain.Interpreters;
using ArchaicLinguistics.TheTransliterator.Domain.Utilities;
using System.Drawing.Text;

namespace ArchaicLinguistics.TheTransliterator.Domain.Transliterators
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