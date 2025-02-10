using SumeroAkkadian.CuneiformGenerator.Domain.Interpreters;
using SumeroAkkadian.CuneiformGenerator.Domain.Renderer;
using SumeroAkkadian.CuneiformGenerator.Domain.Synthesizers;
using SumeroAkkadian.CuneiformGenerator.Domain.Transliterators;

namespace SumeroAkkadian.CuneiformGenerator
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btnPhoneticize_Click(object sender, EventArgs e)
        {
            var text = rtbInputSpeech.Text;

            AkkadianPersianSynthesizer.Synthesize(text);
        }

        private void btnTransliterate_Click(object sender, EventArgs e)
        {
            this.Refresh();

            var cuneiformImages = AkkadianPersianTransliterator.Transliterate(rtbInputSpeech.Text);

            var englishImages =  LatinTransliterator.Transliterate(rtbInputSpeech.Text);

            var sindarinImages = DarkTongueSindarinTransliterator.Transliterate(rtbInputSpeech.Text);

            var ListOfImageLists = new List<List<System.Drawing.Image>>();
            ListOfImageLists.Add(cuneiformImages);
            ListOfImageLists.Add(englishImages);
            ListOfImageLists.Add(sindarinImages);

            var y = 500;

            foreach (var list in ListOfImageLists)
            {

                Renderer.OutputToImage(list, this, y);

                y += 100;

            }
        }
    }
}
