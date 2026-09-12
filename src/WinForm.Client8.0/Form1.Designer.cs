namespace WinForm.Client8._0
{
    partial class Form1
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
            modernTrackBar1 = new GRIT.UI.Controls.WinForms.ModernTrackBar.ModernTrackBar();
            comboBox1 = new ComboBox();
            modernTrackBar2 = new GRIT.UI.Controls.WinForms.ModernTrackBar.ModernTrackBar();
            SuspendLayout();
            // 
            // modernTrackBar1
            // 
            modernTrackBar1.BackColor = Color.Transparent;
            modernTrackBar1.Location = new Point(199, 44);
            modernTrackBar1.MinMaxTextColor = Color.Gray;
            modernTrackBar1.Name = "modernTrackBar1";
            modernTrackBar1.Size = new Size(439, 84);
            modernTrackBar1.TabIndex = 0;
            modernTrackBar1.Theme = GRIT.UI.Controls.WinForms.ModernTrackBar.Enums.Themes.Custom;
            modernTrackBar1.ThumbBorderColor = Color.FromArgb(218, 37, 29);
            modernTrackBar1.ThumbColor = Color.White;
            modernTrackBar1.TrackEmptyColor = Color.FromArgb(220, 220, 225);
            modernTrackBar1.TrackerGradientEnd = Color.FromArgb(255, 87, 34);
            modernTrackBar1.TrackerGradientStart = Color.FromArgb(218, 37, 29);
            modernTrackBar1.ValueTextColor = Color.FromArgb(40, 40, 40);
            // 
            // comboBox1
            // 
            comboBox1.FormattingEnabled = true;
            comboBox1.Location = new Point(344, 259);
            comboBox1.Name = "comboBox1";
            comboBox1.Size = new Size(151, 28);
            comboBox1.TabIndex = 1;
            comboBox1.SelectedIndexChanged += comboBox1_SelectedIndexChanged;
            // 
            // modernTrackBar2
            // 
            modernTrackBar2.BackColor = Color.Transparent;
            modernTrackBar2.Location = new Point(163, 303);
            modernTrackBar2.MinMaxTextColor = Color.Gray;
            modernTrackBar2.Name = "modernTrackBar2";
            modernTrackBar2.Size = new Size(299, 65);
            modernTrackBar2.TabIndex = 2;
            modernTrackBar2.ThumbBorderColor = Color.FromArgb(218, 37, 29);
            modernTrackBar2.ThumbColor = Color.White;
            modernTrackBar2.TrackEmptyColor = Color.FromArgb(220, 220, 225);
            modernTrackBar2.TrackerGradientEnd = Color.FromArgb(255, 87, 34);
            modernTrackBar2.TrackerGradientStart = Color.FromArgb(218, 37, 29);
            modernTrackBar2.ValueTextColor = Color.FromArgb(40, 40, 40);
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(modernTrackBar2);
            Controls.Add(comboBox1);
            Controls.Add(modernTrackBar1);
            Name = "Form1";
            Text = "Form1";
            Load += Form1_Load;
            ResumeLayout(false);
        }

        #endregion

        private GRIT.UI.Controls.WinForms.ModernTrackBar.ModernTrackBar modernTrackBar1;
        private ComboBox comboBox1;
        private GRIT.UI.Controls.WinForms.ModernTrackBar.ModernTrackBar modernTrackBar2;
    }
}
