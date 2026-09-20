using Podargus.UI.Controls.WinForms.ModernDialogs;
using Podargus.UI.Controls.WinForms.ModernDialogs.Enums;
using Podargus.UI.Controls.WinForms.ModernDialogs.Helpers;
using System;
using System.Drawing;
using System.Windows.Forms;

namespace Podargus.UI.Controls.WinForms.Demo
{
    public class ModernDialogsDemoForm : Form
    {
        private ComboBox cmbTheme;
        private ComboBox cmbStyle;
        private Label lblLastResult;
        private Panel pnlResultBadge;

        public ModernDialogsDemoForm()
        {
            InitializeDemoUI();
        }

        private void InitializeDemoUI()
        {
            // Window Settings
            this.Text = "Podargus ModernDialogs & Toast Notifications — Interactive Showcase";
            this.Size = new Size(880, 580);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = Color.FromArgb(24, 24, 30);
            this.ForeColor = Color.White;
            this.Font = new Font("Segoe UI", 9.5f, FontStyle.Regular);
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;

            // 1. HEADER PANEL
            var pnlHeader = new Panel
            {
                Dock = DockStyle.Top,
                Height = 85,
                BackColor = Color.FromArgb(18, 18, 22),
                Padding = new Padding(25, 15, 25, 10)
            };

            var lblHeaderTitle = new Label
            {
                Text = "⚡ Podargus ModernDialogs Showcase",
                Font = new Font("Segoe UI", 15f, FontStyle.Bold),
                ForeColor = Color.FromArgb(0, 240, 255),
                AutoSize = true,
                Location = new Point(20, 15)
            };

            var lblHeaderSubtitle = new Label
            {
                Text = "Anti-aliased, hardware-accelerated Layered Windows with zero corner artifacts.",
                Font = new Font("Segoe UI", 9f),
                ForeColor = Color.FromArgb(160, 165, 180),
                AutoSize = true,
                Location = new Point(22, 45)
            };

            pnlHeader.Controls.Add(lblHeaderTitle);
            pnlHeader.Controls.Add(lblHeaderSubtitle);
            this.Controls.Add(pnlHeader);

            // 2. CONFIGURATION TOOLBAR (Theme & Style Controls)
            var pnlConfig = new Panel
            {
                Location = new Point(25, 105),
                Size = new Size(815, 65),
                BackColor = Color.FromArgb(32, 32, 40)
            };

            var lblTheme = new Label
            {
                Text = "THEME MODE:",
                Font = new Font("Segoe UI", 8.5f, FontStyle.Bold),
                ForeColor = Color.FromArgb(180, 185, 200),
                Location = new Point(15, 23),
                AutoSize = true
            };

            cmbTheme = new ComboBox
            {
                Location = new Point(130, 19),
                Width = 140,
                DropDownStyle = ComboBoxStyle.DropDownList,
                BackColor = Color.FromArgb(45, 45, 55),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat
            };
            cmbTheme.Items.AddRange(Enum.GetNames(typeof(NotificationThemeMode)));
            cmbTheme.SelectedItem = NotificationThemeMode.Dark.ToString();
            cmbTheme.SelectedIndexChanged += (s, e) =>
            {
                ModernNotificationConfig.Theme = (NotificationThemeMode)Enum.Parse(typeof(NotificationThemeMode), cmbTheme.SelectedItem.ToString());
            };

            var lblStyle = new Label
            {
                Text = "DESIGN STYLE:",
                Font = new Font("Segoe UI", 8.5f, FontStyle.Bold),
                ForeColor = Color.FromArgb(180, 185, 200),
                Location = new Point(285, 23),
                AutoSize = true
            };

            cmbStyle = new ComboBox
            {
                Location = new Point(420, 19),
                Width = 200,
                DropDownStyle = ComboBoxStyle.DropDownList,
                BackColor = Color.FromArgb(45, 45, 55),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat
            };
            cmbStyle.Items.AddRange(Enum.GetNames(typeof(NotificationDesignStyle)));
            cmbStyle.SelectedItem = NotificationDesignStyle.DashboardPremium.ToString();
            cmbStyle.SelectedIndexChanged += (s, e) =>
            {
                ModernNotificationConfig.Style = (NotificationDesignStyle)Enum.Parse(typeof(NotificationDesignStyle), cmbStyle.SelectedItem.ToString());
            };

            pnlConfig.Controls.Add(lblTheme);
            pnlConfig.Controls.Add(cmbTheme);
            pnlConfig.Controls.Add(lblStyle);
            pnlConfig.Controls.Add(cmbStyle);
            this.Controls.Add(pnlConfig);

            // 3. LEFT SECTION: MESSAGE BOX TEST BENCH
            var pnlMsgBox = CreateSectionCard("MODERN MESSAGE BOX (MODAL)", 25, 190, 395, 320);

            var btnMsgInfo = CreateActionButton("Show Info Dialog (OK)", Color.FromArgb(0, 120, 212), 20, 45, 355);
            btnMsgInfo.Click += (s, e) =>
            {
                var res = ModernMessageBox.Show(
                    "Your background compilation completed with 0 errors and 0 warnings.",
                    "Build Succeeded",
                    MessageBoxButtons.OK,
                    ModernMessageIcon.Info);
                UpdateLastResult(res);
            };

            var btnMsgSuccess = CreateActionButton("Show Success Dialog (OK)", Color.FromArgb(0, 180, 100), 20, 95, 355);
            btnMsgSuccess.Click += (s, e) =>
            {
                var res = ModernMessageBox.Show(
                    "Payment token was successfully verified and saved to your secure profile.",
                    "Transaction Confirmed",
                    MessageBoxButtons.OK,
                    ModernMessageIcon.Success);
                UpdateLastResult(res);
            };

            var btnMsgWarning = CreateActionButton("Show Warning (Yes / No)", Color.FromArgb(230, 140, 0), 20, 145, 355);
            btnMsgWarning.Click += (s, e) =>
            {
                var res = ModernMessageBox.Show(
                    "This action will permanently purge the cached assets. Are you sure you want to proceed?",
                    "Confirm Deletion",
                    MessageBoxButtons.YesNo,
                    ModernMessageIcon.Warning);
                UpdateLastResult(res);
            };

            var btnMsgError = CreateActionButton("Show Error (Retry / Cancel)", Color.FromArgb(220, 50, 50), 20, 195, 355);
            btnMsgError.Click += (s, e) =>
            {
                var res = ModernMessageBox.Show(
                    "Remote socket timed out: 127.0.0.1:5000 failed to respond within 3000ms.",
                    "Connection Failed",
                    MessageBoxButtons.RetryCancel,
                    ModernMessageIcon.Error);
                UpdateLastResult(res);
            };

            // Dialog Result Status Badge
            pnlResultBadge = new Panel
            {
                Location = new Point(20, 255),
                Size = new Size(355, 45),
                BackColor = Color.FromArgb(20, 22, 28)
            };

            lblLastResult = new Label
            {
                Text = "Last Dialog Result: None",
                Font = new Font("Segoe UI", 9.5f, FontStyle.Bold),
                ForeColor = Color.FromArgb(140, 220, 255),
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleCenter
            };
            pnlResultBadge.Controls.Add(lblLastResult);

            pnlMsgBox.Controls.Add(btnMsgInfo);
            pnlMsgBox.Controls.Add(btnMsgSuccess);
            pnlMsgBox.Controls.Add(btnMsgWarning);
            pnlMsgBox.Controls.Add(btnMsgError);
            pnlMsgBox.Controls.Add(pnlResultBadge);
            this.Controls.Add(pnlMsgBox);

            // 4. RIGHT SECTION: TOAST NOTIFICATIONS (NON-BLOCKING)
            var pnlToast = CreateSectionCard("MODERN TOASTS (NON-BLOCKING)", 445, 190, 395, 320);

            var btnToastInfo = CreateActionButton("Cyan Info Toast", Color.FromArgb(0, 150, 220), 20, 45, 355);
            btnToastInfo.Click += (s, e) =>
            {
                ModernToast.Show("System Sync", "Profile settings synchronized to cloud.", ToasterType.Info, 3000);
            };

            var btnToastSuccess = CreateActionButton("Green Success Toast", Color.FromArgb(0, 170, 90), 20, 95, 355);
            btnToastSuccess.Click += (s, e) =>
            {
                ModernToast.Show("Database Saved", "Record #41829 committed to SQL cluster.", ToasterType.Success, 3000);
            };

            var btnToastWarning = CreateActionButton("Amber Warning Toast", Color.FromArgb(220, 130, 0), 20, 145, 355);
            btnToastWarning.Click += (s, e) =>
            {
                ModernToast.Show("High Memory Pressure", "Process working set exceeded 500 MB threshold.", ToasterType.Warning, 3500);
            };

            var btnToastError = CreateActionButton("Red Error Toast", Color.FromArgb(210, 40, 40), 20, 195, 355);
            btnToastError.Click += (s, e) =>
            {
                ModernToast.Show("Socket Exception", "Address in use: failed to bind Port 5000.", ToasterType.Error, 4000);
            };

            var btnToastStack = CreateActionButton("⚡ Trigger Stacking Queue (3 Toasts)", Color.FromArgb(120, 60, 220), 20, 250, 355);
            btnToastStack.Click += (s, e) =>
            {
                ModernToast.Show("Download 1/3", "Initializing download stream...", ToasterType.Info, 2500);
                ModernToast.Show("Download 2/3", "Validating SHA-256 checksum...", ToasterType.Warning, 3200);
                ModernToast.Show("Download 3/3", "Package extraction completed!", ToasterType.Success, 4000);
            };

            pnlToast.Controls.Add(btnToastInfo);
            pnlToast.Controls.Add(btnToastSuccess);
            pnlToast.Controls.Add(btnToastWarning);
            pnlToast.Controls.Add(btnToastError);
            pnlToast.Controls.Add(btnToastStack);
            this.Controls.Add(pnlToast);
        }

        private void UpdateLastResult(ModernDialogResult res)
        {
            lblLastResult.Text = $"Last Dialog Result: {res}";
            lblLastResult.ForeColor = res switch
            {
                ModernDialogResult.OK or ModernDialogResult.Yes => Color.FromArgb(80, 240, 140),
                ModernDialogResult.Cancel or ModernDialogResult.No => Color.FromArgb(255, 90, 90),
                ModernDialogResult.Retry => Color.FromArgb(255, 200, 50),
                _ => Color.FromArgb(140, 220, 255)
            };
        }

        private Panel CreateSectionCard(string title, int x, int y, int w, int h)
        {
            var pnl = new Panel
            {
                Location = new Point(x, y),
                Size = new Size(w, h),
                BackColor = Color.FromArgb(32, 32, 40)
            };

            var lbl = new Label
            {
                Text = title,
                Font = new Font("Segoe UI", 8f, FontStyle.Bold),
                ForeColor = Color.FromArgb(140, 145, 160),
                Location = new Point(18, 15),
                AutoSize = true
            };
            pnl.Controls.Add(lbl);

            return pnl;
        }

        private void InitializeComponent()
        {
            SuspendLayout();
            // 
            // ModernDialogsDemoForm
            // 
            ClientSize = new Size(966, 555);
            Name = "ModernDialogsDemoForm";
            ResumeLayout(false);

        }

        private Button CreateActionButton(string text, Color accent, int x, int y, int w)
        {
            var btn = new Button
            {
                Text = text,
                Location = new Point(x, y),
                Size = new Size(w, 40),
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.FromArgb(42, 44, 55),
                ForeColor = Color.White,
                Font = new Font("Segoe UI Semibold", 9.5f),
                Cursor = Cursors.Hand
            };
            btn.FlatAppearance.BorderColor = accent;
            btn.FlatAppearance.BorderSize = 1;

            btn.MouseEnter += (s, e) => btn.BackColor = accent;
            btn.MouseLeave += (s, e) => btn.BackColor = Color.FromArgb(42, 44, 55);

            return btn;
        }
    }
}