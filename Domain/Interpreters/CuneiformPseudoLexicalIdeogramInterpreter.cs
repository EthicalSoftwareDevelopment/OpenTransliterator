using Microsoft.VisualBasic;

namespace ArchaicLinguistics.TheTransliterator.Domain.Interpreters
{
    internal class CuneiformPseudoLexicalIdeogramInterpreter
    {
        private const string akkadianCuneiform = @"Cuneiform";

        public static Image GetAssociatedImage(string syllable)
        {
            var imageName = GetAssociatedImageName(syllable);

            var image = GetAssociatedImageFromName(imageName);

            return image;
        }

        private static string GetAssociatedImageName(string text)
        {
            string cuneiformFolder = akkadianCuneiform;
            var fileNames = Directory.GetFiles(cuneiformFolder);
            var fileExtension = ".png";

            var filenamesWithoutPath = fileNames.Select(s => s.Replace(akkadianCuneiform, "")).ToArray();
            filenamesWithoutPath = filenamesWithoutPath.Select(s => s.Replace(fileExtension, "")).ToArray();

            if (filenamesWithoutPath.Any(x => x.ToLower().Contains(text.ToLower())))
            {
                Console.WriteLine(text.ToLower() + " found");
                var match = filenamesWithoutPath.First(x => x.ToLower().Contains(text.ToLower()));
                Console.WriteLine("match file: " + text.ToLower() + " found");
                return cuneiformFolder + match + fileExtension;
            }
            else
            {
                return string.Empty;
            }
        }

        private static Image GetAssociatedImageFromName(string filename)
        {
            if (filename == string.Empty)
            {
                var blankFail = new Bitmap(40, 40);

                using (Graphics graphics = Graphics.FromImage(blankFail))
                {
                    graphics.Clear(Color.Green);
                }

                return blankFail;
            }

            Image image;
            try
            {
                image = Image.FromFile(filename);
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