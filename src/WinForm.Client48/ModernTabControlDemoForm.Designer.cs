namespace WinForm.Client48
{
    partial class ModernTabControlDemoForm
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
            this.modernTabControl1 = new Podargus.UI.Controls.WinForms.ModernTabControl.ModernTabControl();
            this.tabPage1 = new System.Windows.Forms.TabPage();
            this.tabPage2 = new System.Windows.Forms.TabPage();
            this.modernTabControl1.SuspendLayout();
            this.SuspendLayout();
            // 
            // modernTabControl1
            // 
            this.modernTabControl1.Alignment = System.Windows.Forms.TabAlignment.Left;
            this.modernTabControl1.Controls.Add(this.tabPage1);
            this.modernTabControl1.Controls.Add(this.tabPage2);
            this.modernTabControl1.Cursor = System.Windows.Forms.Cursors.Default;
            this.modernTabControl1.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.modernTabControl1.ItemSize = new System.Drawing.Size(45, 160);
            this.modernTabControl1.LayoutStyle = Podargus.UI.Controls.WinForms.ModernTabControl.Enums.TabLayoutStyle.Sidebar;
            this.modernTabControl1.Location = new System.Drawing.Point(151, 74);
            this.modernTabControl1.Multiline = true;
            this.modernTabControl1.Name = "modernTabControl1";
            this.modernTabControl1.SelectedIndex = 0;
            this.modernTabControl1.Size = new System.Drawing.Size(698, 413);
            this.modernTabControl1.TabIndex = 0;
            this.modernTabControl1.Theme = Podargus.UI.Controls.WinForms.ModernTabControl.Enums.ThemeMode.Light;
            // 
            // tabPage1
            // 
            this.tabPage1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(250)))), ((int)(((byte)(252)))));
            this.tabPage1.Location = new System.Drawing.Point(164, 4);
            this.tabPage1.Name = "tabPage1";
            this.tabPage1.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage1.Size = new System.Drawing.Size(530, 405);
            this.tabPage1.TabIndex = 0;
            this.tabPage1.Text = "tabPage1";
            // 
            // tabPage2
            // 
            this.tabPage2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(250)))), ((int)(((byte)(252)))));
            this.tabPage2.Location = new System.Drawing.Point(164, 4);
            this.tabPage2.Name = "tabPage2";
            this.tabPage2.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage2.Size = new System.Drawing.Size(530, 405);
            this.tabPage2.TabIndex = 1;
            this.tabPage2.Text = "tabPage2";
            // 
            // ModernTabControlDemoForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1091, 710);
            this.Controls.Add(this.modernTabControl1);
            this.Name = "ModernTabControlDemoForm";
            this.Text = "ModernTabControlDemoForm";
            this.modernTabControl1.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private Podargus.UI.Controls.WinForms.ModernTabControl.ModernTabControl modernTabControl1;
        private System.Windows.Forms.TabPage tabPage1;
        private System.Windows.Forms.TabPage tabPage2;
    }
}