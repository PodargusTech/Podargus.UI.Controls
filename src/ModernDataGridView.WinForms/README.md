# ModernDataGridView.WinForms

[![NuGet Version](https://img.shields.io/nuget/v/ModernDataGridView.WinForms?style=for-the-badge)](https://www.nuget.org/packages/ModernDataGridView.WinForms/)
[![NuGet Downloads](https://img.shields.io/nuget/dt/ModernDataGridView.WinForms?style=for-the-badge)](https://www.nuget.org/packages/ModernDataGridView.WinForms/)
[![License: MIT](https://img.shields.io/badge/License-MIT-blue.svg?style=for-the-badge)](https://opensource.org/licenses/MIT)
[![.NET Target](https://img.shields.io/badge/.NET-6.0%2B-512BD4.svg?style=for-the-badge)](https://dotnet.microsoft.com/)
[![.NET Framework Target](https://img.shields.io/badge/.NET_Framework-4.7.2%2B-0078D7.svg?style=for-the-badge)](https://dotnet.microsoft.com/en-us/download/dotnet-framework)

**Stop fighting the legacy DataGridView. Upgrade to a blazing-fast, hardware-accelerated data table with built-in Pagination, Sparklines, Conditional Formatting, and PDF/CSV Export.**

![ModernDataGridView Demo](https://raw.githubusercontent.com/COxRIPMIZO/GRIT.UI.Controls.Assets/main/WinForms/ModernDataGridView.WinForm/ModernDataGridViewDemo.gif)

---

## 🛑 The Problem with the Standard DataGridView
The default WinForms `DataGridView` was built 20 years ago. It flickers constantly, crashes with large datasets, looks terrible on modern OS themes, and requires massive commercial libraries (like DevExpress or Telerik) just to add basic features like Pagination or Data Export.

## 🟢 The GRIT Solution
`ModernDataGridView.WinForms` is a complete, **zero-dependency** rewrite of the data table. Engineered from the ground up using pure GDI+ vector graphics, it delivers an enterprise-grade presentation layer that is incredibly fast, visually stunning, and highly functional out of the box.

---

## 🔥 Elite Features (Why you need this)

### 📊 In-Cell Analytics (Zero Code Custom Painting)
Transform boring numbers into visual insights instantly. Turn any column into a smooth **DataBar** or a vector-based **Sparkline** line graph just by setting the column type. No complex `CellPainting` events required.

### ⚡ Built-in Pagination & Kinetic Scrolling
Handle hundreds of thousands of rows without freezing the UI. Enable **Pagination** with a single property (`AllowPagination = true`), or use the smartphone-style smooth **Kinetic Scroll** physics for infinite scrolling. Includes full **Virtual Mode** data-caching.

### 🎨 Rule-Based Conditional Formatting
Highlight critical data dynamically. Apply background and foreground color rules (e.g., `If Status == "Offline" -> Make Row Red`) using simple string operators.

### 📄 Built-In Data Export Engine (No 3rd Party Libs)
Stop importing massive libraries like `iTextSharp` or `CsvHelper`. `ModernDataGridView` has a built-in context menu and API to instantly export your filtered data to **CSV, JSON, XML, and PDF**.

### 📂 Master-Detail Row Expansion
Need to show more data? Users can right-click any row to **Expand Details**, revealing a custom sub-panel beneath the row where you can draw advanced metrics, secondary grids, or charts.

### 🔍 Live Search, Sorting & Context Menus
Includes a built-in right-click context menu with deep functionality: **Copy/Paste integration, One-click Sorting, Hide Columns, Filter-by-Selection**, and **Clear Filters**.

### 🎭 Theme Engine (Dark Mode Native)
Forget trying to style the gray legacy grid. Switch between `Dark` and `Light` mode instantly, and choose from 5 premium design styles: `DashboardPremium`, `FluentGlass`, `MaterialFlat`, `SoftNeumorphic`, and `CyberpunkIndustrial`.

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

## ⚡ Quick Start

### 1. Basic Data Binding & Pagination
Bind to any `IEnumerable`, `List<T>`, or `DataTable`. It uses heavily optimized reflection (compatible with .NET 6/8 AOT Trimming).

```csharp
using GRIT.UI.Controls.WinForms.DataGrid;

var grid = new ModernDataGridView
{
    Dock = DockStyle.Fill,
    Theme = ThemeMode.Dark,
    Style = DataGridStyle.DashboardPremium,
    AllowPagination = true,
    PageSize = 50
};

grid.DataSource = myDatabaseResults; 
this.Controls.Add(grid);
```

### 2. Enable Sparklines & DataBars
Turn standard numeric columns into beautiful in-cell graphics:

```csharp
using GRIT.UI.Controls.WinForms.DataGrid.Enums;

// Convert a numeric column into a smooth DataBar
var cpuCol = grid.Columns.FirstOrDefault(c => c.Name == "CpuLoad");
cpuCol.ColType = ColumnType.DataBar;
cpuCol.MinValue = 0;
cpuCol.MaxValue = 100;

// Convert a comma-separated string column ("10,45,20,90") into a vector Sparkline
var pingCol = grid.Columns.FirstOrDefault(c => c.Name == "PingHistory");
pingCol.ColType = ColumnType.Sparkline;
```

### 3. Add Conditional Formatting
Highlight critical rows automatically:

```csharp
using GRIT.UI.Controls.WinForms.DataGrid.Models;
using System.Drawing;

grid.FormatRules.Add(new FormatRule
{
    ColumnName = "Status",
    Operator = "==",
    Value = "Offline",
    BackColor = Color.FromArgb(230, 57, 70), // Crimson Red
    ForeColor = Color.White
});
```

### 4. Export Data to PDF / CSV
Exporting data is built directly into the control:

```csharp
// Opens a Save File dialog to let the user export the current view
grid.ShowExportDialog(DataFormat.PDF);

// Or export programmatically in the background
grid.ExportData("C:\\reports\\data.csv", DataFormat.CSV);
```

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

### Developed under the GRIT Ecosystem
**Growth • Resilience • Intensity • Tenacity**  
*Building zero-dependency, ultra-performance developer workflows and premium component layouts.*