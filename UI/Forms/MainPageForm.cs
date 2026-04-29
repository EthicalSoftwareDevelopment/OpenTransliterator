using ArchaicLinguistics.TheTransliterator.Audio.Synthesizers;
using ArchaicLinguistics.TheTransliterator.Domain.Enums;
using ArchaicLinguistics.TheTransliterator.Domain.Transliterators;
using ArchaicLinguistics.TheTransliterator.Domain.Transliterators.Factory;
using ArchaicLinguistics.TheTransliterator.Domain.Transliterators.StrategyPatterns;
using ArchaicLinguistics.TheTransliterator.Domain.Utilities;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace ArchaicLinguistics.TheTransliterator.UI.Forms
{
    public partial class MainPageForm : Form
    {
        #region Private Properties

        private UnicodeAlphabets InputLanguage { get; set; }
        private UnicodeAlphabets PrimaryOutputLanguage { get; set; }
        private UnicodeAlphabets SecondaryOutputLanguage { get; set; }
        private UnicodeAlphabets TertiaryOutputLanguage { get; set; }


        #endregion
        
        private readonly ITransliterationStrategyFactory strategyFactory;
        private UnicodeAlphabets defaultPrimaryOutputAlphabet = UnicodeAlphabets.DefaultSelected;
        private UnicodeAlphabets defaultSecondaryOutputAlphabet = UnicodeAlphabets.DefaultSelected;
        public MainPageForm(ITransliterationStrategyFactory strategyFactory, Microsoft.Extensions.Configuration.IConfiguration config)
        {
            this.strategyFactory = strategyFactory;
            InitializeComponent();
            PopulateDropdowns();
            UpdateControls(config);
            PopulateAndTransliterateSample();
        }

        public MainPageForm() : this(CreateDefaultStrategyFactory(), CreateDefaultConfiguration()) { }

        private static IConfiguration CreateDefaultConfiguration()
        {
            return new ConfigurationBuilder()
                .SetBasePath(AppDomain.CurrentDomain.BaseDirectory)
                .AddJsonFile("appsettings.json", optional: true, reloadOnChange: true)
                .Build();
        }

        private static ITransliterationStrategyFactory CreateDefaultStrategyFactory()
        {
            var services = new ServiceCollection();

            services.AddSingleton<ITransliterationStrategy, CuneiformTransliterationStrategy>();
            services.AddSingleton<ITransliterationStrategy, GreekTransliterationStrategy>();
            services.AddSingleton<ITransliterationStrategy, CyrillicTransliterationStrategy>();
            services.AddSingleton<CuneiformTransliterationStrategy>();
            services.AddSingleton<GreekTransliterationStrategy>();
            services.AddSingleton<CyrillicTransliterationStrategy>();
            services.AddSingleton<GeezTransliterationStrategy>();
            services.AddSingleton<KanaTransliterationStrategy>();
            services.AddSingleton<PhoenicianTransliterationStrategy>();
            services.AddSingleton<LinearBTransliterationStrategy>();

            var provider = services.BuildServiceProvider();
            return new TransliterationStrategyFactory(provider, "Cuneiform");
        }

        private void PopulateAndTransliterateSample()
        {
            rtbInputSpeech.Text = "I cannot teach anybody anything, I can only make them think.";
            btnTransliterate_Click(btnTransliterate, EventArgs.Empty);
        }

        private void UpdateControls(IConfiguration config)
        {
            var defaultSource = config["DefaultSourceAlphabet"] ?? "English";
            var defaultPrimary = config["DefaultPrimaryTargetAlphabet"] ?? "BabylonianAkkadianCuneiform";
            var defaultSecondary = config["DefaultSecondaryTargetAlphabet"] ?? "English";
            var defaultTertiary = config["DefaultTertiaryTargetAlphabet"] ?? "English";

            SetComboBoxToEnumValue(cmbInputAlphabet, defaultSource);
            SetComboBoxToEnumValue(cmbPrimaryOutputAlphabet, defaultPrimary);
            SetComboBoxToEnumValue(cmbSecondaryOutputAlphabet, defaultSecondary);
            SetComboBoxToEnumValue(cmbTertiaryOutputAlphabet, defaultTertiary);
        }

        private void SetComboBoxToEnumValue(ComboBox comboBox, string value)
        {
            if (Enum.TryParse(typeof(UnicodeAlphabets), value, out var enumValue))
            {
                comboBox.SelectedValue = enumValue;
            }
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
            
            cmbTertiaryOutputAlphabet.DataSource = EnumHelper.GetEnumDescriptions<UnicodeAlphabets>();
            cmbTertiaryOutputAlphabet.DisplayMember = "Description";
            cmbTertiaryOutputAlphabet.ValueMember = "Value";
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
            
            if(cmbTertiaryOutputAlphabet.SelectedValue != null && cmbTertiaryOutputAlphabet.SelectedValue.ToString() != UnicodeAlphabets.DefaultSelected.ToString())
            {
                ProcessTertiaryTransliteration();
            }
        }

        private void ProcessPrimaryTransliteration()
        {
            rtbPrimaryOutputAlphabet.Text = string.Empty;
            this.Refresh();

            var strategy = strategyFactory.GetStrategy(PrimaryOutputLanguage);
            if (strategy == null)
            {
                strategy = strategyFactory.GetStrategy(defaultPrimaryOutputAlphabet);
            }
            var result = strategy.TransliterateFromLatinEnglishToUnicode(rtbInputSpeech.Text);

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
                strategy = strategyFactory.GetStrategy(defaultSecondaryOutputAlphabet);
            }
            var result = strategy.TransliterateFromLatinEnglishToUnicode(rtbInputSpeech.Text);

            foreach (var text in result)
            {
                rtbSecondaryOutputAlphabet.Text += text + " ";
            }
        }
        
        private void ProcessTertiaryTransliteration()
        {
            rtbTertiaryOutputAlphabet.Text = string.Empty;
            this.Refresh();

            var strategy = strategyFactory.GetStrategy(TertiaryOutputLanguage);
            if (strategy == null)
            { 
                return;
            }
            var result = strategy.TransliterateFromLatinEnglishToUnicode(rtbInputSpeech.Text);

            foreach (var text in result)
            {
                rtbTertiaryOutputAlphabet.Text += text + " ";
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

                Renderer.Renderer.OutputToImage(list, this, y);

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

        private void cmbTertiaryOutputAlphabet_SelectedIndexChanged(object sender, EventArgs e)
        {
            TertiaryOutputLanguage = MatchWithEnum(cmbTertiaryOutputAlphabet);
        }
    }
}