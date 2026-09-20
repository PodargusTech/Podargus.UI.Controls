# ModernDataGridView.WinForms

[![NuGet Version](https://img.shields.io/nuget/v/ModernDataGridView.WinForms?style=for-the-badge)](https://www.nuget.org/packages/ModernDataGridView.WinForms/)
[![NuGet Downloads](https://img.shields.io/nuget/dt/ModernDataGridView.WinForms?style=for-the-badge)](https://www.nuget.org/packages/ModernDataGridView.WinForms/)
[![License: MIT](https://img.shields.io/badge/License-MIT-blue.svg?style=for-the-badge)](https://opensource.org/licenses/MIT)
[![.NET Target](https://img.shields.io/badge/.NET-6.0%2B-512BD4.svg?style=for-the-badge)](https://dotnet.microsoft.com/)
[![.NET Framework Target](https://img.shields.io/badge/.NET_Framework-4.7.2%2B-0078D7.svg?style=for-the-badge)](https://dotnet.microsoft.com/en-us/download/dotnet-framework)

**Stop fighting the legacy DataGridView. Upgrade to a blazing-fast, hardware-accelerated data table with built-in Pagination, Sparklines, Conditional Formatting, and PDF/CSV Export.**

## ModernDataGridView Demo (Theme And Style)
![ModernDataGridView Demo](https://raw.githubusercontent.com/COxRIPMIZO/Podargus.UI.Controls.Assets/main/WinForms/ModernDataGridView.WinForms/ThemeAndStyle.gif)

## ModernDataGridView Demo (Pagination Features)
![ModernDataGridView Demo](https://raw.githubusercontent.com/COxRIPMIZO/Podargus.UI.Controls.Assets/main/WinForms/ModernDataGridView.WinForms/PaginationDemoFeatures.gif)

## ModernDataGridView Demo (Pagination And Search)
![ModernDataGridView Demo](https://raw.githubusercontent.com/COxRIPMIZO/Podargus.UI.Controls.Assets/main/WinForms/ModernDataGridView.WinForms/PaginationAndSearch.gif)

---

## 🛑 The Problem with the Standard DataGridView
The default WinForms `DataGridView` was built over 20 years ago. It flickers constantly, freezes the UI with large datasets, looks terrible on modern OS themes, and requires massive commercial libraries just to add basic features like Pagination, Footer Summaries, or Data Export.

## 🟢 The Podargus Solution
`ModernDataGridView.WinForms` is a complete, **zero-dependency** rewrite of the data table. Engineered from the ground up using pure GDI+ vector graphics, it delivers an enterprise-grade presentation layer that is incredibly fast, visually stunning, and highly functional out of the box.

---

## 📦 Installation

### Package Manager Console
```powershell
Install-Package ModernDataGridView.WinForms
```

### .NET CLI
```bash
dotnet add package ModernDataGridView.WinForms
```

---

## 📖 Comprehensive Feature Guide & API

### 1. Async Data Binding & Pagination
Bind to any `IEnumerable`, `List<T>`, or `DataTable`. It uses heavily optimized, thread-safe reflection (compatible with .NET 6/8 AOT Trimming) to load 100,000+ rows asynchronously without freezing your UI.

```csharp
using Podargus.UI.Controls.WinForms.DataGrid;
using Podargus.UI.Controls.WinForms.DataGrid.Enums;

var grid = new ModernDataGridView
{
    Dock = DockStyle.Fill,
    Theme = ThemeMode.Dark,
    Style = DataGridStyle.DashboardPremium,
    AllowPagination = true,
    PageSize = 50
};

// Bind directly to a list of objects; background threads handle the rest!
grid.DataSource = myServerDataList; 
this.Controls.Add(grid);
```

### 2. In-Cell Analytics (Sparklines & DataBars)
Turn standard numeric columns into beautiful in-cell graphics without writing custom `CellPainting` events.

```csharp
using Podargus.UI.Controls.WinForms.DataGrid.Enums;

// Convert a numeric column into a smooth DataBar
var cpuCol = grid.Columns.FirstOrDefault(c => c.Name == "CpuLoad");
cpuCol.ColType = ColumnType.DataBar;
cpuCol.MinValue = 0;
cpuCol.MaxValue = 100;

// Convert a comma-separated string column ("10,45,20,90") into a vector Sparkline graph
var pingCol = grid.Columns.FirstOrDefault(c => c.Name == "PingHistory");
pingCol.ColType = ColumnType.Sparkline;
```

### 3. Conditional Formatting
Highlight critical rows automatically based on cell values:

```csharp
using Podargus.UI.Controls.WinForms.DataGrid.Models;
using System.Drawing;

// If "Status" equals "Offline", make the whole row Crimson Red
grid.FormatRules.Add(new FormatRule
{
    ColumnName = "Status",
    Operator = "==",
    Value = "Offline",
    BackColor = Color.FromArgb(230, 57, 70), 
    ForeColor = Color.White
});
```

### 4. Automated Footer Summaries
Instantly calculate aggregates (Sum, Avg, Min, Max, Count) at the bottom of the grid.

```csharp
grid.Summaries.Add(new ColumnSummary { ColumnName = "CpuLoad", SummaryType = SummaryType.Avg });
grid.Summaries.Add(new ColumnSummary { ColumnName = "ServerID", SummaryType = SummaryType.Count });
```

### 5. Multi-Column Header Bands
Group related columns under a shared parent header (Band).

```csharp
grid.Bands.Add(new Band 
{ 
    Name = "Hardware Metrics", 
    Columns = new List<string> { "CpuLoad", "MemoryUsage" } 
});
```

### 6. Master-Detail Row Expansion
Allow users to right-click a row and select "Expand Details" to reveal a custom sub-panel for charts or extra data.

```csharp
// 1. Reserve 80 pixels of vertical space when a row is expanded
grid.GetRowDetailsHeight += (rowIndex) => 80;

// 2. Draw your custom UI inside that reserved space
grid.DrawRowDetails += (Graphics g, Rectangle rect, int rowIndex) =>
{
    var rowData = grid.GetRowData(rowIndex);
    g.FillRectangle(Brushes.DarkSlateGray, rect);
    g.DrawString($"Detailed analytics for {rowData[0]}", grid.Font, Brushes.White, rect.X + 10, rect.Y + 10);
};
```

### 7. Frozen Columns
Pin columns to the left side so they remain visible during horizontal scrolling.

```csharp
// Freeze the first column (e.g., Server ID)
grid.FrozenColumnCount = 1; 
```

### 8. Built-In Export Engine (PDF, CSV, JSON, XML)
Zero dependencies required. Users can right-click to export, or you can trigger it programmatically.

```csharp
// Opens a Save File dialog to let the user export the current view
grid.ShowExportDialog(DataFormat.PDF);

// Or export silently in the background
grid.ExportData("C:\\reports\\data.csv", DataFormat.CSV);
```

### 9. Native Clipboard, Context Menus & Keyboard Shortcuts
Your users expect standard spreadsheet controls. The grid natively handles:
* **Right-Click Menus:** Sort Ascending/Descending, Hide Columns, Expand Details, Export Data.
* **Shortcuts:** `Ctrl + C` (Copy), `Ctrl + V` (Paste), `Ctrl + Z` (Undo), `Ctrl + Y` (Redo).
* **Navigation:** Arrow Keys for fluid row scrolling.

---

## 🎨 Theme & Style Matrix

| Design Style | Aesthetic Concept | Key Visual Characteristics |
| :--- | :--- | :--- |
| **`DashboardPremium`** | Modern Executive Suite | Sleek rounded slate surfaces with subtle blue/cyan highlights (Default). |
| **`FluentGlass`** | Windows 11 Fluent | Translucent glass container with electric cyan accents and smooth hover states. |
| **`MaterialFlat`** | Elevated Material Flat | Sharp, minimalist grid lines with deep purple/indigo selection tokens. |
| **`SoftNeumorphic`** | Soft Embossed Surfaces | Organic, borderless data rows with warm coral/orange accent colors. |
| **`Cyberpunk`** | High-Voltage Industrial | Stealth black table with high-contrast glowing neon emerald and cyan focus rectangles. |

---

## ⚙️ Specifications

| Technical Metric | Underlying Architecture Profile |
| :--- | :--- |
| **Package Identity** | `ModernDataGridView.WinForms` |
| **Component Type** | Hardware-Accelerated Custom DataGrid Control |
| **Language Target** | C# (Optimized for .NET Framework 4.7.2+ & .NET 6.0/8.0+) |
| **Rendering Engine** | Anti-Aliased Surface Vector Paint Mapping (GDI+) |
| **Target Platforms** | Microsoft Windows Desktop Environment (WinForms) |
| **Dependencies** | None (`System.Windows.Forms` Base Assembly Only) |

---

## 📄 License

Distributed under the **MIT License**. See the repository `LICENSE` file for details.

---

## 📝 Release Notes

### v2.0.0
* **Rebrand:** Transitioned under Podargus (formerly GRIT).
* **Namespace:** Root namespace updated to `Podargus.UI.WinForms`.
* **Performance:** Performance and rendering pipeline stability enhancements.

---

### Developed under the Podargus
*Building zero-dependency, ultra-performance developer workflows and premium component layouts.*

> 📢 **Brand Notice:** This package has officially transitioned from **GRIT** to **Podargus**. All future updates, performance enhancements, and developer tooling are maintained under the official **Podargus**.