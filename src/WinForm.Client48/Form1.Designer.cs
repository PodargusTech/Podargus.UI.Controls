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
            this.modernTrackBar1 = new Podargus.UI.Controls.WinForms.ModernTrackBar.ModernTrackBar();
            this.comboBox1 = new System.Windows.Forms.ComboBox();
            this.modernTrackBar2 = new Podargus.UI.Controls.WinForms.ModernTrackBar.ModernTrackBar();
            this.modernDataGridView1 = new Podargus.UI.Controls.WinForms.DataGrid.ModernDataGridView();
            this.modernButton1 = new Podargus.UI.Controls.WinForms.ModernButtons.ModernButton();
            this.SuspendLayout();
            // 
            // modernTrackBar1
            // 
            this.modernTrackBar1.BackColor = System.Drawing.Color.Transparent;
            this.modernTrackBar1.Location = new System.Drawing.Point(136, 41);
            this.modernTrackBar1.MinMaxTextColor = System.Drawing.Color.Gray;
            this.modernTrackBar1.Name = "modernTrackBar1";
            this.modernTrackBar1.Size = new System.Drawing.Size(409, 87);
            this.modernTrackBar1.TabIndex = 0;
            this.modernTrackBar1.Theme = Podargus.UI.Controls.WinForms.ModernTrackBar.Enums.Themes.Custom;
            this.modernTrackBar1.ThumbBorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(218)))), ((int)(((byte)(37)))), ((int)(((byte)(29)))));
            this.modernTrackBar1.ThumbColor = System.Drawing.Color.White;
            this.modernTrackBar1.TrackEmptyColor = System.Drawing.Color.FromArgb(((int)(((byte)(220)))), ((int)(((byte)(220)))), ((int)(((byte)(225)))));
            this.modernTrackBar1.TrackerGradientEnd = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(87)))), ((int)(((byte)(34)))));
            this.modernTrackBar1.TrackerGradientStart = System.Drawing.Color.FromArgb(((int)(((byte)(218)))), ((int)(((byte)(37)))), ((int)(((byte)(29)))));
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
            this.modernTrackBar2.Location = new System.Drawing.Point(273, 364);
            this.modernTrackBar2.MinMaxTextColor = System.Drawing.Color.Gray;
            this.modernTrackBar2.Name = "modernTrackBar2";
            this.modernTrackBar2.Size = new System.Drawing.Size(434, 87);
            this.modernTrackBar2.TabIndex = 2;
            this.modernTrackBar2.Theme = Podargus.UI.Controls.WinForms.ModernTrackBar.Enums.Themes.Custom;
            this.modernTrackBar2.ThumbBorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(218)))), ((int)(((byte)(37)))), ((int)(((byte)(29)))));
            this.modernTrackBar2.ThumbColor = System.Drawing.Color.White;
            this.modernTrackBar2.TrackEmptyColor = System.Drawing.Color.FromArgb(((int)(((byte)(220)))), ((int)(((byte)(220)))), ((int)(((byte)(225)))));
            this.modernTrackBar2.TrackerGradientEnd = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(87)))), ((int)(((byte)(34)))));
            this.modernTrackBar2.TrackerGradientStart = System.Drawing.Color.FromArgb(((int)(((byte)(218)))), ((int)(((byte)(37)))), ((int)(((byte)(29)))));
            this.modernTrackBar2.ValueTextColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(40)))), ((int)(((byte)(40)))));
            // 
            // modernDataGridView1
            // 
            this.modernDataGridView1.AllowDrop = true;
            this.modernDataGridView1.BackColor = System.Drawing.Color.Transparent;
            this.modernDataGridView1.Location = new System.Drawing.Point(12, 41);
            this.modernDataGridView1.Name = "modernDataGridView1";
            this.modernDataGridView1.Size = new System.Drawing.Size(676, 240);
            this.modernDataGridView1.TabIndex = 3;
            this.modernDataGridView1.Text = "modernDataGridView1";
            // 
            // modernButton1
            // 
            this.modernButton1.BackColor = System.Drawing.Color.LightGoldenrodYellow;
            this.modernButton1.BorderRadius = 10;
            this.modernButton1.Cursor = System.Windows.Forms.Cursors.Hand;
            this.modernButton1.FlatAppearance.BorderSize = 0;
            this.modernButton1.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.modernButton1.Font = new System.Drawing.Font("Segoe UI Semibold", 9.5F);
            this.modernButton1.Location = new System.Drawing.Point(415, 492);
            this.modernButton1.Name = "modernButton1";
            this.modernButton1.Size = new System.Drawing.Size(139, 45);
            this.modernButton1.TabIndex = 4;
            this.modernButton1.Text = "Test Button";
            this.modernButton1.UseCompatibleTextRendering = true;
            this.modernButton1.UseVisualStyleBackColor = false;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(991, 627);
            this.Controls.Add(this.modernButton1);
            this.Controls.Add(this.modernDataGridView1);
            this.Controls.Add(this.modernTrackBar2);
            this.Controls.Add(this.comboBox1);
            this.Controls.Add(this.modernTrackBar1);
            this.Name = "Form1";
            this.Text = "Form1";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.ResumeLayout(false);

        }

        #endregion

        private Podargus.UI.Controls.WinForms.ModernTrackBar.ModernTrackBar modernTrackBar1;
        private System.Windows.Forms.ComboBox comboBox1;
        private Podargus.UI.Controls.WinForms.ModernTrackBar.ModernTrackBar modernTrackBar2;
        private Podargus.UI.Controls.WinForms.DataGrid.ModernDataGridView modernDataGridView1;
        private Podargus.UI.Controls.WinForms.ModernButtons.ModernButton modernButton1;
    }
}

