# Podargus.UI.WinForms.Core

Shared foundation for the [Podargus UI WinForms suite](https://www.nuget.org/packages/Podargus.UI.WinForms/):
semantic design tokens, theming infrastructure, rendering helpers, animation, DPI,
validation, and accessibility contracts. Zero runtime dependencies.

## What's inside

- **Design tokens & theming** — `DesignTokens`, `ThemeTokenResolver`, `ThemeManager`
  (global Dark/Light routing), `TokenControl` base class, and ambient theme
  inheritance (`IAmbientThemeControl`, `AmbientThemeResolver`).
- **Rendering** — anti-aliased GDI+ helpers (`GraphicsPathFactory`, `ColorUtilities`,
  `GraphicsQuality`).
- **Interaction** — shared control state tracking (`ControlStateTracker`) and keyboard
  input helpers (`KeyboardInput`).
- **Animation & DPI** — `AnimationScheduler` (single UI-thread ticker), `DpiHelper`.
- **Validation & accessibility** — `IValidatableControl`, `ValidationState`,
  `AccessibleStateHelper`.

## Installation

```bash
dotnet add package Podargus.UI.WinForms.Core
```

Most applications should install the flagship `Podargus.UI.WinForms` meta-package
instead, which references this library and every other module behind a compatibility
facade.

## Targets

`net472`, `net48`, `net6.0-windows`, `net8.0-windows` — Microsoft.WindowsDesktop.App /
System.Windows.Forms only.

## Links

- [Suite README & control catalog](https://github.com/PodargusTech/Podargus.UI.Controls/blob/master/src/Podargus.UI.WinForms/README.md)
- [Theming guide](https://github.com/PodargusTech/Podargus.UI.Controls/blob/master/docs/theming.md)
- [CHANGELOG](https://github.com/PodargusTech/Podargus.UI.Controls/blob/master/CHANGELOG.md)

## License

MIT
