---
title: Migration Guide
description: Migrate from standard WinForms controls to Podargus UI in 15 minutes
ms.topic: how-to
ms.prod: podargus-ui
ms.technology: winforms
---

# Migration Guide: Standard WinForms → Podargus UI

This guide helps you replace standard WinForms controls with Podargus UI equivalents in an existing application.

## Before You Start

| Prerequisite | Version |
|--------------|---------|
| Visual Studio | 2022 17.8+ |
| .NET SDK | 8.0+ or Framework 4.7.2+ |
| Podargus UI | Latest NuGet |

## Quick Replacement Table

| Standard Control | Podargus Equivalent | Key Differences |
|------------------|---------------------|-----------------|
| `Button` | `ModernButton` | Rounded, animated, themed, `IsPrimary` property |
| `CheckBox` | `ModernToggle` | Animated slide, `Checked` property same |
| `TrackBar` | `ModernTrackBar` | Gradient, floating tooltip, `Value` same |
| `ProgressBar` | `ModernProgressRing` | Circular/spinner, `Value` same (0-100) |
| `TextBox` | `ModernTextBox` | Placeholder, icons, password reveal, `Text` same |
| `TabControl` | `ModernTabControl` | Animated tabs, sidebar mode, `TabPages` same |
| `DataGridView` | `ModernDataGridView` | Virtualized, sparklines, export, `DataSource` same |
| `MessageBox` | `ModernDialogs.ModernMessageBox` | Themed, owner-drawn dialog |
| `ToolTip` / Custom Toast | `ModernDialogs.ModernToast` | Stacking, animated, themed |

---

## Step-by-Step Migration

### 1. Install Packages
```bash
dotnet add package Podargus.UI.WinForms
dotnet add package Podargus.UI.Analyzers  # Optional but recommended
```

### Modular Packages and Assembly Layout

`Podargus.UI.WinForms` remains the recommended single-package install. It is a
compatibility facade that references the modular implementation packages:

| Package | Contents |
|---------|----------|
| `Podargus.UI.WinForms.Core` | Design tokens, theming, rendering helpers, animation, DPI, validation, and accessibility |
| `Podargus.UI.WinForms.Controls` | Inputs, navigation, feedback, dialogs, overlays, pickers, and sliders |
| `Podargus.UI.WinForms.Data` | `ModernDataGridView` |
| `Podargus.UI.WinForms.Media` | `AdvancedImageViewer` and `ModernImageCarousel` |
| `Podargus.UI.WinForms.Charts` | `ModernGauge`, `ModernSpeedometer`, `ModernSparkline`, and `ModernChart` |

Namespaces and type names are unchanged. The facade uses type forwarders so
existing compiled applications continue to resolve types after upgrading, and
new applications can reference individual modules when they want a smaller
dependency surface. Modules depend only on `Core`.

### Foundation Controls (Phase 5 Expansion)

The modular packages add token-driven controls on top of the shared Core
foundation while keeping all existing v1 APIs intact:

- `ModernCheckBox` and `ModernRadioButton` (namespace `Podargus.UI.WinForms.Selection`) provide custom vector rendering with hover, press, focus, and disabled states.
- `ModernNumericBox` (namespace `Podargus.UI.WinForms.Numeric`) provides clamped decimal values, spinner buttons, keyboard stepping, mouse wheel support, and `ReadOnly` mode.
- `ModernSurfacePanel`, `ModernCard`, and `ModernBadge` (namespace `Podargus.UI.WinForms.Surfaces`) provide tokenized containers, header cards, and semantic status badges.
- `ModernCalendar` and `ModernDatePicker` (namespace `Podargus.UI.WinForms.Calendar`) provide month-grid selection with date bounds, keyboard/month navigation, and a dropdown calendar picker.
- `ModernListBox`, `ModernListView` (with `ModernListViewColumn` and `ModernListViewItem`), and `ModernTreeView` (with `ModernTreeNode` and `ModernTreeNodeCollection`) (namespace `Podargus.UI.WinForms.Lists`) provide token-themed selection lists, column views with checkboxes, and hierarchical trees.
- `ModernPagination` and `PageChangedEventArgs` (namespace `Podargus.UI.WinForms.Navigation`) provide page navigation with numbered buttons, keyboard support, and change events.
- `ModernSidebar` and `ModernSidebarItem` (namespace `Podargus.UI.WinForms.Navigation`) provide a vertical navigation sidebar with selection, keyboard support, badges, and scrolling.
- `ModernMenu`, `ModernMenuItem`, and `ModernMenuItemClickedEventArgs` (namespace `Podargus.UI.WinForms.Navigation`) provide a token-themed horizontal menu bar with keyboard navigation and item activation.
- `ModernBreadcrumb` and `ModernBreadcrumbItemClickedEventArgs` (namespace `Podargus.UI.WinForms.Navigation`) provide a clickable breadcrumb trail with keyboard navigation.
- `ModernDropDownButton` (namespace `Podargus.UI.WinForms.Actions`) provides a button with a selectable dropdown list, primary style support, and keyboard activation.
- `ModernBanner`, `BannerVariant` (namespace `Podargus.UI.WinForms.Feedback`) provide inline notification banners with semantic variants (Info, Success, Warning, Error), icons, and close buttons.
- `ModernSkeleton` and `SkeletonShape` (namespace `Podargus.UI.WinForms.Feedback`) provide shimmer loading placeholders with rectangle, rounded, and circle shapes.
- `ModernBusyOverlay` (namespace `Podargus.UI.WinForms.Feedback`) provides a busy overlay with dimmed backdrop, animated spinner, and status message.
- `ModernToolTip` (namespace `Podargus.UI.WinForms.Overlays`) provides a token-themed tooltip popup with custom styling and positioning.
- `ModernPopover` (namespace `Podargus.UI.WinForms.Overlays`) provides a popover surface with title, body, and close button for anchored content.
- `ModernContextMenu` (namespace `Podargus.UI.WinForms.Overlays`) provides a token-themed context menu with keyboard navigation, shortcuts, check marks, and popup hosting.
- `ModernColorPicker` and `ColorChangedEventArgs` (namespace `Podargus.UI.WinForms.Pickers`) provide a color picker button with a swatch palette dropdown, keyboard swatch navigation, and hex display.
- `ModernTimePicker` (namespace `Podargus.UI.WinForms.Calendar`) provides a time picker with a dropdown option list, min/max bounds, interval stepping, and keyboard support.
- `ModernRangeSlider` and `RangeSliderValueChangedEventArgs` (namespace `Podargus.UI.WinForms.TrackBar`) provide a dual-thumb range slider with cross-clamped bounds, mouse dragging, and keyboard thumb control.
- `ModernImageCarousel` (namespace `Podargus.UI.WinForms.ImageCarousel`, in the Media module) provides an image carousel with prev/next buttons, dot indicators, wrapping navigation, and keyboard support.
- `ModernGauge`, `ModernSpeedometer`, `ModernSparkline`, and `ModernChart` (namespace `Podargus.UI.WinForms.Charts`, in the Charts module) provide token-themed data visualization including circular gauges, animated speedometers, inline sparklines, and line/bar charts.
- All new controls support local `ThemeMode`/`DesignStyle` overrides that inherit through ambient parents, then fall back to `ThemeManager.Instance` and the light `DashboardPremium` defaults.

### 2. Enable Nullable Context (Required for Analyzers)
```xml
<PropertyGroup>
  <Nullable>enable</Nullable>
</PropertyGroup>
```

### 3. Add Global Theme (One Time)
In `Program.cs` or `App.xaml.cs`:
```csharp
using Podargus.UI.WinForms.Theming;

ThemeManager.Instance.CurrentMode = ThemeMode.Dark; // or Light
```

### 4. Replace Controls (Find & Replace)

#### Button → ModernButton
```csharp
// Before
var btn = new Button 
{ 
    Text = "Save", 
    BackColor = Color.FromArgb(0, 120, 215),
    ForeColor = Color.White,
    FlatStyle = FlatStyle.Flat,
    FlatAppearance = { BorderSize = 0 }
};

// After
var btn = new ModernButton
{
    Text = "Save",
    IsPrimary = true,  // Applies primary theme colors
    ColorStyle = ButtonDesignStyle.DashboardPremium
    // Theme inherited from ThemeManager
};
```

#### CheckBox → ModernToggle
```csharp
// Before
var chk = new CheckBox { Text = "Enable Feature", Checked = true };

// After
var tog = new ModernToggle 
{ 
    Text = "Enable Feature",  // Label text
    Checked = true,
    Style = ToggleStyle.DashboardPremium
};
```

#### TrackBar → ModernTrackBar
```csharp
// Before
var track = new TrackBar 
{ 
    Minimum = 0, Maximum = 100, Value = 50,
    TickFrequency = 10
};

// After
var track = new ModernTrackBar
{
    Minimum = 0, Maximum = 100, Value = 50,
    Style = TrackBarAppearanceStyle.Standard
    // Built-in floating tooltip on hover
};
```

#### ProgressBar → ModernProgressRing
```csharp
// Before
var pb = new ProgressBar { Value = 50, Style = ProgressBarStyle.Continuous };

// After - Ring style
var ring = new ModernProgressRing 
{ 
    Value = 50, 
    Style = ProgressStyle.Ring 
};

// Or indeterminate spinner
var spinner = new ModernProgressRing 
{ 
    Style = ProgressStyle.Dots,
    Value = 0 // Triggers indeterminate animation
};
```

#### TextBox → ModernTextBox
```csharp
// Before
var txt = new TextBox 
{ 
    PlaceholderText = "Search...",  // .NET 7+ only
    PasswordChar = '●'
};

// After
var txt = new ModernTextBox
{
    PlaceholderText = "Search...",
    Style = TextBoxStyle.DashboardPremium,
    // Built-in password reveal button (eye icon)
};
```

#### TabControl → ModernTabControl
```csharp
// Before
var tab = new TabControl();
tab.TabPages.Add("Page 1", new Panel());
tab.TabPages.Add("Page 2", new Panel());

// After - with animated sidebar
var tab = new ModernTabControl
{
    LayoutStyle = TabLayoutStyle.Sidebar,  // or TopUnderline, TopPill
    Style = TabDesignStyle.DashboardPremium,
    ItemSize = new Size(140, 40)
};
tab.TabPages.Add("Dashboard", new Panel());
tab.TabPages.Add("Settings", new Panel());
```

#### DataGridView → ModernDataGridView
```csharp
// Before
var grid = new DataGridView 
{ 
    DataSource = myDataTable,
    AllowUserToAddRows = false
};

// After
var grid = new ModernDataGridView
{
    DataSource = myDataTable,
    Style = DataGridStyle.DashboardPremium,
    AllowPagination = true,
    PageSize = 50,
    // Built-in: Sparklines, DataBars, Column summaries, Export to CSV/PDF
};
```

#### MessageBox → ModernMessageBox
```csharp
// Before (blocking)
MessageBox.Show("Are you sure?", "Confirm", MessageBoxButtons.YesNo);

// After (blocking, themed dialog)
var result = ModernMessageBox.Show(
    "Are you sure?",
    "Confirm",
    MessageBoxButtons.YesNo,
    ModernMessageIcon.Question
);

// Or non-blocking toast
ModernToast.Show("Success", "Operation completed!", ToasterType.Success);
```

---

## Property Mapping Reference

### Button → ModernButton
| Standard | Podargus | Notes |
|----------|----------|-------|
| `BackColor` | `Style` + `Theme` | Use `IsPrimary` for primary action |
| `ForeColor` | `ThemeColors.TextPrimary` | Automatic via theme |
| `FlatStyle` | N/A | Always owner-drawn |
| `FlatAppearance.BorderSize` | `BorderWidth` | When `Style=Custom` |
| `Font` | `Font` | Same |
| `Text` | `Text` | Same |
| `Click` | `Click` | Same |

### CheckBox → ModernToggle
| Standard | Podargus | Notes |
|----------|----------|-------|
| `Checked` | `Checked` | Same |
| `Text` | `Text` | Label text |
| `CheckAlign` | N/A | Toggle is fixed layout |
| `Appearance` | `Style` | `ToggleStyle` enum |
| `CheckState` | `Checked` | Bool only (no Indeterminate) |

### TrackBar → ModernTrackBar
| Standard | Podargus | Notes |
|----------|----------|-------|
| `Minimum`/`Maximum` | `Minimum`/`Maximum` | Same (double) |
| `Value` | `Value` | Same (double) |
| `TickFrequency` | N/A | Continuous gradient |
| `Orientation` | N/A | Horizontal only |
| `TickStyle` | `ShowValueLabel` | Floating tooltip |

### ProgressBar → ModernProgressRing
| Standard | Podargus | Notes |
|----------|----------|-------|
| `Value` | `Value` | 0-100 (double) |
| `Maximum` | N/A | Fixed 100 |
| `Style` | `Style` | `ProgressStyle.Ring` or `Dots` |
| `MarqueeAnimationSpeed` | `Animated` | Bool for indeterminate |

---

## Common Patterns Migration

### Data Binding
```csharp
// Standard DataGridView
grid.DataSource = bindingSource;
grid.Columns["ID"].Visible = false;

// Podargus ModernDataGridView
grid.DataSource = bindingSource;
grid.Columns["ID"].Visible = false;
// Additional:
grid.Columns["Name"].ColType = ColumnType.Text;
grid.Columns["Amount"].ColType = ColumnType.Number;  // DataBar support
grid.Columns["Trend"].ColType = ColumnType.Sparkline;  // Inline charts
```

### Event Handling
```csharp
// Standard
btn.Click += (s, e) => DoSomething();

// Podargus - same!
btn.Click += (s, e) => DoSomething();

// Additional Podargus events
grid.DataBindingComplete += (s, e) => AutoSizeColumns();
grid.RetrieveVirtualItemRequested += (s, e) => e.RowData = LoadVirtualRow(e.RowIndex);
toggle.CheckedChanged += (s, e) => UpdateSettings(toggle.Checked);
```

### Deprecated Members (v1.x)

The following members remain available as `[Obsolete]` shims and will be removed in v2.
Migrate to the replacement names before upgrading to v2. See
[ADR 0006 — v2 deprecation and cleanup plan](adr/0006-v2-deprecation-and-cleanup.md)
for the full removal list, migration path, and release gates.

| Deprecated | Replacement |
|------------|-------------|
| `ModernTrackBar.ShowConverSion` | `ShowConversion` |
| `ModernTrackBar.ConverSionVal` | `ConversionValue` |
| `ModernTrackBar.ConversionAbsVal` | `ConversionAbsValue` |
| `ModernTrackBar.ConversionDivFact` | `ConversionDivFactor` |
| `ModernTrackBar.IsRoundOfValue` | `RoundValue` |
| `ModernTrackBar.ConvertkPaToInt(...)` | `ConvertKpaToInt(...)` |
| `ModernDataGridView.RetrieveVirtualItem` | `RetrieveVirtualItemRequested` |
| `ModernDataGridView.GetRowDetailsHeight` | `RowDetailsHeightRequested` |
| `ModernDataGridView.DrawRowDetails` | `RowDetailsDrawing` |

Read-only collection views (`ItemsView`, `ColumnsView`, `RowsView`, `FormatRulesView`,
`SummariesView`, `BandsView`) are also available for consumers that should not mutate
control internals; the existing mutable properties remain for compatibility.

### Custom Drawing → ThemeColors
```csharp
// Before
using (var brush = new SolidBrush(Color.FromArgb(30, 144, 255)))
using (var pen = new Pen(Color.FromArgb(0, 120, 215), 2))
{
    g.FillRectangle(brush, rect);
    g.DrawRectangle(pen, rect);
}

// After
using (var brush = new SolidBrush(ThemeColors.Primary))
using (var pen = new Pen(ThemeColors.PrimaryHover, 2))
{
    g.FillRectangle(brush, rect);
    g.DrawRectangle(pen, rect);
}
```

---

## Analyzer-Assisted Migration

After installing `Podargus.UI.Analyzers`, build your project. The analyzers will flag:

| Warning | Fix |
|---------|-----|
| POD001: Missing Theme | Add `Theme = ThemeMode.Dark` |
| POD002: Missing Style | Add `ColorStyle = ButtonDesignStyle.DashboardPremium` |
| POD003: Custom needs colors | Add all `CustomXxxColor` properties |
| POD005: Too many individual themes | Use `ThemeManager.Instance.CurrentMode` |

Fix all warnings for a clean, maintainable codebase.

---

## Testing Checklist

After migration, verify:

- [ ] All controls render in both Light/Dark themes
- [ ] High contrast mode works (Windows Settings → Accessibility)
- [ ] Keyboard navigation works (Tab, arrows, Enter, Esc)
- [ ] Data binding works (DataSource, SelectedItem, etc.)
- [ ] Animations are smooth (60 FPS)
- [ ] No layout issues at different DPIs (100%, 125%, 150%)
- [ ] All analyzers pass (zero warnings)
- [ ] Performance: large DataGridView (10k+ rows) scrolls smoothly

---

## Rollback Plan

If issues arise:
1. Keep original controls in a separate branch
2. Use `#if` compilation switches for gradual migration:
```csharp
#if USE_PODARGUS
using Podargus.UI.WinForms.Button;
var btn = new ModernButton { ... };
#else
var btn = new Button { ... };
#endif
```
3. Migrate one form at a time

---

## Getting Help

- **Documentation**: [docs/](https://github.com/PodargusTech/Podargus.UI.Controls/tree/master/docs)
- **Issues**: [GitHub Issues](https://github.com/PodargusTech/Podargus.UI.Controls/issues)
- **Analyzers**: [POD001-POD005](analyzers.md)