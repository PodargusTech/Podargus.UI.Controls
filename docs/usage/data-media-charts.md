# Data, Media & Charts

[← Usage examples index](README.md) · [Suite README](../../src/Podargus.UI.WinForms/README.md)

Controls: `ModernDataGridView`, `AdvancedImageViewer`, `ModernImageCarousel`,
`ModernGauge`, `ModernSpeedometer`, `ModernSparkline`, `ModernChart`.

---

## ModernDataGridView

Virtualized data grid (1M+ rows) with pagination, sparklines, data bars, and export.

```csharp
using System;
using System.Data;
using System.Windows.Forms;
using Podargus.UI.WinForms.DataGridView;
using Podargus.UI.WinForms.DataGridView.Enums;

var grid = new ModernDataGridView { Dock = DockStyle.Fill };

var table = new DataTable();
table.Columns.Add("Customer", typeof(string));
table.Columns.Add("Status", typeof(string));
table.Columns.Add("Amount", typeof(decimal));
for (int i = 0; i < 5000; i++)
{
    table.Rows.Add($"Customer {i}", i % 3 == 0 ? "Active" : "Pending", i * 12.5m);
}

grid.DataSource = table;
grid.AllowPagination = true;
grid.DataBindingComplete += (_, _) =>
    Console.WriteLine($"Bound rows: {grid.GetTotalRowCount()}");

this.Controls.Add(grid);
```

Export:

```csharp
using System.Windows.Forms;
using Podargus.UI.WinForms.DataGridView;
using Podargus.UI.WinForms.DataGridView.Enums;

var grid = new ModernDataGridView { Dock = DockStyle.Fill }; // as above

grid.ExportData("report.csv", DataFormat.CSV);   // DataFormat: CSV | JSON | XML | PDF
grid.ShowExportDialog(DataFormat.PDF);            // interactive export dialog
```

Virtual mode (for 1M+ row sources that generate items on demand): subscribe to
`RetrieveVirtualItemRequested` and provide rows per index — see the demo app's
Data Grid tab for a full wiring example. Row-details customization uses
`RowDetailsHeightRequested` / `RowDetailsDrawing`.

> ⚠️ The legacy `Func`-based events `RetrieveVirtualItem`, `GetRowDetailsHeight`, and
> `DrawRowDetails` are `[Obsolete]` shims — use the `...Requested`/`...Drawing`
> `EventHandler<TEventArgs>` events above.

**Key properties**: `DataSource`, `AllowPagination`, plus native grid members.
**Methods**: `ExportData(path, format)`, `ShowExportDialog(preset)`, `GetTotalRowCount()`.
**Events**: `DataBindingComplete`, `RetrieveVirtualItemRequested`,
`RowDetailsHeightRequested`, `RowDetailsDrawing`.

---

## AdvancedImageViewer

4K/8K-capable image canvas with mouse pan, scroll zoom, and HUD telemetry.

```csharp
using System.Windows.Forms;
using Podargus.UI.WinForms.ImageViewer;

var viewer = new AdvancedImageViewer
{
    Dock = DockStyle.Fill,
    ThemeMode = ThemeMode.Dark,                  // ImageViewer.ThemeMode: Light | Dark
    ControlStyle = ViewerStyle.DashboardPremium, // Plain, DashboardPremium, FluentGlass, ...
    ShowHud = true,
    EnhanceImage = true,
    MinZoom = 0.1f,
    MaxZoom = 8f
};

viewer.LoadFromFile(@"C:\photos\landscape.jpg");
// Async variant: await viewer.LoadFromFileAsync(path);
// Also: LoadFromStream(stream), LoadFromBytes(bytes), LoadFromImage(image)

this.Controls.Add(viewer);
```

Programmatic zoom/pan and overlays:

```csharp
using System.Drawing;
using System.Windows.Forms;
using Podargus.UI.WinForms.ImageViewer;

var viewer = new AdvancedImageViewer { Dock = DockStyle.Fill }; // as above

viewer.Zoom = 2f;
viewer.PanOffset = new PointF(0, 0);
viewer.OverlayPaint += (_, e) =>
{
    // e.Graphics: draw custom overlays on top of the image
};
```

**Key properties**: `Image` (`Bitmap?`), `Zoom`, `MinZoom`, `MaxZoom`, `PanOffset`,
`ThemeMode`, `ControlStyle` (`ViewerStyle`), `ShowHud`, `ShowScanlines`, `ShowCrosshair`,
`EnhanceImage`, `Interpolation`.
**Methods**: `LoadFromFile`, `LoadFromFileAsync`, `LoadFromStream`, `LoadFromBytes`,
`LoadFromImage`.
**Events**: `OverlayPaint`, `OnCustomPaint`, `ImageLost`.

---

## ModernImageCarousel

Image carousel with prev/next buttons, dot indicators, and wrapping navigation.

```csharp
using System;
using System.Drawing;
using Podargus.UI.WinForms.ImageCarousel;

var carousel = new ModernImageCarousel
{
    Location = new Point(24, 24),
    Size = new Size(420, 240)
};

// Replace with your own images (the carousel does not own/dispose them)
carousel.AddImage(new Bitmap(320, 180));
carousel.AddImage(new Bitmap(320, 180));
carousel.AddImage(new Bitmap(320, 180));

carousel.SelectedIndexChanged += (_, _) =>
    Console.WriteLine($"Slide {carousel.SelectedIndex + 1}/{carousel.Images.Count}");

this.Controls.Add(carousel);
```

Programmatic navigation:

```csharp
using System.Drawing;
using Podargus.UI.WinForms.ImageCarousel;

var carousel = new ModernImageCarousel { Size = new Size(420, 240) }; // as above
carousel.AddImage(new Bitmap(320, 180));

carousel.Next();        // wraps to first at the end
carousel.Previous();    // wraps to last at the start
carousel.SelectedIndex = 0;
// carousel.ClearImages();
```

**Key properties**: `Images`, `SelectedIndex`, `SelectedImage`, `ThemeMode`, `DesignStyle`.
**Methods**: `AddImage(image)`, `Next()`, `Previous()`, `ClearImages()`.
**Events**: `SelectedIndexChanged`.
**Keyboard**: ←/↑ previous, →/↓ next (wrapping), Home/End jump.

---

## ModernGauge

Circular gauge with configurable range, angles, and unit label.

```csharp
using System.Drawing;
using Podargus.UI.WinForms.Charts;
using Podargus.UI.WinForms.Core.Theming;

var cpu = new ModernGauge
{
    Location = new Point(24, 24),
    Size = new Size(150, 150),
    Minimum = 0,
    Maximum = 100,
    Value = 72,
    Unit = "%",
    ThemeMode = ThemeMode.Light
};
this.Controls.Add(cpu);
```

**Key properties**: `Minimum`, `Maximum`, `Value` (clamped), `Unit`, `Style`
(`GaugeStyle`: Arc, Linear), `StartAngle` (default 135°), `SweepAngle` (default 270°),
`Thickness`, `ThemeMode`, `DesignStyle`.

---

## ModernSpeedometer

Speedometer-style gauge with an animated needle and tick marks.

```csharp
using System.Drawing;
using Podargus.UI.WinForms.Charts;

var speed = new ModernSpeedometer
{
    Location = new Point(200, 24),
    Size = new Size(200, 140),
    Minimum = 0,
    Maximum = 180,
    Value = 96,          // needle animates smoothly to the new value
    Unit = "km/h",
    TickCount = 9
};
this.Controls.Add(speed);
```

**Key properties**: `Minimum`, `Maximum`, `Value`, `Unit`, `TickCount` (major ticks),
`StartAngle`, `SweepAngle`, `ThemeMode`, `DesignStyle`.

---

## ModernSparkline

Compact inline line/bar chart for trends.

```csharp
using System.Drawing;
using Podargus.UI.WinForms.Charts;

var spark = new ModernSparkline
{
    Location = new Point(24, 200),
    Size = new Size(160, 44),
    ShowArea = true
};
foreach (double point in new[] { 4, 9, 6, 12, 8, 15, 11, 18, 14, 21 })
{
    spark.AddPoint(point);
}

// Bulk alternative:
// spark.SetData(new[] { 1.0, 4.0, 3.0, 7.0 });
// spark.Style = SparklineStyle.Bar;
// spark.LineColor = Color.FromArgb(16, 185, 129);

this.Controls.Add(spark);
```

**Key properties**: `Data` (read-only list), `Style` (`SparklineStyle`: Line, Bar),
`ShowArea`, `LineColor`, `AreaColor` (null = theme tokens), `ThemeMode`, `DesignStyle`.
**Methods**: `AddPoint(value)`, `SetData(values)`, `Clear()`.

---

## ModernChart

Multi-series line/bar chart with grid, title, and automatic series colors.

```csharp
using System.Drawing;
using Podargus.UI.WinForms.Charts;

var chart = new ModernChart
{
    Location = new Point(24, 260),
    Size = new Size(420, 220),
    Title = "Weekly revenue",
    ChartType = ChartType.Line,   // Line | Bar
    ShowGrid = true,
    ShowLegend = true
};

var revenue = chart.AddSeries("Revenue");
foreach (double point in new[] { 12, 19, 15, 27, 22, 30, 26 })
{
    revenue.AddPoint(point, $"Week {revenue.Points.Count + 1}");
}

var costs = chart.AddSeries("Costs");
costs.Color = Color.FromArgb(239, 68, 68);   // null = automatic palette color
foreach (double point in new[] { 8, 11, 9, 14, 12, 16, 13 })
{
    costs.AddPoint(point);
}

this.Controls.Add(chart);
```

**Key properties**: `Series`, `ChartType`, `Title`, `ShowGrid`, `ShowLegend`,
`ThemeMode`, `DesignStyle`.
**Methods**: `AddSeries(name)` → `ChartSeries`, `ClearSeries()`.
`ChartSeries`: `Name`, `Points` (`ChartPoint` with `Value`/`Label`), `Color`,
`AddPoint(value)`, `AddPoint(value, label)`, `Clear()`.
