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
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            rtbInputSpeech = new System.Windows.Forms.RichTextBox();
            btnTransliterate = new System.Windows.Forms.Button();
            btnPhoneticize = new System.Windows.Forms.Button();
            rtbOutputSpeech = new System.Windows.Forms.RichTextBox();
            btnSindarinTransliterate = new System.Windows.Forms.Button();
            lblCuneiform = new System.Windows.Forms.Label();
            SuspendLayout();
            // 
            // rtbInputSpeech
            // 
            rtbInputSpeech.Location = new System.Drawing.Point(92, 58);
            rtbInputSpeech.MaxLength = 300;
            rtbInputSpeech.Name = "rtbInputSpeech";
            rtbInputSpeech.Size = new System.Drawing.Size(390, 175);
            rtbInputSpeech.TabIndex = 0;
            rtbInputSpeech.Text = "";
            // 
            // btnTransliterate
            // 
            btnTransliterate.Location = new System.Drawing.Point(120, 300);
            btnTransliterate.Name = "btnTransliterate";
            btnTransliterate.Size = new System.Drawing.Size(111, 60);
            btnTransliterate.TabIndex = 2;
            btnTransliterate.Text = "Cuneiform Transliteration";
            btnTransliterate.UseVisualStyleBackColor = true;
            btnTransliterate.Click += btnTransliterate_Click;
            // 
            // btnPhoneticize
            // 
            btnPhoneticize.Location = new System.Drawing.Point(254, 300);
            btnPhoneticize.Name = "btnPhoneticize";
            btnPhoneticize.Size = new System.Drawing.Size(94, 29);
            btnPhoneticize.TabIndex = 3;
            btnPhoneticize.Text = "Phoneticize";
            btnPhoneticize.UseVisualStyleBackColor = true;
            btnPhoneticize.Click += btnPhoneticize_Click;
            // 
            // rtbOutputSpeech
            // 
            rtbOutputSpeech.Font = new System.Drawing.Font("Segoe UI", 12F);
            rtbOutputSpeech.Location = new System.Drawing.Point(92, 568);
            rtbOutputSpeech.Name = "rtbOutputSpeech";
            rtbOutputSpeech.Size = new System.Drawing.Size(440, 224);
            rtbOutputSpeech.TabIndex = 4;
            rtbOutputSpeech.Text = "";
            // 
            // btnSindarinTransliterate
            // 
            btnSindarinTransliterate.Location = new System.Drawing.Point(371, 303);
            btnSindarinTransliterate.Name = "btnSindarinTransliterate";
            btnSindarinTransliterate.Size = new System.Drawing.Size(111, 60);
            btnSindarinTransliterate.TabIndex = 5;
            btnSindarinTransliterate.Text = "Sindarin Transliteration";
            btnSindarinTransliterate.UseVisualStyleBackColor = true;
            btnSindarinTransliterate.Click += btnSindarinTransliterate_Click;
            // 
            // label1
            // 
            lblCuneiform.Location = new System.Drawing.Point(132, 505);
            lblCuneiform.Name = "label1";
            lblCuneiform.Size = new System.Drawing.Size(159, 47);
            lblCuneiform.TabIndex = 6;
            lblCuneiform.Text = "label1";
            // 
            // MainPageForm
            // 
            AutoScaleDimensions = new System.Drawing.SizeF(8F, 20F);
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            ClientSize = new System.Drawing.Size(1496, 926);
            Controls.Add(lblCuneiform);
            Controls.Add(btnSindarinTransliterate);
            Controls.Add(rtbOutputSpeech);
            Controls.Add(btnPhoneticize);
            Controls.Add(btnTransliterate);
            Controls.Add(rtbInputSpeech);
            Text = "Form1";
            ResumeLayout(false);
        }

        private System.Windows.Forms.Button btnSindarinTransliterate;

        private System.Windows.Forms.RichTextBox rtbOutputSpeech;

        #endregion

        private System.Windows.Forms.RichTextBox rtbInputSpeech;
        private System.Windows.Forms.Button btnTransliterate;
        private Button btnPhoneticize;
        private Label lblCuneiform;
    }
}
