////using System;
////using System.Collections.Generic;
////using System.ComponentModel;
////using System.Data;
////using System.Drawing;
////using System.Linq;
////using System.Text;
////using System.Threading.Tasks;
////using System.Windows.Forms;

////namespace WinForm.Client8._0
////{
////    public partial class ModernExpanderDemoForm : Form
////    {
////        public ModernExpanderDemoForm()
////        {
////            InitializeComponent();
////        }
////    }
////}

//using ModernExpander = Podargus.UI.Controls.WinForms.ModernExpander.ModernExpander;

//using Podargus.UI.Controls.WinForms.ModernExpander;
//using Podargus.UI.Controls.WinForms.ModernExpander.Enums;
//using System;
//using System.Drawing;
//using System.Windows.Forms;

//namespace WinForm.Client8._0
//{
//    public partial class ModernExpanderDemoForm : Form
//    {
//        private Panel pnlHeader;
//        private Panel pnlConfig;
//        private FlowLayoutPanel pnlAccordion; // Magic layout panel for smooth pushing

//        private Label lblHeaderTitle;
//        private Label lblHeaderSubtitle;
//        private ComboBox cmbTheme;
//        private ComboBox cmbStyle;

//        // Expanders
//        private Podargus.UI.Controls.WinForms.ModernExpander.ModernExpander expAccount;
//        private Podargus.UI.Controls.WinForms.ModernExpander.ModernExpander expNetwork;
//        private Podargus.UI.Controls.WinForms.ModernExpander.ModernExpander expSecurity;

//        public ModernExpanderDemoForm()
//        {
//            InitializeDemoUI();
//            UpdateThemeAndStyle();
//        }

//        private void InitializeDemoUI()
//        {
//            // Window Settings
//            this.Text = "Podargus ModernExpander — Interactive Showcase";
//            this.Size = new Size(800, 750);
//            this.StartPosition = FormStartPosition.CenterScreen;
//            this.Font = new Font("Segoe UI", 9.5f, FontStyle.Regular);
//            this.FormBorderStyle = FormBorderStyle.FixedSingle;
//            this.MaximizeBox = false;
//            this.BackColor = Color.FromArgb(24, 24, 30);

//            // =========================================================================
//            // 1. HEADER PANEL
//            // =========================================================================
//            pnlHeader = new Panel { Dock = DockStyle.Top, Height = 85, Padding = new Padding(25, 15, 25, 10), BackColor = Color.FromArgb(18, 18, 22) };
//            lblHeaderTitle = new Label { Text = "⚡ Podargus ModernExpander Showcase", Font = new Font("Segoe UI", 15f, FontStyle.Bold), ForeColor = Color.FromArgb(0, 240, 255), AutoSize = true, Location = new Point(20, 15) };
//            lblHeaderSubtitle = new Label { Text = "Hardware-accelerated collapsible panels with rotating chevrons and dual-text headers.", Font = new Font("Segoe UI", 9f), ForeColor = Color.FromArgb(160, 165, 180), AutoSize = true, Location = new Point(22, 45) };
//            pnlHeader.Controls.Add(lblHeaderTitle); pnlHeader.Controls.Add(lblHeaderSubtitle);
//            this.Controls.Add(pnlHeader);

//            // =========================================================================
//            // 2. CONFIGURATION TOOLBAR
//            // =========================================================================
//            pnlConfig = new Panel { Dock = DockStyle.Top, Height = 65, BackColor = Color.FromArgb(32, 32, 40) };

//            Label lblTheme = new Label { Text = "THEME MODE:", Font = new Font("Segoe UI", 8.5f, FontStyle.Bold), ForeColor = Color.Gray, Location = new Point(20, 23), AutoSize = true };
//            cmbTheme = new ComboBox { Location = new Point(125, 19), Width = 140, DropDownStyle = ComboBoxStyle.DropDownList, FlatStyle = FlatStyle.Flat };
//            cmbTheme.Items.AddRange(Enum.GetNames(typeof(ThemeMode)));
//            cmbTheme.SelectedItem = ThemeMode.Dark.ToString();
//            cmbTheme.SelectedIndexChanged += (s, e) => UpdateThemeAndStyle();

//            Label lblStyle = new Label { Text = "DESIGN STYLE:", Font = new Font("Segoe UI", 8.5f, FontStyle.Bold), ForeColor = Color.Gray, Location = new Point(290, 23), AutoSize = true };
//            cmbStyle = new ComboBox { Location = new Point(395, 19), Width = 220, DropDownStyle = ComboBoxStyle.DropDownList, FlatStyle = FlatStyle.Flat };
//            cmbStyle.Items.AddRange(Enum.GetNames(typeof(ExpanderStyle)));
//            cmbStyle.SelectedItem = ExpanderStyle.DashboardPremium.ToString();
//            cmbStyle.SelectedIndexChanged += (s, e) => UpdateThemeAndStyle();

//            pnlConfig.Controls.Add(lblTheme); pnlConfig.Controls.Add(cmbTheme);
//            pnlConfig.Controls.Add(lblStyle); pnlConfig.Controls.Add(cmbStyle);
//            this.Controls.Add(pnlConfig);

//            // =========================================================================
//            // 3. MAIN ACCORDION LAYOUT (FlowLayoutPanel)
//            // =========================================================================
//            pnlAccordion = new FlowLayoutPanel
//            {
//                Dock = DockStyle.Fill,
//                FlowDirection = FlowDirection.TopDown,
//                WrapContents = false,
//                AutoScroll = true,
//                Padding = new Padding(30, 30, 30, 30)
//            };
//            this.Controls.Add(pnlAccordion);
//            pnlAccordion.BringToFront();

//            // Expander 1: Account Settings
//            expAccount = new Podargus.UI.Controls.WinForms.ModernExpander.ModernExpander
//            {
//                PrimaryText = "Account Settings",
//                SecondaryText = "Manage your profile, email, and preferences",
//                Width = 720,
//                ExpandedHeight = 220,
//                IsExpanded = true,
//                Margin = new Padding(0, 0, 0, 15)
//            };
//            AddDummyContent(expAccount, "Username:", "coxripmizo", "Email Address:", "podargus.tech@gmail.com");
//            pnlAccordion.Controls.Add(expAccount);

//            // Expander 2: Network Configuration
//            expNetwork = new Podargus.UI.Controls.WinForms.ModernExpander.ModernExpander
//            {
//                PrimaryText = "Network Configuration",
//                SecondaryText = "IPv4, DNS, and proxy tunnel settings",
//                Width = 720,
//                ExpandedHeight = 220,
//                IsExpanded = false,
//                Margin = new Padding(0, 0, 0, 15)
//            };
//            AddDummyContent(expNetwork, "IPv4 Address:", "192.168.1.100", "Primary DNS:", "1.1.1.1");
//            pnlAccordion.Controls.Add(expNetwork);

//            // Expander 3: Advanced Security
//            expSecurity = new Podargus.UI.Controls.WinForms.ModernExpander.ModernExpander
//            {
//                PrimaryText = "Advanced Security",
//                SecondaryText = "API keys, 2FA, and session timeouts",
//                Width = 720,
//                ExpandedHeight = 150,
//                IsExpanded = false,
//                Margin = new Padding(0, 0, 0, 15)
//            };
//            // Add a simple button inside security
//            Button btnRevoke = new Button { Text = "Revoke All Sessions", Location = new Point(30, 70), Size = new Size(200, 40), FlatStyle = FlatStyle.Flat, BackColor = Color.Crimson, ForeColor = Color.White, Cursor = Cursors.Hand };
//            btnRevoke.FlatAppearance.BorderSize = 0;
//            expSecurity.Controls.Add(btnRevoke);
//            pnlAccordion.Controls.Add(expSecurity);
//        }

//        private void AddDummyContent(Podargus.UI.Controls.WinForms.ModernExpander.ModernExpander expander, string lbl1, string txt1, string lbl2, string txt2)
//        {
//            // Adding child controls dynamically to prove the container logic works perfectly
//            Label label1 = new Label { Text = lbl1, Location = new Point(30, 70), AutoSize = true, ForeColor = Color.Gray };
//            TextBox text1 = new TextBox { Text = txt1, Location = new Point(30, 95), Width = 300, Font = new Font("Segoe UI", 10f), BackColor = Color.FromArgb(45, 45, 55), ForeColor = Color.White, BorderStyle = BorderStyle.FixedSingle };

//            Label label2 = new Label { Text = lbl2, Location = new Point(370, 70), AutoSize = true, ForeColor = Color.Gray };
//            TextBox text2 = new TextBox { Text = txt2, Location = new Point(370, 95), Width = 300, Font = new Font("Segoe UI", 10f), BackColor = Color.FromArgb(45, 45, 55), ForeColor = Color.White, BorderStyle = BorderStyle.FixedSingle };

//            expander.Controls.Add(label1);
//            expander.Controls.Add(text1);
//            expander.Controls.Add(label2);
//            expander.Controls.Add(text2);
//        }

//        private void UpdateThemeAndStyle()
//        {
//            var theme = (ThemeMode)Enum.Parse(typeof(ThemeMode), cmbTheme.SelectedItem.ToString());
//            var style = (ExpanderStyle)Enum.Parse(typeof(ExpanderStyle), cmbStyle.SelectedItem.ToString());

//            // 1. Update Expanders
//            expAccount.Theme = theme; expAccount.Style = style;
//            expNetwork.Theme = theme; expNetwork.Style = style;
//            expSecurity.Theme = theme; expSecurity.Style = style;

//            // 2. Update Host Window Colors (Dynamic Theming)
//            bool isDark = (theme == ThemeMode.Dark);

//            Color bgWindow = isDark ? Color.FromArgb(24, 24, 30) : Color.FromArgb(240, 243, 246);
//            Color bgHeader = isDark ? Color.FromArgb(18, 18, 22) : Color.FromArgb(248, 250, 252);
//            Color bgToolbar = isDark ? Color.FromArgb(32, 32, 40) : Color.FromArgb(255, 255, 255);
//            Color textPrimary = isDark ? Color.White : Color.FromArgb(20, 25, 35);
//            Color textMuted = isDark ? Color.FromArgb(160, 165, 180) : Color.FromArgb(100, 110, 125);
//            Color btnBaseBg = isDark ? Color.FromArgb(45, 45, 55) : Color.White;

//            this.BackColor = bgWindow;
//            pnlHeader.BackColor = bgHeader;
//            pnlConfig.BackColor = bgToolbar;
//            pnlAccordion.BackColor = bgWindow;

//            lblHeaderTitle.ForeColor = isDark ? Color.FromArgb(0, 240, 255) : Color.FromArgb(0, 120, 212);
//            lblHeaderSubtitle.ForeColor = textMuted;

//            cmbTheme.BackColor = btnBaseBg; cmbTheme.ForeColor = textPrimary;
//            cmbStyle.BackColor = btnBaseBg; cmbStyle.ForeColor = textPrimary;

//            // Update dummy child textboxes
//            Color txtBg = isDark ? Color.FromArgb(45, 45, 55) : Color.White;
//            Color txtFg = isDark ? Color.White : Color.Black;
//            foreach (Control ctrl in expAccount.Controls) if (ctrl is TextBox txt) { txt.BackColor = txtBg; txt.ForeColor = txtFg; }
//            foreach (Control ctrl in expNetwork.Controls) if (ctrl is TextBox txt) { txt.BackColor = txtBg; txt.ForeColor = txtFg; }
//        }
//    }
//}











using Podargus.UI.Controls.WinForms.ModernExpander;
using Podargus.UI.Controls.WinForms.ModernExpander.Enums;
using System;
using System.Drawing;
using System.Windows.Forms;

namespace WinForm.Client8._0
{
    public partial class ModernExpanderDemoForm : Form
    {
        private Panel pnlHeader;
        private Panel pnlConfig;
        private FlowLayoutPanel pnlAccordion;

        private Label lblHeaderTitle;
        private Label lblHeaderSubtitle;
        private ComboBox cmbTheme;
        private ComboBox cmbStyle;

        // Expanders
        private Podargus.UI.Controls.WinForms.ModernExpander.ModernExpander expAccount;
        private Podargus.UI.Controls.WinForms.ModernExpander.ModernExpander expNetwork;
        private Podargus.UI.Controls.WinForms.ModernExpander.ModernExpander expSecurity;

        public ModernExpanderDemoForm()
        {
            InitializeDemoUI();
            UpdateThemeAndStyle();
        }

        private void InitializeDemoUI()
        {
            this.Text = "Podargus ModernExpander — Interactive Showcase";
            this.Size = new Size(800, 750);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Font = new Font("Segoe UI", 9.5f, FontStyle.Regular);
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.BackColor = Color.FromArgb(24, 24, 30);

            // 1. HEADER
            pnlHeader = new Panel { Dock = DockStyle.Top, Height = 85, Padding = new Padding(25, 15, 25, 10), BackColor = Color.FromArgb(18, 18, 22) };
            lblHeaderTitle = new Label { Text = "⚡ Podargus ModernExpander Showcase", Font = new Font("Segoe UI", 15f, FontStyle.Bold), ForeColor = Color.FromArgb(0, 240, 255), AutoSize = true, Location = new Point(20, 15) };
            lblHeaderSubtitle = new Label { Text = "Hardware-accelerated collapsible panels with rotating chevrons, zero-flicker drawing, and action footers.", Font = new Font("Segoe UI", 9f), ForeColor = Color.FromArgb(160, 165, 180), AutoSize = true, Location = new Point(22, 45) };
            pnlHeader.Controls.Add(lblHeaderTitle); pnlHeader.Controls.Add(lblHeaderSubtitle);
            this.Controls.Add(pnlHeader);

            // 2. TOOLBAR
            pnlConfig = new Panel { Dock = DockStyle.Top, Height = 65, BackColor = Color.FromArgb(32, 32, 40) };
            Label lblTheme = new Label { Text = "THEME MODE:", Font = new Font("Segoe UI", 8.5f, FontStyle.Bold), ForeColor = Color.Gray, Location = new Point(20, 23), AutoSize = true };
            cmbTheme = new ComboBox { Location = new Point(125, 19), Width = 140, DropDownStyle = ComboBoxStyle.DropDownList, FlatStyle = FlatStyle.Flat };
            cmbTheme.Items.AddRange(Enum.GetNames(typeof(ThemeMode)));
            cmbTheme.SelectedItem = ThemeMode.Dark.ToString();
            cmbTheme.SelectedIndexChanged += (s, e) => UpdateThemeAndStyle();

            Label lblStyle = new Label { Text = "DESIGN STYLE:", Font = new Font("Segoe UI", 8.5f, FontStyle.Bold), ForeColor = Color.Gray, Location = new Point(290, 23), AutoSize = true };
            cmbStyle = new ComboBox { Location = new Point(395, 19), Width = 220, DropDownStyle = ComboBoxStyle.DropDownList, FlatStyle = FlatStyle.Flat };
            cmbStyle.Items.AddRange(Enum.GetNames(typeof(ExpanderStyle)));
            cmbStyle.SelectedItem = ExpanderStyle.DashboardPremium.ToString();
            cmbStyle.SelectedIndexChanged += (s, e) => UpdateThemeAndStyle();

            pnlConfig.Controls.Add(lblTheme); pnlConfig.Controls.Add(cmbTheme);
            pnlConfig.Controls.Add(lblStyle); pnlConfig.Controls.Add(cmbStyle);
            this.Controls.Add(pnlConfig);

            // 3. MAIN ACCORDION
            pnlAccordion = new FlowLayoutPanel
            {
                Dock = DockStyle.Fill,
                FlowDirection = FlowDirection.TopDown,
                WrapContents = false,
                AutoScroll = true,
                Padding = new Padding(30, 30, 30, 30)
            };
            this.Controls.Add(pnlAccordion);
            pnlAccordion.BringToFront();

            // Expander 1: Account Settings
            expAccount = new Podargus.UI.Controls.WinForms.ModernExpander.ModernExpander
            {
                PrimaryText = "Account Settings",
                SecondaryText = "Manage your profile, email, and preferences",
                Width = 720,
                ExpandedHeight = 220,
                IsExpanded = true,
                Margin = new Padding(0, 0, 0, 15),
                //ShowActionFooter = true,
                //ActionSaveText = "Apply Changes",
                //CollapseOnSave = true
            };
            //expAccount.SaveClicked += (s, e) => MessageBox.Show("Settings Applied successfully!");
            AddDummyContent(expAccount, "Username:", "coxripmizo", "Email Address:", "podargus.tech@gmail.com");
            pnlAccordion.Controls.Add(expAccount);

            // Expander 2: Network Configuration
            expNetwork = new Podargus.UI.Controls.WinForms.ModernExpander.ModernExpander
            {
                PrimaryText = "Network Configuration",
                SecondaryText = "IPv4, DNS, and proxy tunnel settings",
                Width = 720,
                ExpandedHeight = 220,
                IsExpanded = false,
                Margin = new Padding(0, 0, 0, 15),
                //ShowActionFooter = true,
                //ActionSaveText = "Save Config",
                //CollapseOnSave = true
            };
            //expNetwork.SaveClicked += (s, e) => MessageBox.Show("Network saved and restarted!");
            AddDummyContent(expNetwork, "IPv4 Address:", "192.168.1.100", "Primary DNS:", "1.1.1.1");
            pnlAccordion.Controls.Add(expNetwork);

            // Expander 3: Advanced Security
            expSecurity = new Podargus.UI.Controls.WinForms.ModernExpander.ModernExpander
            {
                PrimaryText = "Advanced Security",
                SecondaryText = "API keys, 2FA, and session timeouts",
                Width = 720,
                ExpandedHeight = 150,
                IsExpanded = false,
                Margin = new Padding(0, 0, 0, 15),
                //ShowActionFooter = false // Prove we can hide it!
            };
            Button btnRevoke = new Button { Text = "Revoke All Sessions", Location = new Point(30, 70), Size = new Size(200, 40), FlatStyle = FlatStyle.Flat, BackColor = Color.Crimson, ForeColor = Color.White, Cursor = Cursors.Hand };
            btnRevoke.FlatAppearance.BorderSize = 0;
            expSecurity.Controls.Add(btnRevoke);
            pnlAccordion.Controls.Add(expSecurity);
        }

        private void AddDummyContent(Podargus.UI.Controls.WinForms.ModernExpander.ModernExpander expander, string lbl1, string txt1, string lbl2, string txt2)
        {
            Label label1 = new Label { Text = lbl1, Location = new Point(30, 70), AutoSize = true, ForeColor = Color.Gray };
            TextBox text1 = new TextBox { Text = txt1, Location = new Point(30, 95), Width = 300, Font = new Font("Segoe UI", 10f), BackColor = Color.FromArgb(45, 45, 55), ForeColor = Color.White, BorderStyle = BorderStyle.FixedSingle };

            Label label2 = new Label { Text = lbl2, Location = new Point(370, 70), AutoSize = true, ForeColor = Color.Gray };
            TextBox text2 = new TextBox { Text = txt2, Location = new Point(370, 95), Width = 300, Font = new Font("Segoe UI", 10f), BackColor = Color.FromArgb(45, 45, 55), ForeColor = Color.White, BorderStyle = BorderStyle.FixedSingle };

            expander.Controls.Add(label1);
            expander.Controls.Add(text1);
            expander.Controls.Add(label2);
            expander.Controls.Add(text2);
        }

        private void UpdateThemeAndStyle()
        {
            var theme = (ThemeMode)Enum.Parse(typeof(ThemeMode), cmbTheme.SelectedItem.ToString());
            var style = (ExpanderStyle)Enum.Parse(typeof(ExpanderStyle), cmbStyle.SelectedItem.ToString());

            expAccount.Theme = theme; expAccount.Style = style;
            expNetwork.Theme = theme; expNetwork.Style = style;
            expSecurity.Theme = theme; expSecurity.Style = style;

            bool isDark = (theme == ThemeMode.Dark);

            Color bgWindow = isDark ? Color.FromArgb(24, 24, 30) : Color.FromArgb(240, 243, 246);
            Color bgHeader = isDark ? Color.FromArgb(18, 18, 22) : Color.FromArgb(248, 250, 252);
            Color bgToolbar = isDark ? Color.FromArgb(32, 32, 40) : Color.FromArgb(255, 255, 255);
            Color textPrimary = isDark ? Color.White : Color.FromArgb(20, 25, 35);
            Color textMuted = isDark ? Color.FromArgb(160, 165, 180) : Color.FromArgb(100, 110, 125);
            Color btnBaseBg = isDark ? Color.FromArgb(45, 45, 55) : Color.White;

            this.BackColor = bgWindow;
            pnlHeader.BackColor = bgHeader;
            pnlConfig.BackColor = bgToolbar;
            pnlAccordion.BackColor = bgWindow;

            lblHeaderTitle.ForeColor = isDark ? Color.FromArgb(0, 240, 255) : Color.FromArgb(0, 120, 212);
            lblHeaderSubtitle.ForeColor = textMuted;

            cmbTheme.BackColor = btnBaseBg; cmbTheme.ForeColor = textPrimary;
            cmbStyle.BackColor = btnBaseBg; cmbStyle.ForeColor = textPrimary;

            Color txtBg = isDark ? Color.FromArgb(45, 45, 55) : Color.White;
            Color txtFg = isDark ? Color.White : Color.Black;
            foreach (Control ctrl in expAccount.Controls) if (ctrl is TextBox txt) { txt.BackColor = txtBg; txt.ForeColor = txtFg; }
            foreach (Control ctrl in expNetwork.Controls) if (ctrl is TextBox txt) { txt.BackColor = txtBg; txt.ForeColor = txtFg; }
        }
    }
}
