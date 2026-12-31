# Podargus.UI.WinForms.Controls

Input, navigation, feedback, dialog, overlay, and picker controls for
[Podargus UI WinForms](https://www.nuget.org/packages/Podargus.UI.WinForms/)
applications. Token-themed (Dark/Light + 5 design styles), hardware-accelerated
GDI+ rendering, suite-wide keyboard accessibility, zero runtime dependencies
beyond `Podargus.UI.WinForms.Core`.

## Controls

- **Actions & inputs**: `ModernButton`, `ModernDropDownButton`, `ModernTextBox`,
  `ModernComboBox`, `ModernNumericBox`, `ModernCheckBox`, `ModernRadioButton`,
  `ModernToggle`, `ModernTrackBar`, `ModernRangeSlider`, `ModernColorPicker`
- **Calendars & time**: `ModernCalendar`, `ModernDatePicker`, `ModernTimePicker`
- **Lists & trees**: `ModernListBox`, `ModernListView`, `ModernTreeView`
- **Navigation**: `ModernTabControl`, `ModernPagination`, `ModernSidebar`,
  `ModernMenu`, `ModernBreadcrumb`, `ModernExpander`
- **Surfaces**: `ModernSurfacePanel`, `ModernCard`, `ModernBadge`
- **Feedback**: `ModernBanner`, `ModernSkeleton`, `ModernBusyOverlay`, `ModernProgressRing`
- **Dialogs & notifications**: `ModernMessageBox`, `ModernToast`
- **Overlays**: `ModernToolTip`, `ModernPopover`, `ModernContextMenu`

## Installation

```bash
dotnet add package Podargus.UI.WinForms.Controls
```

Most applications should install the flagship `Podargus.UI.WinForms` meta-package
instead, which references this library behind a compatibility facade.

## Targets

`net472`, `net48`, `net6.0-windows`, `net8.0-windows`.

## Links

- [Suite README & quick start](https://github.com/PodargusTech/Podargus.UI.Controls/blob/master/src/Podargus.UI.WinForms/README.md)
- [Accessibility guide](https://github.com/PodargusTech/Podargus.UI.Controls/blob/master/docs/accessibility.md)
- [CHANGELOG](https://github.com/PodargusTech/Podargus.UI.Controls/blob/master/CHANGELOG.md)

## License

MIT
