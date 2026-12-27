# Podargus.UI.WinForms.Charts

Token-themed chart and gauge controls for the Podargus UI WinForms suite.

## Controls

- **ModernGauge**: Circular gauge with configurable min/max, value, and semantic zones.
- **ModernSpeedometer**: Speedometer-style gauge with needle animation and tick marks.
- **ModernSparkline**: Inline line chart for displaying trends in compact spaces.
- **ModernChart**: Basic charting control with line and bar series support.

## Installation

```bash
dotnet add package Podargus.UI.WinForms.Charts
```

## Dependencies

- `Podargus.UI.WinForms.Core` (design tokens, theming, rendering helpers)

## Usage

All controls support the Podargus theming system with `ThemeMode` and `DesignStyle` properties, and inherit ambient theme from parent controls.

```csharp
using Podargus.UI.WinForms.Charts;

var gauge = new ModernGauge
{
    Minimum = 0,
    Maximum = 100,
    Value = 75,
    ThemeMode = ThemeMode.Dark
};
```
