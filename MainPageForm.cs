using SumeroAkkadian.CuneiformGenerator.Domain.Interpreters;
using SumeroAkkadian.CuneiformGenerator.Domain.Renderer;
using SumeroAkkadian.CuneiformGenerator.Domain.Synthesizers;
using SumeroAkkadian.CuneiformGenerator.Domain.Transliterators;

namespace SumeroAkkadian.CuneiformGenerator
{
    public partial class MainPageForm : Form
    {
        public MainPageForm()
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

            var cuneiformUnicode = CuneiformTransliterator.TransliterateToUnicode(rtbInputSpeech.Text);
            
            var englishImages =  LatinTransliterator.Transliterate(rtbInputSpeech.Text);

            var sindarinImages = DarkTongueSindarinTransliterator.Transliterate(rtbInputSpeech.Text);

            var listOfImageLists = new List<List<System.Drawing.Image>>();
            listOfImageLists.Add(englishImages);
            listOfImageLists.Add(sindarinImages);

            var y = 500;

            foreach (var list in listOfImageLists)
            {

                Renderer.OutputToImage(list, this, y);

                y += 100;

            }

            foreach (var text in cuneiformUnicode)
            {
                rtbOutputSpeech.Text += text + " ";
            }
        }
    }
}