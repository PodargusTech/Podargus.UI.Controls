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
//    public partial class ModernToggleDemoForm : Form
//    {
//        public ModernToggleDemoForm()
//        {
//            InitializeComponent();
//        }
//    }
//}




using Podargus.UI.Controls.WinForms.ModernToggle;
using Podargus.UI.Controls.WinForms.ModernToggle.Enums;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WinForm.Client8._0
{
    public partial class ModernToggleDemoForm : Form
    {
        private Panel pnlHeader;
        private Panel pnlConfig;
        private Panel pnlLeftCard;
        private Panel pnlRightCard;

        private Label lblHeaderTitle;
        private Label lblHeaderSubtitle;
        private ComboBox cmbTheme;
        private ComboBox cmbStyle;

        // Interactive Toggles
        private ModernToggle tglHwAccel;
        private ModernToggle tglTelemetry;
        private ModernToggle tglBackup;
        private ModernToggle tglDebug;
        private ModernToggle tglCustom;

        // Labels
        private Label lblHwAccel;
        private Label lblTelemetry;
        private Label lblBackup;
        private Label lblDebug;
        private Label lblCustom;
        private Label lblTerminalLog;

        // Action Buttons
        private Button btnToggleAll;
        private Button btnRandomColor;

        private readonly Random _rand = new Random();
        private readonly List<ModernToggle> _standardToggles = new List<ModernToggle>();

        public ModernToggleDemoForm()
        {
            InitializeDemoUI();
            UpdateThemeAndStyle();
        }

        private void InitializeDemoUI()
        {
            // Window Configuration
            this.Text = "Podargus ModernToggle — Interactive Showcase";
            this.Size = new Size(880, 600);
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
                Padding = new Padding(25, 15, 25, 10),
                BackColor = Color.FromArgb(18, 18, 22)
            };

            lblHeaderTitle = new Label
            {
                Text = "⚡ Podargus ModernToggle Showcase",
                Font = new Font("Segoe UI", 15f, FontStyle.Bold),
                ForeColor = Color.FromArgb(0, 240, 255),
                AutoSize = true,
                Location = new Point(20, 15)
            };

            lblHeaderSubtitle = new Label
            {
                Text = "Hardware-accelerated 60 FPS animated sliding switch replacing legacy WinForms CheckBoxes.",
                Font = new Font("Segoe UI", 9f),
                ForeColor = Color.FromArgb(160, 165, 180),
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
                Size = new Size(815, 65),
                BackColor = Color.FromArgb(32, 32, 40)
            };

            var lblThemeText = new Label
            {
                Text = "THEME MODE:",
                Font = new Font("Segoe UI", 8.5f, FontStyle.Bold),
                ForeColor = Color.FromArgb(180, 185, 200),
                Location = new Point(20, 23),
                AutoSize = true
            };

            cmbTheme = new ComboBox
            {
                Location = new Point(135, 19),
                Width = 140,
                DropDownStyle = ComboBoxStyle.DropDownList,
                FlatStyle = FlatStyle.Flat
            };
            cmbTheme.Items.AddRange(Enum.GetNames(typeof(ThemeMode)));
            cmbTheme.SelectedItem = ThemeMode.Dark.ToString();
            cmbTheme.SelectedIndexChanged += (s, e) => UpdateThemeAndStyle();

            var lblStyleText = new Label
            {
                Text = "DESIGN STYLE:",
                Font = new Font("Segoe UI", 8.5f, FontStyle.Bold),
                ForeColor = Color.FromArgb(180, 185, 200),
                Location = new Point(290, 23),
                AutoSize = true
            };

            cmbStyle = new ComboBox
            {
                Location = new Point(415, 19),
                Width = 220,
                DropDownStyle = ComboBoxStyle.DropDownList,
                FlatStyle = FlatStyle.Flat
            };
            cmbStyle.Items.AddRange(Enum.GetNames(typeof(ToggleStyle)));
            cmbStyle.SelectedItem = ToggleStyle.DashboardPremium.ToString();
            cmbStyle.SelectedIndexChanged += (s, e) => UpdateThemeAndStyle();

            pnlConfig.Controls.Add(lblThemeText);
            pnlConfig.Controls.Add(cmbTheme);
            pnlConfig.Controls.Add(lblStyleText);
            pnlConfig.Controls.Add(cmbStyle);
            this.Controls.Add(pnlConfig);

            // =========================================================================
            // 3. LEFT CARD: SETTINGS PANEL SIMULATION
            // =========================================================================
            pnlLeftCard = new Panel
            {
                Location = new Point(25, 190),
                Size = new Size(400, 340),
                BackColor = Color.FromArgb(32, 32, 40)
            };

            var lblLeftHeader = new Label
            {
                Text = "APPLICATION SETTINGS PANEL",
                Font = new Font("Segoe UI", 8f, FontStyle.Bold),
                ForeColor = Color.FromArgb(140, 145, 160),
                Location = new Point(20, 15),
                AutoSize = true
            };
            pnlLeftCard.Controls.Add(lblLeftHeader);

            // Row 1: Hardware Acceleration
            tglHwAccel = CreateToggleRow(pnlLeftCard, "Hardware Acceleration", 55, true, out lblHwAccel);
            // Row 2: Real-time Telemetry
            tglTelemetry = CreateToggleRow(pnlLeftCard, "Real-time Telemetry", 105, true, out lblTelemetry);
            // Row 3: Auto Cloud Backup
            tglBackup = CreateToggleRow(pnlLeftCard, "Auto Cloud Backup", 155, false, out lblBackup);
            // Row 4: Developer Debug Mode
            tglDebug = CreateToggleRow(pnlLeftCard, "Developer Debug Mode", 205, false, out lblDebug);

            _standardToggles.Add(tglHwAccel);
            _standardToggles.Add(tglTelemetry);
            _standardToggles.Add(tglBackup);
            _standardToggles.Add(tglDebug);

            // Sequential Toggle Button
            btnToggleAll = new Button
            {
                Text = "⚡ Staggered Toggle Animation Test",
                Location = new Point(20, 270),
                Size = new Size(360, 42),
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.FromArgb(42, 44, 55),
                ForeColor = Color.White,
                Font = new Font("Segoe UI Semibold", 9f),
                Cursor = Cursors.Hand
            };
            btnToggleAll.FlatAppearance.BorderColor = Color.FromArgb(0, 150, 220);
            btnToggleAll.Click += async (s, e) => await StaggerToggleAll();
            pnlLeftCard.Controls.Add(btnToggleAll);

            this.Controls.Add(pnlLeftCard);

            // =========================================================================
            // 4. RIGHT CARD: CUSTOM BRANDING & LIVE CONSOLE
            // =========================================================================
            pnlRightCard = new Panel
            {
                Location = new Point(440, 190),
                Size = new Size(400, 340),
                BackColor = Color.FromArgb(32, 32, 40)
            };

            var lblRightHeader = new Label
            {
                Text = "ENTERPRISE BRAND OVERRIDE (CUSTOM)",
                Font = new Font("Segoe UI", 8f, FontStyle.Bold),
                ForeColor = Color.FromArgb(140, 145, 160),
                Location = new Point(20, 15),
                AutoSize = true
            };
            pnlRightCard.Controls.Add(lblRightHeader);

            // Custom Brand Toggle
            tglCustom = new ModernToggle
            {
                Location = new Point(20, 55),
                Size = new Size(60, 32),
                Style = ToggleStyle.Custom,
                CustomOnColor = Color.FromArgb(255, 87, 34),
                CustomOffColor = Color.FromArgb(50, 55, 65),
                CustomThumbColor = Color.White,
                Checked = true
            };
            tglCustom.CheckedChanged += (s, e) => LogState("Custom Brand Toggle", tglCustom.Checked);
            pnlRightCard.Controls.Add(tglCustom);

            lblCustom = new Label
            {
                Text = "Active Brand Hex: #FF5722",
                Font = new Font("Segoe UI Semibold", 9.5f),
                ForeColor = Color.White,
                Location = new Point(90, 61),
                AutoSize = true
            };
            pnlRightCard.Controls.Add(lblCustom);

            // Random Color Button
            btnRandomColor = new Button
            {
                Text = "Generate Random Brand Color",
                Location = new Point(20, 105),
                Size = new Size(360, 38),
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.FromArgb(42, 44, 55),
                ForeColor = Color.White,
                Font = new Font("Segoe UI Semibold", 9f),
                Cursor = Cursors.Hand
            };
            btnRandomColor.FlatAppearance.BorderColor = Color.FromArgb(255, 87, 34);
            btnRandomColor.Click += (s, e) =>
            {
                Color brandColor = Color.FromArgb(_rand.Next(60, 255), _rand.Next(60, 255), _rand.Next(60, 255));
                tglCustom.CustomOnColor = brandColor;
                btnRandomColor.FlatAppearance.BorderColor = brandColor;
                string hex = $"#{brandColor.R:X2}{brandColor.G:X2}{brandColor.B:X2}";
                lblCustom.Text = $"Active Brand Hex: {hex}";
                LogState("Custom OnColor Updated", hex);
            };
            pnlRightCard.Controls.Add(btnRandomColor);

            // Live Telemetry Terminal Strip
            var pnlTerminal = new Panel
            {
                Location = new Point(20, 165),
                Size = new Size(360, 147),
                BackColor = Color.FromArgb(16, 18, 24),
                Padding = new Padding(12)
            };

            var lblTerminalHeader = new Label
            {
                Text = "REAL-TIME EVENT LOG",
                Font = new Font("Consolas", 8f, FontStyle.Bold),
                ForeColor = Color.FromArgb(0, 240, 255),
                Dock = DockStyle.Top,
                Height = 20
            };

            lblTerminalLog = new Label
            {
                Text = "> System initialized.\n> All toggles mounted with native events.",
                Font = new Font("Consolas", 8.5f, FontStyle.Regular),
                ForeColor = Color.FromArgb(0, 255, 170),
                Dock = DockStyle.Fill
            };

            pnlTerminal.Controls.Add(lblTerminalLog);
            pnlTerminal.Controls.Add(lblTerminalHeader);
            pnlRightCard.Controls.Add(pnlTerminal);

            this.Controls.Add(pnlRightCard);
        }

        private ModernToggle CreateToggleRow(Panel parent, string title, int y, bool initialChecked, out Label label)
        {
            var toggle = new ModernToggle
            {
                Location = new Point(20, y),
                Size = new Size(52, 28),
                Checked = initialChecked
            };

            label = new Label
            {
                Text = title,
                Font = new Font("Segoe UI", 9.5f),
                ForeColor = Color.White,
                Location = new Point(82, y + 4),
                AutoSize = true
            };

            toggle.CheckedChanged += (s, e) => LogState(title, toggle.Checked);

            parent.Controls.Add(toggle);
            parent.Controls.Add(label);
            return toggle;
        }

        private void LogState(string name, object state)
        {
            string time = DateTime.Now.ToString("HH:mm:ss");
            lblTerminalLog.Text = $"> [{time}] {name}: {state}\n" + lblTerminalLog.Text;
            if (lblTerminalLog.Text.Length > 300)
                lblTerminalLog.Text = lblTerminalLog.Text.Substring(0, 300);
        }

        private async Task StaggerToggleAll()
        {
            btnToggleAll.Enabled = false;
            LogState("Batch Animation", "Staggering toggle states...");

            foreach (var tgl in _standardToggles)
            {
                tgl.Checked = !tgl.Checked;
                await Task.Delay(90); // Stagger each toggle slightly to show ease-out physics
            }

            btnToggleAll.Enabled = true;
        }

        private void UpdateThemeAndStyle()
        {
            var theme = (ThemeMode)Enum.Parse(typeof(ThemeMode), cmbTheme.SelectedItem.ToString());
            var style = (ToggleStyle)Enum.Parse(typeof(ToggleStyle), cmbStyle.SelectedItem.ToString());

            // 1. Update Standard Toggles
            foreach (var tgl in _standardToggles)
            {
                tgl.Theme = theme;
                tgl.Style = style;
            }

            // 2. Synchronize Host Window Colors (Full Dynamic Theming)
            bool isDark = (theme == ThemeMode.Dark);

            Color bgWindow = isDark ? Color.FromArgb(24, 24, 30) : Color.FromArgb(240, 243, 246);
            Color bgCards = isDark ? Color.FromArgb(32, 32, 40) : Color.FromArgb(255, 255, 255);
            Color bgHeader = isDark ? Color.FromArgb(18, 18, 22) : Color.FromArgb(248, 250, 252);
            Color textPrimary = isDark ? Color.White : Color.FromArgb(20, 25, 35);
            Color textMuted = isDark ? Color.FromArgb(160, 165, 180) : Color.FromArgb(100, 110, 125);
            Color btnBaseBg = isDark ? Color.FromArgb(45, 45, 55) : Color.FromArgb(242, 244, 248);

            this.BackColor = bgWindow;
            pnlHeader.BackColor = bgHeader;
            pnlConfig.BackColor = bgCards;
            pnlLeftCard.BackColor = bgCards;
            pnlRightCard.BackColor = bgCards;

            lblHeaderTitle.ForeColor = isDark ? Color.FromArgb(0, 240, 255) : Color.FromArgb(0, 120, 212);
            lblHeaderSubtitle.ForeColor = textMuted;

            lblHwAccel.ForeColor = textPrimary;
            lblTelemetry.ForeColor = textPrimary;
            lblBackup.ForeColor = textPrimary;
            lblDebug.ForeColor = textPrimary;
            lblCustom.ForeColor = textPrimary;

            cmbTheme.BackColor = btnBaseBg;
            cmbTheme.ForeColor = textPrimary;
            cmbStyle.BackColor = btnBaseBg;
            cmbStyle.ForeColor = textPrimary;

            btnToggleAll.BackColor = btnBaseBg;
            btnToggleAll.ForeColor = textPrimary;
            btnRandomColor.BackColor = btnBaseBg;
            btnRandomColor.ForeColor = textPrimary;
        }
    }
}