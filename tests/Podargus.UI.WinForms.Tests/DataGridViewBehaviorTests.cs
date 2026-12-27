using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text.Json;
using System.Windows.Forms;
using System.Xml.Linq;
using Podargus.UI.WinForms.DataGridView;
using Podargus.UI.WinForms.DataGridView.Enums;
using Podargus.UI.WinForms.DataGridView.Models;
using Xunit;

namespace Podargus.UI.WinForms.Tests;

public class ModernDataGridViewBehaviorTests
{
    private static Form Host(Control control)
    {
        var form = new Form { Size = new Size(600, 400), StartPosition = FormStartPosition.Manual, Location = new Point(50, 50) };
        control.Dock = DockStyle.Fill;
        form.Controls.Add(control);
        form.Show();
        Application.DoEvents();
        return form;
    }

    private static List<ColumnInfo> Columns(params string[] names) =>
        names.Select((n, i) => new ColumnInfo { Name = n, DisplayIndex = i, Width = 120 }).ToList();

    private static void WaitLoaded(ModernDataGridView grid)
    {
        StaTest.Pump(30);
        StaTest.WaitUntil(() => !grid.IsLoading, 5000);
        Application.DoEvents();
    }

    [Fact]
    public void Search_RapidQueryChanges_LastQueryWins()
    {
        StaTest.Run(() =>
        {
            using var grid = new ModernDataGridView { Size = new Size(500, 300) };
            using var form = Host(grid);
            grid.Columns = Columns("Name", "City");
            grid.Rows = Enumerable.Range(0, 500)
                .Select(i => new[] { $"Name {i}", i % 2 == 0 ? "Alpha" : "Beta" })
                .ToList();
            WaitLoaded(grid);

            grid.SearchQuery = "Alpha";
            grid.SearchQuery = "Beta";
            WaitLoaded(grid);
            StaTest.Pump(50);

            Assert.True(grid.GetTotalRowCount() > 0);
            for (int i = 0; i < Math.Min(5, grid.GetTotalRowCount()); i++)
            {
                var row = grid.GetRowData(i);
                Assert.NotNull(row);
                Assert.Equal("Beta", row![1]);
            }
        });
    }

    [Fact]
    public void VirtualMode_CallbackException_DoesNotRemainStuckPending()
    {
        StaTest.Run(() =>
        {
            using var grid = new ModernDataGridView { Size = new Size(500, 300) };
            using var form = Host(grid);
            grid.Columns = Columns("A", "B");
            int calls = 0;
            grid.RetrieveVirtualItemRequested += (_, args) =>
            {
                calls++;
                if (calls == 1) throw new InvalidOperationException("simulated provider failure");
                args.RowData = new[] { $"row{args.RowIndex}", "ok" };
            };
            grid.VirtualMode = true;
            grid.VirtualRowCount = 5;
            WaitLoaded(grid);

            Assert.NotNull(grid.GetRowData(0)); // triggers failing callback
            StaTest.Pump(100);
            StaTest.WaitUntil(() =>
            {
                var pending = (System.Collections.IEnumerable)StaTest.GetField(grid, "_pendingRequests")!;
                return !pending.Cast<object>().Any();
            });

            grid.GetRowData(0); // retry succeeds
            StaTest.WaitUntil(() => calls >= 2, 3000);
            StaTest.WaitUntil(() =>
            {
                var row = grid.GetRowData(0);
                return row != null && row[0] == "row0";
            }, 3000);
        });
    }

    [Fact]
    public void ExportMethods_ProduceValidAndEscapedFormats()
    {
        StaTest.Run(() =>
        {
            using var grid = new ModernDataGridView();
            grid.Columns = Columns("Name", "Note");
            grid.Rows = new List<string[]>
            {
                new[] { "Alice", "has, comma \"quote\" (paren)" },
                new[] { "Bob\tTab", "line1\nline2" }
            };
            WaitLoaded(grid);

            string dir = Path.Combine(Path.GetTempPath(), "podargus-tests-" + Guid.NewGuid().ToString("N"));
            Directory.CreateDirectory(dir);
            try
            {
                string csv = Path.Combine(dir, "out.csv");
                string json = Path.Combine(dir, "out.json");
                string xml = Path.Combine(dir, "out.xml");
                string pdf = Path.Combine(dir, "out.pdf");

                StaTest.Invoke(grid, "ExportCSV", csv);
                string csvText = File.ReadAllText(csv);
                Assert.Contains("\"has, comma \"\"quote\"\" (paren)\"", csvText);
                Assert.Contains("\"line1\nline2\"", csvText.Replace("\r\n", "\n"));

                StaTest.Invoke(grid, "ExportJSON", json);
                using (var doc = JsonDocument.Parse(File.ReadAllText(json)))
                {
                    Assert.Equal(2, doc.RootElement.GetProperty("rows").GetArrayLength());
                    Assert.Equal("Bob\tTab", doc.RootElement.GetProperty("rows")[1][0].GetString());
                }

                StaTest.Invoke(grid, "ExportXML", xml);
                var xdoc = XDocument.Load(xml);
                Assert.Equal("GridData", xdoc.Root!.Name.LocalName);
                Assert.Contains("line1\nline2", xdoc.Descendants("Cell").Select(e => e.Value));

                StaTest.Invoke(grid, "ExportPDF", pdf);
                string pdfText = File.ReadAllText(pdf);
                Assert.StartsWith("%PDF-1.4", pdfText);
                Assert.Contains("startxref", pdfText);
                Assert.EndsWith("%%EOF", pdfText);
                Assert.Contains("\\(paren\\)", pdfText);
            }
            finally
            {
                Directory.Delete(dir, true);
            }
        });
    }

    [Fact]
    public void Layout_RoundTripAndInvalidJson_DoNotThrow()
    {
        StaTest.Run(() =>
        {
            using var grid = new ModernDataGridView();
            grid.Columns = Columns("A", "B");
            grid.Columns[0].Width = 180;
            string json = grid.SaveLayout();
            grid.Columns[0].Width = 50;
            grid.LoadLayout(json);
            Assert.Equal(180, grid.Columns.First(c => c.Name == "A").Width);
            grid.LoadLayout("{not valid json");
            Assert.Equal(180, grid.Columns.First(c => c.Name == "A").Width);
        });
    }

    [Fact]
    public void LegacyEvents_StillProvideVirtualRowsAndRowDetails()
    {
        StaTest.Run(() =>
        {
            using var grid = new ModernDataGridView { Size = new Size(500, 300) };
            using var form = Host(grid);
            grid.Columns = Columns("A", "B");
            int heightRequests = 0;
            int drawRequests = 0;
#pragma warning disable CS0618
            grid.RetrieveVirtualItem += index => new[] { $"legacy{index}", "ok" };
            grid.GetRowDetailsHeight += index => { heightRequests++; return 40; };
            grid.DrawRowDetails += (g, rect, index) => { drawRequests++; };
#pragma warning restore CS0618
            grid.VirtualMode = true;
            grid.VirtualRowCount = 3;
            WaitLoaded(grid);

            grid.GetRowData(0);
            StaTest.WaitUntil(() =>
            {
                var row = grid.GetRowData(0);
                return row != null && row[0] == "legacy0";
            }, 3000);

            grid.ToggleRowDetails(0);
            using var bmp = new Bitmap(500, 300);
            grid.DrawToBitmap(bmp, new Rectangle(0, 0, 500, 300));

            Assert.True(heightRequests > 0);
            Assert.True(drawRequests > 0);
        });
    }

    [Fact]
    public void StandardEvents_SupplyVirtualRowsAndRowDetails()
    {
        StaTest.Run(() =>
        {
            using var grid = new ModernDataGridView { Size = new Size(500, 300) };
            using var form = Host(grid);
            grid.Columns = Columns("A", "B");
            bool heightRequested = false;
            bool drawRequested = false;
            grid.RetrieveVirtualItemRequested += (_, args) => args.RowData = new[] { $"row{args.RowIndex}", "ok" };
            grid.RowDetailsHeightRequested += (_, args) => { heightRequested = true; args.Height = 35; };
            grid.RowDetailsDrawing += (_, args) => { drawRequested = true; Assert.True(args.Bounds.Height > 0); };
            grid.VirtualMode = true;
            grid.VirtualRowCount = 3;
            WaitLoaded(grid);

            grid.GetRowData(0);
            StaTest.WaitUntil(() =>
            {
                var row = grid.GetRowData(0);
                return row != null && row[0] == "row0";
            }, 3000);

            grid.ToggleRowDetails(0);
            using var bmp = new Bitmap(500, 300);
            grid.DrawToBitmap(bmp, new Rectangle(0, 0, 500, 300));

            Assert.True(heightRequested);
            Assert.True(drawRequested);
        });
    }

    [Fact]
    public void Grid_PaintsWithoutException()
    {
        StaTest.Run(() =>
        {
            using var grid = new ModernDataGridView { Size = new Size(700, 400), Theme = ThemeMode.Dark, Style = DataGridStyle.CyberpunkIndustrial };
            using var form = Host(grid);
            grid.Columns = Columns("Name", "Value");
            grid.Rows = new List<string[]> { new[] { "Alpha", "42" }, new[] { "Beta", "7" } };
            grid.SearchQuery = "Al";
            grid.EnableGhostRow = true;
            WaitLoaded(grid);
            using var bmp = new Bitmap(700, 400);
            grid.DrawToBitmap(bmp, new Rectangle(0, 0, 700, 400));
            Assert.True(bmp.Width == 700);
        });
    }
}
