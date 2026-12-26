---
title: Podargus UI Controls Documentation
description: Complete documentation for Podargus UI WinForms component suite
ms.topic: overview
ms.prod: podargus-ui
ms.technology: winforms
---

# Podargus UI Controls

**The ultimate zero-dependency, hardware-accelerated UI framework for Windows Forms.**

[![NuGet Version](https://img.shields.io/nuget/v/Podargus.UI.WinForms?style=for-the-badge)](https://www.nuget.org/packages/Podargus.UI.WinForms/)
[![NuGet Downloads](https://img.shields.io/nuget/dt/Podargus.UI.WinForms?style=for-the-badge)](https://www.nuget.org/packages/Podargus.UI.WinForms/)
[![License: MIT](https://img.shields.io/badge/License-MIT-blue.svg?style=for-the-badge)](https://opensource.org/licenses/MIT)
[![.NET Target](https://img.shields.io/badge/.NET-6.0%2B-512BD4.svg?style=for-the-badge)](https://dotnet.microsoft.com/)
[![.NET Framework Target](https://img.shields.io/badge/.NET_Framework-4.7.2%2B-0078D7.svg?style=for-the-badge)](https://dotnet.microsoft.com/en-us/download/dotnet-framework)

---

## Overview

Building modern, dark-mode desktop applications in standard Windows Forms is notoriously difficult. Developers are forced to either tolerate flickering, 20-year-old 3D gray controls, or purchase bloated, 50MB commercial UI frameworks that cost thousands of dollars per license.

`Podargus.UI.WinForms` is a single, unified assembly that completely overhauls the WinForms rendering engine using pure native GDI+. It provides an ecosystem of heavily optimized, anti-aliased controls that support 60 FPS animations, global dark mode, and a unified design matrix—all with **zero external dependencies**.

---

## The 11-Component Ecosystem

By installing this single flagship package, you get instant access to our complete UI library:

| Component | Description |
|-----------|-------------|
| **ModernDataGridView** | 1M+ Row Virtualization, Pagination, Sparklines, DataBars, PDF/CSV Export |
| **ModernTabControl** | Animated Sidebar routing and floating pill navigation |
| **ModernTextBox** | Glowing focus rings, integrated search icons, password reveals |
| **ModernButton** | Hardware-accelerated rounded action buttons with tactile hover physics |
| **ModernToggle** | 60 FPS animated sliding switch replacing the legacy CheckBox |
| **ModernTrackBar** | Ultra-smooth gradient slider with floating value tooltips |
| **ModernDialogs** | Alpha-blended layered message boxes and non-blocking stacking toast notifications |
| **ModernProgressRing** | Dual-mode circular progress bar and infinite loading spinner |
| **AdvancedImageViewer** | 4K/8K hardware-accelerated image canvas with mouse pan & zoom |
| **ModernComboBox** | Owner-drawn dropdown with search filtering, keyboard navigation, animations |
| **ModernExpander** | 60 FPS animated collapsible panel with rotating chevron and child hosting |

---

## Installation

### Package Manager Console
```powershell
Install-Package Podargus.UI.WinForms
```

### .NET CLI
```bash
dotnet add package Podargus.UI.WinForms
```

### Roslyn Analyzers (Optional - Recommended)
Catch common misuses at compile time:
```bash
dotnet add package Podargus.UI.Analyzers
```

---

## Quick Start

Simply drag and drop the controls from the Visual Studio Toolbox, or initialize them instantly in code. The controls natively inherit standard WinForms behaviors (like `DataSource`, `DialogResult`, and `Checked`), meaning your existing C# logic works flawlessly without rewrites.

```csharp
using Podargus.UI.WinForms.Button;
using Podargus.UI.WinForms.Button.Enums;

// Create a globally themed Primary Action Button
var btnDeploy = new ModernButton
{
    Text = "Deploy System",
    Theme = ThemeMode.Dark,
    ColorStyle = ButtonDesignStyle.DashboardPremium,
    IsPrimary = true,
    Size = new Size(160, 42)
};

this.Controls.Add(btnDeploy);
```

---

## The Unified Design Matrix

Podargus features a globally unified design system. Set it once, and your entire application adapts automatically.

### 2 Theme Modes
Seamlessly adapt to user OS preferences:
* **`Dark`** — Deep obsidian and matte charcoal aesthetics.
* **`Light`** — Clean platinum and soft daylight panels.

### 5 Design Styles
Apply cohesive branding across every control in your application:
* **`DashboardPremium`** — Executive corporate slate with blue/cyan highlights (Default).
* **`FluentGlass`** — Windows 11 frosted glass with electric cyan hover states.
* **`MaterialFlat`** — Modern material flat geometry with deep purple/indigo accents.
* **`SoftNeumorphic`** — Organic, embossed shadows with warm coral accents.
* **`Cyberpunk`** — High-voltage industrial stealth black with neon emerald focus glows.
* **`Custom`** — Unlocked enterprise mode for exact corporate hex color overrides.

### Global Theme Switching
Instead of setting Theme on each control individually, use ThemeManager for centralized theme management:

```csharp
using Podargus.UI.WinForms.Theming;

// Set global theme - all registered controls update automatically
ThemeManager.Instance.CurrentMode = ThemeMode.Dark;

// Or enable high contrast mode for accessibility
ThemeManager.Instance.HighContrastMode = HighContrastMode.WhiteOnBlack;
```

---

## Specifications

| Technical Metric | Underlying Architecture Profile |
| :--- | :--- |
| **Package Identity** | `Podargus.UI.WinForms` |
| **Framework Category** | Hardware-Accelerated UI Component Suite |
| **Language Target** | C# (Optimized for .NET Framework 4.7.2+ & .NET 6.0/8.0+) |
| **Rendering Engine** | Anti-Aliased Surface Vector Paint Mapping (GDI+) |
| **Target Platforms** | Microsoft Windows Desktop Environment (WinForms) |
| **Dependencies** | None (`System.Windows.Forms` & `System.Design` Only) |
| **Analyzer Package** | `Podargus.UI.Analyzers` (5 rules) |

---

## Documentation Contents

| Section | Description |
|---------|-------------|
| [Getting Started](getting-started.md) | Installation, first control, basic theming |
| [Controls Reference](controls/) | Detailed API for all 10+ controls |
| [Theming Guide](theming.md) | ThemeManager, custom palettes, high contrast |
| [Analyzers Reference](analyzers.md) | POD001-POD005 rule documentation |
| [Migration Guide](migration.md) | Migrating from standard WinForms controls |
| [Performance](performance.md) | Virtualization, rendering optimization tips |
| [Accessibility](accessibility.md) | High contrast, keyboard navigation, screen readers |

---

## Support & Community

- **GitHub Repository**: [github.com/COxRIPMIZO/Podargus.UI.Controls](https://github.com/COxRIPMIZO/Podargus.UI.Controls)
- **Issues & Bug Reports**: [GitHub Issues](https://github.com/COxRIPMIZO/Podargus.UI.Controls/issues)
- **Discussions**: [GitHub Discussions](https://github.com/COxRIPMIZO/Podargus.UI.Controls/discussions)
- **NuGet Package**: [Podargus.UI.WinForms](https://www.nuget.org/packages/Podargus.UI.WinForms/)

---

## License

Distributed under the **MIT License**. See the repository `LICENSE` file for details.

---

### Podargus
**Build Incredible.**  
*High-performance developer tooling, modern component architectures, and zero-dependency software.*