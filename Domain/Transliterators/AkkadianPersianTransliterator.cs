using NAudio.Wave;
using System.Media;
using System.Speech.Synthesis;
using NAudio.CoreAudioApi;
using static System.Net.Mime.MediaTypeNames;
using SumeroAkkadian.CuneiformGenerator.Domain.Utilities;
using SumeroAkkadian.CuneiformGenerator.Domain.Interpreters;

namespace SumeroAkkadian.CuneiformGenerator.Domain.Transliterators
{
    internal class AkkadianPersianTransliterator
	{

		public AkkadianPersianTransliterator()
		{
		}


		public static List<System.Drawing.Image> Transliterate(string text)
		{

			var syllables = SyllableProcessor.GetSyllables(text);

			var imageList = new List<System.Drawing.Image>();

			foreach (var syllable in syllables)
			{
				Console.Write(syllable + " ");
				var associatedImage = CuneiformPseudoLexicalIdeogramInterpreter.GetAssociatedImage(syllable);
				imageList.Add(associatedImage);
			}

			return imageList;
		}
    }
}