namespace WinForm.Client48
{
    partial class Form1
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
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
            this.modernTrackBar1 = new GRIT.UI.Controls.WinForms.ModernTrackBar.ModernTrackBar();
            this.comboBox1 = new System.Windows.Forms.ComboBox();
            this.modernTrackBar2 = new GRIT.UI.Controls.WinForms.ModernTrackBar.ModernTrackBar();
            this.SuspendLayout();
            // 
            // modernTrackBar1
            // 
            this.modernTrackBar1.BackColor = System.Drawing.Color.Transparent;
            this.modernTrackBar1.ConversionAbsVal = 2475D;
            this.modernTrackBar1.ConversionDivFact = 17D;
            this.modernTrackBar1.Inverted = false;
            this.modernTrackBar1.IsRoundOfValue = false;
            this.modernTrackBar1.LargeChange = 5D;
            this.modernTrackBar1.Location = new System.Drawing.Point(136, 41);
            this.modernTrackBar1.Maximum = 100D;
            this.modernTrackBar1.Minimum = 0D;
            this.modernTrackBar1.MinMaxTextColor = System.Drawing.Color.Gray;
            this.modernTrackBar1.Name = "modernTrackBar1";
            this.modernTrackBar1.ShowConverSion = true;
            this.modernTrackBar1.Size = new System.Drawing.Size(409, 87);
            this.modernTrackBar1.SmallChange = 1D;
            this.modernTrackBar1.TabIndex = 0;
            this.modernTrackBar1.Theme = GRIT.UI.Controls.WinForms.ModernTrackBar.Enums.Themes.Custom;
            this.modernTrackBar1.ThumbBorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(218)))), ((int)(((byte)(37)))), ((int)(((byte)(29)))));
            this.modernTrackBar1.ThumbColor = System.Drawing.Color.White;
            this.modernTrackBar1.TrackEmptyColor = System.Drawing.Color.FromArgb(((int)(((byte)(220)))), ((int)(((byte)(220)))), ((int)(((byte)(225)))));
            this.modernTrackBar1.TrackerGradientEnd = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(87)))), ((int)(((byte)(34)))));
            this.modernTrackBar1.TrackerGradientStart = System.Drawing.Color.FromArgb(((int)(((byte)(218)))), ((int)(((byte)(37)))), ((int)(((byte)(29)))));
            this.modernTrackBar1.Unit = "";
            this.modernTrackBar1.Value = 0D;
            this.modernTrackBar1.ValueTextColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(40)))), ((int)(((byte)(40)))));
            // 
            // comboBox1
            // 
            this.comboBox1.FormattingEnabled = true;
            this.comboBox1.Location = new System.Drawing.Point(304, 257);
            this.comboBox1.Name = "comboBox1";
            this.comboBox1.Size = new System.Drawing.Size(121, 24);
            this.comboBox1.TabIndex = 1;
            this.comboBox1.SelectedIndexChanged += new System.EventHandler(this.comboBox1_SelectedIndexChanged);
            // 
            // modernTrackBar2
            // 
            this.modernTrackBar2.BackColor = System.Drawing.Color.Transparent;
            this.modernTrackBar2.ConversionAbsVal = 2475D;
            this.modernTrackBar2.ConversionDivFact = 17D;
            this.modernTrackBar2.Inverted = false;
            this.modernTrackBar2.IsRoundOfValue = false;
            this.modernTrackBar2.LargeChange = 5D;
            this.modernTrackBar2.Location = new System.Drawing.Point(304, 330);
            this.modernTrackBar2.Maximum = 100D;
            this.modernTrackBar2.Minimum = 0D;
            this.modernTrackBar2.MinMaxTextColor = System.Drawing.Color.Gray;
            this.modernTrackBar2.Name = "modernTrackBar2";
            this.modernTrackBar2.ShowConverSion = true;
            this.modernTrackBar2.Size = new System.Drawing.Size(280, 85);
            this.modernTrackBar2.SmallChange = 1D;
            this.modernTrackBar2.TabIndex = 2;
            this.modernTrackBar2.Theme = GRIT.UI.Controls.WinForms.ModernTrackBar.Enums.Themes.GRITSpecial;
            this.modernTrackBar2.ThumbBorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(218)))), ((int)(((byte)(37)))), ((int)(((byte)(29)))));
            this.modernTrackBar2.ThumbColor = System.Drawing.Color.White;
            this.modernTrackBar2.TrackEmptyColor = System.Drawing.Color.FromArgb(((int)(((byte)(220)))), ((int)(((byte)(220)))), ((int)(((byte)(225)))));
            this.modernTrackBar2.TrackerGradientEnd = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(87)))), ((int)(((byte)(34)))));
            this.modernTrackBar2.TrackerGradientStart = System.Drawing.Color.FromArgb(((int)(((byte)(218)))), ((int)(((byte)(37)))), ((int)(((byte)(29)))));
            this.modernTrackBar2.Unit = "";
            this.modernTrackBar2.Value = 0D;
            this.modernTrackBar2.ValueTextColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(40)))), ((int)(((byte)(40)))));
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.modernTrackBar2);
            this.Controls.Add(this.comboBox1);
            this.Controls.Add(this.modernTrackBar1);
            this.Name = "Form1";
            this.Text = "Form1";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.ResumeLayout(false);

        }

        #endregion

        private GRIT.UI.Controls.WinForms.ModernTrackBar.ModernTrackBar modernTrackBar1;
        private System.Windows.Forms.ComboBox comboBox1;
        private GRIT.UI.Controls.WinForms.ModernTrackBar.ModernTrackBar modernTrackBar2;
    }
}

