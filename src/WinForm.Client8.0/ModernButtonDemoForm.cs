//using System;
//using System.Collections.Generic;
//using System.ComponentModel;
//using System.Data;
//using System.Drawing;
//using System.Linq;
//using System.Text;
//using System.Threading.Tasks;
//using System.Windows.Forms;

//namespace WinForm.Client8._0
//{
//    public partial class ModernButtonDemoForm : Form
//    {
//        public ModernButtonDemoForm()
//        {
//            InitializeComponent();
//        }
//    }
//}




using Podargus.UI.Controls.WinForms.ModernButtons;
using Podargus.UI.Controls.WinForms.ModernButtons.Enums;
using System;
using System.Drawing;
using System.Windows.Forms;

namespace WinForm.Client8._0
{
    public class ModernButtonsDemoForm : Form
    {
        private Panel pnlHeader;
        private Panel pnlConfig;
        private Panel pnlContent;

        private Label lblHeaderTitle;
        private Label lblHeaderSubtitle;
        private ComboBox cmbTheme;
        private ComboBox cmbStyle;

        private ModernButton btnPrimary1;
        private ModernButton btnSecondary1;
        private ModernButton btnPrimary2;
        private ModernButton btnSecondary2;

        public ModernButtonsDemoForm()
        {
            InitializeDemoUI();
            UpdateThemeAndStyle();
        }

        private void InitializeDemoUI()
        {
            // Window Settings
            this.Text = "Podargus ModernButtons — Interactive Showcase";
            this.Size = new Size(700, 500);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Font = new Font("Segoe UI", 9.5f, FontStyle.Regular);
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;

            // =========================================================================
            // 1. HEADER PANEL
            // =========================================================================
            pnlHeader = new Panel { Dock = DockStyle.Top, Height = 85, Padding = new Padding(25, 15, 25, 10) };

            lblHeaderTitle = new Label { Text = "⚡ Podargus ModernButton Showcase", Font = new Font("Segoe UI", 15f, FontStyle.Bold), AutoSize = true, Location = new Point(20, 15) };
            lblHeaderSubtitle = new Label { Text = "Hardware-accelerated buttons with hover states, rounded corners, and native routing.", Font = new Font("Segoe UI", 9f), AutoSize = true, Location = new Point(22, 45) };

            pnlHeader.Controls.Add(lblHeaderTitle);
            pnlHeader.Controls.Add(lblHeaderSubtitle);
            this.Controls.Add(pnlHeader);

            // =========================================================================
            // 2. CONFIGURATION TOOLBAR
            // =========================================================================
            pnlConfig = new Panel { Location = new Point(25, 105), Size = new Size(635, 65) };

            Label lblTheme = new Label { Text = "THEME MODE:", Font = new Font("Segoe UI", 8.5f, FontStyle.Bold), ForeColor = Color.Gray, Location = new Point(20, 23), AutoSize = true };
            cmbTheme = new ComboBox { Location = new Point(135, 19), Width = 140, DropDownStyle = ComboBoxStyle.DropDownList, FlatStyle = FlatStyle.Flat };
            cmbTheme.Items.AddRange(Enum.GetNames(typeof(ThemeMode)));
            cmbTheme.SelectedItem = ThemeMode.Dark.ToString();
            cmbTheme.SelectedIndexChanged += (s, e) => UpdateThemeAndStyle();

            Label lblStyle = new Label { Text = "DESIGN STYLE:", Font = new Font("Segoe UI", 8.5f, FontStyle.Bold), ForeColor = Color.Gray, Location = new Point(290, 23), AutoSize = true };
            cmbStyle = new ComboBox { Location = new Point(410, 19), Width = 220, DropDownStyle = ComboBoxStyle.DropDownList, FlatStyle = FlatStyle.Flat };
            cmbStyle.Items.AddRange(Enum.GetNames(typeof(ButtonDesignStyle)));
            cmbStyle.SelectedItem = ButtonDesignStyle.DashboardPremium.ToString();
            cmbStyle.SelectedIndexChanged += (s, e) => UpdateThemeAndStyle();

            pnlConfig.Controls.Add(lblTheme); pnlConfig.Controls.Add(cmbTheme);
            pnlConfig.Controls.Add(lblStyle); pnlConfig.Controls.Add(cmbStyle);
            this.Controls.Add(pnlConfig);

            // =========================================================================
            // 3. MAIN CONTENT (BUTTONS)
            // =========================================================================
            pnlContent = new Panel { Location = new Point(25, 190), Size = new Size(635, 240) };

            Label lblPrimary = new Label { Text = "Primary Action Buttons (IsPrimary = true)", Font = new Font("Segoe UI", 8.5f, FontStyle.Bold), ForeColor = Color.Gray, Location = new Point(40, 30), AutoSize = true };

            btnPrimary1 = new ModernButton { Text = "Save Changes", Location = new Point(40, 60), Size = new Size(150, 45), IsPrimary = true };
            btnPrimary2 = new ModernButton { Text = "Deploy App", Location = new Point(210, 60), Size = new Size(150, 45), IsPrimary = true };

            Label lblSecondary = new Label { Text = "Secondary Action Buttons (IsPrimary = false)", Font = new Font("Segoe UI", 8.5f, FontStyle.Bold), ForeColor = Color.Gray, Location = new Point(40, 130), AutoSize = true };

            btnSecondary1 = new ModernButton { Text = "Cancel", Location = new Point(40, 160), Size = new Size(150, 45), IsPrimary = false };
            btnSecondary2 = new ModernButton { Text = "Read Docs", Location = new Point(210, 160), Size = new Size(150, 45), IsPrimary = false };

            pnlContent.Controls.Add(lblPrimary); pnlContent.Controls.Add(btnPrimary1); pnlContent.Controls.Add(btnPrimary2);
            pnlContent.Controls.Add(lblSecondary); pnlContent.Controls.Add(btnSecondary1); pnlContent.Controls.Add(btnSecondary2);

            this.Controls.Add(pnlContent);
        }

        private void UpdateThemeAndStyle()
        {
            var theme = (ThemeMode)Enum.Parse(typeof(ThemeMode), cmbTheme.SelectedItem.ToString());
            var style = (ButtonDesignStyle)Enum.Parse(typeof(ButtonDesignStyle), cmbStyle.SelectedItem.ToString());

            // 1. Update Buttons
            btnPrimary1.Theme = theme; btnPrimary1.Style = style;
            btnPrimary2.Theme = theme; btnPrimary2.Style = style;
            btnSecondary1.Theme = theme; btnSecondary1.Style = style;
            btnSecondary2.Theme = theme; btnSecondary2.Style = style;

            // 2. Update Host Window Colors (Dynamic Theming)
            bool isDark = (theme == ThemeMode.Dark);

            Color bgWindow = isDark ? Color.FromArgb(24, 24, 30) : Color.FromArgb(240, 243, 246);
            Color bgCards = isDark ? Color.FromArgb(32, 32, 40) : Color.FromArgb(255, 255, 255);
            Color bgHeader = isDark ? Color.FromArgb(18, 18, 22) : Color.FromArgb(248, 250, 252);
            Color textPrimary = isDark ? Color.White : Color.FromArgb(20, 25, 35);
            Color textMuted = isDark ? Color.FromArgb(160, 165, 180) : Color.FromArgb(100, 110, 125);
            Color btnBaseBg = isDark ? Color.FromArgb(45, 45, 55) : Color.White;

            this.BackColor = bgWindow;
            pnlHeader.BackColor = bgHeader;
            pnlConfig.BackColor = bgCards;
            pnlContent.BackColor = bgCards;

            lblHeaderTitle.ForeColor = isDark ? Color.FromArgb(0, 240, 255) : Color.FromArgb(0, 120, 212);
            lblHeaderSubtitle.ForeColor = textMuted;

            cmbTheme.BackColor = btnBaseBg; cmbTheme.ForeColor = textPrimary;
            cmbStyle.BackColor = btnBaseBg; cmbStyle.ForeColor = textPrimary;
        }
    }
}
