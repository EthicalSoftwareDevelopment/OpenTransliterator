namespace SumeroAkkadian.CuneiformGenerator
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            rtbInputSpeech = new RichTextBox();
            rtbOutputSpeech = new RichTextBox();
            btnTransliterate = new Button();
            btnPhoneticize = new Button();
            SuspendLayout();
            // 
            // rtbInputSpeech
            // 
            rtbInputSpeech.Location = new Point(92, 58);
            rtbInputSpeech.MaxLength = 40;
            rtbInputSpeech.Name = "rtbInputSpeech";
            rtbInputSpeech.Size = new Size(236, 175);
            rtbInputSpeech.TabIndex = 0;
            rtbInputSpeech.Text = "";
            // 
            // btnTransliterate
            // 
            btnTransliterate.Location = new Point(120, 300);
            btnTransliterate.Name = "btnTransliterate";
            btnTransliterate.Size = new Size(99, 29);
            btnTransliterate.TabIndex = 2;
            btnTransliterate.Text = "Transliterate";
            btnTransliterate.UseVisualStyleBackColor = true;
            btnTransliterate.Click += btnTransliterate_Click;
            // 
            // rtbOutputSpeech
            // 
            rtbOutputSpeech.Location = new Point(92, 58);
            rtbOutputSpeech.MaxLength = 40;
            rtbOutputSpeech.Name = "rtbOutputSpeech";
            rtbOutputSpeech.Size = new Size(236, 175);
            rtbOutputSpeech.TabIndex = 0;
            rtbOutputSpeech.Text = "";
            // 
            // btnPhoneticize
            // 
            btnPhoneticize.Location = new Point(254, 300);
            btnPhoneticize.Name = "btnPhoneticize";
            btnPhoneticize.Size = new Size(94, 29);
            btnPhoneticize.TabIndex = 3;
            btnPhoneticize.Text = "Phoneticize";
            btnPhoneticize.UseVisualStyleBackColor = true;
            btnPhoneticize.Click += btnPhoneticize_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1496, 926);
            Controls.Add(btnPhoneticize);
            Controls.Add(btnTransliterate);
            Controls.Add(rtbInputSpeech);
            Name = "MainPageForm";
            Text = "Form1";
            ResumeLayout(false);
        }

        #endregion

        private RichTextBox rtbInputSpeech;
        private RichTextBox rtbOutputSpeech;
        private Button btnTransliterate;
        private Button btnPhoneticize;
    }
}
