# Podargus UI Component Suite

[![NuGet Version](https://img.shields.io/nuget/v/Podargus.UI.WinForms?style=for-the-badge)](https://www.nuget.org/packages/Podargus.UI.WinForms/)
[![NuGet Downloads](https://img.shields.io/nuget/dt/Podargus.UI.WinForms?style=for-the-badge)](https://www.nuget.org/packages/Podargus.UI.WinForms/)
[![License: MIT](https://img.shields.io/badge/License-MIT-blue.svg?style=for-the-badge)](https://opensource.org/licenses/MIT)
[![.NET Target](https://img.shields.io/badge/.NET-6.0%2B-512BD4.svg?style=for-the-badge)](https://dotnet.microsoft.com/)
[![.NET Framework Target](https://img.shields.io/badge/.NET_Framework-4.7.2%2B-0078D7.svg?style=for-the-badge)](https://dotnet.microsoft.com/en-us/download/dotnet-framework)

**The ultimate zero-dependency, hardware-accelerated UI framework for Windows Forms.**

![Podargus UI Suite Showcase](https://raw.githubusercontent.com/COxRIPMIZO/GRIT.UI.Controls.Assets/main/WinForms/Podargus.UI.WinForms/SuiteShowcase.gif)

---

## 🛑 The Legacy WinForms Problem

Building modern, dark-mode desktop applications in standard Windows Forms is notoriously difficult. Developers are forced to either tolerate flickering, 20-year-old 3D gray controls, or purchase bloated, 50MB commercial UI frameworks that cost thousands of dollars per license.

## 🟢 The Podargus Solution

`Podargus.UI.WinForms` is a compatibility facade over five modular assemblies — **Core**, **Controls**, **Data**, **Media**, and **Charts** — that completely overhaul the WinForms rendering experience using pure native GDI+. You get 40+ optimized, anti-aliased controls with 60 FPS animations, global dark mode, a unified design matrix, and suite-wide keyboard accessibility — all with **zero external dependencies**.

---

## ✨ What's New in v2.0.0

- **Modular architecture** — the suite is split into `Podargus.UI.WinForms.Core`, `.Controls`, `.Data`, `.Media`, and `.Charts`. The flagship package remains a fully compatible facade: every type is forwarded, so existing source **and** compiled applications keep working unchanged.
- **30+ new token-driven controls** — selection & numeric inputs, surfaces & cards, calendars and date/time pickers, lists, trees, and pagination, sidebar/menu/breadcrumb navigation, drop-down buttons, banners, skeletons, and busy overlays, tooltips, popovers, and context menus, a color picker, a dual-thumb range slider, an image carousel, and a full charts module (gauges, speedometers, sparklines, charts).
- **Suite-wide keyboard accessibility** — every interactive control claims its navigation keys (arrows, Home/End, PageUp/PageDown, Enter/Space, Escape, F4) with visible focus indicators and automatic scroll-into-view.
- **XML documentation** shipped inside every package.
- **Deprecated v1 members** (`ModernTrackBar` typo shims, `ModernDataGridView` legacy events) remain available as `[Obsolete]` and are scheduled for removal in a future major release.

See the [Migration Guide](https://github.com/PodargusTech/Podargus.UI.Controls/blob/master/docs/migration.md) and [CHANGELOG](https://github.com/PodargusTech/Podargus.UI.Controls/blob/master/CHANGELOG.md) for details.

---

## 🎬 See it in action

**Actions & inputs** — buttons, toggles, text boxes, combo boxes, selection controls:

![Actions and inputs](https://raw.githubusercontent.com/PodargusTech/Podargus.UI.Controls/master/docs/media/inputs.png)

**Sliders, pickers & calendars**:

![Sliders, pickers and calendars](https://raw.githubusercontent.com/PodargusTech/Podargus.UI.Controls/master/docs/media/sliders-pickers.png)

**Lists, trees & navigation**:

![Lists and navigation](https://raw.githubusercontent.com/PodargusTech/Podargus.UI.Controls/master/docs/media/lists-navigation.png)

**Surfaces, feedback, dialogs & overlays**:

![Surfaces and feedback](https://raw.githubusercontent.com/PodargusTech/Podargus.UI.Controls/master/docs/media/surfaces-feedback.png)
![Dialogs and overlays](https://raw.githubusercontent.com/PodargusTech/Podargus.UI.Controls/master/docs/media/dialogs-overlays.png)

**Data grid & image viewer** (demo recordings of the same control families):

![ModernDataGridView demo](https://raw.githubusercontent.com/COxRIPMIZO/GRIT.UI.Controls.Assets/main/WinForms/ModernDataGridView.WinForms/ThemeAndStyle.gif)
![AdvancedImageViewer demo](https://raw.githubusercontent.com/COxRIPMIZO/GRIT.UI.Controls.Assets/main/WinForms/AdvancedImageViewer.WinForm/Theme%26Style.gif)

**Carousel & charts**:

![Image carousel](https://raw.githubusercontent.com/PodargusTech/Podargus.UI.Controls/master/docs/media/image-carousel.png)
![Charts module](https://raw.githubusercontent.com/PodargusTech/Podargus.UI.Controls/master/docs/media/charts.png)

**Theming & keyboard accessibility**:

![Theming and design styles](https://raw.githubusercontent.com/PodargusTech/Podargus.UI.Controls/master/docs/media/theming-styles.png)
![Keyboard accessibility](https://raw.githubusercontent.com/PodargusTech/Podargus.UI.Controls/master/docs/media/keyboard-accessibility.png)

### 🎥 Video walkthrough

[![Podargus UI v2 walkthrough](https://raw.githubusercontent.com/PodargusTech/Podargus.UI.Controls/master/docs/media/video-walkthrough-thumb.png)](https://youtu.be/VIDEO_URL_HERE)

*Click the thumbnail to watch the full walkthrough.*

---

## 📦 Installation

### Flagship meta-package (recommended)

```powershell
# Package Manager Console
Install-Package Podargus.UI.WinForms
```

```bash
# .NET CLI
dotnet add package Podargus.UI.WinForms
```

### Modular packages

Prefer a smaller dependency surface? Reference the modules directly. Every module depends only on `Core`.

| Package | Contents |
|---------|----------|
| `Podargus.UI.WinForms` | Compatibility facade + meta-package (type forwarders to all modules) |
| `Podargus.UI.WinForms.Core` | Design tokens, theming, rendering, animation, DPI, validation, accessibility |
| `Podargus.UI.WinForms.Controls` | Input, navigation, feedback, dialog, overlay, and picker controls |
| `Podargus.UI.WinForms.Data` | `ModernDataGridView` |
| `Podargus.UI.WinForms.Media` | `AdvancedImageViewer`, `ModernImageCarousel` |
| `Podargus.UI.WinForms.Charts` | `ModernGauge`, `ModernSpeedometer`, `ModernSparkline`, `ModernChart` |
| `Podargus.UI.Analyzers` | Optional Roslyn analyzers (POD001–POD005) |

---

## 🎨 The Unified Design Matrix

Podargus features a globally unified design system. Set it once, and your entire application adapts automatically.

### 2 Theme Modes

* **`Dark`**: Deep obsidian and matte charcoal aesthetics.
* **`Light`**: Clean platinum and soft daylight panels.

### 5 Design Styles

* **`DashboardPremium`**: Executive corporate slate with blue/cyan highlights (default).
* **`FluentGlass`**: Windows 11 frosted glass with electric cyan hover states.
* **`MaterialFlat`**: Modern material flat geometry with deep purple/indigo accents.
* **`SoftNeumorphic`**: Organic, embossed shadows with warm coral accents.
* **`Cyberpunk`**: High-voltage industrial stealth black with neon emerald focus glows.
* **`Custom`**: Unlocked enterprise mode for exact corporate hex color overrides.

New token-driven controls additionally support **ambient theme inheritance**: a control with no local override follows its nearest themed ancestor, then the global `ThemeManager`, then the light `DashboardPremium` defaults.

---

## ⚡ Quick Start

Controls natively inherit standard WinForms behaviors (`DataSource`, `DialogResult`, `Checked`, databinding), so your existing C# logic works without rewrites. Drag and drop from the Visual Studio Toolbox, or initialize in code:

```csharp
using Podargus.UI.WinForms.Theming;
using Podargus.UI.WinForms.Button;
using Podargus.UI.WinForms.Button.Enums;

// One-time global theme setup (e.g., in Program.cs)
ThemeManager.Instance.CurrentMode = ThemeMode.Dark;

// Classic themed button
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

```csharp
using Podargus.UI.WinForms.Calendar;
using Podargus.UI.WinForms.Core.Theming;

// Token-driven v2 control — inherits the ambient/global theme automatically
var picker = new ModernDatePicker
{
    Location = new Point(24, 24),
    Size = new Size(210, 34),
    Value = DateTime.Today
};
picker.ValueChanged += (_, _) => Console.WriteLine(picker.Value);
this.Controls.Add(picker);
```

---

## 🧩 Control Catalog

**Actions & Inputs** — `ModernButton`, `ModernDropDownButton`, `ModernTextBox`, `ModernComboBox`, `ModernNumericBox`, `ModernCheckBox`, `ModernRadioButton`, `ModernToggle`, `ModernTrackBar`, `ModernRangeSlider`, `ModernColorPicker`

**Calendars & Time** — `ModernCalendar`, `ModernDatePicker`, `ModernTimePicker`

**Lists & Trees** — `ModernListBox`, `ModernListView` (columns, checkboxes), `ModernTreeView` (hierarchical nodes)

**Navigation** — `ModernTabControl`, `ModernPagination`, `ModernSidebar`, `ModernMenu`, `ModernBreadcrumb`, `ModernExpander`

**Surfaces** — `ModernSurfacePanel`, `ModernCard`, `ModernBadge`

**Feedback** — `ModernBanner`, `ModernSkeleton`, `ModernBusyOverlay`, `ModernProgressRing`

**Dialogs & Notifications** — `ModernMessageBox`, `ModernToast`

**Overlays** — `ModernToolTip`, `ModernPopover`, `ModernContextMenu`

**Data** — `ModernDataGridView` (1M+ row virtualization, pagination, sparklines, data bars, PDF/CSV export)

**Media** — `AdvancedImageViewer` (4K/8K pan & zoom), `ModernImageCarousel`

**Charts** — `ModernGauge`, `ModernSpeedometer`, `ModernSparkline`, `ModernChart`

📘 **Complete copy-paste examples for every control**: [Usage Examples](https://github.com/PodargusTech/Podargus.UI.Controls/blob/master/docs/usage/README.md) — Actions & Inputs · Sliders/Pickers/Calendars · Lists & Navigation · Surfaces & Feedback · Dialogs & Overlays · Data/Media/Charts. Every example is compile-verified against the shipped packages.

### ⌨️ Keyboard Accessibility

All interactive controls are fully keyboard-operable:

- **Lists & trees**: arrows, Home/End, PageUp/PageDown; Space toggles checkboxes; Enter/Space activate.
- **Pickers & drop-downs**: F4 / Alt+Down / Space / Enter open; Escape closes; arrows navigate options.
- **Sliders**: arrows and PageUp/PageDown step; Home/End jump; the range slider switches thumbs with Tab.
- **Menus, sidebars, breadcrumbs**: arrows navigate; Enter/Space activate.
- **Focus is always visible** (focus ring / border) and selections **scroll into view** automatically.

---

## 🔁 Migrating from v1.x

v2.0.0 is a **major milestone with no source-breaking API changes**:

- **Same namespaces and type names** — the facade type-forwards every module type, so `using Podargus.UI.WinForms.*` code compiles unchanged, and applications compiled against v1 binaries keep resolving types at runtime.
- **Assembly layout changed** — types now physically live in `Podargus.UI.WinForms.Core/Controls/Data/Media/Charts.dll`. If you use IL-level tooling, `AssemblyRef` scanning, or NuGet package consolidation audits, note the split.
- **Legacy standalone packages are frozen** — `ModernButtons.WinForms`, `ModernToggle.WinForms`, and the other ten standalone v1 packages are no longer published (per the repository ADRs). Migrate to `Podargus.UI.WinForms`.
- **Deprecated members** — nine v1 members (`ModernTrackBar.IsRoundOfValue`, `ShowConverSion`, `ConverSionVal`, `ConversionAbsVal`, `ConversionDivFact`, `ConvertkPaToInt`, and `ModernDataGridView.RetrieveVirtualItem`, `GetRowDetailsHeight`, `DrawRowDetails`) remain as `[Obsolete]` shims with drop-in replacements and are scheduled for removal in a future major release.

---

## ⚙️ Specifications

| Technical Metric | Underlying Architecture Profile |
| :--- | :--- |
| **Package Identity** | `Podargus.UI.WinForms` (facade) + 5 modular libraries |
| **Framework Category** | Hardware-Accelerated UI Component Suite |
| **Language Target** | C# (Optimized for .NET Framework 4.7.2+ & .NET 6.0/8.0+) |
| **Target Frameworks** | `net472`, `net48`, `net6.0-windows`, `net8.0-windows` |
| **Rendering Engine** | Anti-Aliased Surface Vector Paint Mapping (GDI+) |
| **Target Platforms** | Microsoft Windows Desktop Environment (WinForms) |
| **Dependencies** | None (`System.Windows.Forms` & `System.Design` only) |
| **License** | MIT |

---

## 📄 License & Support

Distributed under the **MIT License** — see `LICENSE.txt` in the repository and package for details.

- **Source & issues**: [github.com/PodargusTech/Podargus.UI.Controls](https://github.com/PodargusTech/Podargus.UI.Controls)
- **Docs**: [Getting Started](https://github.com/PodargusTech/Podargus.UI.Controls/blob/master/docs/getting-started.md) · [Theming](https://github.com/PodargusTech/Podargus.UI.Controls/blob/master/docs/theming.md) · [Accessibility](https://github.com/PodargusTech/Podargus.UI.Controls/blob/master/docs/accessibility.md) · [Migration](https://github.com/PodargusTech/Podargus.UI.Controls/blob/master/docs/migration.md)
- **Usage examples**: [docs/usage](https://github.com/PodargusTech/Podargus.UI.Controls/blob/master/docs/usage/README.md) — every control, compile-verified
- **NuGet profile**: [nuget.org/profiles/Podargus](https://www.nuget.org/profiles/Podargus) · **Contact**: podargus.tech@gmail.com
- **Contributing**: contributions are welcome — please open an issue first to discuss major changes, and keep the four target frameworks building with warnings-as-errors, tests passing, and `dotnet format` clean.

---

### Podargus

**Build Incredible.**
*High-performance developer tooling, modern component architectures, and zero-dependency software.*
