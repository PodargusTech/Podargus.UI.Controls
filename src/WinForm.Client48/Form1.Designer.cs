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
            this.modernTrackBar1 = new Podargus.UI.WinForms.TrackBar.ModernTrackBar();
            this.SuspendLayout();
            // 
            // modernTrackBar1
            // 
            this.modernTrackBar1.BackColor = System.Drawing.Color.Transparent;
            this.modernTrackBar1.BorderRadius = 1;
            this.modernTrackBar1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.modernTrackBar1.BorderWidth = 5F;
            this.modernTrackBar1.Cursor = System.Windows.Forms.Cursors.Hand;
            this.modernTrackBar1.IsRoundOfValue = true;
            this.modernTrackBar1.Location = new System.Drawing.Point(193, 74);
            this.modernTrackBar1.MinMaxTextColor = System.Drawing.Color.Gray;
            this.modernTrackBar1.Name = "modernTrackBar1";
            this.modernTrackBar1.Size = new System.Drawing.Size(372, 98);
            this.modernTrackBar1.Style = Podargus.UI.WinForms.TrackBar.Enums.TrackBarAppearanceStyle.Underline;
            this.modernTrackBar1.TabIndex = 0;
            this.modernTrackBar1.ThumbBorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(218)))), ((int)(((byte)(37)))), ((int)(((byte)(29)))));
            this.modernTrackBar1.ThumbColor = System.Drawing.Color.White;
            this.modernTrackBar1.TrackEmptyColor = System.Drawing.Color.FromArgb(((int)(((byte)(220)))), ((int)(((byte)(220)))), ((int)(((byte)(225)))));
            this.modernTrackBar1.TrackerGradientEnd = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(87)))), ((int)(((byte)(34)))));
            this.modernTrackBar1.TrackerGradientStart = System.Drawing.Color.FromArgb(((int)(((byte)(218)))), ((int)(((byte)(37)))), ((int)(((byte)(29)))));
            this.modernTrackBar1.ValueTextColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(40)))), ((int)(((byte)(40)))));
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.modernTrackBar1);
            this.Name = "Form1";
            this.Text = "Form1";
            this.ResumeLayout(false);

        }

        #endregion

        private Podargus.UI.WinForms.TrackBar.ModernTrackBar modernTrackBar1;
    }
}