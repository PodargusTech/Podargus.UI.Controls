---
title: ModernButton
description: Hardware-accelerated, themed button with 10 shapes, animations, and full customization
ms.topic: reference
ms.prod: podargus-ui
ms.technology: winforms
---

# ModernButton

A hardware-accelerated, anti-aliased button replacement with 10 geometric shapes, smooth animations, and a powerful layout engine supporting `TextImageRelation`, `ImageAlign`, and `TextAlign`.

## Namespace
`Podargus.UI.WinForms.Button`

## Quick Start

```csharp
using Podargus.UI.WinForms.Button;
using Podargus.UI.WinForms.Button.Enums;

var btn = new ModernButton
{
    Text = "Deploy",
    Theme = ThemeMode.Dark,
    ColorStyle = ButtonDesignStyle.FluentGlass,
    IsPrimary = true,
    Size = new Size(160, 42)
};

btn.Click += (s, e) => DeploySystem();
```

## Properties

### Core Properties

| Property | Type | Default | Description |
|----------|------|---------|-------------|
| `Text` | `string` | `""` | Button text (supports `TextImageRelation`) |
| `Theme` | `ThemeMode` | `Light` | `Dark` or `Light` |
| `ColorStyle` | `ButtonDesignStyle` | `DashboardPremium` | Visual preset (see below) |
| `Style` | `ButtonAppearanceStyle` | `Standard` | Shape (see below) |
| `IsPrimary` | `bool` | `false` | Applies primary accent coloring |
| `Image` | `Image` | `null` | Optional icon/image |
| `TextImageRelation` | `TextImageRelation` | `Overlay` | Text/image layout |
| `ImageAlign` | `ContentAlignment` | `MiddleCenter` | Image alignment |
| `TextAlign` | `ContentAlignment` | `MiddleCenter` | Text alignment |

### Shape & Appearance

| Property | Type | Default | Description |
|----------|------|---------|-------------|
| `BorderRadius` | `int` | `8` | Corner radius (0 = square) |
| `BorderWidth` | `float` | `0` | Border thickness |
| `Shape` | `ButtonAppearanceStyle` | `Standard` | **10 shapes**: `Standard`, `Pill`, `Leaf`, `CutCorners`, `Hexagon`, `TearDrop`, `Trapezoid`, `Underline`, `Ghost`, `Elevated3D` |

### Color Overrides (`ColorStyle = ButtonDesignStyle.Custom`)

| Property | Type | Description |
|----------|------|-------------|
| `CustomPrimaryColor` | `Color` | Primary accent/background color |
| `CustomHoverColor` | `Color` | Hover background |
| `CustomPressedColor` | `Color` | Pressed background |
| `CustomDisabledColor` | `Color` | Disabled background/text tint |
| `CustomTextColor` | `Color` | Normal text color |
| `CustomHoverTextColor` | `Color` | Hover text color |
| `CustomPressedTextColor` | `Color` | Pressed text color |
| `CustomDisabledTextColor` | `Color` | Disabled text color |
| `CustomBorderColor` | `Color` | Normal border color |
| `CustomHoverBorderColor` | `Color` | Hover border color |
| `CustomPressedBorderColor` | `Color` | Pressed border color |

### Events

| Event | Description |
|-------|-------------|
| `Click` | Standard click event |
| `MouseEnter` / `MouseLeave` | Hover tracking |

## Design Styles

| Style | Appearance |
|-------|------------|
| `DashboardPremium` | Corporate slate, blue/cyan accents |
| `FluentGlass` | Frosted glass, cyan hover |
| `MaterialFlat` | Flat material, purple/indigo |
| `SoftNeumorphic` | Embossed shadows, coral |
| `Cyberpunk` | Neon emerald, dark industrial |
| `Custom` | Full manual color control |

## Shape Gallery

```
Standard      ████████████
Pill          ██████████████
Leaf          █████████████
CutCorners    █████████████
Hexagon       ██████████████
TearDrop      █████████████
Trapezoid     █████████████
Underline     █████████████
Ghost         █████████████
Elevated3D    ███████████████
```

## Layout Engine

ModernButton fully supports standard WinForms layout properties:

```csharp
btn.TextImageRelation = TextImageRelation.ImageBeforeText;
btn.ImageAlign = ContentAlignment.MiddleLeft;
btn.TextAlign = ContentAlignment.MiddleRight;
btn.Image = Properties.Resources.SaveIcon;
btn.Padding = new Padding(12, 8, 12, 8);  // Respected!
```

## Animations

- **Hover**: Smooth color transition (150ms ease-out)
- **Press**: Scale-down + color shift (100ms)
- **Focus**: Glow ring expansion (200ms)
- **Disabled**: Auto-grayscale (instant)

All animations run at 60 FPS on UI thread.

## Accessibility

- **Keyboard**: `Tab` focus, `Enter`/`Space` activation
- **Focus Ring**: Visible `ThemeColors.FocusRing` glow
- **High Contrast**: Auto-adapts to `ThemeManager.HighContrastMode`
- **Screen Readers**: Standard `Button` role, `Text` as name

## Examples

### Primary Action Button
```csharp
var btnSave = new ModernButton
{
    Text = "Save Changes",
    IsPrimary = true,
    ColorStyle = ButtonDesignStyle.DashboardPremium,
    Size = new Size(180, 44)
};
```

### Icon + Text
```csharp
var btnExport = new ModernButton
{
    Text = "Export PDF",
    Image = Properties.Resources.PdfIcon,
    TextImageRelation = TextImageRelation.ImageBeforeText,
    ImageAlign = ContentAlignment.MiddleLeft,
    TextAlign = ContentAlignment.MiddleRight,
    Padding = new Padding(16, 8, 16, 8)
};
```

### Ghost Style (Outline Only)
```csharp
var btnCancel = new ModernButton
{
    Text = "Cancel",
    Style = ButtonAppearanceStyle.Ghost,
    Theme = ThemeMode.Dark,
    BorderWidth = 2,
    BorderRadius = 6
};
```

### Elevated 3D
```csharp
var btnAction = new ModernButton
{
    Text = "Launch",
    Style = ButtonAppearanceStyle.Elevated3D,
    IsPrimary = true,
    Size = new Size(200, 56)
};
```

## Analyzer Rules

| Rule | Trigger |
|------|---------|
| POD001 | Missing `Theme` property |
| POD002 | Missing `Style` property |
| POD003 | `Style=Custom` without custom colors |

## Migration from Standard Button

| Standard | Podargus |
|----------|----------|
| `FlatStyle = FlatStyle.Flat` | Always owner-drawn |
| `FlatAppearance.BorderSize = 0` | `BorderWidth = 0` |
| `BackColor` | `Style` + `Theme` |
| `FlatAppearance.MouseOverBackColor` | `CustomHoverColor` (Custom only) |

## Performance Notes

- **Zero allocations** per frame during animations
- **60 FPS** via `Timer` (16ms interval)
- **Double-buffered** by default
- **GPU-accelerated** via GDI+ (no DirectX/OpenGL required)

## See Also

- [ModernToggle](modern-toggle.md)
- [ModernProgressRing](modern-progress-ring.md)
- [Theming Guide](../theming.md)
- [Analyzers Reference](../analyzers.md)