using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using Podargus.UI.WinForms.DataGridView;
using Podargus.UI.WinForms.DataGridView.Enums;
using Podargus.UI.WinForms.DataGridView.Models;
using Podargus.UI.WinForms.ImageViewer;
using Xunit;
using ViewerThemeMode = Podargus.UI.WinForms.ImageViewer.ThemeMode;
using GridThemeMode = Podargus.UI.WinForms.DataGridView.Enums.ThemeMode;

namespace Podargus.UI.WinForms.Tests;

public class RenderingRegressionTests
{
    private static List<ColumnInfo> Columns(params string[] names) =>
        names.Select((n, i) => new ColumnInfo { Name = n, DisplayIndex = i, Width = 140 }).ToList();

    [Fact]
    public void DataGridView_VerticalScroll_RowsDoNotBleedIntoHeader()
    {
        StaTest.Run(() =>
        {
            using var grid = new ModernDataGridView { Size = new Size(600, 320), Theme = GridThemeMode.Dark, Style = DataGridStyle.DashboardPremium };
            using var host = new Form { Size = new Size(700, 420), StartPosition = FormStartPosition.Manual, Location = new Point(40, 40) };
            grid.Dock = DockStyle.Fill;
            host.Controls.Add(grid);
            host.Show();
            Application.DoEvents();

            grid.Columns = Columns("Name", "Value");
            grid.Rows = Enumerable.Range(0, 80).Select(i => new[] { $"Row {i}", $"{i * 10}" }).ToList();
            StaTest.Pump(50);
            StaTest.WaitUntil(() => !grid.IsLoading, 5000);
            Application.DoEvents();

            var contentBounds = (Rectangle)StaTest.GetField(grid, "_contentBounds")!;
            int headerHeight = (int)StaTest.GetField(grid, "_headerHeight")!;
            int bandHeight = (int)StaTest.GetField(grid, "_bandHeight")!;
            var headerRect = new Rectangle(contentBounds.X, contentBounds.Y + bandHeight, contentBounds.Width, headerHeight);
            Assert.True(headerRect.Width > 10 && headerRect.Height > 10);

            StaTest.SetField(grid, "_scrollOffset", 0);
            using var baseBitmap = new Bitmap(grid.Width, grid.Height);
            grid.DrawToBitmap(baseBitmap, new Rectangle(0, 0, grid.Width, grid.Height));

            StaTest.SetField(grid, "_scrollOffset", 25);
            using var scrolledBitmap = new Bitmap(grid.Width, grid.Height);
            grid.DrawToBitmap(scrolledBitmap, new Rectangle(0, 0, grid.Width, grid.Height));

            // Header area is a solid opaque surface: scrolled rows must never bleed into it.
            int differences = 0;
            for (int y = headerRect.Top + 2; y < headerRect.Bottom - 2; y++)
            {
                for (int x = headerRect.Left + 2; x < headerRect.Right - 2; x++)
                {
                    if (baseBitmap.GetPixel(x, y) != scrolledBitmap.GetPixel(x, y))
                        differences++;
                }
            }
            Assert.Equal(0, differences);

            // Header background itself must be painted, not left transparent/unpainted.
            Color bg = StaTest.Invoke<Color>(grid, "GetBackgroundColor");
            Assert.Equal(bg, scrolledBitmap.GetPixel(headerRect.Right - 6, headerRect.Top + 3));
        });
    }

    [Fact]
    public void ImageViewer_PlainStyle_HasFullClientContentAndNoChrome()
    {
        StaTest.Run(() =>
        {
            using var viewer = new AdvancedImageViewer
            {
                Size = new Size(240, 180),
                ControlStyle = ViewerStyle.Plain,
                ThemeMode = ViewerThemeMode.Dark,
                ShowHud = true
            };
            using var host = new Form { StartPosition = FormStartPosition.Manual, Location = new Point(30, 30), Size = new Size(320, 260) };
            host.Controls.Add(viewer);
            host.Show();
            Application.DoEvents();

            var layout = StaTest.Invoke<object>(viewer, "ComputeLayout")!;
            var content = (RectangleF)layout.GetType().GetField("Content")!.GetValue(layout)!;
            var view = (RectangleF)layout.GetType().GetField("View")!.GetValue(layout)!;
            Assert.Equal(new RectangleF(0, 0, viewer.Width, viewer.Height), content);
            Assert.Equal(content, view);
            Assert.Equal(0f, (float)layout.GetType().GetField("ContentRadius")!.GetValue(layout)!);

            // Empty Plain surface is completely flat (no decorative grid, icon, border or HUD).
            using var emptyBitmap = new Bitmap(viewer.Width, viewer.Height);
            viewer.DrawToBitmap(emptyBitmap, new Rectangle(0, 0, viewer.Width, viewer.Height));
            Color canvas = viewer.GetPalette().Canvas;
            Assert.Equal(canvas, emptyBitmap.GetPixel(1, 1));
            Assert.Equal(canvas, emptyBitmap.GetPixel(viewer.Width / 2, viewer.Height / 2));
            Assert.Equal(canvas, emptyBitmap.GetPixel(viewer.Width - 2, viewer.Height - 2));
            Assert.Equal(canvas, emptyBitmap.GetPixel(viewer.Width / 2, 2));
            Assert.Equal(canvas, emptyBitmap.GetPixel(2, viewer.Height / 2));

            // Image still renders, auto-fits and zooms; no frame is drawn around it.
            Color imageColor = Color.Magenta;
            using (var source = new Bitmap(100, 100))
            {
                using (var g = Graphics.FromImage(source)) g.Clear(imageColor);
                viewer.LoadFromImage(source);
            }
            Assert.NotNull(viewer.Image);
            viewer.AutoFit();
            Application.DoEvents();
            using var imageBitmap = new Bitmap(viewer.Width, viewer.Height);
            viewer.DrawToBitmap(imageBitmap, new Rectangle(0, 0, viewer.Width, viewer.Height));
            Assert.Equal(imageColor.ToArgb(), imageBitmap.GetPixel(viewer.Width / 2, viewer.Height / 2).ToArgb());
            Assert.Equal(canvas, imageBitmap.GetPixel(2, 2));
            Assert.Equal(canvas, imageBitmap.GetPixel(viewer.Width - 3, viewer.Height - 3));

            float zoomBefore = (float)StaTest.GetField(viewer, "_zoom")!;
            viewer.SetZoom(zoomBefore * 1.5f, new PointF(viewer.Width / 2f, viewer.Height / 2f));
            Assert.True((float)StaTest.GetField(viewer, "_zoom")! > zoomBefore);
            var wheel = new HandledMouseEventArgs(MouseButtons.None, 0, 100, 100, 120);
            StaTest.Invoke(viewer, "OnMouseWheel", wheel);
            Assert.True(wheel.Handled);

            bool overlayRaised = false;
            viewer.OverlayPaint += (_, _) => overlayRaised = true;
            using var overlayBitmap = new Bitmap(viewer.Width, viewer.Height);
            viewer.DrawToBitmap(overlayBitmap, new Rectangle(0, 0, viewer.Width, viewer.Height));
            Assert.True(overlayRaised);

            // Empty image after Clear still paints a clean flat surface.
            viewer.Clear();
            using var clearedBitmap = new Bitmap(viewer.Width, viewer.Height);
            viewer.DrawToBitmap(clearedBitmap, new Rectangle(0, 0, viewer.Width, viewer.Height));
            Assert.Equal(canvas, clearedBitmap.GetPixel(viewer.Width / 2, viewer.Height / 2));

            viewer.ControlStyle = ViewerStyle.DashboardPremium;
            Assert.NotEqual(ViewerStyle.Plain, viewer.ControlStyle);
        });
    }

    [Fact]
    public void ImageViewer_FollowsGlobalThemeManagerUnlessLocalThemeIsExplicit()
    {
        StaTest.Run(() =>
        {
            var previous = Podargus.UI.WinForms.Theming.ThemeManager.Instance.CurrentMode;
            try
            {
                Podargus.UI.WinForms.Theming.ThemeManager.Instance.CurrentMode = Podargus.UI.WinForms.Theming.ThemeMode.Dark;
                using var viewer = new AdvancedImageViewer { Size = new Size(160, 120), ControlStyle = ViewerStyle.Plain };
                using var host = new Form { StartPosition = FormStartPosition.Manual, Location = new Point(30, 30), Size = new Size(240, 200) };
                host.Controls.Add(viewer);
                host.Show();
                Application.DoEvents();

                Assert.Equal(Color.FromArgb(0x12, 0x12, 0x12).ToArgb(), viewer.GetPalette().Canvas.ToArgb());

                Podargus.UI.WinForms.Theming.ThemeManager.Instance.CurrentMode = Podargus.UI.WinForms.Theming.ThemeMode.Light;
                StaTest.Pump(30);
                Assert.Equal(Color.White.ToArgb(), viewer.GetPalette().Canvas.ToArgb());

                using var explicitViewer = new AdvancedImageViewer
                {
                    Size = new Size(160, 120),
                    ControlStyle = ViewerStyle.Plain,
                    ThemeMode = ViewerThemeMode.Dark
                };
                host.Controls.Add(explicitViewer);
                Podargus.UI.WinForms.Theming.ThemeManager.Instance.CurrentMode = Podargus.UI.WinForms.Theming.ThemeMode.Dark;
                StaTest.Pump(30);
                Assert.Equal(Color.FromArgb(0x12, 0x12, 0x12).ToArgb(), explicitViewer.GetPalette().Canvas.ToArgb());

                Podargus.UI.WinForms.Theming.ThemeManager.Instance.CurrentMode = Podargus.UI.WinForms.Theming.ThemeMode.Light;
                StaTest.Pump(30);
                Assert.Equal(Color.FromArgb(0x12, 0x12, 0x12).ToArgb(), explicitViewer.GetPalette().Canvas.ToArgb());
            }
            finally
            {
                Podargus.UI.WinForms.Theming.ThemeManager.Instance.CurrentMode = previous;
            }
        });
    }

    [Fact]
    public void ImageViewer_PlainStyle_LightThemeUsesOpaqueBlankBackground()
    {
        StaTest.Run(() =>
        {
            using var viewer = new AdvancedImageViewer
            {
                Size = new Size(160, 120),
                ControlStyle = ViewerStyle.Plain,
                ThemeMode = ViewerThemeMode.Light
            };
            using var host = new Form { StartPosition = FormStartPosition.Manual, Location = new Point(30, 30), Size = new Size(240, 200) };
            host.Controls.Add(viewer);
            host.Show();
            Application.DoEvents();

            Color canvas = viewer.GetPalette().Canvas;
            Assert.Equal(255, canvas.A);
            using var bitmap = new Bitmap(viewer.Width, viewer.Height);
            viewer.DrawToBitmap(bitmap, new Rectangle(0, 0, viewer.Width, viewer.Height));
            Assert.Equal(canvas, bitmap.GetPixel(viewer.Width / 2, viewer.Height / 2));
            Assert.Equal(canvas, bitmap.GetPixel(3, 3));
        });
    }
}
