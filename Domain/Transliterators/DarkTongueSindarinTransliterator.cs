using NAudio.Wave;
using System.Media;
using System.Speech.Synthesis;
using NAudio.CoreAudioApi;
using static System.Net.Mime.MediaTypeNames;
using ArchaicLinguistics.TheTransliterator.Domain.Utilities;
using ArchaicLinguistics.TheTransliterator.Domain.Interpreters;

namespace ArchaicLinguistics.TheTransliterator.Domain.Transliterators
{
    internal class DarkTongueSindarinTransliterator
    {

		public DarkTongueSindarinTransliterator()
		{
		}


		public static List<System.Drawing.Image> Transliterate(string text)
        {
            var availableSyllables = GetSindarinSyllables();

            var syllables = SyllableBreaker.BreakIntoSindarinSyllables(text, availableSyllables);
            var imageList = new List<System.Drawing.Image>();

            foreach (var syllable in syllables)
            {
                Console.Write(syllable + " ");
                var associatedImage = SindarinPseudoLexicalIdeogramInterpreter.GetAssociatedImage(syllable);
                imageList.Add(associatedImage);
            }

            return imageList;
        }

        private static List<string> GetSindarinSyllables()
        {
            var availableSyllables = new List<string>();

            availableSyllables.Add("a");
            availableSyllables.Add("b");
            availableSyllables.Add("e");
            availableSyllables.Add("f");
            availableSyllables.Add("gw");
            availableSyllables.Add("l");
            availableSyllables.Add("kh");
            availableSyllables.Add("n");
            availableSyllables.Add("u");
            availableSyllables.Add("p");
            availableSyllables.Add("r");
            availableSyllables.Add("t");
            availableSyllables.Add("z");

            return availableSyllables;
        }
    }
}