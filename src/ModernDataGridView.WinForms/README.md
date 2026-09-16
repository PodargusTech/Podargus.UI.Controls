# ModernDataGridView.WinForms

[![NuGet Version](https://img.shields.io/nuget/v/ModernDataGridView.WinForms?style=for-the-badge)](https://www.nuget.org/packages/ModernDataGridView.WinForms/)
[![NuGet Downloads](https://img.shields.io/nuget/dt/ModernDataGridView.WinForms?style=for-the-badge)](https://www.nuget.org/packages/ModernDataGridView.WinForms/)
[![License: MIT](https://img.shields.io/badge/License-MIT-blue.svg?style=for-the-badge)](https://opensource.org/licenses/MIT)
[![.NET Target](https://img.shields.io/badge/.NET-6.0%2B-512BD4.svg?style=for-the-badge)](https://dotnet.microsoft.com/)
[![.NET Framework Target](https://img.shields.io/badge/.NET_Framework-4.7.2%2B-0078D7.svg?style=for-the-badge)](https://dotnet.microsoft.com/en-us/download/dotnet-framework)

**A high-performance, hardware-accelerated DataGrid replacement for Windows Forms with built-in Pagination, Sparklines, DataBars, and Conditional Formatting.**

![ModernDataGridView Demo](https://raw.githubusercontent.com/COxRIPMIZO/GRIT.UI.Controls.Assets/main/WinForms/ModernDataGridView.WinForm/ModernDataGridViewDemo.gif)

---

## Overview

`ModernDataGridView.WinForms` completely replaces the legacy, slow `System.Windows.Forms.DataGridView`. 

Engineered from the ground up using pure GDI+ vector graphics, it delivers a blazing-fast, modern data presentation layer for C# desktop applications. It features smooth kinetic scrolling, native dark mode support, rule-based conditional formatting, in-cell analytics, and seamless data binding via Reflection.

Built for:
* .NET Framework 4.7.2+
* .NET 6.0 Windows
* .NET 8.0+ Windows

---

## 🚀 Key Features

* **📊 In-Cell Analytics (DataBars & Sparklines):** Render dynamic progress bars and vector line graphs directly inside data cells without complex custom painting events.
* **⚡ Pagination & Kinetic Scrolling:** Handle thousands of rows effortlessly with a built-in paging engine and smartphone-style smooth kinetic scroll physics.
* **🎨 Conditional Formatting:** Automatically highlight rows and cells based on data values (e.g., highlight "Offline" servers in red).
* **📄 Zero-Dependency Data Export:** Built-in context menus allow users to instantly export grid data to **CSV, JSON, XML, and PDF**.
* **🔍 Live Search & Column Filtering:** Real-time data filtering, column grouping, and instantaneous multi-column sorting.
* **📂 Master-Detail Row Expansion:** Expand individual rows to reveal custom sub-panels and detail views.
* **🎭 2 Theme Modes & 5 Core Styles:** Full support for the GRIT Design Matrix (`Dark`/`Light` × `DashboardPremium`, `FluentGlass`, `MaterialFlat`, `SoftNeumorphic`, `Cyberpunk`).
* **📦 Zero External Dependencies:** Built natively using standard `.NET` and `System.Drawing` assemblies. No bulky third-party enterprise wrappers.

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

### 1. Basic Data Binding
The grid automatically reflects properties from any `IEnumerable`, `List<T>`, or `DataTable`.

```csharp
using GRIT.UI.Controls.WinForms.DataGrid;
using GRIT.UI.Controls.WinForms.DataGrid.Enums;

var grid = new ModernDataGridView
{
    Dock = DockStyle.Fill,
    Theme = ThemeMode.Dark,
    Style = DataGridStyle.DashboardPremium,
    AllowPagination = true,
    PageSize = 50
};

// Bind directly to a list of objects
grid.DataSource = myServerDataList; 

this.Controls.Add(grid);
```

### 2. Adding Sparklines & DataBars
Turn standard numeric columns into beautiful in-cell graphics:

```csharp
// Convert a standard column into a smooth DataBar
var cpuCol = grid.Columns.FirstOrDefault(c => c.Name == "CpuLoad");
cpuCol.ColType = ColumnType.DataBar;
cpuCol.MinValue = 0;
cpuCol.MaxValue = 100;

// Convert a comma-separated string column ("10,45,20,90") into a vector Sparkline graph
var pingCol = grid.Columns.FirstOrDefault(c => c.Name == "PingHistory");
pingCol.ColType = ColumnType.Sparkline;
```

### 3. Conditional Formatting
Highlight rows dynamically without writing complex `CellFormatting` event handlers:

```csharp
using GRIT.UI.Controls.WinForms.DataGrid.Models;
using System.Drawing;

// If the "Status" column equals "Offline", make the whole row Red
grid.FormatRules.Add(new FormatRule
{
    ColumnName = "Status",
    Operator = "==",
    Value = "Offline",
    BackColor = Color.FromArgb(230, 57, 70), // Crimson Red
    ForeColor = Color.White
});

grid.Invalidate();
```

---

## ⚙️ Specifications

| Technical Metric | Underlying Architecture Profile |
| :--- | :--- |
| **Package Identity** | `ModernDataGridView.WinForms` |
| **Component Type** | Hardware-Accelerated Custom DataGrid Control |
| **Language Target** | C# (Optimized for .NET Framework 4.7.2+ & .NET 6.0+) |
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