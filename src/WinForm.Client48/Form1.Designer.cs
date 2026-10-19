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
            this.modernButton1 = new Podargus.UI.WinForms.Button.ModernButton();
            this.SuspendLayout();
            // 
            // modernButton1
            // 
            this.modernButton1.BackColor = System.Drawing.Color.Transparent;
            this.modernButton1.Cursor = System.Windows.Forms.Cursors.Hand;
            this.modernButton1.CustomBorderColor = System.Drawing.Color.DodgerBlue;
            this.modernButton1.CustomDisabledColor = System.Drawing.Color.FromArgb(((int)(((byte)(204)))), ((int)(((byte)(204)))), ((int)(((byte)(204)))));
            this.modernButton1.CustomDisabledTextColor = System.Drawing.Color.FromArgb(((int)(((byte)(160)))), ((int)(((byte)(160)))), ((int)(((byte)(160)))));
            this.modernButton1.CustomHoverBorderColor = System.Drawing.Color.RoyalBlue;
            this.modernButton1.CustomHoverColor = System.Drawing.Color.RoyalBlue;
            this.modernButton1.CustomHoverTextColor = System.Drawing.Color.White;
            this.modernButton1.CustomPressedBorderColor = System.Drawing.Color.DarkBlue;
            this.modernButton1.CustomPressedColor = System.Drawing.Color.DarkBlue;
            this.modernButton1.CustomPressedTextColor = System.Drawing.Color.White;
            this.modernButton1.CustomPrimaryColor = System.Drawing.Color.DodgerBlue;
            this.modernButton1.CustomTextColor = System.Drawing.Color.White;
            this.modernButton1.FlatAppearance.BorderSize = 0;
            this.modernButton1.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.modernButton1.Font = new System.Drawing.Font("Segoe UI Semibold", 9.5F);
            this.modernButton1.Location = new System.Drawing.Point(435, 68);
            this.modernButton1.Name = "modernButton1";
            this.modernButton1.Size = new System.Drawing.Size(130, 40);
            this.modernButton1.TabIndex = 0;
            this.modernButton1.Text = "modernButton1";
            this.modernButton1.UseVisualStyleBackColor = false;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.modernButton1);
            this.Name = "Form1";
            this.Text = "Form1";
            this.ResumeLayout(false);

        }

        #endregion

        private Podargus.UI.WinForms.Button.ModernButton modernButton1;
    }
}