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
            var images = AkkadianPersianTransliterator.Transliterate(rtbInputSpeech.Text);
            Renderer.OutputToImage(images, this);
        }
    }
}
