# Changelog

All notable changes to the Podargus UI suite are documented in this file.
The format is based on [Keep a Changelog](https://keepachangelog.com/en/1.1.0/),
and this project adheres to [Semantic Versioning](https://semver.org/spec/v2.0.0.html).

## [2.0.0] - 2026-12-27

Major milestone release: modular architecture, 30+ new controls, and suite-wide
keyboard accessibility. **No source-breaking API changes** — the flagship
`Podargus.UI.WinForms` package remains a compatibility facade that type-forwards
every module type, so v1 source and compiled binaries keep working.

### Added

- **Modular packages**: `Podargus.UI.WinForms.Core`, `.Controls`, `.Data`, `.Media`,
  and the new `.Charts` module. The flagship package references all modules and
  forwards their public types via `[assembly: TypeForwardedTo]`.
- **Foundation controls**: `ModernCheckBox`, `ModernRadioButton`, `ModernNumericBox`,
  `ModernSurfacePanel`, `ModernCard`, `ModernBadge` (+ `SurfaceElevation`, `BadgeVariant`).
- **Calendar & time**: `ModernCalendar`, `ModernDatePicker`, `ModernTimePicker`.
- **Lists & navigation**: `ModernListBox`, `ModernListView` (+ `ModernListViewColumn`,
  `ModernListViewItem`), `ModernTreeView` (+ `ModernTreeNode`, `ModernTreeNodeCollection`),
  `ModernPagination` (+ `PageChangedEventArgs`), `ModernSidebar` (+ `ModernSidebarItem`),
  `ModernMenu` (+ `ModernMenuItem`, `ModernMenuItemClickedEventArgs`),
  `ModernBreadcrumb` (+ `ModernBreadcrumbItemClickedEventArgs`), `ModernDropDownButton`.
- **Feedback & overlays**: `ModernBanner` (+ `BannerVariant`), `ModernSkeleton`
  (+ `SkeletonShape`), `ModernBusyOverlay`, `ModernToolTip`, `ModernPopover`, `ModernContextMenu`.
- **Pickers & sliders**: `ModernColorPicker` (+ `ColorChangedEventArgs`), `ModernRangeSlider`
  (+ `RangeSliderValueChangedEventArgs`), `ModernImageCarousel` (Media module).
- **Charts module**: `ModernGauge` (+ `GaugeStyle`), `ModernSpeedometer`,
  `ModernSparkline` (+ `SparklineStyle`), `ModernChart` (+ `ChartSeries`, `ChartPoint`,
  `ChartType`).
- **Keyboard accessibility across the suite**: interactive controls now claim their
  navigation/activation keys via `IsInputKey` (arrows, Home/End, PageUp/PageDown,
  Enter/Space, Escape, F4), render visible focus indicators, and scroll selections
  into view. Shared `KeyboardInput` helper in Core.
- **Shared theming foundation**: `TokenControl` base with semantic design tokens,
  ambient theme inheritance (`IAmbientThemeControl` / `AmbientThemeResolver`),
  `ThemeMode`/`DesignStyle` local overrides per control.
- **Packaging**: XML documentation files shipped in every package; `LICENSE.txt`,
  `icon.png`, and per-package `README.md` packed; `.snupkg` symbol packages;
  standardized metadata (title, authors, copyright, tags, release notes, repository
  links) across all publishable projects; `IsPackable=false` enforced on demo,
  sample, test, and frozen legacy projects.
- **Documentation**: `docs/usage/` — complete, compile-verified copy-paste examples
  for all 42 controls (6 category pages + index); `docs/nuget-publish-guide.md` —
  manual NuGet.org release walkthrough; `docs/media/` — 9 rendered PNGs + 5
  animated GIFs of the real controls (programmatically captured from the v2.0.0
  assemblies, no screen recording) with a final asset inventory; repository URLs
  standardized to `github.com/PodargusTech/Podargus.UI.Controls`; README
  visual-preview sections using NuGet-safe absolute `raw.githubusercontent.com`
  image URLs.

### Changed

- Version 2.0.0 across all publishable packages (assembly/file versions 2.0.0.0).
- `GenerateDocumentationFile` enabled solution-wide (`CS1591` suppressed while
  legacy XML docs are completed incrementally).
- Legacy standalone packages (`ModernButtons.WinForms` and the other nine) remain
  frozen and non-packable per ADR 0004; they are no longer published.

### Deprecated

- The nine v1 `[Obsolete]` shims (`ModernTrackBar.IsRoundOfValue`, `ShowConverSion`,
  `ConverSionVal`, `ConversionAbsVal`, `ConversionDivFact`, `ConvertkPaToInt`;
  `ModernDataGridView.RetrieveVirtualItem`, `GetRowDetailsHeight`, `DrawRowDetails`)
  remain available with drop-in replacements. Per ADR 0006 they are scheduled for
  removal in a future major release behind a binary-compatibility gate.

## [1.0.0] - 2026-12-26

### Added

- Initial flagship release consolidating the Podargus ecosystem (11 controls):
  `ModernDataGridView`, `ModernTabControl`, `ModernTextBox`, `ModernComboBox`,
  `ModernButton`, `ModernToggle`, `ModernTrackBar`, `ModernProgressRing`,
  `ModernExpander`, `AdvancedImageViewer`, and `ModernDialogs` (message boxes + toasts).
- Global Dark/Light theme routing and 5 premium design styles.
- Zero external dependencies; multi-targets .NET Framework 4.7.2/4.8 and .NET 6/8 Windows.
- Roslyn analyzers package (`Podargus.UI.Analyzers`, rules POD001–POD005).

[2.0.0]: https://github.com/PodargusTech/Podargus.UI.Controls/compare/v1.0.0...v2.0.0
[1.0.0]: https://github.com/PodargusTech/Podargus.UI.Controls/releases/tag/v1.0.0
