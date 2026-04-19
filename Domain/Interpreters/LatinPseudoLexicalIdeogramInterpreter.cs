using System.Drawing.Text;

namespace ArchaicLinguistics.TheTransliterator.Domain.Interpreters
{
    internal class LatinPseudoLexicalIdeogramInterpreter
    {
        public static System.Drawing.Image GetAssociatedImage(string syllable)
        {
            var bitmap = new Bitmap(40, 40);

            var graphics = GetGraphics(bitmap);

            var font = new System.Drawing.Font("Arial", 12);

            var textPosition = GetTextPosition(syllable, graphics, font);

            graphics.DrawString(syllable, font, Brushes.Black, textPosition);

            graphics.Dispose();

            return bitmap;
        }

        private static PointF GetTextPosition(string syllable, Graphics graphics, System.Drawing.Font font)
        {
            var textSize = graphics.MeasureString(syllable, font);

            var textPosition = new PointF((40 - textSize.Width) / 2, (40 - textSize.Height) / 2);
            return textPosition;
        }

        private static Graphics GetGraphics(Bitmap bitmap)
        {
            var graphics = Graphics.FromImage(bitmap);

            graphics.TextRenderingHint = TextRenderingHint.AntiAlias;
            return graphics;
        }

    }
}