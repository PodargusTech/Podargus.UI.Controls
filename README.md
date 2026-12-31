# Podargus.UI.Controls

Enterprise-grade WinForms UI component suite built on pure GDI+ with zero runtime dependencies.

**Current release: v2.0.0** — modular architecture, 40+ controls, suite-wide keyboard accessibility. See [CHANGELOG.md](CHANGELOG.md).

## Packages

- `Podargus.UI.WinForms` — flagship compatibility facade and meta-package for .NET Framework 4.7.2/4.8 and .NET 6/8 Windows.
- `Podargus.UI.WinForms.Core` — shared design tokens, theming, rendering, animation, DPI, validation, and accessibility foundation.
- `Podargus.UI.WinForms.Controls` — input, navigation, feedback, dialog, overlay, and picker controls.
- `Podargus.UI.WinForms.Data` — data controls, including `ModernDataGridView`.
- `Podargus.UI.WinForms.Media` — media controls, including `AdvancedImageViewer` and `ModernImageCarousel`.
- `Podargus.UI.WinForms.Charts` — chart controls: `ModernGauge`, `ModernSpeedometer`, `ModernSparkline`, `ModernChart`.
- `Podargus.UI.Analyzers` — optional Roslyn analyzers for common control usage rules.

The flagship package type-forwards every module type, so v1 source and compiled
applications keep working unchanged (see the [Migration Guide](docs/migration.md)).

## Controls

`ModernButton`, `ModernCheckBox`, `ModernComboBox`, `ModernDataGridView`, `ModernDialogs`, `ModernExpander`, `ModernNumericBox`, `ModernProgressRing`, `ModernRadioButton`, `ModernTabControl`, `ModernTextBox`, `ModernToggle`, `ModernTrackBar`, `ModernBadge`, `ModernCard`, `ModernSurfacePanel`, `ModernCalendar`, `ModernDatePicker`, `ModernTimePicker`, `ModernListBox`, `ModernListView`, `ModernTreeView`, `ModernPagination`, `ModernSidebar`, `ModernMenu`, `ModernBreadcrumb`, `ModernDropDownButton`, `ModernBanner`, `ModernSkeleton`, `ModernBusyOverlay`, `ModernToolTip`, `ModernPopover`, `ModernContextMenu`, `ModernColorPicker`, `ModernRangeSlider`, `ModernImageCarousel`, `ModernGauge`, `ModernSpeedometer`, `ModernSparkline`, `ModernChart`, and `AdvancedImageViewer`.

All interactive controls are keyboard-operable (navigation keys, visible focus,
scroll-into-view) and theme-aware via local `ThemeMode`/`DesignStyle` overrides
with ambient inheritance.

## Preview

| Actions & inputs | Lists & navigation |
|---|---|
| ![Actions and inputs](docs/media/inputs.png) | ![Lists and navigation](docs/media/lists-navigation.png) |

| Dialogs & overlays | Charts |
|---|---|
| ![Dialogs and overlays](docs/media/dialogs-overlays.png) | ![Charts module](docs/media/charts.png) |

More screenshots (sliders/pickers, surfaces/feedback, carousel, theming,
keyboard accessibility) live in [docs/media/](docs/media/PLACEHOLDERS.md) —
some are clearly labeled placeholders until recorded (checklist inside).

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

Pack all publishable projects with:

```powershell
dotnet pack Podargus.UI.Controls.sln -c Release -o artifacts
```

## Documentation

- [Usage Examples](docs/usage/README.md) — complete, compile-verified examples for every control
- [Getting Started](docs/getting-started.md)
- [Theming](docs/theming.md)
- [Accessibility](docs/accessibility.md)
- [Migration Guide](docs/migration.md)
- [Publishing Guide](docs/nuget-publish-guide.md) — manual NuGet.org release walkthrough
- [Architecture Decision Records](docs/adr/)
- [Control Reference](src/Podargus.UI.WinForms/README.md)
- [Changelog](CHANGELOG.md)

## License

MIT — see [LICENSE.txt](LICENSE.txt).

**Podargus** · [NuGet profile](https://www.nuget.org/profiles/Podargus) · podargus.tech@gmail.com · **Build Incredible.**
