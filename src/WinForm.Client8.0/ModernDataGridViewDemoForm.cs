using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Threading.Tasks;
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
        private ComboBox cmbPageSize;
        private TextBox txtSearch;

        private ModernDataGridView gridHero;
        private List<ServerMetric> _serverData;

        public ModernDataGridViewDemoForm()
        {
            InitializeDemoUI();
            LoadMockDataAsync();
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
            lblHeaderSubtitle = new Label { Text = "Hardware-accelerated GDI+ DataGrid loading 100,000 rows with fully functional Sorting, Searching & Export.", Font = new Font("Segoe UI", 9f), ForeColor = Color.FromArgb(160, 165, 180), AutoSize = true, Location = new Point(22, 45) };
            pnlHeader.Controls.Add(lblHeaderTitle); pnlHeader.Controls.Add(lblHeaderSubtitle); this.Controls.Add(pnlHeader);

            // 2. TOOLBAR
            pnlToolbar = new Panel { Dock = DockStyle.Top, Height = 60, BackColor = Color.FromArgb(32, 32, 40) };

            cmbTheme = new ComboBox { Location = new Point(20, 18), Width = 100, DropDownStyle = ComboBoxStyle.DropDownList, FlatStyle = FlatStyle.Flat };
            cmbTheme.Items.AddRange(Enum.GetNames(typeof(ThemeMode))); cmbTheme.SelectedItem = ThemeMode.Dark.ToString(); cmbTheme.SelectedIndexChanged += (s, e) => UpdateThemeAndStyle();

            cmbStyle = new ComboBox { Location = new Point(130, 18), Width = 180, DropDownStyle = ComboBoxStyle.DropDownList, FlatStyle = FlatStyle.Flat };
            cmbStyle.Items.AddRange(Enum.GetNames(typeof(DataGridStyle))); cmbStyle.SelectedItem = DataGridStyle.DashboardPremium.ToString(); cmbStyle.SelectedIndexChanged += (s, e) => UpdateThemeAndStyle();

            // PAGE SIZE SELECTOR
            cmbPageSize = new ComboBox { Location = new Point(320, 18), Width = 100, DropDownStyle = ComboBoxStyle.DropDownList, FlatStyle = FlatStyle.Flat };
            cmbPageSize.Items.AddRange(new string[] { "15 Rows", "50 Rows", "100 Rows", "500 Rows", "10000 Rows" });
            cmbPageSize.SelectedIndex = 1; // Default to 50
            cmbPageSize.SelectedIndexChanged += (s, e) =>
            {
                int newSize = int.Parse(cmbPageSize.SelectedItem.ToString().Split(' ')[0]);
                gridHero.PageSize = newSize;
            };

            // SEARCH BAR
            txtSearch = new TextBox { Location = new Point(430, 18), Width = 200, Font = new Font("Segoe UI", 10f) };
            txtSearch.TextChanged += (s, e) => gridHero.SearchQuery = txtSearch.Text;

            pnlToolbar.Controls.Add(cmbTheme); pnlToolbar.Controls.Add(cmbStyle); pnlToolbar.Controls.Add(cmbPageSize); pnlToolbar.Controls.Add(txtSearch);
            this.Controls.Add(pnlToolbar);

            // 3. MAIN DATA GRID (Standard Mode for fully functional sorting/searching)
            gridHero = new ModernDataGridView
            {
                Dock = DockStyle.Fill,
                Margin = new Padding(20),
                Theme = ThemeMode.Dark,
                Style = DataGridStyle.DashboardPremium,
                FrozenColumnCount = 1,
                AllowPagination = true,
                PageSize = 50,
                VirtualMode = false, // <--- MUST BE FALSE TO ALLOW BUILT-IN SORTING/SEARCHING
                IsLoading = true
            };

            gridHero.DataBindingComplete += GridHero_DataBindingComplete;
            gridHero.GetRowDetailsHeight += (rowIndex) => 80;
            gridHero.DrawRowDetails += GridHero_DrawRowDetails;

            this.Controls.Add(gridHero);
            gridHero.BringToFront();
        }

        private async void LoadMockDataAsync()
        {
            _serverData = await Task.Run(() =>
            {
                var rand = new Random();
                var data = new List<ServerMetric>();

                // 100,000 Rows: Big enough to prove performance, small enough to sort instantly in RAM
                for (int i = 1; i <= 100000; i++)
                {
                    bool isOffline = rand.Next(1000) > 905;

                    string pingHistoryStr = "";
                    for (int p = 0; p < 15; p++) pingHistoryStr += (isOffline ? 0 : rand.Next(10, 120)) + (p < 14 ? "," : "");

                    data.Add(new ServerMetric
                    {
                        ServerID = $"SRV-{i:000000}",
                        Region = i % 3 == 0 ? "eu-west-1" : i % 2 == 0 ? "us-east-1" : "ap-south-1",
                        Status = isOffline ? "Offline" : "Running",
                        CpuLoad = isOffline ? 0 : rand.Next(10, 100),
                        MemoryUsage = isOffline ? 0 : rand.NextDouble() * 64,
                        PingHistory = pingHistoryStr
                    });
                }
                return data;
            });

            // Hand the massive list to the Grid. Its background thread will process it safely.
            gridHero.DataSource = _serverData;
        }

        private void GridHero_DataBindingComplete(object sender, EventArgs e)
        {
            // Detach so we only format the columns once
            gridHero.DataBindingComplete -= GridHero_DataBindingComplete;

            var columns = gridHero.Columns;
            if (columns.Count == 0) return;

            // Resize columns
            var idCol = columns.FirstOrDefault(c => c.Name == "ServerID"); if (idCol != null) idCol.Width = 100;

            // Turn CPU Load into a DataBar
            var cpuCol = columns.FirstOrDefault(c => c.Name == "CpuLoad");
            if (cpuCol != null) { cpuCol.ColType = ColumnType.DataBar; cpuCol.MinValue = 0; cpuCol.MaxValue = 100; cpuCol.Width = 180; }

            // Turn Ping History into a Sparkline Graph
            var pingCol = columns.FirstOrDefault(c => c.Name == "PingHistory");
            if (pingCol != null) { pingCol.ColType = ColumnType.Sparkline; pingCol.Width = 200; }

            // Apply Conditional Formatting Rule
            gridHero.FormatRules.Clear();
            gridHero.FormatRules.Add(new FormatRule
            {
                ColumnName = "Status",
                Operator = "==",
                Value = "Offline",
                BackColor = Color.FromArgb(230, 57, 70), // Crimson Red Row
                ForeColor = Color.White                  // White Text
            });

            // Apply Footer Summaries
            gridHero.Summaries.Clear();
            gridHero.Summaries.Add(new ColumnSummary { ColumnName = "CpuLoad", SummaryType = SummaryType.Avg });
            gridHero.Summaries.Add(new ColumnSummary { ColumnName = "ServerID", SummaryType = SummaryType.Count });

            gridHero.Invalidate();
        }

        private void GridHero_DrawRowDetails(Graphics g, Rectangle rect, int rowIndex)
        {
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
                g.DrawString($"Current Status: {status} • Active Connections: 1,402", fontReg, mutedBrush, new Point(rect.X + 20, rect.Y + 40));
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

            cmbTheme.BackColor = txtSearch.BackColor; cmbTheme.ForeColor = txtSearch.ForeColor;
            cmbStyle.BackColor = txtSearch.BackColor; cmbStyle.ForeColor = txtSearch.ForeColor;
            cmbPageSize.BackColor = txtSearch.BackColor; cmbPageSize.ForeColor = txtSearch.ForeColor;
        }

        public class ServerMetric
        {
            public string ServerID { get; set; }
            public string Region { get; set; }
            public string Status { get; set; }
            public int CpuLoad { get; set; }
            public double MemoryUsage { get; set; }
            public string PingHistory { get; set; }
        }

        private void InitializeComponent()
        {
            SuspendLayout();
            // 
            // ModernDataGridViewDemoForm
            // 
            ClientSize = new Size(971, 596);
            Name = "ModernDataGridViewDemoForm";
            ResumeLayout(false);

        }
    }
}