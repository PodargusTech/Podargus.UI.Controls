# Podargus UI — Usage Examples

Complete, copy-paste-ready C# examples for every control in the Podargus UI suite
(v2.0.0). Every example below is compiled against the shipped packages, so you can
paste it into a .NET Framework 4.7.2+/4.8 or .NET 6/8 Windows Forms project as-is.

## Pages

| Page | Controls |
|------|----------|
| [Actions & Inputs](actions-inputs.md) | `ModernButton`, `ModernDropDownButton`, `ModernTextBox`, `ModernComboBox`, `ModernNumericBox`, `ModernCheckBox`, `ModernRadioButton`, `ModernToggle` |
| [Sliders, Pickers & Calendars](sliders-pickers.md) | `ModernTrackBar`, `ModernRangeSlider`, `ModernColorPicker`, `ModernCalendar`, `ModernDatePicker`, `ModernTimePicker` |
| [Lists & Navigation](lists-navigation.md) | `ModernListBox`, `ModernListView`, `ModernTreeView`, `ModernPagination`, `ModernSidebar`, `ModernMenu`, `ModernBreadcrumb`, `ModernTabControl`, `ModernExpander` |
| [Surfaces & Feedback](surfaces-feedback.md) | `ModernSurfacePanel`, `ModernCard`, `ModernBadge`, `ModernBanner`, `ModernSkeleton`, `ModernBusyOverlay`, `ModernProgressRing` |
| [Dialogs & Overlays](dialogs-overlays.md) | `ModernMessageBox`, `ModernToast`, `ModernToolTip`, `ModernPopover`, `ModernContextMenu` |
| [Data, Media & Charts](data-media-charts.md) | `ModernDataGridView`, `AdvancedImageViewer`, `ModernImageCarousel`, `ModernGauge`, `ModernSpeedometer`, `ModernSparkline`, `ModernChart` |

## Conventions used in these examples

- Examples are **statement-level**: they create a control, configure it, wire events,
  and are ready to add to your form (`this.Controls.Add(control)`).
- Each example lists the `using` directives it needs at the top of the code block.
- Each legacy control family (Button, TextBox, ComboBox, Toggle, TrackBar,
  ProgressRing, Expander, TabControl) has its **own** `ThemeMode` enum
  (`<Family>.Enums.ThemeMode` with `Dark`/`Light`). When a file mixes families,
  alias them, exactly as the demo app does:

  ```csharp
  using ButtonTheme = Podargus.UI.WinForms.Button.Enums.ThemeMode;
  using ToggleTheme = Podargus.UI.WinForms.Toggle.Enums.ThemeMode;
  ```

- v2 token-driven controls (Calendar, Lists, Navigation, Feedback, Overlays,
  Pickers, Charts, ImageCarousel, RangeSlider, Surfaces, Selection, Numeric) use
  `Podargus.UI.WinForms.Core.Theming.ThemeMode` / `DesignStyle` with **ambient
  inheritance**: a control with no local override follows its nearest themed
  ancestor, then the global `ThemeManager`, then light `DashboardPremium`.

## Global theming (one line for the whole app)

```csharp
using Podargus.UI.WinForms.Theming;

// In Program.cs / form constructor — every theme-aware control updates automatically.
ThemeManager.Instance.CurrentMode = ThemeMode.Dark; // or ThemeMode.Light
```

High contrast accessibility mode:

```csharp
using Podargus.UI.WinForms.Theming;

ThemeManager.Instance.HighContrastMode = HighContrastMode.WhiteOnBlack;
```

## Keyboard accessibility

Every interactive control is keyboard-operable out of the box:

- **Lists/trees**: ↑/↓ move selection, Home/End jump, PageUp/PageDown page, Space toggles checkboxes, Enter/Space activate.
- **Pickers/drop-downs**: F4, Alt+↓, Space, or Enter open; Escape closes; arrows navigate options.
- **Sliders**: arrows step, PageUp/PageDown large-step, Home/End jump; `ModernRangeSlider` switches thumbs with Tab.
- **Menus/sidebars/breadcrumbs**: arrows navigate, Enter/Space activate.
- Focus is always visible (focus ring/border) and keyboard selection scrolls into view.
