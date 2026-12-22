---
title: ModernToggle
description: 60 FPS animated toggle switch replacing legacy CheckBox
ms.topic: reference
ms.prod: podargus-ui
ms.technology: winforms
---

# ModernToggle

An animated, hardware-accelerated toggle switch replacement for CheckBox with 60 FPS sliding animation and full theme support.

## Namespace
`Podargus.UI.WinForms.Toggle`

## Quick Start

```csharp
using Podargus.UI.WinForms.Toggle;
using Podargus.UI.WinForms.Toggle.Enums;

var tog = new ModernToggle
{
    Text = "Enable Feature",
    Theme = ThemeMode.Dark,
    Style = ToggleStyle.DashboardPremium,
    Checked = true,
    Size = new Size(60, 30)
};

tog.CheckedChanged += (s, e) => UpdateFeature(tog.Checked);
```

## Properties

### Core Properties

| Property | Type | Default | Description |
|----------|------|---------|-------------|
| `Checked` | `bool` | `false` | Toggle state |
| `Text` | `string` | `""` | Label text (right of toggle) |
| `Theme` | `ThemeMode` | `Dark` | `Dark` or `Light` |
| `Style` | `ToggleStyle` | `DashboardPremium` | Visual preset |

### Design Styles

| Style | Appearance |
|-------|------------|
| `DashboardPremium` | Corporate slate, blue thumb |
| `FluentGlass` | Frosted track, cyan thumb |
| `MaterialFlat` | Flat material, purple thumb |
| `SoftNeumorphic` | Soft shadows, coral thumb |
| `Cyberpunk` | Neon emerald thumb |
| `Custom` | Full manual color control |

### Color Overrides (Style = Custom)

| Property | Type | Description |
|----------|------|-------------|
| `CustomOnColor` | `Color` | Active track color |
| `CustomOffColor` | `Color` | Inactive track color |
| `CustomThumbColor` | `Color` | Thumb knob color |

## Events

| Event | Description |
|-------|-------------|
| `CheckedChanged` | Fires when `Checked` changes |

## Animation

- **60 FPS** easing (0.32 factor ease-out)
- **Direction**: Left (off) → Right (on)
- **Duration**: ~200ms to complete
- **Interruptible**: Mid-animation direction changes smoothly

## Accessibility

- **Keyboard**: `Space` toggles, `Tab` navigation
- **Focus**: Visible `ThemeColors.FocusRing` glow
- **Screen Readers**: `CheckBox` role, `Text` as name, `Checked` as state
- **High Contrast**: Auto-adapts

## Examples

### Basic Toggle
```csharp
var togDarkMode = new ModernToggle
{
    Text = "Dark Mode",
    Checked = true,
    Style = ToggleStyle.DashboardPremium,
    Location = new Point(20, 20)
};

togDarkMode.CheckedChanged += (s, e) => 
    ThemeManager.Instance.CurrentMode = togDarkMode.Checked ? ThemeMode.Dark : ThemeMode.Light;
```

### Settings Panel
```csharp
var panel = new FlowLayoutPanel { FlowDirection = FlowDirection.TopDown, AutoSize = true };

var settings = new[]
{
    ("Notifications", true),
    ("Auto-save", true),
    ("Dark Mode", false),
    ("Analytics", true)
};

foreach (var (name, enabled) in settings)
{
    var tog = new ModernToggle
    {
        Text = name,
        Checked = enabled,
        Style = ToggleStyle.DashboardPremium,
        Width = 300
    };
    tog.CheckedChanged += (s, e) => SaveSetting(name, tog.Checked);
    panel.Controls.Add(tog);
}

this.Controls.Add(panel);
```

### Custom Colors
```csharp
var tog = new ModernToggle
{
    Style = ToggleStyle.Custom,
    CustomOnColor = Color.FromArgb(0, 200, 100),   // Green
    CustomOffColor = Color.FromArgb(80, 80, 90),   // Dark gray
    CustomThumbColor = Color.White
};
```

## Analyzer Rules

| Rule | Trigger |
|------|---------|
| POD001 | Missing `Theme` |
| POD002 | Missing `Style` |
| POD003 | `Style=Custom` without `CustomOnColor`/`CustomOffColor`/`CustomThumbColor` |

## Migration from CheckBox

| Standard | Podargus |
|----------|----------|
| `Checked` | `Checked` |
| `Text` | `Text` |
| `CheckAlign` | N/A (fixed layout) |
| `Appearance` | `Style` enum |
| `ThreeState` | N/A (bool only) |

## See Also

- [ModernButton](modern-button.md)
- [ModernProgressRing](modern-progress-ring.md)
- [Theming Guide](../theming.md)