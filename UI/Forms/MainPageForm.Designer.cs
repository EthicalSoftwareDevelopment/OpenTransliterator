namespace ArchaicLinguistics.TheTransliterator.UI.Forms
{
    partial class MainPageForm
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            rtbInputSpeech = new System.Windows.Forms.RichTextBox();
            btnTransliterate = new System.Windows.Forms.Button();
            btnPhoneticize = new System.Windows.Forms.Button();
            rtbPrimaryOutputAlphabet = new System.Windows.Forms.RichTextBox();
            btnSindarinTransliterate = new System.Windows.Forms.Button();
            lblPrimaryOutputAlphabet = new System.Windows.Forms.Label();
            cmbInputAlphabet = new System.Windows.Forms.ComboBox();
            cmbPrimaryOutputAlphabet = new System.Windows.Forms.ComboBox();
            rtbSecondaryOutputAlphabet = new System.Windows.Forms.RichTextBox();
            lblSecondaryOutputAlphabet = new System.Windows.Forms.Label();
            cmbSecondaryOutputAlphabet = new System.Windows.Forms.ComboBox();
            rtbTertiaryOutputAlphabet = new System.Windows.Forms.RichTextBox();
            cmbTertiaryOutputAlphabet = new System.Windows.Forms.ComboBox();
            lblTertiaryOutputAlphabet = new System.Windows.Forms.Label();
            lblSourceAlphabet = new System.Windows.Forms.Label();
            SuspendLayout();
            // 
            // rtbInputSpeech
            // 
            rtbInputSpeech.Location = new System.Drawing.Point(92, 91);
            rtbInputSpeech.MaxLength = 300;
            rtbInputSpeech.Name = "rtbInputSpeech";
            rtbInputSpeech.Size = new System.Drawing.Size(440, 175);
            rtbInputSpeech.TabIndex = 0;
            rtbInputSpeech.Text = "";
            // 
            // btnTransliterate
            // 
            btnTransliterate.Location = new System.Drawing.Point(120, 303);
            btnTransliterate.Name = "btnTransliterate";
            btnTransliterate.Size = new System.Drawing.Size(111, 60);
            btnTransliterate.TabIndex = 2;
            btnTransliterate.Text = "Transliterate";
            btnTransliterate.UseVisualStyleBackColor = true;
            btnTransliterate.Click += btnTransliterate_Click;
            // 
            // btnPhoneticize
            // 
            btnPhoneticize.Location = new System.Drawing.Point(254, 303);
            btnPhoneticize.Name = "btnPhoneticize";
            btnPhoneticize.Size = new System.Drawing.Size(94, 29);
            btnPhoneticize.TabIndex = 3;
            btnPhoneticize.Text = "Phoneticize";
            btnPhoneticize.UseVisualStyleBackColor = true;
            btnPhoneticize.Click += btnPhoneticize_Click;
            // 
            // rtbPrimaryOutputAlphabet
            // 
            rtbPrimaryOutputAlphabet.Font = new System.Drawing.Font("Segoe UI", 12F);
            rtbPrimaryOutputAlphabet.Location = new System.Drawing.Point(92, 568);
            rtbPrimaryOutputAlphabet.Name = "rtbPrimaryOutputAlphabet";
            rtbPrimaryOutputAlphabet.Size = new System.Drawing.Size(440, 224);
            rtbPrimaryOutputAlphabet.TabIndex = 4;
            rtbPrimaryOutputAlphabet.Text = "";
            // 
            // btnSindarinTransliterate
            // 
            btnSindarinTransliterate.Location = new System.Drawing.Point(371, 306);
            btnSindarinTransliterate.Name = "btnSindarinTransliterate";
            btnSindarinTransliterate.Size = new System.Drawing.Size(111, 60);
            btnSindarinTransliterate.TabIndex = 5;
            btnSindarinTransliterate.Text = "Sindarin Transliteration";
            btnSindarinTransliterate.UseVisualStyleBackColor = true;
            btnSindarinTransliterate.Visible = false;
            btnSindarinTransliterate.Click += btnSindarinTransliterate_Click;
            // 
            // lblPrimaryOutputAlphabet
            // 
            lblPrimaryOutputAlphabet.Font = new System.Drawing.Font("Consolas", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)0));
            lblPrimaryOutputAlphabet.Location = new System.Drawing.Point(120, 520);
            lblPrimaryOutputAlphabet.Name = "lblPrimaryOutputAlphabet";
            lblPrimaryOutputAlphabet.Size = new System.Drawing.Size(211, 26);
            lblPrimaryOutputAlphabet.TabIndex = 6;
            lblPrimaryOutputAlphabet.Text = "Primary Target Alphabet\r\n";
            // 
            // cmbInputAlphabet
            // 
            cmbInputAlphabet.FormattingEnabled = true;
            cmbInputAlphabet.Items.AddRange(new object[] { "Source Alphabet", "English", "Babylonian & Akkadian Cuneiform", "Cyrillic", "Greek ", "Ge\'ez", "Kana" });
            cmbInputAlphabet.Location = new System.Drawing.Point(360, 43);
            cmbInputAlphabet.Name = "cmbInputAlphabet";
            cmbInputAlphabet.Size = new System.Drawing.Size(121, 28);
            cmbInputAlphabet.TabIndex = 7;
            cmbInputAlphabet.SelectedIndexChanged += cmbInputAlphabet_SelectedIndexChanged;
            // 
            // cmbPrimaryOutputAlphabet
            // 
            cmbPrimaryOutputAlphabet.FormattingEnabled = true;
            cmbPrimaryOutputAlphabet.Items.AddRange(new object[] { "Destination Alphabet", "English", "Babylonian & Akkadian Cuneiform", "Cyrillic", "Greek ", "Ge\'ez", "Kana" });
            cmbPrimaryOutputAlphabet.Location = new System.Drawing.Point(360, 520);
            cmbPrimaryOutputAlphabet.Name = "cmbPrimaryOutputAlphabet";
            cmbPrimaryOutputAlphabet.Size = new System.Drawing.Size(122, 28);
            cmbPrimaryOutputAlphabet.TabIndex = 8;
            cmbPrimaryOutputAlphabet.SelectedIndexChanged += cmbPrimaryOutputAlphabet_SelectedIndexChanged;
            // 
            // rtbSecondaryOutputAlphabet
            // 
            rtbSecondaryOutputAlphabet.Font = new System.Drawing.Font("Segoe UI", 12F);
            rtbSecondaryOutputAlphabet.Location = new System.Drawing.Point(767, 84);
            rtbSecondaryOutputAlphabet.Name = "rtbSecondaryOutputAlphabet";
            rtbSecondaryOutputAlphabet.Size = new System.Drawing.Size(465, 224);
            rtbSecondaryOutputAlphabet.TabIndex = 9;
            rtbSecondaryOutputAlphabet.Text = "";
            // 
            // lblSecondaryOutputAlphabet
            // 
            lblSecondaryOutputAlphabet.Font = new System.Drawing.Font("Consolas", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)0));
            lblSecondaryOutputAlphabet.Location = new System.Drawing.Point(799, 43);
            lblSecondaryOutputAlphabet.Name = "lblSecondaryOutputAlphabet";
            lblSecondaryOutputAlphabet.Size = new System.Drawing.Size(211, 26);
            lblSecondaryOutputAlphabet.TabIndex = 10;
            lblSecondaryOutputAlphabet.Text = "Secondary Target Alphabet\r\n";
            // 
            // cmbSecondaryOutputAlphabet
            // 
            cmbSecondaryOutputAlphabet.FormattingEnabled = true;
            cmbSecondaryOutputAlphabet.Items.AddRange(new object[] { "Destination Alphabet", "English", "Babylonian & Akkadian Cuneiform", "Cyrillic", "Greek ", "Ge\'ez", "Kana" });
            cmbSecondaryOutputAlphabet.Location = new System.Drawing.Point(1061, 43);
            cmbSecondaryOutputAlphabet.Name = "cmbSecondaryOutputAlphabet";
            cmbSecondaryOutputAlphabet.Size = new System.Drawing.Size(122, 28);
            cmbSecondaryOutputAlphabet.TabIndex = 11;
            cmbSecondaryOutputAlphabet.SelectedIndexChanged += cmbSecondaryOutputAlphabet_SelectedIndexChanged;
            // 
            // rtbTertiaryOutputAlphabet
            // 
            rtbTertiaryOutputAlphabet.Font = new System.Drawing.Font("Segoe UI", 12F);
            rtbTertiaryOutputAlphabet.Location = new System.Drawing.Point(767, 568);
            rtbTertiaryOutputAlphabet.Name = "rtbTertiaryOutputAlphabet";
            rtbTertiaryOutputAlphabet.Size = new System.Drawing.Size(465, 224);
            rtbTertiaryOutputAlphabet.TabIndex = 12;
            rtbTertiaryOutputAlphabet.Text = "";
            // 
            // cmbTertiaryOutputAlphabet
            // 
            cmbTertiaryOutputAlphabet.FormattingEnabled = true;
            cmbTertiaryOutputAlphabet.Items.AddRange(new object[] { "Destination Alphabet", "English", "Babylonian & Akkadian Cuneiform", "Cyrillic", "Greek ", "Ge\'ez", "Kana" });
            cmbTertiaryOutputAlphabet.Location = new System.Drawing.Point(1061, 520);
            cmbTertiaryOutputAlphabet.Name = "cmbTertiaryOutputAlphabet";
            cmbTertiaryOutputAlphabet.Size = new System.Drawing.Size(122, 28);
            cmbTertiaryOutputAlphabet.TabIndex = 13;
            cmbTertiaryOutputAlphabet.SelectedIndexChanged += cmbTertiaryOutputAlphabet_SelectedIndexChanged;
            // 
            // lblTertiaryOutputAlphabet
            // 
            lblTertiaryOutputAlphabet.Font = new System.Drawing.Font("Consolas", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)0));
            lblTertiaryOutputAlphabet.Location = new System.Drawing.Point(799, 520);
            lblTertiaryOutputAlphabet.Name = "lblTertiaryOutputAlphabet";
            lblTertiaryOutputAlphabet.Size = new System.Drawing.Size(211, 26);
            lblTertiaryOutputAlphabet.TabIndex = 14;
            lblTertiaryOutputAlphabet.Text = "Tertiary Target Alphabet\r\n";
            // 
            // lblSourceAlphabet
            // 
            lblSourceAlphabet.Font = new System.Drawing.Font("Consolas", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)0));
            lblSourceAlphabet.Location = new System.Drawing.Point(120, 43);
            lblSourceAlphabet.Name = "lblSourceAlphabet";
            lblSourceAlphabet.Size = new System.Drawing.Size(211, 26);
            lblSourceAlphabet.TabIndex = 15;
            lblSourceAlphabet.Text = "Source Alphabet\r\n";
            // 
            // MainPageForm
            // 
            AutoScaleDimensions = new System.Drawing.SizeF(8F, 20F);
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            ClientSize = new System.Drawing.Size(1496, 926);
            Controls.Add(lblSourceAlphabet);
            Controls.Add(lblTertiaryOutputAlphabet);
            Controls.Add(cmbTertiaryOutputAlphabet);
            Controls.Add(rtbTertiaryOutputAlphabet);
            Controls.Add(cmbSecondaryOutputAlphabet);
            Controls.Add(lblSecondaryOutputAlphabet);
            Controls.Add(rtbSecondaryOutputAlphabet);
            Controls.Add(cmbPrimaryOutputAlphabet);
            Controls.Add(cmbInputAlphabet);
            Controls.Add(lblPrimaryOutputAlphabet);
            Controls.Add(btnSindarinTransliterate);
            Controls.Add(rtbPrimaryOutputAlphabet);
            Controls.Add(btnPhoneticize);
            Controls.Add(btnTransliterate);
            Controls.Add(rtbInputSpeech);
            Text = "The Transliterator";
            ResumeLayout(false);
        }

        private System.Windows.Forms.RichTextBox rtbTertiaryOutputAlphabet;
        private System.Windows.Forms.ComboBox cmbTertiaryOutputAlphabet;
        private System.Windows.Forms.Label lblTertiaryOutputAlphabet;
        private System.Windows.Forms.Label lblSourceAlphabet;

        private System.Windows.Forms.ComboBox cmbInputAlphabet;

        private System.Windows.Forms.RichTextBox rtbSecondaryOutputAlphabet;
        private System.Windows.Forms.Label lblSecondaryOutputAlphabet;

        private System.Windows.Forms.ComboBox cmbPrimaryOutputAlphabet;

        private System.Windows.Forms.ComboBox cmbSecondaryOutputAlphabet;

        private System.Windows.Forms.Button btnSindarinTransliterate;

        private System.Windows.Forms.RichTextBox rtbPrimaryOutputAlphabet;

        #endregion

        private System.Windows.Forms.RichTextBox rtbInputSpeech;
        private System.Windows.Forms.Button btnTransliterate;
        private System.Windows.Forms.Button btnPhoneticize;
        private System.Windows.Forms.Label lblPrimaryOutputAlphabet;
    }
}
