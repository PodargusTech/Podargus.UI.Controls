# Podargus.UI.Controls

Enterprise-grade WinForms UI component suite built on pure GDI+ with zero runtime dependencies.

## Packages

- `Podargus.UI.WinForms` — flagship compatibility facade and meta-package for .NET Framework 4.7.2/4.8 and .NET 6/8 Windows.
- `Podargus.UI.WinForms.Core` — shared design tokens, theming, rendering, animation, DPI, validation, and accessibility foundation.
- `Podargus.UI.WinForms.Controls` — input, navigation, feedback, dialog, and overlay controls.
- `Podargus.UI.WinForms.Data` — data controls, including `ModernDataGridView`.
- `Podargus.UI.WinForms.Media` — media controls, including `AdvancedImageViewer`.
- `Podargus.UI.Analyzers` — optional Roslyn analyzers for common control usage rules.

## Controls

`ModernButton`, `ModernCheckBox`, `ModernComboBox`, `ModernDataGridView`, `ModernDialogs`, `ModernExpander`, `ModernNumericBox`, `ModernProgressRing`, `ModernRadioButton`, `ModernTabControl`, `ModernTextBox`, `ModernToggle`, `ModernTrackBar`, `ModernBadge`, `ModernCard`, `ModernSurfacePanel`, `ModernCalendar`, `ModernDatePicker`, `ModernTimePicker`, `ModernListBox`, `ModernListView`, `ModernTreeView`, `ModernPagination`, `ModernSidebar`, `ModernMenu`, `ModernBreadcrumb`, `ModernDropDownButton`, `ModernBanner`, `ModernSkeleton`, `ModernBusyOverlay`, `ModernToolTip`, `ModernPopover`, `ModernContextMenu`, `ModernColorPicker`, `ModernRangeSlider`, `ModernImageCarousel`, `ModernGauge`, `ModernSpeedometer`, `ModernSparkline`, `ModernChart`, and `AdvancedImageViewer`.

## Build and Test

```powershell
dotnet restore Podargus.UI.Controls.sln
dotnet build Podargus.UI.Controls.sln -c Release -warnaserror
dotnet test tests/Podargus.UI.WinForms.Tests/Podargus.UI.WinForms.Tests.csproj -c Release
dotnet format Podargus.UI.Controls.sln --verify-no-changes --no-restore
```

Run the showcase app with:

```powershell
dotnet run --project src/WinForm.Client8.0/WinForm.Client8.0.csproj
```

## Documentation

- [Getting Started](docs/getting-started.md)
- [Theming](docs/theming.md)
- [Accessibility](docs/accessibility.md)
- [Migration Guide](docs/migration.md)
- [Architecture Decision Records](docs/adr/)
- [Control Reference](src/Podargus.UI.WinForms/README.md)
