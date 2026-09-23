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
//    public partial class ModernTabControlDemoForm : Form
//    {
//        public ModernTabControlDemoForm()
//        {
//            InitializeComponent();
//        }
//    }
//}


using Podargus.UI.Controls.WinForms.ModernTabControl;
using Podargus.UI.Controls.WinForms.ModernTabControl.Enums;
using System;
using System.Drawing;
using System.Windows.Forms;

namespace WinForm.Client8._0
{
    public partial class ModernTabControlDemoForm : Form
    {
        private Panel pnlHeader;
        private Panel pnlConfig;
        private Label lblHeaderTitle;
        private Label lblHeaderSubtitle;
        private ComboBox cmbTheme;
        private ComboBox cmbStyle;
        private ComboBox cmbLayout;

        private ModernTabControl mainTabControl;

        public ModernTabControlDemoForm()
        {
            InitializeDemoUI();
            UpdateThemeAndStyle();
        }

        private void InitializeDemoUI()
        {
            // Window Settings
            this.Text = "Podargus ModernTabControl — Interactive Showcase";
            this.Size = new Size(1000, 700);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Font = new Font("Segoe UI", 9.5f, FontStyle.Regular);
            this.BackColor = Color.FromArgb(24, 24, 30);

            // =========================================================================
            // 1. HEADER PANEL
            // =========================================================================
            pnlHeader = new Panel { Dock = DockStyle.Top, Height = 85, Padding = new Padding(25, 15, 25, 10), BackColor = Color.FromArgb(18, 18, 22) };
            lblHeaderTitle = new Label { Text = "⚡ Podargus ModernTabControl Showcase", Font = new Font("Segoe UI", 15f, FontStyle.Bold), ForeColor = Color.FromArgb(0, 240, 255), AutoSize = true, Location = new Point(20, 15) };
            lblHeaderSubtitle = new Label { Text = "Hardware-accelerated App Routing with Sidebar, TopPill, and TopUnderline 60FPS animations.", Font = new Font("Segoe UI", 9f), ForeColor = Color.FromArgb(160, 165, 180), AutoSize = true, Location = new Point(22, 45) };
            pnlHeader.Controls.Add(lblHeaderTitle); pnlHeader.Controls.Add(lblHeaderSubtitle); this.Controls.Add(pnlHeader);

            // =========================================================================
            // 2. CONFIGURATION TOOLBAR
            // =========================================================================
            pnlConfig = new Panel { Location = new Point(25, 105), Size = new Size(935, 65), BackColor = Color.FromArgb(32, 32, 40) };

            cmbTheme = new ComboBox { Location = new Point(20, 18), Width = 120, DropDownStyle = ComboBoxStyle.DropDownList, FlatStyle = FlatStyle.Flat };
            cmbTheme.Items.AddRange(Enum.GetNames(typeof(ThemeMode))); cmbTheme.SelectedItem = ThemeMode.Dark.ToString(); cmbTheme.SelectedIndexChanged += (s, e) => UpdateThemeAndStyle();

            cmbStyle = new ComboBox { Location = new Point(160, 18), Width = 180, DropDownStyle = ComboBoxStyle.DropDownList, FlatStyle = FlatStyle.Flat };
            cmbStyle.Items.AddRange(Enum.GetNames(typeof(TabDesignStyle))); cmbStyle.SelectedItem = TabDesignStyle.DashboardPremium.ToString(); cmbStyle.SelectedIndexChanged += (s, e) => UpdateThemeAndStyle();

            cmbLayout = new ComboBox { Location = new Point(360, 18), Width = 180, DropDownStyle = ComboBoxStyle.DropDownList, FlatStyle = FlatStyle.Flat };
            cmbLayout.Items.AddRange(Enum.GetNames(typeof(TabLayoutStyle))); cmbLayout.SelectedItem = TabLayoutStyle.Sidebar.ToString(); cmbLayout.SelectedIndexChanged += (s, e) => UpdateThemeAndStyle();

            pnlConfig.Controls.Add(cmbTheme); pnlConfig.Controls.Add(cmbStyle); pnlConfig.Controls.Add(cmbLayout);
            this.Controls.Add(pnlConfig);

            // =========================================================================
            // 3. THE MODERN TAB CONTROL
            // =========================================================================
            mainTabControl = new ModernTabControl
            {
                Location = new Point(25, 190),
                
                Size = new Size(935, 450),
                Theme = ThemeMode.Dark,
                Style = TabDesignStyle.DashboardPremium,
                LayoutStyle = TabLayoutStyle.Sidebar // Start in Sidebar Mode
            };

            // Add Tab Pages with dummy content
            mainTabControl.TabPages.Add(CreateTabPage("Dashboard", "Welcome to the Dashboard", "Traffic and analytics overview."));
            mainTabControl.TabPages.Add(CreateTabPage("Users", "User Management", "Add, edit, or remove system users."));
            mainTabControl.TabPages.Add(CreateTabPage("Settings", "System Configuration", "Adjust global application preferences."));
            mainTabControl.TabPages.Add(CreateTabPage("Logs", "System Logs", "Real-time application tracing."));

            this.Controls.Add(mainTabControl);
        }

        private TabPage CreateTabPage(string tabName, string title, string description)
        {
            TabPage page = new TabPage(tabName);
            page.Padding = new Padding(30);

            Label lblTitle = new Label { Text = title, Font = new Font("Segoe UI", 18f, FontStyle.Bold), AutoSize = true, Location = new Point(30, 30) };
            Label lblDesc = new Label { Text = description, Font = new Font("Segoe UI", 11f), AutoSize = true, Location = new Point(32, 70) };

            page.Controls.Add(lblTitle);
            page.Controls.Add(lblDesc);
            return page;
        }

        private void UpdateThemeAndStyle()
        {
            var theme = (ThemeMode)Enum.Parse(typeof(ThemeMode), cmbTheme.SelectedItem.ToString());
            var style = (TabDesignStyle)Enum.Parse(typeof(TabDesignStyle), cmbStyle.SelectedItem.ToString());
            var layout = (TabLayoutStyle)Enum.Parse(typeof(TabLayoutStyle), cmbLayout.SelectedItem.ToString());

            mainTabControl.Theme = theme;
            mainTabControl.Style = style;
            mainTabControl.LayoutStyle = layout;

            bool isDark = theme == ThemeMode.Dark;
            this.BackColor = isDark ? Color.FromArgb(24, 24, 30) : Color.FromArgb(240, 243, 246);
            pnlHeader.BackColor = isDark ? Color.FromArgb(18, 18, 22) : Color.FromArgb(248, 250, 252);
            pnlConfig.BackColor = isDark ? Color.FromArgb(32, 32, 40) : Color.FromArgb(255, 255, 255);

            lblHeaderTitle.ForeColor = isDark ? Color.FromArgb(0, 240, 255) : Color.FromArgb(0, 120, 212);
            lblHeaderSubtitle.ForeColor = isDark ? Color.FromArgb(160, 165, 180) : Color.FromArgb(100, 110, 125);

            cmbTheme.BackColor = isDark ? Color.FromArgb(45, 45, 55) : Color.White;
            cmbTheme.ForeColor = isDark ? Color.White : Color.Black;
            cmbStyle.BackColor = cmbTheme.BackColor; cmbStyle.ForeColor = cmbTheme.ForeColor;
            cmbLayout.BackColor = cmbTheme.BackColor; cmbLayout.ForeColor = cmbTheme.ForeColor;

            // Update TabPage inner content colors
            foreach (TabPage page in mainTabControl.TabPages)
            {
                page.BackColor = mainTabControl.BackColor;
                foreach (Control ctrl in page.Controls)
                {
                    if (ctrl is Label lbl)
                        lbl.ForeColor = isDark ? Color.White : Color.Black;
                }
            }
        }
    }
}