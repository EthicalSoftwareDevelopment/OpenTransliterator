using System.Drawing;

namespace SumeroAkkadian.CuneiformGenerator.Domain.Transliterators
{
    internal class PseudoLexicalIdeogramInterpreter
	{
        private const string akkadianCuneiform = @"Cuneiform";

        public static System.Drawing.Image GetAssociatedImage(string syllable)
		{
			var imageName = GetAssociatedImageName(syllable);

			var image = GetAssociatedImageFromName(imageName);

			return image;
		}

		private static string GetAssociatedImageName(string text)
		{
			string cuneiformFolder = akkadianCuneiform;
			var fileNames = Directory.GetFiles(cuneiformFolder);


			if (fileNames.Any(x => x.ToLower().Contains(text.ToLower())))
			{
				Console.WriteLine(text.ToLower() + " found");
				var match = fileNames.First(x => x.ToLower().Contains(text.ToLower()));
                Console.WriteLine("match file: " + text.ToLower() + " found");
                return match;
			}
			else
			{
				return string.Empty;
			}
		}

		private static System.Drawing.Image GetAssociatedImageFromName(string filename)
		{
			if(filename == string.Empty)
			{
				var blankFail = new Bitmap(40, 40);

                using (Graphics graphics = Graphics.FromImage(blankFail))
                {
                    graphics.Clear(Color.Green);
                }

				return blankFail;
            }

			System.Drawing.Image image;
			try
			{
				image = System.Drawing.Image.FromFile(filename);
				return image;
			}

			catch (Exception e)
			{
				Console.WriteLine("Image not found:" + filename);
				return new Bitmap(40, 40);
			}
		}
	}
}