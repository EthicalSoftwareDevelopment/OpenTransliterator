using SumeroAkkadian.CuneiformGenerator.Domain.Interpreters;
using SumeroAkkadian.CuneiformGenerator.Domain.Renderer;
using SumeroAkkadian.CuneiformGenerator.Domain.Synthesizers;
using SumeroAkkadian.CuneiformGenerator.Domain.Transliterators;
using SumeroAkkadian.CuneiformGenerator.Domain.Enums;
using System.ComponentModel;
using System.Reflection;
using SumeroAkkadian.CuneiformGenerator.Domain.Transliterators.Factory;
using SumeroAkkadian.CuneiformGenerator.Domain.Utilities;

namespace SumeroAkkadian.CuneiformGenerator
{
    public partial class MainPageForm : Form
    {
        #region Private Properties

        private UnicodeAlphabets InputLanguage { get; set; }
        private UnicodeAlphabets PrimaryOutputLanguage { get; set; }
        private UnicodeAlphabets SecondaryOutputLanguage { get; set; }


        #endregion
        
        private readonly ITransliterationStrategyFactory strategyFactory;
        private UnicodeAlphabets defaultAlphabet = UnicodeAlphabets.DefaultSelected;
        public MainPageForm(ITransliterationStrategyFactory strategyFactory)
        {
            this.strategyFactory = strategyFactory;
            InitializeComponent();
            PopulateDropdowns();
        }

        private void PopulateDropdowns()
        {
            cmbInputAlphabet.DataSource = EnumHelper.GetEnumDescriptions<UnicodeAlphabets>();
            cmbInputAlphabet.DisplayMember = "Description";
            cmbInputAlphabet.ValueMember = "Value";
            
            cmbPrimaryOutputAlphabet.DataSource = EnumHelper.GetEnumDescriptions<UnicodeAlphabets>();
            cmbPrimaryOutputAlphabet.DisplayMember = "Description";
            cmbPrimaryOutputAlphabet.ValueMember = "Value";
            
            cmbSecondaryOutputAlphabet.DataSource = EnumHelper.GetEnumDescriptions<UnicodeAlphabets>();
            cmbSecondaryOutputAlphabet.DisplayMember = "Description";
            cmbSecondaryOutputAlphabet.ValueMember = "Value";
        }

        private void btnPhoneticize_Click(object sender, EventArgs e)
        {
            var text = rtbInputSpeech.Text;

            AkkadianPersianSynthesizer.Synthesize(text);
        }

        private void btnTransliterate_Click(object sender, EventArgs e)
        {
            ProcessPrimaryTransliteration();
            
            if(cmbSecondaryOutputAlphabet.SelectedValue != null && cmbSecondaryOutputAlphabet.SelectedValue.ToString() != UnicodeAlphabets.DefaultSelected.ToString())
            {
                ProcessSecondaryTransliteration();
            }
        }

        private void ProcessPrimaryTransliteration()
        {
            rtbPrimaryOutputAlphabet.Text = string.Empty;
            this.Refresh();

            var strategy = strategyFactory.GetStrategy(PrimaryOutputLanguage);
            if (strategy == null)
            {
                MessageBox.Show("No transliteration strategy found for the selected alphabet.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            var result = strategy.Transliterate(rtbInputSpeech.Text);

            foreach (var text in result)
            {
                rtbPrimaryOutputAlphabet.Text += text + " ";
            }
        }
        
        private void ProcessSecondaryTransliteration()
        {
            rtbSecondaryOutputAlphabet.Text = string.Empty;
            this.Refresh();

            var strategy = strategyFactory.GetStrategy(SecondaryOutputLanguage);
            if (strategy == null)
            {
                MessageBox.Show("No transliteration strategy found for the selected alphabet.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            var result = strategy.Transliterate(rtbInputSpeech.Text);

            foreach (var text in result)
            {
                rtbSecondaryOutputAlphabet.Text += text + " ";
            }
        }

        private void btnSindarinTransliterate_Click(object sender, EventArgs e)
        {
            var sindarinImages = DarkTongueSindarinTransliterator.Transliterate(rtbInputSpeech.Text);

            var listOfImageLists = new List<List<System.Drawing.Image>>();

            listOfImageLists.Add(sindarinImages);

            var y = 500;

            foreach (var list in listOfImageLists)
            {

                Renderer.OutputToImage(list, this, y);

                y += 100;

            }
        }

        private void cmbInputAlphabet_SelectedIndexChanged(object sender, EventArgs e)
        {
            InputLanguage = MatchWithEnum(cmbInputAlphabet);
        }

        private UnicodeAlphabets MatchWithEnum(ComboBox comboBox)
        {
            if (comboBox.SelectedValue is UnicodeAlphabets alphabet)
                return alphabet;
            if (comboBox.SelectedValue is int intVal)
                return (UnicodeAlphabets)intVal;
            if (comboBox.SelectedValue is string strVal && Enum.TryParse(typeof(UnicodeAlphabets), strVal, out var result))
                return (UnicodeAlphabets)result;
            return UnicodeAlphabets.DefaultSelected;
        }

        private void cmbPrimaryOutputAlphabet_SelectedIndexChanged(object sender, EventArgs e)
        {
            PrimaryOutputLanguage = MatchWithEnum(cmbPrimaryOutputAlphabet);
        }

        private void cmbSecondaryOutputAlphabet_SelectedIndexChanged(object sender, EventArgs e)
        {
            SecondaryOutputLanguage = MatchWithEnum(cmbSecondaryOutputAlphabet);
        }
    }
}