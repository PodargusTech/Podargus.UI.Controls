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
//    public partial class ModernTextBoxDemoForm : Form
//    {
//        public ModernTextBoxDemoForm()
//        {
//            InitializeComponent();
//        }
//    }
//}


using System;
using System.Drawing;
using System.Windows.Forms;
using Podargus.UI.Controls.WinForms.ModernTextBox;
using Podargus.UI.Controls.WinForms.ModernTextBox.Enums;

namespace WinForm.Client8._0
{
    public partial class ModernTextBoxDemoForm : Form
    {
        private Panel pnlHeader;
        private Panel pnlConfig;
        private Panel pnlContent;

        private Label lblHeaderTitle;
        private Label lblHeaderSubtitle;
        private ComboBox cmbTheme;
        private ComboBox cmbStyle;

        private ModernTextBox txtStandard;
        private ModernTextBox txtPassword;
        private ModernTextBox txtSearch;

        public ModernTextBoxDemoForm()
        {
            InitializeDemoUI();
            UpdateThemeAndStyle();
        }

        private void InitializeDemoUI()
        {
            // Window Settings
            this.Text = "Podargus ModernTextBox — Interactive Showcase";
            this.Size = new Size(700, 600);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Font = new Font("Segoe UI", 9.5f, FontStyle.Regular);
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;

            // =========================================================================
            // 1. HEADER PANEL
            // =========================================================================
            pnlHeader = new Panel
            {
                Dock = DockStyle.Top,
                Height = 85,
                Padding = new Padding(25, 15, 25, 10)
            };

            lblHeaderTitle = new Label
            {
                Text = "⚡ Podargus ModernTextBox Showcase",
                Font = new Font("Segoe UI", 15f, FontStyle.Bold),
                AutoSize = true,
                Location = new Point(20, 15)
            };

            lblHeaderSubtitle = new Label
            {
                Text = "Hardware-accelerated inputs with glowing focus borders and interactive GDI+ inline icons.",
                Font = new Font("Segoe UI", 9f),
                AutoSize = true,
                Location = new Point(22, 45)
            };

            pnlHeader.Controls.Add(lblHeaderTitle);
            pnlHeader.Controls.Add(lblHeaderSubtitle);
            this.Controls.Add(pnlHeader);

            // =========================================================================
            // 2. CONFIGURATION TOOLBAR
            // =========================================================================
            pnlConfig = new Panel
            {
                Location = new Point(25, 105),
                Size = new Size(635, 65)
            };

            Label lblTheme = new Label { Text = "THEME MODE:", Font = new Font("Segoe UI", 8.5f, FontStyle.Bold), ForeColor = Color.Gray, Location = new Point(20, 23), AutoSize = true };
            cmbTheme = new ComboBox { Location = new Point(125, 19), Width = 140, DropDownStyle = ComboBoxStyle.DropDownList, FlatStyle = FlatStyle.Flat };
            cmbTheme.Items.AddRange(Enum.GetNames(typeof(ThemeMode)));
            cmbTheme.SelectedItem = ThemeMode.Dark.ToString();
            cmbTheme.SelectedIndexChanged += (s, e) => UpdateThemeAndStyle();

            Label lblStyle = new Label { Text = "DESIGN STYLE:", Font = new Font("Segoe UI", 8.5f, FontStyle.Bold), ForeColor = Color.Gray, Location = new Point(290, 23), AutoSize = true };
            cmbStyle = new ComboBox { Location = new Point(395, 19), Width = 220, DropDownStyle = ComboBoxStyle.DropDownList, FlatStyle = FlatStyle.Flat };
            cmbStyle.Items.AddRange(Enum.GetNames(typeof(TextBoxStyle)));
            cmbStyle.SelectedItem = TextBoxStyle.DashboardPremium.ToString();
            cmbStyle.SelectedIndexChanged += (s, e) => UpdateThemeAndStyle();

            pnlConfig.Controls.Add(lblTheme); pnlConfig.Controls.Add(cmbTheme);
            pnlConfig.Controls.Add(lblStyle); pnlConfig.Controls.Add(cmbStyle);
            this.Controls.Add(pnlConfig);

            // =========================================================================
            // 3. MAIN CONTENT (INPUTS)
            // =========================================================================
            pnlContent = new Panel
            {
                Location = new Point(25, 190),
                Size = new Size(635, 340)
            };

            // 3A. Standard TextBox
            Label lblStandard = new Label { Text = "Standard Input (With Placeholder)", Font = new Font("Segoe UI", 8.5f, FontStyle.Bold), ForeColor = Color.Gray, Location = new Point(40, 30), AutoSize = true };
            txtStandard = new ModernTextBox
            {
                Type = TextBoxType.Standard,
                PlaceholderText = "Enter your username or email...",
                Location = new Point(40, 55),
                Size = new Size(550, 45)
            };

            // 3B. Password TextBox
            Label lblPassword = new Label { Text = "Secure Password Input (With Interactive Reveal Eye)", Font = new Font("Segoe UI", 8.5f, FontStyle.Bold), ForeColor = Color.Gray, Location = new Point(40, 120), AutoSize = true };
            txtPassword = new ModernTextBox
            {
                Type = TextBoxType.Password,
                PlaceholderText = "Enter your secure password...",
                Location = new Point(40, 145),
                Size = new Size(550, 45)
            };

            // 3C. Search TextBox
            Label lblSearch = new Label { Text = "Search Input (With Search Glass & Clear 'X' Button)", Font = new Font("Segoe UI", 8.5f, FontStyle.Bold), ForeColor = Color.Gray, Location = new Point(40, 210), AutoSize = true };
            txtSearch = new ModernTextBox
            {
                Type = TextBoxType.Search,
                PlaceholderText = "Search the database...",
                Location = new Point(40, 235),
                Size = new Size(550, 45)
            };

            // Dummy button just to steal focus so you can test the "Lost Focus" blur effect
            Button btnDummyFocus = new Button
            {
                Text = "Click to Remove Focus",
                Location = new Point(40, 295),
                Size = new Size(150, 30),
                FlatStyle = FlatStyle.Flat
            };

            pnlContent.Controls.Add(lblStandard); pnlContent.Controls.Add(txtStandard);
            pnlContent.Controls.Add(lblPassword); pnlContent.Controls.Add(txtPassword);
            pnlContent.Controls.Add(lblSearch); pnlContent.Controls.Add(txtSearch);
            pnlContent.Controls.Add(btnDummyFocus);

            this.Controls.Add(pnlContent);
        }

        private void UpdateThemeAndStyle()
        {
            var theme = (ThemeMode)Enum.Parse(typeof(ThemeMode), cmbTheme.SelectedItem.ToString());
            var style = (TextBoxStyle)Enum.Parse(typeof(TextBoxStyle), cmbStyle.SelectedItem.ToString());

            // 1. Update Controls
            txtStandard.Theme = theme; txtStandard.Style = style;
            txtPassword.Theme = theme; txtPassword.Style = style;
            txtSearch.Theme = theme; txtSearch.Style = style;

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
