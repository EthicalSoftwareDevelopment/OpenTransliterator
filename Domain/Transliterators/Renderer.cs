namespace SumeroAkkadian.CuneiformGenerator.Domain.Transliterators
{
    internal static class Renderer
    {

        public static void OutputToImage(List<System.Drawing.Image> images, Form form)
        {
            int x = 0; // starting x position
            int y = 500; // starting y position

            foreach (System.Drawing.Image image in images)
            {
                Graphics graphics = form.CreateGraphics();
                graphics.DrawImage(image, new Point(x, y));
                x += image.Width + 40; // add 40 pixels to the x position for spacing
                if (x > form.ClientSize.Width) // if we've reached the end of the form
                {
                    x = 0; // reset the x position to 0
                    y += image.Height + 40; // add 40 pixels to the y position for spacing
                }
            }

        }
    }
}