# Sliders, Pickers & Calendars

[← Usage examples index](README.md) · [Suite README](../../src/Podargus.UI.WinForms/README.md)

Controls: `ModernTrackBar`, `ModernRangeSlider`, `ModernColorPicker`, `ModernCalendar`,
`ModernDatePicker`, `ModernTimePicker`.

---

## ModernTrackBar

Ultra-smooth gradient slider with floating value tooltip and optional kPa conversion.

```csharp
using System;
using Podargus.UI.WinForms.TrackBar;
using Podargus.UI.WinForms.TrackBar.Enums;

var volume = new ModernTrackBar
{
    Location = new System.Drawing.Point(24, 24),
    Size = new System.Drawing.Size(260, 48),
    Minimum = 0,
    Maximum = 100,
    Value = 42,
    Unit = "%",
    RoundValue = true,
    SmallChange = 1,
    LargeChange = 10,
    LayoutMode = TrackBarLayoutMode.Expanded,
    Theme = ThemeMode.DarkMode,                 // TrackBar.Enums.ThemeMode
    Style = TrackBarAppearanceStyle.Standard    // Standard, Pill, Leaf, Hexagon, ...
};
volume.ValueChanged += (_, _) => Console.WriteLine($"Value: {volume.Value}");

this.Controls.Add(volume);
```

Conversion display (kPa-style):

```csharp
using Podargus.UI.WinForms.TrackBar;

var pressure = new ModernTrackBar
{
    Minimum = 0,
    Maximum = 5000,
    ShowConversion = true,
    ConversionAbsValue = 2475.0,
    ConversionDivFactor = 17.0
};
double converted = pressure.ConversionValue;
```

**Key properties**: `Value`/`Minimum`/`Maximum` (double), `Unit`, `RoundValue`,
`ShowConversion`, `ConversionAbsValue`, `ConversionDivFactor`, `ConversionValue` (read),
`SmallChange`, `LargeChange`, `LayoutMode` (`Expanded`/`Compact`), `Theme`, `Style`.
**Events**: `ValueChanged`.
**Keyboard**: ←/→ and ↑/↓ step (`SmallChange`), PageUp/PageDown (`LargeChange`), Home/End.

> ⚠️ The typo-named v1 members `IsRoundOfValue`, `ShowConverSion`, `ConverSionVal`,
> `ConversionAbsVal`, `ConversionDivFact`, and `ConvertkPaToInt` are `[Obsolete]`
> shims — use the names above.

---

## ModernRangeSlider

Dual-thumb range slider with cross-clamped bounds (v2, token-driven).

```csharp
using System;
using System.Drawing;
using Podargus.UI.WinForms.Core.Theming;
using Podargus.UI.WinForms.TrackBar;

var priceRange = new ModernRangeSlider
{
    Location = new Point(24, 24),
    Size = new Size(320, 44),
    Minimum = 0,
    Maximum = 1000,
    LowerValue = 200,
    UpperValue = 800,
    LargeChange = 50,
    ThemeMode = ThemeMode.Light
};
priceRange.RangeValueChanged += (_, e) =>
    Console.WriteLine($"Range: {e.LowerValue}–{e.UpperValue}");

this.Controls.Add(priceRange);
```

**Key properties**: `Minimum`, `Maximum`, `LowerValue`, `UpperValue` (auto cross-clamped),
`LargeChange`, `ActiveThumb` (0 = lower, 1 = upper), `ThemeMode`, `DesignStyle`.
**Events**: `RangeValueChanged` (`RangeSliderValueChangedEventArgs` with `LowerValue`/`UpperValue`).
**Keyboard**: ←/→/↑/↓ step, PageUp/PageDown large-step, Home/End jump, Tab switches thumb.

---

## ModernColorPicker

Color picker button with a swatch palette dropdown and hex readout (v2, token-driven).

```csharp
using System;
using System.Drawing;
using Podargus.UI.WinForms.Pickers;

var accent = new ModernColorPicker
{
    Location = new Point(24, 24),
    Size = new Size(170, 36),
    SelectedColor = Color.FromArgb(16, 185, 129)
};

// Optional: customize the palette (defaults to 8 swatches)
accent.Palette.Clear();
accent.Palette.Add(Color.FromArgb(0, 120, 212));
accent.Palette.Add(Color.FromArgb(16, 185, 129));
accent.Palette.Add(Color.FromArgb(239, 68, 68));
accent.Palette.Add(Color.FromArgb(20, 20, 24));

accent.ColorChanged += (_, e) =>
    Console.WriteLine($"New color: {e.Color}");

this.Controls.Add(accent);
```

**Key properties**: `SelectedColor`, `Palette` (`ObservableCollection<Color>`),
`DroppedDown`, `ThemeMode`, `DesignStyle`.
**Methods**: `OpenDropDown()`, `CloseDropDown()`.
**Events**: `ColorChanged` (`ColorChangedEventArgs.Color`).
**Keyboard**: F4 / Alt+↓ / Space / Enter open; arrows move the hot swatch; Enter/Space
select; Escape closes.

---

## ModernCalendar

Month-grid calendar with date bounds and keyboard navigation (v2, token-driven).

```csharp
using System;
using System.Drawing;
using Podargus.UI.WinForms.Calendar;
using Podargus.UI.WinForms.Core.Theming;

var calendar = new ModernCalendar
{
    Location = new Point(24, 24),
    Size = new Size(308, 280),
    DisplayMonth = new DateTime(2026, 12, 1),
    MinDate = new DateTime(2026, 1, 1),
    MaxDate = new DateTime(2026, 12, 31),
    ThemeMode = ThemeMode.Light
};
calendar.SelectedDate = new DateTime(2026, 12, 15);

calendar.SelectedDateChanged += (_, _) =>
    Console.WriteLine($"Selected: {calendar.SelectedDate:yyyy-MM-dd}");
calendar.DisplayMonthChanged += (_, _) =>
    Console.WriteLine($"Viewing: {calendar.DisplayMonth:yyyy-MM}");

this.Controls.Add(calendar);
```

**Key properties**: `SelectedDate` (`DateTime?`, time truncated), `DisplayMonth`,
`MinDate`, `MaxDate` (setting bounds clamps the selection and raises events),
`ThemeMode`, `DesignStyle`.
**Events**: `SelectedDateChanged`, `DisplayMonthChanged`.
**Methods**: `ChangeMonth(int delta)` (overflow-safe).
**Keyboard**: ←/→/↑/↓ move the date cursor (±1 day / ±7 days), PageUp/PageDown change
month, Enter/Space select.

---

## ModernDatePicker

Text field + dropdown calendar picker (v2, token-driven).

```csharp
using System;
using System.Drawing;
using Podargus.UI.WinForms.Calendar;

var dueDate = new ModernDatePicker
{
    Location = new Point(24, 24),
    Size = new Size(210, 34),
    MinDate = new DateTime(2026, 1, 1),
    MaxDate = new DateTime(2026, 12, 31),
    Value = new DateTime(2026, 12, 15)
};
dueDate.ValueChanged += (_, _) =>
    Console.WriteLine(dueDate.Value.HasValue
        ? $"Due: {dueDate.Value:yyyy-MM-dd}"
        : "Due: none");

this.Controls.Add(dueDate);
```

Programmatic control of the dropdown:

```csharp
using System;
using Podargus.UI.WinForms.Calendar;

var dueDate = new ModernDatePicker { Value = new DateTime(2026, 12, 15) }; // as above
dueDate.OpenCalendar();    // shows the hosted ModernCalendar
dueDate.CloseCalendar();
bool open = dueDate.DroppedDown;
```

**Key properties**: `Value` (`DateTime?`, clamped to bounds), `MinDate`, `MaxDate`,
`DroppedDown`, `ThemeMode`, `DesignStyle`.
**Events**: `ValueChanged` (also raised when bounds clamping changes the value).
**Keyboard**: F4 / Alt+↓ / Space / Enter open; Escape closes; arrows navigate inside the calendar.

---

## ModernTimePicker

Time picker with a dropdown option list at a configurable interval (v2, token-driven).

```csharp
using System;
using System.Drawing;
using Podargus.UI.WinForms.Calendar;

var shiftStart = new ModernTimePicker
{
    Location = new Point(24, 24),
    Size = new Size(160, 34),
    Minimum = new TimeSpan(6, 0, 0),
    Maximum = new TimeSpan(22, 0, 0),
    Interval = TimeSpan.FromMinutes(30),
    Format = "hh\\:mm",              // any standard time format
    Value = new TimeSpan(9, 30, 0)
};
shiftStart.ValueChanged += (_, _) => Console.WriteLine($"Start: {shiftStart.Value}");

this.Controls.Add(shiftStart);
```

**Key properties**: `Value` (`TimeSpan?`, clamped), `Minimum`, `Maximum`, `Interval`
(dropdown step, default 15 min, max 96 options), `Format`, `DroppedDown`,
`ThemeMode`, `DesignStyle`.
**Methods**: `OpenDropDown()`, `CloseDropDown()`.
**Events**: `ValueChanged`.
**Keyboard**: F4 / Alt+↓ / Space / Enter open; ↑/↓ step the value when closed;
PageUp/PageDown step by 4 intervals; arrows navigate the dropdown list; Escape closes.
