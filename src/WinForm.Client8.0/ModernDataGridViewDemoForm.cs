//using System;
//using System.Collections.Generic;
//using System.Drawing;
//using System.Linq;
//using System.Windows.Forms;
//using GRIT.UI.Controls.WinForms.DataGrid;
//using GRIT.UI.Controls.WinForms.DataGrid.Enums;
//using GRIT.UI.Controls.WinForms.DataGrid.Models;

//namespace WinForm.Client8._0
//{
//    public partial class ModernDataGridViewDemoForm : Form
//    {
//        private Panel pnlHeader;
//        private Panel pnlToolbar;
//        private Label lblHeaderTitle;
//        private Label lblHeaderSubtitle;
//        private ComboBox cmbTheme;
//        private ComboBox cmbStyle;
//        private TextBox txtSearch;

//        private ModernDataGridView gridHero;
//        private List<ServerMetric> _serverData;

//        public ModernDataGridViewDemoForm()
//        {
//            InitializeDemoUI();
//            LoadMockData();
//            UpdateThemeAndStyle();
//        }

//        private void InitializeDemoUI()
//        {
//            // Window Settings
//            this.Text = "GRIT ModernDataGridView — Interactive Showcase";
//            this.Size = new Size(1100, 750);
//            this.StartPosition = FormStartPosition.CenterScreen;
//            this.Font = new Font("Segoe UI", 9.5f, FontStyle.Regular);
//            this.BackColor = Color.FromArgb(24, 24, 30);

//            // =========================================================================
//            // 1. HEADER PANEL
//            // =========================================================================
//            pnlHeader = new Panel
//            {
//                Dock = DockStyle.Top,
//                Height = 85,
//                Padding = new Padding(25, 15, 25, 10),
//                BackColor = Color.FromArgb(18, 18, 22)
//            };

//            lblHeaderTitle = new Label
//            {
//                Text = "⚡ GRIT ModernDataGridView Showcase",
//                Font = new Font("Segoe UI", 15f, FontStyle.Bold),
//                ForeColor = Color.FromArgb(0, 240, 255),
//                AutoSize = true,
//                Location = new Point(20, 15)
//            };

//            lblHeaderSubtitle = new Label
//            {
//                Text = "Hardware-accelerated GDI+ DataGrid with Sparklines, DataBars, and Kinetic Scrolling.",
//                Font = new Font("Segoe UI", 9f),
//                ForeColor = Color.FromArgb(160, 165, 180),
//                AutoSize = true,
//                Location = new Point(22, 45)
//            };

//            pnlHeader.Controls.Add(lblHeaderTitle);
//            pnlHeader.Controls.Add(lblHeaderSubtitle);
//            this.Controls.Add(pnlHeader);

//            // =========================================================================
//            // 2. TOOLBAR
//            // =========================================================================
//            pnlToolbar = new Panel
//            {
//                Dock = DockStyle.Top,
//                Height = 60,
//                BackColor = Color.FromArgb(32, 32, 40)
//            };

//            cmbTheme = new ComboBox { Location = new Point(20, 18), Width = 120, DropDownStyle = ComboBoxStyle.DropDownList, FlatStyle = FlatStyle.Flat };
//            cmbTheme.Items.AddRange(Enum.GetNames(typeof(ThemeMode)));
//            cmbTheme.SelectedItem = ThemeMode.Dark.ToString();
//            cmbTheme.SelectedIndexChanged += (s, e) => UpdateThemeAndStyle();

//            cmbStyle = new ComboBox { Location = new Point(150, 18), Width = 200, DropDownStyle = ComboBoxStyle.DropDownList, FlatStyle = FlatStyle.Flat };
//            cmbStyle.Items.AddRange(Enum.GetNames(typeof(DataGridStyle)));
//            cmbStyle.SelectedItem = DataGridStyle.DashboardPremium.ToString();
//            cmbStyle.SelectedIndexChanged += (s, e) => UpdateThemeAndStyle();

//            txtSearch = new TextBox { Location = new Point(370, 18), Width = 250, Font = new Font("Segoe UI", 10f) };
//            txtSearch.TextChanged += (s, e) => gridHero.SearchQuery = txtSearch.Text;

//            var btnExportCSV = CreateActionButton("Export CSV", 640, 15, 100);
//            btnExportCSV.Click += (s, e) => gridHero.ExportData("ServerData.csv", DataFormat.CSV);

//            var btnExportJSON = CreateActionButton("Export JSON", 750, 15, 100);
//            btnExportJSON.Click += (s, e) => gridHero.ExportData("ServerData.json", DataFormat.JSON);

//            pnlToolbar.Controls.Add(cmbTheme);
//            pnlToolbar.Controls.Add(cmbStyle);
//            pnlToolbar.Controls.Add(txtSearch);
//            pnlToolbar.Controls.Add(btnExportCSV);
//            pnlToolbar.Controls.Add(btnExportJSON);
//            this.Controls.Add(pnlToolbar);

//            // =========================================================================
//            // 3. MAIN DATA GRID
//            // =========================================================================
//            gridHero = new ModernDataGridView
//            {
//                Dock = DockStyle.Fill,
//                Margin = new Padding(20),
//                Theme = ThemeMode.Dark,
//                Style = DataGridStyle.DashboardPremium,
//                FrozenColumnCount = 1,
//                EnableGhostRow = false
//            };

//            // Provide Sparkline data via event
//            //gridHero.GetSparklineData += GridHero_GetSparklineData;

//            this.Controls.Add(gridHero);
//            gridHero.BringToFront();
//        }

//        private void LoadMockData()
//        {
//            var rand = new Random();
//            _serverData = new List<ServerMetric>();

//            for (int i = 1; i <= 50; i++)
//            {
//                bool isOffline = rand.Next(100) > 90;
//                double[] pingHistory = new double[15];
//                for (int p = 0; p < 15; p++) pingHistory[p] = isOffline ? 0 : rand.Next(10, 120);

//                _serverData.Add(new ServerMetric
//                {
//                    ServerID = $"SRV-{i:000}",
//                    Region = i % 3 == 0 ? "eu-west-1" : i % 2 == 0 ? "us-east-1" : "ap-south-1",
//                    Status = isOffline ? "Offline" : "Running",
//                    CpuLoad = isOffline ? 0 : rand.Next(10, 100),
//                    MemoryUsage = isOffline ? 0 : rand.NextDouble() * 64,
//                    PingHistory = pingHistory
//                });
//            }

//            // Bind Data
//            gridHero.DataSource = _serverData;

//            // Configure Columns (After binding, the control auto-creates text columns, we tweak them)
//            var columns = gridHero.Columns;

//            var idCol = columns.FirstOrDefault(c => c.Name == "ServerID");
//            if (idCol != null) idCol.Width = 100;

//            var cpuCol = columns.FirstOrDefault(c => c.Name == "CpuLoad");
//            if (cpuCol != null)
//            {
//                cpuCol.ColType = ColumnType.DataBar;
//                cpuCol.MinValue = 0;
//                cpuCol.MaxValue = 100;
//                cpuCol.Width = 180;
//            }

//            var pingCol = columns.FirstOrDefault(c => c.Name == "PingHistory");
//            if (pingCol != null)
//            {
//                pingCol.ColType = ColumnType.Sparkline;
//                pingCol.Width = 200;
//            }

//            // Setup Conditional Formatting (Highlight Offline Servers)
//            gridHero.FormatRules.Add(new FormatRule
//            {
//                ColumnName = "Status",
//                Operator = "==",
//                Value = "Offline",
//                BackColor = Color.FromArgb(40, 220, 50, 50), // Semi-transparent Red
//                ForeColor = Color.FromArgb(255, 100, 100)
//            });

//            // Setup Footer Summary
//            gridHero.Summaries.Add(new ColumnSummary { ColumnName = "CpuLoad", SummaryType = SummaryType.Avg });
//            gridHero.Summaries.Add(new ColumnSummary { ColumnName = "ServerID", SummaryType = SummaryType.Count });

//            gridHero.Invalidate();
//        }

//        private double[] GridHero_GetSparklineData(int rowIndex, int colIndex)
//        {
//            // The grid asks for sparkline array data for a specific cell.
//            // Since we bound to _serverData, we just return the array from our model.
//            if (rowIndex >= 0 && rowIndex < _serverData.Count)
//            {
//                return _serverData[rowIndex].PingHistory;
//            }
//            return null;
//        }

//        private void UpdateThemeAndStyle()
//        {
//            var theme = (ThemeMode)Enum.Parse(typeof(ThemeMode), cmbTheme.SelectedItem.ToString());
//            var style = (DataGridStyle)Enum.Parse(typeof(DataGridStyle), cmbStyle.SelectedItem.ToString());

//            gridHero.Theme = theme;
//            gridHero.Style = style;

//            bool isDark = theme == ThemeMode.Dark;
//            this.BackColor = isDark ? Color.FromArgb(24, 24, 30) : Color.FromArgb(240, 243, 246);
//            pnlHeader.BackColor = isDark ? Color.FromArgb(18, 18, 22) : Color.FromArgb(248, 250, 252);
//            pnlToolbar.BackColor = isDark ? Color.FromArgb(32, 32, 40) : Color.FromArgb(255, 255, 255);

//            lblHeaderTitle.ForeColor = isDark ? Color.FromArgb(0, 240, 255) : Color.FromArgb(0, 120, 212);
//            lblHeaderSubtitle.ForeColor = isDark ? Color.FromArgb(160, 165, 180) : Color.FromArgb(100, 110, 125);
//            txtSearch.BackColor = isDark ? Color.FromArgb(45, 45, 55) : Color.White;
//            txtSearch.ForeColor = isDark ? Color.White : Color.Black;
//        }

//        private Button CreateActionButton(string text, int x, int y, int w)
//        {
//            var btn = new Button
//            {
//                Text = text,
//                Location = new Point(x, y),
//                Size = new Size(w, 30),
//                FlatStyle = FlatStyle.Flat,
//                BackColor = Color.FromArgb(42, 44, 55),
//                ForeColor = Color.White,
//                Font = new Font("Segoe UI Semibold", 9f),
//                Cursor = Cursors.Hand
//            };
//            btn.FlatAppearance.BorderColor = Color.FromArgb(0, 150, 220);
//            return btn;
//        }

//        // Mock Data Model
//        public class ServerMetric
//        {
//            public string ServerID { get; set; }
//            public string Region { get; set; }
//            public string Status { get; set; }
//            public int CpuLoad { get; set; }
//            public double MemoryUsage { get; set; }
//            public double[] PingHistory { get; set; } // Will be drawn as a sparkline
//        }
//    }
//}









//using System;
//using System.Collections.Generic;
//using System.Drawing;
//using System.Linq;
//using System.Windows.Forms;
//using GRIT.UI.Controls.WinForms.DataGrid;
//using GRIT.UI.Controls.WinForms.DataGrid.Enums;
//using GRIT.UI.Controls.WinForms.DataGrid.Models;

//namespace WinForm.Client8._0
//{
//    public partial class ModernDataGridViewDemoForm : Form
//    {
//        private Panel pnlHeader;
//        private Panel pnlToolbar;
//        private Label lblHeaderTitle;
//        private Label lblHeaderSubtitle;
//        private ComboBox cmbTheme;
//        private ComboBox cmbStyle;
//        private TextBox txtSearch;

//        private ModernDataGridView gridHero;
//        private List<ServerMetric> _serverData;

//        public ModernDataGridViewDemoForm()
//        {
//            InitializeDemoUI();
//            LoadMockData();
//            UpdateThemeAndStyle();
//        }

//        private void InitializeDemoUI()
//        {
//            this.Text = "GRIT ModernDataGridView — Interactive Showcase";
//            this.Size = new Size(1100, 750);
//            this.StartPosition = FormStartPosition.CenterScreen;
//            this.Font = new Font("Segoe UI", 9.5f, FontStyle.Regular);
//            this.BackColor = Color.FromArgb(24, 24, 30);

//            // 1. HEADER PANEL
//            pnlHeader = new Panel { Dock = DockStyle.Top, Height = 85, Padding = new Padding(25, 15, 25, 10), BackColor = Color.FromArgb(18, 18, 22) };
//            lblHeaderTitle = new Label { Text = "⚡ GRIT ModernDataGridView Showcase", Font = new Font("Segoe UI", 15f, FontStyle.Bold), ForeColor = Color.FromArgb(0, 240, 255), AutoSize = true, Location = new Point(20, 15) };
//            lblHeaderSubtitle = new Label { Text = "Hardware-accelerated GDI+ DataGrid with Sparklines, DataBars, Pagination, and Kinetic Scrolling.", Font = new Font("Segoe UI", 9f), ForeColor = Color.FromArgb(160, 165, 180), AutoSize = true, Location = new Point(22, 45) };
//            pnlHeader.Controls.Add(lblHeaderTitle); pnlHeader.Controls.Add(lblHeaderSubtitle); this.Controls.Add(pnlHeader);

//            // 2. TOOLBAR
//            pnlToolbar = new Panel { Dock = DockStyle.Top, Height = 60, BackColor = Color.FromArgb(32, 32, 40) };
//            cmbTheme = new ComboBox { Location = new Point(20, 18), Width = 120, DropDownStyle = ComboBoxStyle.DropDownList, FlatStyle = FlatStyle.Flat };
//            cmbTheme.Items.AddRange(Enum.GetNames(typeof(ThemeMode))); cmbTheme.SelectedItem = ThemeMode.Dark.ToString(); cmbTheme.SelectedIndexChanged += (s, e) => UpdateThemeAndStyle();
//            cmbStyle = new ComboBox { Location = new Point(150, 18), Width = 200, DropDownStyle = ComboBoxStyle.DropDownList, FlatStyle = FlatStyle.Flat };
//            cmbStyle.Items.AddRange(Enum.GetNames(typeof(DataGridStyle))); cmbStyle.SelectedItem = DataGridStyle.DashboardPremium.ToString(); cmbStyle.SelectedIndexChanged += (s, e) => UpdateThemeAndStyle();
//            txtSearch = new TextBox { Location = new Point(370, 18), Width = 250, Font = new Font("Segoe UI", 10f) };
//            txtSearch.TextChanged += (s, e) => gridHero.SearchQuery = txtSearch.Text;

//            pnlToolbar.Controls.Add(cmbTheme); pnlToolbar.Controls.Add(cmbStyle); pnlToolbar.Controls.Add(txtSearch);
//            this.Controls.Add(pnlToolbar);

//            // 3. MAIN DATA GRID
//            gridHero = new ModernDataGridView
//            {
//                Dock = DockStyle.Fill,
//                Margin = new Padding(20),
//                Theme = ThemeMode.Dark,
//                Style = DataGridStyle.DashboardPremium,
//                FrozenColumnCount = 1,
//                AllowPagination = true,  // <--- ENABLE PAGINATION
//                PageSize = 15            // <--- 15 Rows per page
//            };

//            this.Controls.Add(gridHero);
//            gridHero.BringToFront();
//        }

//        private void LoadMockData()
//        {
//            var rand = new Random();
//            _serverData = new List<ServerMetric>();

//            // Let's generate 150 rows so pagination is clearly visible!
//            for (int i = 1; i <= 150; i++)
//            {
//                bool isOffline = rand.Next(100) > 90;

//                // Generate a comma-separated string for the Sparkline!
//                string pingHistoryStr = "";
//                for (int p = 0; p < 15; p++) pingHistoryStr += (isOffline ? 0 : rand.Next(10, 120)) + (p < 14 ? "," : "");

//                _serverData.Add(new ServerMetric
//                {
//                    ServerID = $"SRV-{i:000}",
//                    Region = i % 3 == 0 ? "eu-west-1" : i % 2 == 0 ? "us-east-1" : "ap-south-1",
//                    Status = isOffline ? "Offline" : "Running",
//                    CpuLoad = isOffline ? 0 : rand.Next(10, 100),
//                    MemoryUsage = isOffline ? 0 : rand.NextDouble() * 64,
//                    PingHistory = pingHistoryStr // Stored directly as a string
//                });
//            }

//            // Bind Data
//            gridHero.DataSource = _serverData;

//            // Configure Columns
//            var columns = gridHero.Columns;
//            var idCol = columns.FirstOrDefault(c => c.Name == "ServerID"); if (idCol != null) idCol.Width = 100;

//            var cpuCol = columns.FirstOrDefault(c => c.Name == "CpuLoad");
//            if (cpuCol != null) { cpuCol.ColType = ColumnType.DataBar; cpuCol.MinValue = 0; cpuCol.MaxValue = 100; cpuCol.Width = 180; }

//            var pingCol = columns.FirstOrDefault(c => c.Name == "PingHistory");
//            if (pingCol != null) { pingCol.ColType = ColumnType.Sparkline; pingCol.Width = 200; }

//            // FIXED CONDITIONAL FORMATTING: Solid Crimson Red with White Text
//            gridHero.FormatRules.Add(new FormatRule
//            {
//                ColumnName = "Status",
//                Operator = "==",
//                Value = "Offline",
//                BackColor = Color.FromArgb(230, 57, 70), // High-visibility red
//                ForeColor = Color.White                  // Crisp white text
//            });

//            // Setup Footer Summary
//            gridHero.Summaries.Add(new ColumnSummary { ColumnName = "CpuLoad", SummaryType = SummaryType.Avg });
//            gridHero.Summaries.Add(new ColumnSummary { ColumnName = "ServerID", SummaryType = SummaryType.Count });

//            gridHero.Invalidate();
//        }

//        private void UpdateThemeAndStyle()
//        {
//            var theme = (ThemeMode)Enum.Parse(typeof(ThemeMode), cmbTheme.SelectedItem.ToString());
//            var style = (DataGridStyle)Enum.Parse(typeof(DataGridStyle), cmbStyle.SelectedItem.ToString());

//            gridHero.Theme = theme;
//            gridHero.Style = style;

//            bool isDark = theme == ThemeMode.Dark;
//            this.BackColor = isDark ? Color.FromArgb(24, 24, 30) : Color.FromArgb(240, 243, 246);
//            pnlHeader.BackColor = isDark ? Color.FromArgb(18, 18, 22) : Color.FromArgb(248, 250, 252);
//            pnlToolbar.BackColor = isDark ? Color.FromArgb(32, 32, 40) : Color.FromArgb(255, 255, 255);

//            lblHeaderTitle.ForeColor = isDark ? Color.FromArgb(0, 240, 255) : Color.FromArgb(0, 120, 212);
//            lblHeaderSubtitle.ForeColor = isDark ? Color.FromArgb(160, 165, 180) : Color.FromArgb(100, 110, 125);
//            txtSearch.BackColor = isDark ? Color.FromArgb(45, 45, 55) : Color.White;
//            txtSearch.ForeColor = isDark ? Color.White : Color.Black;
//        }

//        // Mock Data Model
//        public class ServerMetric
//        {
//            public string ServerID { get; set; }
//            public string Region { get; set; }
//            public string Status { get; set; }
//            public int CpuLoad { get; set; }
//            public double MemoryUsage { get; set; }
//            public string PingHistory { get; set; }
//        }
//    }
//}















using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using GRIT.UI.Controls.WinForms.DataGrid;
using GRIT.UI.Controls.WinForms.DataGrid.Enums;
using GRIT.UI.Controls.WinForms.DataGrid.Models;

namespace WinForm.Client8._0
{
    public partial class ModernDataGridViewDemoForm : Form
    {
        private Panel pnlHeader;
        private Panel pnlToolbar;
        private Label lblHeaderTitle;
        private Label lblHeaderSubtitle;
        private ComboBox cmbTheme;
        private ComboBox cmbStyle;
        private TextBox txtSearch;

        private ModernDataGridView gridHero;
        private List<ServerMetric> _serverData;

        public ModernDataGridViewDemoForm()
        {
            InitializeDemoUI();
            LoadMockData();
            UpdateThemeAndStyle();
        }

        private void InitializeDemoUI()
        {
            this.Text = "GRIT ModernDataGridView — Interactive Showcase";
            this.Size = new Size(1100, 750);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Font = new Font("Segoe UI", 9.5f, FontStyle.Regular);
            this.BackColor = Color.FromArgb(24, 24, 30);

            // 1. HEADER PANEL
            pnlHeader = new Panel { Dock = DockStyle.Top, Height = 85, Padding = new Padding(25, 15, 25, 10), BackColor = Color.FromArgb(18, 18, 22) };
            lblHeaderTitle = new Label { Text = "⚡ GRIT ModernDataGridView Showcase", Font = new Font("Segoe UI", 15f, FontStyle.Bold), ForeColor = Color.FromArgb(0, 240, 255), AutoSize = true, Location = new Point(20, 15) };
            lblHeaderSubtitle = new Label { Text = "Hardware-accelerated GDI+ DataGrid with Sparklines, DataBars, Pagination, and Kinetic Scrolling.", Font = new Font("Segoe UI", 9f), ForeColor = Color.FromArgb(160, 165, 180), AutoSize = true, Location = new Point(22, 45) };
            pnlHeader.Controls.Add(lblHeaderTitle); pnlHeader.Controls.Add(lblHeaderSubtitle); this.Controls.Add(pnlHeader);

            // 2. TOOLBAR
            pnlToolbar = new Panel { Dock = DockStyle.Top, Height = 60, BackColor = Color.FromArgb(32, 32, 40) };
            cmbTheme = new ComboBox { Location = new Point(20, 18), Width = 120, DropDownStyle = ComboBoxStyle.DropDownList, FlatStyle = FlatStyle.Flat };
            cmbTheme.Items.AddRange(Enum.GetNames(typeof(ThemeMode))); cmbTheme.SelectedItem = ThemeMode.Dark.ToString(); cmbTheme.SelectedIndexChanged += (s, e) => UpdateThemeAndStyle();
            cmbStyle = new ComboBox { Location = new Point(150, 18), Width = 200, DropDownStyle = ComboBoxStyle.DropDownList, FlatStyle = FlatStyle.Flat };
            cmbStyle.Items.AddRange(Enum.GetNames(typeof(DataGridStyle))); cmbStyle.SelectedItem = DataGridStyle.DashboardPremium.ToString(); cmbStyle.SelectedIndexChanged += (s, e) => UpdateThemeAndStyle();
            txtSearch = new TextBox { Location = new Point(370, 18), Width = 250, Font = new Font("Segoe UI", 10f) };
            txtSearch.TextChanged += (s, e) => gridHero.SearchQuery = txtSearch.Text;

            pnlToolbar.Controls.Add(cmbTheme); pnlToolbar.Controls.Add(cmbStyle); pnlToolbar.Controls.Add(txtSearch);
            this.Controls.Add(pnlToolbar);

            // 3. MAIN DATA GRID
            gridHero = new ModernDataGridView
            {
                Dock = DockStyle.Fill,
                Margin = new Padding(20),
                Theme = ThemeMode.Dark,
                Style = DataGridStyle.DashboardPremium,
                FrozenColumnCount = 1,
                AllowPagination = true,  // <--- ENABLE PAGINATION
                PageSize = 15            // <--- 15 Rows per page
            };

            // Wire up the Row Details (Expand/Collapse) Engine!
            gridHero.GetRowDetailsHeight += (rowIndex) => 80;
            gridHero.DrawRowDetails += GridHero_DrawRowDetails;

            this.Controls.Add(gridHero);
            gridHero.BringToFront();
        }

        private void LoadMockData()
        {
            var rand = new Random();
            _serverData = new List<ServerMetric>();

            // Generate 150 rows
            for (int i = 1; i <= 1000000; i++)
            {
                bool isOffline = rand.Next(100) > 90;

                // Generate a comma-separated string for the Sparkline!
                string pingHistoryStr = "";
                for (int p = 0; p < 15; p++) pingHistoryStr += (isOffline ? 0 : rand.Next(10, 120)) + (p < 14 ? "," : "");

                _serverData.Add(new ServerMetric
                {
                    ServerID = $"SRV-{i:000}",
                    Region = i % 3 == 0 ? "eu-west-1" : i % 2 == 0 ? "us-east-1" : "ap-south-1",
                    Status = isOffline ? "Offline" : "Running",
                    CpuLoad = isOffline ? 0 : rand.Next(10, 100),
                    MemoryUsage = isOffline ? 0 : rand.NextDouble() * 64,
                    PingHistory = pingHistoryStr
                });
            }

            // Bind Data
            gridHero.DataSource = _serverData;

            // Configure Columns
            var columns = gridHero.Columns;
            var idCol = columns.FirstOrDefault(c => c.Name == "ServerID"); if (idCol != null) idCol.Width = 100;

            var cpuCol = columns.FirstOrDefault(c => c.Name == "CpuLoad");
            if (cpuCol != null) { cpuCol.ColType = ColumnType.DataBar; cpuCol.MinValue = 0; cpuCol.MaxValue = 100; cpuCol.Width = 180; }

            var pingCol = columns.FirstOrDefault(c => c.Name == "PingHistory");
            if (pingCol != null) { pingCol.ColType = ColumnType.Sparkline; pingCol.Width = 200; }

            // CONDITIONAL FORMATTING: Solid Red with White Text
            gridHero.FormatRules.Add(new FormatRule
            {
                ColumnName = "Status",
                Operator = "==",
                Value = "Offline",
                BackColor = Color.FromArgb(230, 57, 70), // Red
                ForeColor = Color.White                  // White text
            });

            // Setup Footer Summary
            gridHero.Summaries.Add(new ColumnSummary { ColumnName = "CpuLoad", SummaryType = SummaryType.Avg });
            gridHero.Summaries.Add(new ColumnSummary { ColumnName = "ServerID", SummaryType = SummaryType.Count });

            gridHero.Invalidate();
        }

        private void GridHero_DrawRowDetails(Graphics g, Rectangle rect, int rowIndex)
        {
            // This renders the expanded panel when a user right-clicks a row and clicks "Expand/Collapse Details"
            var rowData = gridHero.GetRowData(rowIndex);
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
            using (var textBrush = new SolidBrush(gridHero.Theme == ThemeMode.Dark ? Color.White : Color.Black))
            using (var mutedBrush = new SolidBrush(Color.Gray))
            {
                g.DrawString($"Server Uptime Analytics ({serverName})", fontBold, textBrush, new Point(rect.X + 20, rect.Y + 15));
                g.DrawString($"Current Status: {status} • Total Uptime: 99.98% • Last Restart: {DateTime.Now.AddDays(-14):d}", fontReg, mutedBrush, new Point(rect.X + 20, rect.Y + 40));
            }
        }

        private void UpdateThemeAndStyle()
        {
            var theme = (ThemeMode)Enum.Parse(typeof(ThemeMode), cmbTheme.SelectedItem.ToString());
            var style = (DataGridStyle)Enum.Parse(typeof(DataGridStyle), cmbStyle.SelectedItem.ToString());

            gridHero.Theme = theme;
            gridHero.Style = style;

            bool isDark = theme == ThemeMode.Dark;
            this.BackColor = isDark ? Color.FromArgb(24, 24, 30) : Color.FromArgb(240, 243, 246);
            pnlHeader.BackColor = isDark ? Color.FromArgb(18, 18, 22) : Color.FromArgb(248, 250, 252);
            pnlToolbar.BackColor = isDark ? Color.FromArgb(32, 32, 40) : Color.FromArgb(255, 255, 255);

            lblHeaderTitle.ForeColor = isDark ? Color.FromArgb(0, 240, 255) : Color.FromArgb(0, 120, 212);
            lblHeaderSubtitle.ForeColor = isDark ? Color.FromArgb(160, 165, 180) : Color.FromArgb(100, 110, 125);
            txtSearch.BackColor = isDark ? Color.FromArgb(45, 45, 55) : Color.White;
            txtSearch.ForeColor = isDark ? Color.White : Color.Black;
        }

        // Mock Data Model
        public class ServerMetric
        {
            public string ServerID { get; set; }
            public string Region { get; set; }
            public string Status { get; set; }
            public int CpuLoad { get; set; }
            public double MemoryUsage { get; set; }
            public string PingHistory { get; set; }
        }
    }
}