using Podargus.UI.Controls.WinForms.ProgressRing;
using Podargus.UI.Controls.WinForms.ProgressRing.Enums;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WinForm.Client8._0
{
    public partial class ModernProgressRingDemoForm : Form
    {
        private ComboBox cmbTheme;
        private ComboBox cmbStyle;

        private ModernProgressRing ringHero;
        private ModernProgressRing ringMiniSpinner;
        private ModernProgressRing ringMiniCustom;

        private TrackBar tbValue;
        private Label lblSliderVal;
        private bool _isSimulating = false;

        // Container references for dynamic theming
        private Panel pnlHeader;
        private Panel pnlConfig;
        private Panel pnlHero;
        private Panel pnlModes;
        private Label lblHeaderTitle;
        private Label lblHeaderSubtitle;
        private Label lblTheme;
        private Label lblStyle;
        private Label lblHeroTitle;
        private Label lblModesTitle;
        private Label lblSpinnerDesc;
        private Label lblCustomDesc;
        private readonly List<Button> _actionButtons = new List<Button>();

        public ModernProgressRingDemoForm()
        {
            InitializeDemoUI();
            UpdateThemeAndStyle(); // Set initial theme state
        }

        private void InitializeDemoUI()
        {
            // Window Settings
            this.Text = "Podargus ModernProgressRing — Interactive Showcase";
            this.Size = new Size(920, 640);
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
                Text = "⚡ Podargus ModernProgressRing Showcase",
                Font = new Font("Segoe UI", 15f, FontStyle.Bold),
                AutoSize = true,
                Location = new Point(20, 15)
            };

            lblHeaderSubtitle = new Label
            {
                Text = "Hardware-accelerated, anti-aliased circular progress bar & infinite loading spinner.",
                Font = new Font("Segoe UI", 9f),
                AutoSize = true,
                Location = new Point(22, 45)
            };

            pnlHeader.Controls.Add(lblHeaderTitle);
            pnlHeader.Controls.Add(lblHeaderSubtitle);
            this.Controls.Add(pnlHeader);

            // =========================================================================
            // 2. CONFIGURATION TOOLBAR (Theme Mode & Design Style)
            // =========================================================================
            pnlConfig = new Panel
            {
                Location = new Point(25, 105),
                Size = new Size(855, 65)
            };

            lblTheme = new Label
            {
                Text = "THEME MODE:",
                Font = new Font("Segoe UI", 8.5f, FontStyle.Bold),
                Location = new Point(20, 23),
                AutoSize = true
            };

            cmbTheme = new ComboBox
            {
                Location = new Point(140, 19),
                Width = 140,
                DropDownStyle = ComboBoxStyle.DropDownList,
                FlatStyle = FlatStyle.Flat
            };
            cmbTheme.Items.AddRange(Enum.GetNames(typeof(ThemeMode)));
            cmbTheme.SelectedItem = ThemeMode.Dark.ToString();
            cmbTheme.SelectedIndexChanged += (s, e) => UpdateThemeAndStyle();

            lblStyle = new Label
            {
                Text = "DESIGN STYLE:",
                Font = new Font("Segoe UI", 8.5f, FontStyle.Bold),
                Location = new Point(310, 23),
                AutoSize = true
            };

            cmbStyle = new ComboBox
            {
                Location = new Point(440, 19),
                Width = 220,
                DropDownStyle = ComboBoxStyle.DropDownList,
                FlatStyle = FlatStyle.Flat
            };
            cmbStyle.Items.AddRange(Enum.GetNames(typeof(ProgressStyle)));
            cmbStyle.SelectedItem = ProgressStyle.DashboardPremium.ToString();
            cmbStyle.SelectedIndexChanged += (s, e) => UpdateThemeAndStyle();

            pnlConfig.Controls.Add(lblTheme);
            pnlConfig.Controls.Add(cmbTheme);
            pnlConfig.Controls.Add(lblStyle);
            pnlConfig.Controls.Add(cmbStyle);
            this.Controls.Add(pnlConfig);

            // =========================================================================
            // 3. LEFT SECTION: HERO PROGRESS RING & REAL-TIME CONTROLS
            // =========================================================
            pnlHero = CreateSectionCard("HERO DISPLAY (PERCENTAGE TRACKING)", 25, 190, 415, 385, out lblHeroTitle);

            ringHero = new ModernProgressRing
            {
                Size = new Size(175, 175),
                Location = new Point(120, 45),
                RingThickness = 12f,
                Minimum = 0,
                Maximum = 100,
                Value = 65,
                Animated = true,
                ShowPercentage = true,
                ThemeMode = ThemeMode.Dark,
                ControlStyle = ProgressStyle.DashboardPremium
            };

            lblSliderVal = new Label
            {
                Text = "DRAG VALUE: 65%",
                Font = new Font("Segoe UI", 8.5f, FontStyle.Bold),
                Location = new Point(20, 235),
                AutoSize = true
            };

            tbValue = new TrackBar
            {
                Location = new Point(15, 255),
                Size = new Size(385, 45),
                Minimum = 0,
                Maximum = 100,
                Value = 65,
                TickStyle = TickStyle.None
            };
            tbValue.ValueChanged += (s, e) =>
            {
                if (!_isSimulating)
                {
                    ringHero.Value = tbValue.Value;
                    lblSliderVal.Text = $"DRAG VALUE: {tbValue.Value}%";
                }
            };

            // Preset Buttons
            int btnW = 85, startX = 20, btnY = 320;
            var btn0 = CreateActionButton("0%", Color.FromArgb(120, 130, 145), startX, btnY, btnW, 35);
            var btn25 = CreateActionButton("25%", Color.FromArgb(0, 150, 220), startX + 95, btnY, btnW, 35);
            var btn75 = CreateActionButton("75%", Color.FromArgb(0, 200, 140), startX + 190, btnY, btnW, 35);
            var btn100 = CreateActionButton("100%", Color.FromArgb(220, 80, 50), startX + 285, btnY, btnW, 35);

            btn0.Click += (s, e) => SetHeroProgress(0);
            btn25.Click += (s, e) => SetHeroProgress(25);
            btn75.Click += (s, e) => SetHeroProgress(75);
            btn100.Click += (s, e) => SetHeroProgress(100);

            pnlHero.Controls.Add(ringHero);
            pnlHero.Controls.Add(lblSliderVal);
            pnlHero.Controls.Add(tbValue);
            pnlHero.Controls.Add(btn0);
            pnlHero.Controls.Add(btn25);
            pnlHero.Controls.Add(btn75);
            pnlHero.Controls.Add(btn100);
            this.Controls.Add(pnlHero);

            // =========================================================================
            // 4. RIGHT SECTION: OPERATING MODES & SPINNERS
            // =========================================================================
            pnlModes = CreateSectionCard("MODES, THICKNESS & SIMULATION BENCH", 465, 190, 415, 385, out lblModesTitle);

            ringMiniSpinner = new ModernProgressRing
            {
                Size = new Size(85, 85),
                Location = new Point(50, 45),
                RingThickness = 8f,
                IsIndeterminate = true,
                ThemeMode = ThemeMode.Dark,
                ControlStyle = ProgressStyle.DashboardPremium
            };

            lblSpinnerDesc = new Label
            {
                Text = "Infinite Spinner",
                Font = new Font("Segoe UI", 8f, FontStyle.Regular),
                Location = new Point(48, 135),
                AutoSize = true
            };

            ringMiniCustom = new ModernProgressRing
            {
                Size = new Size(85, 85),
                Location = new Point(270, 45),
                RingThickness = 8f,
                Value = 100,
                ShowPercentage = true,
                CustomText = "SYNC",
                Font = new Font("Segoe UI", 10f, FontStyle.Bold),
                ThemeMode = ThemeMode.Dark,
                ControlStyle = ProgressStyle.DashboardPremium
            };

            lblCustomDesc = new Label
            {
                Text = "Custom Text Mode",
                Font = new Font("Segoe UI", 8f, FontStyle.Regular),
                Location = new Point(260, 135),
                AutoSize = true
            };

            var btnToggleSpinner = CreateActionButton("Toggle Hero Spinner Mode", Color.FromArgb(0, 150, 220), 20, 175, 375, 40);
            btnToggleSpinner.Click += (s, e) =>
            {
                ringHero.IsIndeterminate = !ringHero.IsIndeterminate;
                btnToggleSpinner.Text = ringHero.IsIndeterminate
                    ? "Switch Hero to Percentage Mode"
                    : "Toggle Hero Spinner Mode";
            };

            var btnSimulate = CreateActionButton("⚡ Simulate Async Download (0 to 100%)", Color.FromArgb(120, 60, 220), 20, 230, 375, 40);
            btnSimulate.Click += async (s, e) => await SimulateDownloadTask();

            var btnThin = CreateActionButton("Thin Ring (6px)", Color.FromArgb(100, 110, 130), 20, 285, 180, 35);
            btnThin.Click += (s, e) => { ringHero.RingThickness = 6f; ringMiniSpinner.RingThickness = 5f; };

            var btnThick = CreateActionButton("Thick Ring (16px)", Color.FromArgb(220, 140, 0), 215, 285, 180, 35);
            btnThick.Click += (s, e) => { ringHero.RingThickness = 16f; ringMiniSpinner.RingThickness = 10f; };

            pnlModes.Controls.Add(ringMiniSpinner);
            pnlModes.Controls.Add(lblSpinnerDesc);
            pnlModes.Controls.Add(ringMiniCustom);
            pnlModes.Controls.Add(lblCustomDesc);
            pnlModes.Controls.Add(btnToggleSpinner);
            pnlModes.Controls.Add(btnSimulate);
            pnlModes.Controls.Add(btnThin);
            pnlModes.Controls.Add(btnThick);
            this.Controls.Add(pnlModes);
        }

        #region DYNAMIC THEME ENGINE FOR DEMO WINDOW

        private void UpdateThemeAndStyle()
        {
            var theme = (ThemeMode)Enum.Parse(typeof(ThemeMode), cmbTheme.SelectedItem.ToString());
            var style = (ProgressStyle)Enum.Parse(typeof(ProgressStyle), cmbStyle.SelectedItem.ToString());

            // 1. Update the Controls
            ringHero.ThemeMode = theme;
            ringHero.ControlStyle = style;

            ringMiniSpinner.ThemeMode = theme;
            ringMiniSpinner.ControlStyle = style;

            ringMiniCustom.ThemeMode = theme;
            ringMiniCustom.ControlStyle = style;

            // 2. DYNAMICALLY THEME THE HOST WINDOW ITSELF
            bool isDark = (theme == ThemeMode.Dark);

            Color bgWindow = isDark ? Color.FromArgb(24, 24, 30) : Color.FromArgb(240, 243, 246);
            Color bgCards = isDark ? Color.FromArgb(32, 32, 40) : Color.FromArgb(255, 255, 255);
            Color bgHeader = isDark ? Color.FromArgb(18, 18, 22) : Color.FromArgb(248, 250, 252);
            Color textPrimary = isDark ? Color.White : Color.FromArgb(20, 25, 35);
            Color textMuted = isDark ? Color.FromArgb(160, 165, 180) : Color.FromArgb(100, 110, 125);
            Color btnBaseBg = isDark ? Color.FromArgb(42, 44, 55) : Color.FromArgb(242, 244, 248);

            this.BackColor = bgWindow;
            pnlHeader.BackColor = bgHeader;
            pnlConfig.BackColor = bgCards;
            pnlHero.BackColor = bgCards;
            pnlModes.BackColor = bgCards;

            lblHeaderTitle.ForeColor = isDark ? Color.FromArgb(0, 240, 255) : Color.FromArgb(0, 120, 212);
            lblHeaderSubtitle.ForeColor = textMuted;
            lblTheme.ForeColor = textMuted;
            lblStyle.ForeColor = textMuted;
            lblHeroTitle.ForeColor = textMuted;
            lblModesTitle.ForeColor = textMuted;
            lblSpinnerDesc.ForeColor = textMuted;
            lblCustomDesc.ForeColor = textMuted;
            lblSliderVal.ForeColor = isDark ? Color.FromArgb(0, 240, 255) : Color.FromArgb(0, 120, 212);

            cmbTheme.BackColor = btnBaseBg;
            cmbTheme.ForeColor = textPrimary;
            cmbStyle.BackColor = btnBaseBg;
            cmbStyle.ForeColor = textPrimary;

            // Update Action Buttons
            foreach (var btn in _actionButtons)
            {
                btn.BackColor = btnBaseBg;
                btn.ForeColor = textPrimary;
            }
        }

        #endregion

        #region HELPER LOGIC & SIMULATION

        private void SetHeroProgress(int val)
        {
            if (ringHero.IsIndeterminate)
                ringHero.IsIndeterminate = false;

            tbValue.Value = val;
            ringHero.Value = val;
            lblSliderVal.Text = $"DRAG VALUE: {val}%";
        }

        private async Task SimulateDownloadTask()
        {
            if (_isSimulating) return;
            _isSimulating = true;

            ringHero.IsIndeterminate = false;
            ringHero.Value = 0;
            tbValue.Value = 0;

            for (int i = 0; i <= 100; i += 5)
            {
                ringHero.Value = i;
                tbValue.Value = i;
                lblSliderVal.Text = $"SIMULATING: {i}%";
                await Task.Delay(80);
            }

            lblSliderVal.Text = "DOWNLOAD COMPLETE (100%)";
            _isSimulating = false;
        }

        private Panel CreateSectionCard(string title, int x, int y, int w, int h, out Label titleLabel)
        {
            var pnl = new Panel
            {
                Location = new Point(x, y),
                Size = new Size(w, h)
            };

            titleLabel = new Label
            {
                Text = title,
                Font = new Font("Segoe UI", 8f, FontStyle.Bold),
                Location = new Point(18, 15),
                AutoSize = true
            };
            pnl.Controls.Add(titleLabel);

            return pnl;
        }

        private Button CreateActionButton(string text, Color accent, int x, int y, int w, int h)
        {
            var btn = new Button
            {
                Text = text,
                Location = new Point(x, y),
                Size = new Size(w, h),
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI Semibold", 9f),
                Cursor = Cursors.Hand
            };
            btn.FlatAppearance.BorderColor = accent;
            btn.FlatAppearance.BorderSize = 1;

            btn.MouseEnter += (s, e) => btn.BackColor = accent;
            btn.MouseLeave += (s, e) => btn.BackColor = (cmbTheme?.SelectedItem?.ToString() == "Dark")
                ? Color.FromArgb(42, 44, 55)
                : Color.FromArgb(242, 244, 248);

            _actionButtons.Add(btn);
            return btn;
        }

        #endregion
    }
}