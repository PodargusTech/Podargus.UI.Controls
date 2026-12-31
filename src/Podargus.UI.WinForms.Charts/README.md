# Podargus.UI.WinForms.Charts

Token-themed chart and gauge controls for
[Podargus UI WinForms](https://www.nuget.org/packages/Podargus.UI.WinForms/)
applications. Dark/Light theming with 5 design styles, hardware-accelerated GDI+
rendering, zero runtime dependencies beyond `Podargus.UI.WinForms.Core`.

## Controls

- **`ModernGauge`** — circular gauge with configurable minimum/maximum, start/sweep
  angles, thickness, and unit label.
- **`ModernSpeedometer`** — speedometer-style gauge with an animated needle,
  major/minor tick marks, and value readout.
- **`ModernSparkline`** — compact inline line or bar chart for showing trends.
- **`ModernChart`** — line and bar chart with multiple series, grid, title, and
  automatic series coloring plus legend.

## Installation

```bash
dotnet add package Podargus.UI.WinForms.Charts
```

Most applications should install the flagship `Podargus.UI.WinForms` meta-package
instead, which references this library behind a compatibility facade.

## Usage

All controls consume the Podargus theming system and inherit ambient themes from
parent controls:

```csharp
using Podargus.UI.WinForms.Charts;
using Podargus.UI.WinForms.Core.Theming;

var gauge = new ModernGauge
{
    Minimum = 0,
    Maximum = 100,
    Value = 72,
    Unit = "%",
    ThemeMode = ThemeMode.Dark
};
```

## Targets

`net472`, `net48`, `net6.0-windows`, `net8.0-windows`.

## Links

- [Suite README & quick start](https://github.com/PodargusTech/Podargus.UI.Controls/blob/master/src/Podargus.UI.WinForms/README.md)
- [CHANGELOG](https://github.com/PodargusTech/Podargus.UI.Controls/blob/master/CHANGELOG.md)

## License

MIT
