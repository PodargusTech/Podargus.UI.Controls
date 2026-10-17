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




//using Podargus.UI.Controls.WinForms.ModernButtons;
//using Podargus.UI.Controls.WinForms.ModernButtons.Enums;
//using System;
//using System.Drawing;
//using System.Windows.Forms;

//namespace WinForm.Client8._0
//{
//    public class ModernButtonsDemoForm : Form
//    {
//        private Panel pnlHeader;
//        private Panel pnlConfig;
//        private Panel pnlContent;

//        private Label lblHeaderTitle;
//        private Label lblHeaderSubtitle;
//        private ComboBox cmbTheme;
//        private ComboBox cmbStyle;

//        private ModernButton btnPrimary1;
//        private ModernButton btnSecondary1;
//        private ModernButton btnPrimary2;
//        private ModernButton btnSecondary2;

//        public ModernButtonsDemoForm()
//        {
//            InitializeDemoUI();
//            UpdateThemeAndStyle();
//        }

//        private void InitializeDemoUI()
//        {
//            // Window Settings
//            this.Text = "Podargus ModernButtons — Interactive Showcase";
//            this.Size = new Size(700, 500);
//            this.StartPosition = FormStartPosition.CenterScreen;
//            this.Font = new Font("Segoe UI", 9.5f, FontStyle.Regular);
//            this.FormBorderStyle = FormBorderStyle.FixedSingle;
//            this.MaximizeBox = false;

//            // =========================================================================
//            // 1. HEADER PANEL
//            // =========================================================================
//            pnlHeader = new Panel { Dock = DockStyle.Top, Height = 85, Padding = new Padding(25, 15, 25, 10) };

//            lblHeaderTitle = new Label { Text = "⚡ Podargus ModernButton Showcase", Font = new Font("Segoe UI", 15f, FontStyle.Bold), AutoSize = true, Location = new Point(20, 15) };
//            lblHeaderSubtitle = new Label { Text = "Hardware-accelerated buttons with hover states, rounded corners, and native routing.", Font = new Font("Segoe UI", 9f), AutoSize = true, Location = new Point(22, 45) };

//            pnlHeader.Controls.Add(lblHeaderTitle);
//            pnlHeader.Controls.Add(lblHeaderSubtitle);
//            this.Controls.Add(pnlHeader);

//            // =========================================================================
//            // 2. CONFIGURATION TOOLBAR
//            // =========================================================================
//            pnlConfig = new Panel { Location = new Point(25, 105), Size = new Size(635, 65) };

//            Label lblTheme = new Label { Text = "THEME MODE:", Font = new Font("Segoe UI", 8.5f, FontStyle.Bold), ForeColor = Color.Gray, Location = new Point(20, 23), AutoSize = true };
//            cmbTheme = new ComboBox { Location = new Point(135, 19), Width = 140, DropDownStyle = ComboBoxStyle.DropDownList, FlatStyle = FlatStyle.Flat };
//            cmbTheme.Items.AddRange(Enum.GetNames(typeof(ThemeMode)));
//            cmbTheme.SelectedItem = ThemeMode.Dark.ToString();
//            cmbTheme.SelectedIndexChanged += (s, e) => UpdateThemeAndStyle();

//            Label lblStyle = new Label { Text = "DESIGN STYLE:", Font = new Font("Segoe UI", 8.5f, FontStyle.Bold), ForeColor = Color.Gray, Location = new Point(290, 23), AutoSize = true };
//            cmbStyle = new ComboBox { Location = new Point(410, 19), Width = 220, DropDownStyle = ComboBoxStyle.DropDownList, FlatStyle = FlatStyle.Flat };
//            cmbStyle.Items.AddRange(Enum.GetNames(typeof(ButtonDesignStyle)));
//            cmbStyle.SelectedItem = ButtonDesignStyle.DashboardPremium.ToString();
//            cmbStyle.SelectedIndexChanged += (s, e) => UpdateThemeAndStyle();

//            pnlConfig.Controls.Add(lblTheme); pnlConfig.Controls.Add(cmbTheme);
//            pnlConfig.Controls.Add(lblStyle); pnlConfig.Controls.Add(cmbStyle);
//            this.Controls.Add(pnlConfig);

//            // =========================================================================
//            // 3. MAIN CONTENT (BUTTONS)
//            // =========================================================================
//            pnlContent = new Panel { Location = new Point(25, 190), Size = new Size(635, 240) };

//            Label lblPrimary = new Label { Text = "Primary Action Buttons (IsPrimary = true)", Font = new Font("Segoe UI", 8.5f, FontStyle.Bold), ForeColor = Color.Gray, Location = new Point(40, 30), AutoSize = true };

//            btnPrimary1 = new ModernButton { Text = "Save Changes", Location = new Point(40, 60), Size = new Size(150, 45), IsPrimary = true };
//            btnPrimary2 = new ModernButton { Text = "Deploy App", Location = new Point(210, 60), Size = new Size(150, 45), IsPrimary = true };

//            Label lblSecondary = new Label { Text = "Secondary Action Buttons (IsPrimary = false)", Font = new Font("Segoe UI", 8.5f, FontStyle.Bold), ForeColor = Color.Gray, Location = new Point(40, 130), AutoSize = true };

//            btnSecondary1 = new ModernButton { Text = "Cancel", Location = new Point(40, 160), Size = new Size(150, 45), IsPrimary = false };
//            btnSecondary2 = new ModernButton { Text = "Read Docs", Location = new Point(210, 160), Size = new Size(150, 45), IsPrimary = false };

//            pnlContent.Controls.Add(lblPrimary); pnlContent.Controls.Add(btnPrimary1); pnlContent.Controls.Add(btnPrimary2);
//            pnlContent.Controls.Add(lblSecondary); pnlContent.Controls.Add(btnSecondary1); pnlContent.Controls.Add(btnSecondary2);

//            this.Controls.Add(pnlContent);
//        }

//        private void UpdateThemeAndStyle()
//        {
//            var theme = (ThemeMode)Enum.Parse(typeof(ThemeMode), cmbTheme.SelectedItem.ToString());
//            var style = (ButtonDesignStyle)Enum.Parse(typeof(ButtonDesignStyle), cmbStyle.SelectedItem.ToString());

//            // 1. Update Buttons
//            btnPrimary1.Theme = theme; btnPrimary1.Style = style;
//            btnPrimary2.Theme = theme; btnPrimary2.Style = style;
//            btnSecondary1.Theme = theme; btnSecondary1.Style = style;
//            btnSecondary2.Theme = theme; btnSecondary2.Style = style;

//            // 2. Update Host Window Colors (Dynamic Theming)
//            bool isDark = (theme == ThemeMode.Dark);

//            Color bgWindow = isDark ? Color.FromArgb(24, 24, 30) : Color.FromArgb(240, 243, 246);
//            Color bgCards = isDark ? Color.FromArgb(32, 32, 40) : Color.FromArgb(255, 255, 255);
//            Color bgHeader = isDark ? Color.FromArgb(18, 18, 22) : Color.FromArgb(248, 250, 252);
//            Color textPrimary = isDark ? Color.White : Color.FromArgb(20, 25, 35);
//            Color textMuted = isDark ? Color.FromArgb(160, 165, 180) : Color.FromArgb(100, 110, 125);
//            Color btnBaseBg = isDark ? Color.FromArgb(45, 45, 55) : Color.White;

//            this.BackColor = bgWindow;
//            pnlHeader.BackColor = bgHeader;
//            pnlConfig.BackColor = bgCards;
//            pnlContent.BackColor = bgCards;

//            lblHeaderTitle.ForeColor = isDark ? Color.FromArgb(0, 240, 255) : Color.FromArgb(0, 120, 212);
//            lblHeaderSubtitle.ForeColor = textMuted;

//            cmbTheme.BackColor = btnBaseBg; cmbTheme.ForeColor = textPrimary;
//            cmbStyle.BackColor = btnBaseBg; cmbStyle.ForeColor = textPrimary;
//        }
//    }
//}




















//using Podargus.UI.Controls.WinForms.ModernButtons;
//using Podargus.UI.Controls.WinForms.ModernButtons.Enums;
//using System;
//using System.Drawing;
//using System.Threading.Tasks;
//using System.Windows.Forms;

//namespace WinForm.Client8._0
//{
//    public partial class ModernButtonsDemoForm : Form
//    {
//        private Panel pnlHeader;
//        private Panel pnlConfig;
//        private Panel pnlLeftCard;
//        private Panel pnlRightCard;

//        private Label lblHeaderTitle;
//        private Label lblHeaderSubtitle;
//        private ComboBox cmbTheme;
//        private ComboBox cmbStyle;

//        // Interactive Controls
//        private ModernButton btnDeploy;
//        private ModernButton btnCancel;
//        private ModernButton btnCustomizer;
//        private TrackBar tbRadius;
//        private Label lblRadiusVal;
//        private Label lblTerminalLog;

//        private Random _rand = new Random();

//        public ModernButtonsDemoForm()
//        {
//            InitializeDemoUI();
//            UpdateThemeAndStyle();
//        }

//        private void InitializeDemoUI()
//        {
//            // Window Settings
//            this.Text = "Podargus ModernButtons — Interactive Showcase";
//            this.Size = new Size(850, 550);
//            this.StartPosition = FormStartPosition.CenterScreen;
//            this.Font = new Font("Segoe UI", 9.5f, FontStyle.Regular);
//            this.FormBorderStyle = FormBorderStyle.FixedSingle;
//            this.MaximizeBox = false;

//            // =========================================================================
//            // 1. HEADER PANEL
//            // =========================================================================
//            pnlHeader = new Panel { Dock = DockStyle.Top, Height = 85, Padding = new Padding(25, 15, 25, 10) };

//            lblHeaderTitle = new Label { Text = "⚡ Podargus ModernButton Showcase", Font = new Font("Segoe UI", 15f, FontStyle.Bold), AutoSize = true, Location = new Point(20, 15) };
//            lblHeaderSubtitle = new Label { Text = "Hardware-accelerated buttons with async state handling, randomizer, and live radius scaling.", Font = new Font("Segoe UI", 9f), AutoSize = true, Location = new Point(22, 45) };

//            pnlHeader.Controls.Add(lblHeaderTitle);
//            pnlHeader.Controls.Add(lblHeaderSubtitle);
//            this.Controls.Add(pnlHeader);

//            // =========================================================================
//            // 2. CONFIGURATION TOOLBAR
//            // =========================================================================
//            pnlConfig = new Panel { Location = new Point(25, 105), Size = new Size(785, 65) };

//            Label lblTheme = new Label { Text = "THEME MODE:", Font = new Font("Segoe UI", 8.5f, FontStyle.Bold), ForeColor = Color.Gray, Location = new Point(20, 23), AutoSize = true };
//            cmbTheme = new ComboBox { Location = new Point(135, 19), Width = 140, DropDownStyle = ComboBoxStyle.DropDownList, FlatStyle = FlatStyle.Flat };
//            cmbTheme.Items.AddRange(Enum.GetNames(typeof(ThemeMode)));
//            cmbTheme.SelectedItem = ThemeMode.Dark.ToString();
//            cmbTheme.SelectedIndexChanged += (s, e) => UpdateThemeAndStyle();

//            Label lblStyle = new Label { Text = "DESIGN STYLE:", Font = new Font("Segoe UI", 8.5f, FontStyle.Bold), ForeColor = Color.Gray, Location = new Point(290, 23), AutoSize = true };
//            cmbStyle = new ComboBox { Location = new Point(410, 19), Width = 220, DropDownStyle = ComboBoxStyle.DropDownList, FlatStyle = FlatStyle.Flat };
//            cmbStyle.Items.AddRange(Enum.GetNames(typeof(ButtonDesignStyle)));
//            cmbStyle.SelectedItem = ButtonDesignStyle.DashboardPremium.ToString();
//            cmbStyle.SelectedIndexChanged += (s, e) => UpdateThemeAndStyle();

//            pnlConfig.Controls.Add(lblTheme); pnlConfig.Controls.Add(cmbTheme);
//            pnlConfig.Controls.Add(lblStyle); pnlConfig.Controls.Add(cmbStyle);
//            this.Controls.Add(pnlConfig);

//            // =========================================================================
//            // 3. LEFT CARD: ASYNC ACTION SIMULATION
//            // =========================================================================
//            pnlLeftCard = new Panel { Location = new Point(25, 190), Size = new Size(380, 230) };

//            Label lblPrimary = new Label { Text = "PRODUCTION ACTIONS (ASYNC)", Font = new Font("Segoe UI", 8.5f, FontStyle.Bold), ForeColor = Color.Gray, Location = new Point(20, 20), AutoSize = true };

//            btnDeploy = new ModernButton { Text = "Deploy to Production", Location = new Point(20, 50), Size = new Size(340, 45), IsPrimary = true };
//            btnDeploy.Click += async (s, e) => await SimulateDeploymentTask();

//            btnCancel = new ModernButton { Text = "Cancel Process", Location = new Point(20, 110), Size = new Size(340, 45), IsPrimary = false };
//            btnCancel.Click += (s, e) =>
//            {
//                var result = MessageBox.Show("Are you sure you want to abort the current operation?", "Abort", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
//                if (result == DialogResult.Yes) LogToTerminal("Operation aborted by user.");
//            };

//            lblTerminalLog = new Label { Text = "Status: Idle...", Font = new Font("Consolas", 9f), ForeColor = Color.FromArgb(0, 255, 150), Location = new Point(20, 180), AutoSize = true };

//            pnlLeftCard.Controls.Add(lblPrimary); pnlLeftCard.Controls.Add(btnDeploy); pnlLeftCard.Controls.Add(btnCancel); pnlLeftCard.Controls.Add(lblTerminalLog);
//            this.Controls.Add(pnlLeftCard);

//            // =========================================================================
//            // 4. RIGHT CARD: FULL CUSTOMIZATION ENGINE
//            // =========================================================================
//            pnlRightCard = new Panel { Location = new Point(420, 190), Size = new Size(390, 230) };

//            Label lblCustom = new Label { Text = "ENTERPRISE BRANDING (CUSTOM STYLE)", Font = new Font("Segoe UI", 8.5f, FontStyle.Bold), ForeColor = Color.Gray, Location = new Point(20, 20), AutoSize = true };

//            btnCustomizer = new ModernButton
//            {
//                Text = "Generate Random Brand Color",
//                Location = new Point(20, 50),
//                Size = new Size(350, 45),
//                Style = ButtonDesignStyle.Custom, // LOCK to custom mode
//                CustomPrimaryColor = Color.Crimson,
//                CustomHoverColor = ControlPaint.Light(Color.Crimson, 0.15f),
//                CustomPressedColor = ControlPaint.Dark(Color.Crimson, 0.1f)
//            };

//            btnCustomizer.Click += (s, e) =>
//            {
//                // Generate a random bright color
//                Color randomColor = Color.FromArgb(_rand.Next(50, 255), _rand.Next(50, 255), _rand.Next(50, 255));
//                btnCustomizer.CustomPrimaryColor = randomColor;
//                btnCustomizer.CustomHoverColor = ControlPaint.Light(randomColor, 0.15f);
//                btnCustomizer.CustomPressedColor = ControlPaint.Dark(randomColor, 0.1f);
//                LogToTerminal($"Brand color updated to HEX: #{randomColor.R:X2}{randomColor.G:X2}{randomColor.B:X2}");
//            };

//            lblRadiusVal = new Label { Text = "BORDER RADIUS: 6px", Font = new Font("Segoe UI", 8.5f, FontStyle.Bold), ForeColor = Color.Gray, Location = new Point(20, 120), AutoSize = true };

//            tbRadius = new TrackBar { Location = new Point(15, 145), Size = new Size(355, 45), Minimum = 0, Maximum = 22, Value = 6, TickStyle = TickStyle.None };
//            tbRadius.ValueChanged += (s, e) =>
//            {
//                lblRadiusVal.Text = $"BORDER RADIUS: {tbRadius.Value}px";
//                btnDeploy.BorderRadius = tbRadius.Value;
//                btnCancel.BorderRadius = tbRadius.Value;
//                btnCustomizer.BorderRadius = tbRadius.Value;
//            };

//            pnlRightCard.Controls.Add(lblCustom); pnlRightCard.Controls.Add(btnCustomizer);
//            pnlRightCard.Controls.Add(lblRadiusVal); pnlRightCard.Controls.Add(tbRadius);
//            this.Controls.Add(pnlRightCard);
//        }

//        private async Task SimulateDeploymentTask()
//        {
//            btnDeploy.Enabled = false;
//            btnDeploy.Text = "Deploying to Podargus Cloud...";
//            LogToTerminal("Initializing container upload...");

//            await Task.Delay(1000); // Simulate network latency
//            LogToTerminal("Building assets...");

//            await Task.Delay(1000); // Simulate build time
//            LogToTerminal("Deployment successful! Route active.");

//            btnDeploy.Text = "Deploy to Production";
//            btnDeploy.Enabled = true;
//        }

//        private void LogToTerminal(string msg)
//        {
//            lblTerminalLog.Text = $"> {msg}";
//        }

//        private void UpdateThemeAndStyle()
//        {
//            var theme = (ThemeMode)Enum.Parse(typeof(ThemeMode), cmbTheme.SelectedItem.ToString());
//            var style = (ButtonDesignStyle)Enum.Parse(typeof(ButtonDesignStyle), cmbStyle.SelectedItem.ToString());

//            // 1. Update Buttons (Leave btnCustomizer alone, it stays 'Custom')
//            btnDeploy.Theme = theme; btnDeploy.Style = style;
//            btnCancel.Theme = theme; btnCancel.Style = style;

//            // 2. Update Host Window Colors (Dynamic Theming)
//            bool isDark = (theme == ThemeMode.Dark);

//            Color bgWindow = isDark ? Color.FromArgb(24, 24, 30) : Color.FromArgb(240, 243, 246);
//            Color bgCards = isDark ? Color.FromArgb(32, 32, 40) : Color.FromArgb(255, 255, 255);
//            Color bgHeader = isDark ? Color.FromArgb(18, 18, 22) : Color.FromArgb(248, 250, 252);
//            Color textPrimary = isDark ? Color.White : Color.FromArgb(20, 25, 35);
//            Color textMuted = isDark ? Color.FromArgb(160, 165, 180) : Color.FromArgb(100, 110, 125);
//            Color btnBaseBg = isDark ? Color.FromArgb(45, 45, 55) : Color.White;

//            this.BackColor = bgWindow;
//            pnlHeader.BackColor = bgHeader;
//            pnlConfig.BackColor = bgCards;
//            pnlLeftCard.BackColor = bgCards;
//            pnlRightCard.BackColor = bgCards;

//            lblHeaderTitle.ForeColor = isDark ? Color.FromArgb(0, 240, 255) : Color.FromArgb(0, 120, 212);
//            lblHeaderSubtitle.ForeColor = textMuted;
//            lblTerminalLog.ForeColor = isDark ? Color.FromArgb(0, 255, 150) : Color.FromArgb(0, 150, 80);

//            cmbTheme.BackColor = btnBaseBg; cmbTheme.ForeColor = textPrimary;
//            cmbStyle.BackColor = btnBaseBg; cmbStyle.ForeColor = textPrimary;
//        }
//    }
//}






























using Podargus.UI.Controls.WinForms.ModernButtons;
using Podargus.UI.Controls.WinForms.ModernButtons.Enums;
using Podargus.UI.Controls.WinForms.ModernTrackBar.Enums;

// ADD THIS USING STATEMENT FOR THE TRACKBAR
using Podargus.UI.Controls.WinForms;

using System;
using System.Drawing;
using System.Threading.Tasks;
using System.Windows.Forms;
using Podargus.UI.Controls.WinForms.ModernTrackBar;

namespace WinForm.Client8._0
{
    public class ModernButtonsDemoForm : Form
    {
        private Panel pnlHeader;
        private Panel pnlConfig;
        private Panel pnlLeftCard;
        private Panel pnlRightCard;

        private Label lblHeaderTitle;
        private Label lblHeaderSubtitle;
        private ComboBox cmbTheme;
        private ComboBox cmbStyle;

        // Interactive Controls
        private ModernButton btnDeploy;
        private ModernButton btnCancel;
        private ModernButton btnCustomizer;

        // UPGRADED TO OUR OWN MODERN TRACKBAR
        private ModernTrackBar tbRadius;

        private Label lblRadiusVal;
        private Label lblTerminalLog;

        private Random _rand = new Random();

        public ModernButtonsDemoForm()
        {
            InitializeDemoUI();
            UpdateThemeAndStyle();
        }

        private void InitializeDemoUI()
        {
            // Window Settings
            this.Text = "Podargus ModernButtons — Interactive Showcase";
            this.Size = new Size(850, 550);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Font = new Font("Segoe UI", 9.5f, FontStyle.Regular);
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;

            // =========================================================================
            // 1. HEADER PANEL
            // =========================================================================
            pnlHeader = new Panel { Dock = DockStyle.Top, Height = 85, Padding = new Padding(25, 15, 25, 10) };

            lblHeaderTitle = new Label { Text = "⚡ Podargus ModernButton Showcase", Font = new Font("Segoe UI", 15f, FontStyle.Bold), AutoSize = true, Location = new Point(20, 15) };
            lblHeaderSubtitle = new Label { Text = "Hardware-accelerated buttons with async state handling, randomizer, and live radius scaling.", Font = new Font("Segoe UI", 9f), AutoSize = true, Location = new Point(22, 45) };

            pnlHeader.Controls.Add(lblHeaderTitle);
            pnlHeader.Controls.Add(lblHeaderSubtitle);
            this.Controls.Add(pnlHeader);

            // =========================================================================
            // 2. CONFIGURATION TOOLBAR
            // =========================================================================
            pnlConfig = new Panel { Location = new Point(25, 105), Size = new Size(785, 65) };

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
            // 3. LEFT CARD: ASYNC ACTION SIMULATION
            // =========================================================================
            pnlLeftCard = new Panel { Location = new Point(25, 190), Size = new Size(380, 260) };

            Label lblPrimary = new Label { Text = "PRODUCTION ACTIONS (ASYNC)", Font = new Font("Segoe UI", 8.5f, FontStyle.Bold), ForeColor = Color.Gray, Location = new Point(20, 20), AutoSize = true };

            btnDeploy = new ModernButton { Text = "Deploy to Production", Location = new Point(20, 50), Size = new Size(340, 45), IsPrimary = true };
            btnDeploy.Click += async (s, e) => await SimulateDeploymentTask();

            btnCancel = new ModernButton { Text = "Cancel Process", Location = new Point(20, 110), Size = new Size(340, 45), IsPrimary = false };
            btnCancel.Click += (s, e) =>
            {
                var result = MessageBox.Show("Are you sure you want to abort the current operation?", "Abort", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
                if (result == DialogResult.Yes) LogToTerminal("Operation aborted by user.");
            };

            lblTerminalLog = new Label { Text = "Status: Idle...", Font = new Font("Consolas", 9f), ForeColor = Color.FromArgb(0, 255, 150), Location = new Point(20, 180), AutoSize = true };

            pnlLeftCard.Controls.Add(lblPrimary); pnlLeftCard.Controls.Add(btnDeploy); pnlLeftCard.Controls.Add(btnCancel); pnlLeftCard.Controls.Add(lblTerminalLog);
            this.Controls.Add(pnlLeftCard);

            // =========================================================================
            // 4. RIGHT CARD: FULL CUSTOMIZATION ENGINE
            // =========================================================================
            pnlRightCard = new Panel { Location = new Point(420, 190), Size = new Size(390, 260) };

            Label lblCustom = new Label { Text = "ENTERPRISE BRANDING (CUSTOM STYLE)", Font = new Font("Segoe UI", 8.5f, FontStyle.Bold), ForeColor = Color.Gray, Location = new Point(20, 20), AutoSize = true };

            btnCustomizer = new ModernButton
            {
                Text = "Generate Random Brand Color",
                Location = new Point(20, 50),
                Size = new Size(350, 45),
                //Style = ButtonDesignStyle.Custom, // LOCK to custom mode
                //ColorStyle = ButtonDesignStyle.Custom, // LOCK to custom mode
                CustomPrimaryColor = Color.Crimson,
                CustomHoverColor = ControlPaint.Light(Color.Crimson, 0.15f),
                CustomPressedColor = ControlPaint.Dark(Color.Crimson, 0.1f)
            };

            btnCustomizer.Click += (s, e) =>
            {
                Color randomColor = Color.FromArgb(_rand.Next(50, 255), _rand.Next(50, 255), _rand.Next(50, 255));
                btnCustomizer.CustomPrimaryColor = randomColor;
                btnCustomizer.CustomHoverColor = ControlPaint.Light(randomColor, 0.15f);
                btnCustomizer.CustomPressedColor = ControlPaint.Dark(randomColor, 0.1f);
                LogToTerminal($"Brand color updated to HEX: #{randomColor.R:X2}{randomColor.G:X2}{randomColor.B:X2}");
            };

            lblRadiusVal = new Label { Text = "BORDER RADIUS: 6px", Font = new Font("Segoe UI", 8.5f, FontStyle.Bold), ForeColor = Color.Gray, Location = new Point(20, 120), AutoSize = true };

            // INTEGRATE THE PODARGUS MODERN TRACKBAR
            tbRadius = new ModernTrackBar
            {
                Location = new Point(15, 145),
                Size = new Size(355, 100),
                Minimum = 0,
                Maximum = 22,
                Value = 6,
                Theme = Themes.DarkMode,
                //ShowConverSion = true
            };

            tbRadius.ValueChanged += (s, e) =>
            {
                int val = (int)tbRadius.Value;
                lblRadiusVal.Text = $"BORDER RADIUS: {val}px";
                btnDeploy.BorderRadius = val;
                btnCancel.BorderRadius = val;
                btnCustomizer.BorderRadius = val;
            };

            pnlRightCard.Controls.Add(lblCustom); pnlRightCard.Controls.Add(btnCustomizer);
            pnlRightCard.Controls.Add(lblRadiusVal); pnlRightCard.Controls.Add(tbRadius);
            this.Controls.Add(pnlRightCard);
        }

        private async Task SimulateDeploymentTask()
        {
            btnDeploy.Enabled = false;
            btnDeploy.Text = "Deploying to Podargus Cloud...";
            LogToTerminal("Initializing container upload...");

            await Task.Delay(1000); // Simulate network latency
            LogToTerminal("Building assets...");

            await Task.Delay(1000); // Simulate build time
            LogToTerminal("Deployment successful! Route active.");

            btnDeploy.Text = "Deploy to Production";
            btnDeploy.Enabled = true;
        }

        private void LogToTerminal(string msg)
        {
            lblTerminalLog.Text = $"> {msg}";
        }

        private void UpdateThemeAndStyle()
        {
            var themeMode = (ThemeMode)Enum.Parse(typeof(ThemeMode), cmbTheme.SelectedItem.ToString());
            var style = (ButtonDesignStyle)Enum.Parse(typeof(ButtonDesignStyle), cmbStyle.SelectedItem.ToString());

            // 1. Update Buttons
            //btnDeploy.Theme = themeMode; btnDeploy.Style = style;
            //btnCancel.Theme = themeMode; btnCancel.Style = style;

            // 2. Sync the TrackBar Theme
            tbRadius.Theme = themeMode == ThemeMode.Dark ? Themes.DarkMode : Themes.LightMode;

            // 3. Update Host Window Colors
            bool isDark = (themeMode == ThemeMode.Dark);

            Color bgWindow = isDark ? Color.FromArgb(24, 24, 30) : Color.FromArgb(240, 243, 246);
            Color bgCards = isDark ? Color.FromArgb(32, 32, 40) : Color.FromArgb(255, 255, 255);
            Color bgHeader = isDark ? Color.FromArgb(18, 18, 22) : Color.FromArgb(248, 250, 252);
            Color textPrimary = isDark ? Color.White : Color.FromArgb(20, 25, 35);
            Color textMuted = isDark ? Color.FromArgb(160, 165, 180) : Color.FromArgb(100, 110, 125);
            Color btnBaseBg = isDark ? Color.FromArgb(45, 45, 55) : Color.White;

            this.BackColor = bgWindow;
            pnlHeader.BackColor = bgHeader;
            pnlConfig.BackColor = bgCards;
            pnlLeftCard.BackColor = bgCards;
            pnlRightCard.BackColor = bgCards;

            lblHeaderTitle.ForeColor = isDark ? Color.FromArgb(0, 240, 255) : Color.FromArgb(0, 120, 212);
            lblHeaderSubtitle.ForeColor = textMuted;
            lblTerminalLog.ForeColor = isDark ? Color.FromArgb(0, 255, 150) : Color.FromArgb(0, 150, 80);

            cmbTheme.BackColor = btnBaseBg; cmbTheme.ForeColor = textPrimary;
            cmbStyle.BackColor = btnBaseBg; cmbStyle.ForeColor = textPrimary;
        }
    }
}
