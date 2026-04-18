namespace ArchaicLinguistics.TheTransliterator.Domain.Interpreters
{
    internal class SindarinPseudoLexicalIdeogramInterpreter
    {
        private const string blackspeechSindarin = @"BlackspeechSindarin";

        public static Image GetAssociatedImage(string syllable)
        {
            var imageName = GetAssociatedImageName(syllable);

            var image = GetAssociatedImageFromName(imageName);

            return image;
        }

        private static string GetAssociatedImageName(string text)
        {
            string sindarinFolder = blackspeechSindarin;
            var fileNames = Directory.GetFiles(sindarinFolder);
            var fileExtension = ".png";
            var filenamesWithoutPath = fileNames.Select(s => s.Replace(blackspeechSindarin, "")).ToArray();
            filenamesWithoutPath = filenamesWithoutPath.Select(s => s.Replace(fileExtension, "")).ToArray();

            if (filenamesWithoutPath.Any(x => x.ToLower().Contains(text.ToLower())))
            {
                Console.WriteLine(text.ToLower() + " found");
                var match = filenamesWithoutPath.First(x => x.ToLower().Contains(text.ToLower()));
                Console.WriteLine("match file: " + text.ToLower() + " found");
                return sindarinFolder + match + fileExtension;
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

            catch (Exception)
            {
                Console.WriteLine("Image not found:" + filename);
                return new Bitmap(40, 40);
            }
        }
    }
}