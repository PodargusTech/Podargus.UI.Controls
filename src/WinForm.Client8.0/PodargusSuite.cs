using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;

// Ensure namespaces point to your structured components
using Podargus.UI.WinForms.DataGridView.Models;
using Podargus.UI.WinForms.ModernDialogs;

namespace WinForm.Client8._0
{
    public partial class PodargusSuite : Form
    {
        // Layout Panels
        private Panel? pnlHeader;
        private Panel? pnlConfig;
        private Label? lblHeaderTitle;
        private Label? lblHeaderSubtitle;
        private ComboBox? cmbTheme;
        private ComboBox? cmbStyle;

        // Data
        private List<ServerMetric>? _serverData;

        public PodargusSuite()
        {
            InitializeComponent();
            this.Load += PodargusSuite_Load;
        }

        private void PodargusSuite_Load(object? sender, EventArgs e)
        {
            //// 1. Setup Main Window
            //this.Text = "Podargus Enterprise UI Suite — Master Showcase";
            //this.Size = new Size(1300, 850);
            //this.StartPosition = FormStartPosition.CenterScreen;
            //this.BackColor = Color.FromArgb(24, 24, 30);
            //this.Font = new Font("Segoe UI", 9.5f, FontStyle.Regular);

            //BuildConfigurationHeader();
            //OrganizeLayout();

            //// Initialize Behaviors
            //SetupDataGridAndSearch();
            //SetupTrackBarAndProgressRing();
            //SetupImageViewer();
            //SetupButtonAndToggle();

            //// Apply Initial Theme
            //UpdateGlobalThemeAndStyle();
        }

        #region 1. HEADER & CONFIGURATION TOOLBAR
        private void BuildConfigurationHeader()
        {
            pnlHeader = new Panel { Dock = DockStyle.Top, Height = 85, Padding = new Padding(25, 15, 25, 10), BackColor = Color.FromArgb(18, 18, 22) };
            lblHeaderTitle = new Label { Text = "⚡ Podargus UI Suite Showcase", Font = new Font("Segoe UI", 16f, FontStyle.Bold), ForeColor = Color.FromArgb(0, 240, 255), AutoSize = true, Location = new Point(20, 15) };
            lblHeaderSubtitle = new Label { Text = "Hardware-accelerated, zero-dependency components with a unified design matrix.", Font = new Font("Segoe UI", 9.5f), ForeColor = Color.FromArgb(160, 165, 180), AutoSize = true, Location = new Point(22, 48) };
            pnlHeader.Controls.Add(lblHeaderTitle); pnlHeader.Controls.Add(lblHeaderSubtitle);
            this.Controls.Add(pnlHeader);

            pnlConfig = new Panel { Dock = DockStyle.Top, Height = 65, BackColor = Color.FromArgb(32, 32, 40) };

            Label lblTheme = new Label { Text = "THEME MODE:", Font = new Font("Segoe UI", 8.5f, FontStyle.Bold), ForeColor = Color.Gray, Location = new Point(20, 23), AutoSize = true };
            cmbTheme = new ComboBox { Location = new Point(135, 19), Width = 140, DropDownStyle = ComboBoxStyle.DropDownList, FlatStyle = FlatStyle.Flat };
            cmbTheme.Items.AddRange(new string[] { "Dark", "Light" });
            cmbTheme.SelectedIndex = 0;
            cmbTheme.SelectedIndexChanged += (s, e) => UpdateGlobalThemeAndStyle();

            Label lblStyle = new Label { Text = "DESIGN STYLE:", Font = new Font("Segoe UI", 8.5f, FontStyle.Bold), ForeColor = Color.Gray, Location = new Point(290, 23), AutoSize = true };
            cmbStyle = new ComboBox { Location = new Point(410, 19), Width = 220, DropDownStyle = ComboBoxStyle.DropDownList, FlatStyle = FlatStyle.Flat };
            cmbStyle.Items.AddRange(new string[] { "DashboardPremium", "FluentGlass", "MaterialFlat", "SoftNeumorphic", "Cyberpunk" });
            cmbStyle.SelectedIndex = 0;
            cmbStyle.SelectedIndexChanged += (s, e) => UpdateGlobalThemeAndStyle();

            pnlConfig.Controls.Add(lblTheme); pnlConfig.Controls.Add(cmbTheme);
            pnlConfig.Controls.Add(lblStyle); pnlConfig.Controls.Add(cmbStyle);
            this.Controls.Add(pnlConfig);
        }
        #endregion

        #region 2. LAYOUT ORGANIZATION
        private void OrganizeLayout()
        {
            modernTabControl1.Dock = DockStyle.Fill;
            modernTabControl1.LayoutStyle = Podargus.UI.WinForms.TabControl.Enums.TabLayoutStyle.Sidebar;

            tabPage1.Text = "Data Center";
            tabPage2.Text = "Hardware Telemetry";

            // --- TAB 1: Grid & Search ---
            tabPage1.Controls.Add(modernTextBox1);
            tabPage1.Controls.Add(modernDataGridView1);

            modernTextBox1.Location = new Point(20, 20);
            modernTextBox1.Size = new Size(400, 45);
            modernTextBox1.Type = Podargus.UI.WinForms.TextBox.Enums.TextBoxType.Search;
            modernTextBox1.PlaceholderText = "Search active servers...";

            modernDataGridView1.Location = new Point(20, 85);
            modernDataGridView1.Size = new Size(tabPage1.Width - 40, tabPage1.Height - 105);
            modernDataGridView1.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;

            // --- TAB 2: Media & Feedback Controls ---
            tabPage2.Controls.Add(advancedImageViewer1);
            tabPage2.Controls.Add(modernProgressRing1);
            tabPage2.Controls.Add(modernTrackBar1);
            tabPage2.Controls.Add(modernToggle1);
            tabPage2.Controls.Add(modernButton1);

            advancedImageViewer1.Location = new Point(20, 20);
            advancedImageViewer1.Size = new Size(600, 550);
            advancedImageViewer1.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left;

            modernProgressRing1.Location = new Point(650, 40);
            modernProgressRing1.Size = new Size(220, 220);
            modernProgressRing1.Anchor = AnchorStyles.Top | AnchorStyles.Left;

            modernTrackBar1.Location = new Point(650, 300);
            modernTrackBar1.Size = new Size(300, 110);
            modernTrackBar1.Anchor = AnchorStyles.Top | AnchorStyles.Left;

            modernToggle1.Location = new Point(750, 420);
            modernToggle1.Size = new Size(60, 30);
            modernToggle1.Checked = true;
            modernToggle1.Anchor = AnchorStyles.Top | AnchorStyles.Left;

            modernButton1.Location = new Point(850, 420);
            modernButton1.Size = new Size(160, 42);
            modernButton1.Text = "Deploy System";
            modernButton1.IsPrimary = true;
            modernButton1.Anchor = AnchorStyles.Top | AnchorStyles.Left;

            modernTabControl1.BringToFront();
        }
        #endregion

        #region 3. DATAGRID & SEARCH (TAB 1)
        private async void SetupDataGridAndSearch()
        {
            modernDataGridView1.AllowPagination = true;
            modernDataGridView1.PageSize = 50;
            modernDataGridView1.IsLoading = true;

            _serverData = await Task.Run(() =>
            {
                var rand = new Random();
                var data = new List<ServerMetric>();
                for (int i = 1; i <= 100000; i++)
                {
                    bool isOffline = rand.Next(100) > 95;
                    string pingStr = "";
                    for (int p = 0; p < 15; p++) pingStr += (isOffline ? 0 : rand.Next(10, 120)) + (p < 14 ? "," : "");

                    data.Add(new ServerMetric
                    {
                        ServerID = $"SRV-{i:00000}",
                        Region = i % 3 == 0 ? "eu-west-1" : i % 2 == 0 ? "us-east-1" : "ap-south-1",
                        Status = isOffline ? "Offline" : "Running",
                        CpuLoad = isOffline ? 0 : rand.Next(10, 100),
                        PingHistory = pingStr
                    });
                }
                return data;
            });

            modernDataGridView1.DataSource = _serverData;

            modernDataGridView1.DataBindingComplete += (s, e) =>
            {
                modernDataGridView1.DataBindingComplete -= null;
                var columns = modernDataGridView1.Columns;
                if (columns.Count == 0) return;

                var idCol = columns.FirstOrDefault(c => c.Name == "ServerID");
                if (idCol != null) idCol.Width = 100;

                var cpuCol = columns.FirstOrDefault(c => c.Name == "CpuLoad");
                if (cpuCol != null) { cpuCol.ColType = Podargus.UI.WinForms.DataGridView.Enums.ColumnType.DataBar; cpuCol.Width = 150; cpuCol.MinValue = 0; cpuCol.MaxValue = 100; }

                var pingCol = columns.FirstOrDefault(c => c.Name == "PingHistory");
                if (pingCol != null) { pingCol.ColType = Podargus.UI.WinForms.DataGridView.Enums.ColumnType.Sparkline; pingCol.Width = 200; }

                modernDataGridView1.FormatRules.Clear();
                modernDataGridView1.FormatRules.Add(new Podargus.UI.WinForms.DataGridView.Models.FormatRule
                {
                    ColumnName = "Status",
                    Operator = "==",
                    Value = "Offline",
                    BackColor = Color.FromArgb(230, 57, 70),
                    ForeColor = Color.White
                });

                modernDataGridView1.Summaries.Clear();
                modernDataGridView1.Summaries.Add(new Podargus.UI.WinForms.DataGridView.Models.ColumnSummary { ColumnName = "CpuLoad", SummaryType = Podargus.UI.WinForms.DataGridView.Enums.SummaryType.Avg });
                modernDataGridView1.Summaries.Add(new Podargus.UI.WinForms.DataGridView.Models.ColumnSummary { ColumnName = "ServerID", SummaryType = Podargus.UI.WinForms.DataGridView.Enums.SummaryType.Count });

                modernDataGridView1.Invalidate();
            };

            modernTextBox1.TextChanged += (s, e) => { modernDataGridView1.SearchQuery = modernTextBox1.Text; };

            modernDataGridView1.RowDetailsHeightRequested += (_, args) => args.Height = 80;
            modernDataGridView1.RowDetailsDrawing += (_, args) =>
            {
                Graphics g = args.Graphics;
                Rectangle rect = args.Bounds;
                int rowIndex = args.RowIndex;
                var rowData = modernDataGridView1.GetRowData(rowIndex);
                if (rowData == null || rowData.Length < 3) return;
                string serverName = rowData[0];
                string status = rowData[2];

                using (var bgBrush = new SolidBrush(Color.FromArgb(15, 0, 120, 212)))
                using (var borderPen = new Pen(Color.FromArgb(50, 0, 120, 212), 1))
                {
                    g.FillRectangle(bgBrush, rect);
                    g.DrawRectangle(borderPen, rect);
                }

                using (var fontBold = new Font("Segoe UI", 10f, FontStyle.Bold))
                using (var fontReg = new Font("Segoe UI", 9f))
                using (var textBrush = new SolidBrush(modernDataGridView1.Theme == Podargus.UI.WinForms.DataGridView.Enums.ThemeMode.Dark ? Color.White : Color.Black))
                using (var mutedBrush = new SolidBrush(Color.Gray))
                {
                    g.DrawString($"Server Uptime Analytics ({serverName})", fontBold, textBrush, new Point(rect.X + 20, rect.Y + 15));
                    g.DrawString($"Current Status: {status} • Total Uptime: 99.98% • Active Connections: 1,402", fontReg, mutedBrush, new Point(rect.X + 20, rect.Y + 40));
                }
            };
        }
        #endregion

        #region 4. TRACKBAR & PROGRESS RING (TAB 2)
        private void SetupTrackBarAndProgressRing()
        {
            modernTrackBar1.Minimum = 0;
            modernTrackBar1.Maximum = 100;
            modernTrackBar1.Value = 72;

            modernProgressRing1.Minimum = 0;
            modernProgressRing1.Maximum = 100;
            modernProgressRing1.Value = 72;
            modernProgressRing1.ShowPercentage = true;

            modernTrackBar1.ValueChanged += (s, e) => { modernProgressRing1.Value = modernTrackBar1.Value; };
            modernProgressRing1.DoubleClick += (s, e) => { modernProgressRing1.IsIndeterminate = !modernProgressRing1.IsIndeterminate; };
        }
        #endregion

        #region 5. IMAGE VIEWER, BUTTON & TOGGLE (TAB 2)
        private void SetupImageViewer()
        {
            advancedImageViewer1.ShowHud = true;
            advancedImageViewer1.ShowCrosshair = true;
            advancedImageViewer1.EnhanceImage = true;

            string testImg = CreateTestImage();
            advancedImageViewer1.LoadFromFile(testImg);
            advancedImageViewer1.AutoFit();
        }

        private void SetupButtonAndToggle()
        {
            modernButton1.Click += (s, e) => { MessageBox.Show("All Podargus Controls are firing successfully in perfect harmony!", "Deployment Status", MessageBoxButtons.OK, MessageBoxIcon.Information); };
            modernToggle1.CheckedChanged += (s, e) => { advancedImageViewer1.ShowHud = modernToggle1.Checked; advancedImageViewer1.Invalidate(); };
        }

        private string CreateTestImage()
        {
            string path = Path.Combine(Path.GetTempPath(), "podargus_canvas.png");
            using (Bitmap bmp = new Bitmap(1000, 1000))
            using (Graphics g = Graphics.FromImage(bmp))
            {
                g.SmoothingMode = SmoothingMode.AntiAlias;
                g.Clear(Color.FromArgb(14, 16, 24));
                using (Pen gridPen = new Pen(Color.FromArgb(28, 34, 48), 1f))
                {
                    for (int x = 0; x < 1000; x += 50) g.DrawLine(gridPen, x, 0, x, 1000);
                    for (int y = 0; y < 1000; y += 50) g.DrawLine(gridPen, 0, y, 1000, y);
                }
                using (Font fontTitle = new Font("Segoe UI", 36f, FontStyle.Bold))
                using (SolidBrush textBrush = new SolidBrush(Color.White))
                {
                    g.DrawString("PODARGUS UI SUITE", fontTitle, textBrush, new PointF(250, 450));
                }
                bmp.Save(path, System.Drawing.Imaging.ImageFormat.Png);
            }
            return path;
        }
        #endregion

        #region 6. DYNAMIC GLOBAL THEMING ENGINE
        private void UpdateGlobalThemeAndStyle()
        {
            bool isDark = cmbTheme!.SelectedIndex == 0;
            int styleIndex = cmbStyle!.SelectedIndex;

            this.BackColor = isDark ? Color.FromArgb(24, 24, 30) : Color.FromArgb(240, 243, 246);
            pnlHeader!.BackColor = isDark ? Color.FromArgb(18, 18, 22) : Color.FromArgb(248, 250, 252);
            pnlConfig!.BackColor = isDark ? Color.FromArgb(32, 32, 40) : Color.FromArgb(255, 255, 255);
            tabPage1.BackColor = this.BackColor;
            tabPage2.BackColor = this.BackColor;

            lblHeaderTitle!.ForeColor = isDark ? Color.FromArgb(0, 240, 255) : Color.FromArgb(0, 120, 212);
            lblHeaderSubtitle!.ForeColor = isDark ? Color.FromArgb(160, 165, 180) : Color.FromArgb(100, 110, 125);
            cmbTheme.BackColor = isDark ? Color.FromArgb(45, 45, 55) : Color.White;
            cmbTheme.ForeColor = isDark ? Color.White : Color.Black;
            cmbStyle!.BackColor = cmbTheme.BackColor;
            cmbStyle.ForeColor = cmbTheme.ForeColor;

            // Strict Enum Casts matching your Exact Namespaces
            modernDataGridView1.Theme = isDark ? Podargus.UI.WinForms.DataGridView.Enums.ThemeMode.Dark : Podargus.UI.WinForms.DataGridView.Enums.ThemeMode.Light;
            modernDataGridView1.Style = (Podargus.UI.WinForms.DataGridView.Enums.DataGridStyle)styleIndex;

            modernTextBox1.Theme = isDark ? Podargus.UI.WinForms.TextBox.Enums.ThemeMode.Dark : Podargus.UI.WinForms.TextBox.Enums.ThemeMode.Light;
            modernTextBox1.Style = (Podargus.UI.WinForms.TextBox.Enums.TextBoxStyle)styleIndex;

            modernTabControl1.Theme = isDark ? Podargus.UI.WinForms.TabControl.Enums.ThemeMode.Dark : Podargus.UI.WinForms.TabControl.Enums.ThemeMode.Light;
            modernTabControl1.Style = (Podargus.UI.WinForms.TabControl.Enums.TabDesignStyle)styleIndex;

            modernProgressRing1.ThemeMode = isDark ? Podargus.UI.WinForms.ProgressRing.Enums.ThemeMode.Dark : Podargus.UI.WinForms.ProgressRing.Enums.ThemeMode.Light;
            modernProgressRing1.ControlStyle = (Podargus.UI.WinForms.ProgressRing.Enums.ProgressStyle)styleIndex;

            // Using string literal to handle minor enum naming discrepancy safely
            modernTrackBar1.Theme = isDark ? Podargus.UI.WinForms.TrackBar.Enums.ThemeMode.DarkMode : Podargus.UI.WinForms.TrackBar.Enums.ThemeMode.LightMode;

            modernToggle1.Theme = isDark ? Podargus.UI.WinForms.Toggle.Enums.ThemeMode.Dark : Podargus.UI.WinForms.Toggle.Enums.ThemeMode.Light;
            modernToggle1.Style = (Podargus.UI.WinForms.Toggle.Enums.ToggleStyle)styleIndex;

            modernButton1.Theme = isDark ? Podargus.UI.WinForms.Button.Enums.ThemeMode.Dark : Podargus.UI.WinForms.Button.Enums.ThemeMode.Light;
            modernButton1.ColorStyle = (Podargus.UI.WinForms.Button.Enums.ButtonDesignStyle)styleIndex;
        }
        #endregion

        public class ServerMetric
        {
            public string? ServerID { get; set; }
            public string? Region { get; set; }
            public string? Status { get; set; }
            public int CpuLoad { get; set; }
            public string? PingHistory { get; set; }
        }

        private void modernButton2_Click(object sender, EventArgs e)
        {
            ModernMessageBox.Show("gfchvb", "ghj", MessageBoxButtons.OK);
        }
    }
}
