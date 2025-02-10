namespace SumeroAkkadian.CuneiformGenerator.Domain.Renderer
{
    internal static class Renderer
    {

        public static void OutputToImage(List<Image> images, Form form, int startingYPosition = 500)
        {
            int x = 0; // starting x position


            foreach (Image image in images)
            {
                Graphics graphics = form.CreateGraphics();
                graphics.DrawImage(image, new Point(x, startingYPosition));
                x += image.Width + 40; // add 40 pixels to the x position for spacing
                if (x > form.ClientSize.Width) // if we've reached the end of the form
                {
                    x = 0; // reset the x position to 0
                    startingYPosition += image.Height + 40; // add 40 pixels to the y position for spacing
                }
            }

        }
    }
}