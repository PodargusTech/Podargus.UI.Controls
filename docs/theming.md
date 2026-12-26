---
title: Theming Guide
description: Master Podargus UI theming - ThemeManager, custom palettes, design styles, high contrast
ms.topic: conceptual
ms.prod: podargus-ui
ms.technology: winforms
---

# Theming Guide

Podargus UI provides a powerful, flexible theming system built around **semantic color tokens** and a global **ThemeManager**. This guide covers everything from basic usage to advanced customization.

## Architecture Overview

```
┌─────────────────────────────────────────────────────────────┐
│                    ThemeManager (Singleton)                 │
│  • CurrentMode (Light/Dark/Custom)                          │
│  • HighContrastMode (Off/WhiteOnBlack/BlackOnWhite)         │
│  • CurrentPalette (ThemePalette - 45+ semantic tokens)      │
│  • Auto-registration of IThemableControl                    │
│  • INotifyPropertyChanged for live updates                  │
└─────────────────────────────────────────────────────────────┘
                              │
                              ▼
┌─────────────────────────────────────────────────────────────┐
│                    ThemePalette (Immutable)                 │
│  Dictionary<string, Color> with 45+ semantic keys:         │
│  • Surface, SurfaceHover, SurfacePressed, SurfaceDisabled  │
│  • Background, BackgroundSecondary, BackgroundTertiary     │
│  • Border, BorderHover, BorderFocus, BorderDisabled        │
│  • TextPrimary, TextSecondary, TextDisabled                │
│  • Primary, PrimaryHover, PrimaryPressed, OnPrimary        │
│  • Success, Warning, Error, Info                           │
│  • Shadow, ShadowHover, FocusRing                          │
│  • Selection, SelectionText, Divider                       │
│  • ScrollbarTrack, ScrollbarThumb, ScrollbarThumbHover     │
│  • And more...                                             │
└─────────────────────────────────────────────────────────────┘
                              │
                              ▼
┌─────────────────────────────────────────────────────────────┐
│                    Controls (IThemableControl)              │
│  • ModernButton, ModernToggle, ModernTextBox, etc.         │
│  • Auto-register with ThemeManager on HandleCreated        │
│  • Override ApplyTheme(ThemePalette) for custom rendering  │
│  • Consume tokens via ThemeColors static accessors         │
└─────────────────────────────────────────────────────────────┘
```

## Quick Reference: Theme Tokens

### Surface Colors
| Token | Light | Dark | Purpose |
|-------|-------|------|---------|
| `surface` | `#FFFFFF` | `#1F2937` | Primary control background |
| `surface.hover` | `#F3F4F6` | `#374151` | Hover state |
| `surface.pressed` | `#E5E7EB` | `#4B5563` | Pressed/active |
| `surface.disabled` | `#F9FAFB` | `#111827` | Disabled state |
| `surface.elevated` | `#FFFFFF` | `#374151` | Cards, dropdowns, modals |

### Background Colors
| Token | Light | Dark | Purpose |
|-------|-------|------|---------|
| `background` | `#F8FAFC` | `#0F172A` | Main form background |
| `background.secondary` | `#F1F5F9` | `#1E293B` | Sidebars, panels |
| `background.tertiary` | `#E2E8F0` | `#334155` | Nested panels |

### Border Colors
| Token | Light | Dark | Purpose |
|-------|-------|------|---------|
| `border` | `#D1D5DB` | `#374151` | Default borders |
| `border.hover` | `#9CA3AF` | `#4B5563` | Hover borders |
| `border.focus` | `#3B82F6` | `#60A5FA` | Focused input |
| `border.disabled` | `#E5E7EB` | `#1F2937` | Disabled borders |

### Text Colors
| Token | Light | Dark | Purpose |
|-------|-------|------|---------|
| `text.primary` | `#111827` | `#F9FAFB` | Main text |
| `text.secondary` | `#4B5563` | `#D1D5DB` | Muted text |
| `text.disabled` | `#9CA3AF` | `#6B7280` | Disabled text |
| `text.on-primary` | `#FFFFFF` | `#FFFFFF` | Text on primary |
| `text.on-surface` | `#1F2937` | `#F3F4F6` | Text on surface |

### Brand/State Colors
| Token | Light | Dark | Purpose |
|-------|-------|------|---------|
| `primary` | `#2563EB` | `#3B82F6` | Primary actions |
| `primary.hover` | `#1D4ED8` | `#60A5FA` | Primary hover |
| `primary.pressed` | `#1E40AF` | `#2563EB` | Primary pressed |
| `success` | `#10B981` | `#34D399` | Success states |
| `warning` | `#F59E0B` | `#FBBF24` | Warnings |
| `error` | `#EF4444` | `#F87171` | Errors |
| `info` | `#3B82F6` | `#60A5FA` | Info |

---

## Using ThemeManager

### Global Theme Switching
```csharp
using Podargus.UI.WinForms.Theming;

// Switch entire application theme
ThemeManager.Instance.CurrentMode = ThemeMode.Dark;  // or ThemeMode.Light

// High contrast for accessibility
ThemeManager.Instance.HighContrastMode = HighContrastMode.WhiteOnBlack;
// or HighContrastMode.BlackOnWhite

// Custom palette (bypasses Light/Dark presets)
var custom = ThemePalette.CreateBuilder()
    .Set(ThemeColorKeys.Primary, "#FF6B35")
    .Set(ThemeColorKeys.Surface, "#1A1A2E")
    // ... more tokens
    .Build();
ThemeManager.Instance.SetCustomPalette(custom);
```

### Reacting to Theme Changes
```csharp
ThemeManager.Instance.PropertyChanged += (sender, e) =>
{
    if (e.PropertyName == nameof(ThemeManager.CurrentMode))
    {
        // Theme changed - refresh custom drawing
        myCustomControl.Invalidate();
    }
    else if (e.PropertyName == nameof(ThemeManager.HighContrastMode))
    {
        // High contrast toggled
        UpdateAccessibilityColors();
    }
};
```

### Manual Control Registration
```csharp
// For custom controls implementing IThemableControl
var myControl = new MyThemedControl();
ThemeManager.Instance.Register(myControl);

// Later, when disposing
ThemeManager.Instance.Unregister(myControl);

// Force all controls to refresh
ThemeManager.Instance.InvalidateAll();
```

---

## Design Styles (Presets)

Each control supports 5 design styles + Custom:

| Style | Aesthetic | Best For |
|-------|-----------|----------|
| `DashboardPremium` | Corporate slate, blue/cyan accents | Enterprise dashboards |
| `FluentGlass` | Windows 11 frosted glass, cyan | Modern Windows 11 apps |
| `MaterialFlat` | Material Design, purple/indigo | Cross-platform consistency |
| `SoftNeumorphic` | Organic embossed shadows, coral | Soft, friendly UIs |
| `Cyberpunk` | Industrial black, neon emerald | Dark-mode focused apps |
| `Custom` | Your exact hex colors | Brand compliance |

### Applying Styles
```csharp
// Per-control
btn.ColorStyle = ButtonDesignStyle.FluentGlass;
txt.Style = TextBoxStyle.MaterialFlat;

// Or via ThemeManager (if control auto-registered)
ThemeManager.Instance.CurrentMode = ThemeMode.Dark; // Uses default DashboardPremium
```

---

## Custom Palettes

### Building a Custom Palette
```csharp
using Podargus.UI.WinForms.Theming;

var brandPalette = ThemePalette.CreateBuilder()
    // Brand colors
    .Set(ThemeColorKeys.Primary, "#E31E24")      // Your brand red
    .Set(ThemeColorKeys.PrimaryHover, "#CC1A1E")
    .Set(ThemeColorKeys.PrimaryPressed, "#B3161B")
    .Set(ThemeColorKeys.OnPrimary, "#FFFFFF")
    
    // Surfaces
    .Set(ThemeColorKeys.Surface, "#FFFFFF")
    .Set(ThemeColorKeys.SurfaceHover, "#F5F5F5")
    .Set(ThemeColorKeys.SurfacePressed, "#EEEEEE")
    
    // Text
    .Set(ThemeColorKeys.TextPrimary, "#1A1A1A")
    .Set(ThemeColorKeys.TextSecondary, "#666666")
    
    // State
    .Set(ThemeColorKeys.Success, "#28A745")
    .Set(ThemeColorKeys.Warning, "#FFC107")
    .Set(ThemeColorKeys.Error, "#DC3545")
    .Set(ThemeColorKeys.Info, "#17A2B8")
    
    .Build();

ThemeManager.Instance.SetCustomPalette(brandPalette);
```

### Loading from JSON
```csharp
// theme.json
{
  "primary": "#E31E24",
  "primaryHover": "#CC1A1E",
  "surface": "#FFFFFF",
  "textPrimary": "#1A1A1A",
  // ... more tokens
}

// Load at startup
var json = File.ReadAllText("theme.json");
var palette = ThemePalette.FromDictionary(JsonSerializer.Deserialize<Dictionary<string, string>>(json)
    .ToDictionary(k => k.Key, v => ColorTranslator.FromHtml(v.Value)));
ThemeManager.Instance.SetCustomPalette(palette);
```

---

## High Contrast Mode

Podargus includes two built-in high contrast palettes meeting WCAG AA:

```csharp
// White on Black (for dark preference)
ThemeManager.Instance.HighContrastMode = HighContrastMode.WhiteOnBlack;

// Black on White (for light preference)  
ThemeManager.Instance.HighContrastMode = HighContrastMode.BlackOnWhite;

// Disable
ThemeManager.Instance.HighContrastMode = HighContrastMode.Off;
```

### Auto-detect OS Setting
```csharp
// Listen for OS high contrast changes
SystemEvents.UserPreferenceChanged += (s, e) =>
{
    if (e.Category == UserPreferenceCategory.Accessibility)
    {
        // Check SystemParameters.HighContrast
        // ThemeManager.Instance.HighContrastMode = SystemParameters.HighContrast 
        //     ? HighContrastMode.WhiteOnBlack : HighContrastMode.Off;
    }
};
```

---

## Consuming Theme Colors in Controls

### Static Accessors (Recommended)
```csharp
using Podargus.UI.WinForms.Theming;

protected override void OnPaint(PaintEventArgs e)
{
    var g = e.Graphics;
    
    // Direct token access
    using var bgBrush = new SolidBrush(ThemeColors.Surface);
    using var textBrush = new SolidBrush(ThemeColors.TextPrimary);
    using var borderPen = new Pen(ThemeColors.Border, 1);
    
    // With alpha
    var overlay = ThemeColors.WithAlpha(ThemeColors.Primary, 50);
    
    // Blend two theme colors
    var gradient = ThemeColors.Blend(ThemeColorKeys.Primary, ThemeColorKeys.Secondary, 0.5f);
}
```

### Dictionary Access (Dynamic Keys)
```csharp
var palette = ThemeManager.Instance.CurrentPalette;

if (palette.TryGetValue("custom.token", out var color))
{
    // Use color
}

// Or with fallback
var color = palette.Get("maybe.exists", Color.Gray);
```

---

## Creating Custom Themed Controls

### Implement IThemableControl
```csharp
using Podargus.UI.WinForms.Theming;

public class MyCustomControl : Control, IThemableControl
{
    public bool IsDisposed => IsDisposed;
    
    public MyCustomControl()
    {
        SetStyle(ControlStyles.UserPaint | 
                 ControlStyles.AllPaintingInWmPaint | 
                 ControlStyles.OptimizedDoubleBuffer, true);
    }
    
    public void ApplyTheme(ThemePalette palette)
    {
        // Consume theme tokens
        BackColor = palette[ThemeColorKeys.Surface];
        ForeColor = palette[ThemeColorKeys.TextPrimary];
        
        // Store for OnPaint
        _borderColor = palette[ThemeColorKeys.Border];
        _hoverColor = palette[ThemeColorKeys.SurfaceHover];
        
        Invalidate();
    }
    
    protected override void OnPaint(PaintEventArgs e)
    {
        base.OnPaint(e);
        // Use _borderColor, _hoverColor, etc.
    }
}
```

### Auto-registration
The base class `ThemableControlBase` handles auto-registration:
```csharp
public class MyControl : ThemableControlBase
{
    public MyControl()
    {
        AutoRegister = true; // Default
    }
    
    public override void ApplyTheme(ThemePalette palette)
    {
        base.ApplyTheme(palette); // Handles BackColor/ForeColor auto
        
        // Custom theme logic
        _accentColor = palette[ThemeColorKeys.Primary];
        Invalidate();
    }
}
```

---

## Theme Persistence

### Save User Preference
```csharp
// On theme change
ThemeManager.Instance.PropertyChanged += (s, e) =>
{
    if (e.PropertyName == nameof(ThemeManager.CurrentMode))
    {
        Properties.Settings.Default.ThemeMode = ThemeManager.Instance.CurrentMode.ToString();
        Properties.Settings.Default.Save();
    }
};

// On startup
if (Enum.TryParse(Properties.Settings.Default.ThemeMode, out ThemeMode mode))
{
    ThemeManager.Instance.CurrentMode = mode;
}
```

---

## Best Practices

| Do | Don't |
|----|-------|
| Use `ThemeColors` static accessors in `OnPaint` | Hardcode `Color.FromArgb(...)` |
| Set `ThemeManager.Instance.CurrentMode` once at startup | Set `Theme`/`Style` on every control individually |
| Use `ThemeColors.Blend()` for gradients | Calculate color math manually |
| Implement `IThemableControl` for custom controls | Subscribe to `PropertyChanged` on every control |
| Test both Light and Dark modes | Assume only one theme will be used |
| Test High Contrast mode | Ignore accessibility |

---

## Migration: From Hardcoded Colors

| Before | After |
|--------|-------|
| `BackColor = Color.FromArgb(30, 30, 40)` | `BackColor = ThemeColors.Surface` |
| `btn.ForeColor = Color.White` | `btn.ForeColor = ThemeColors.TextPrimary` |
| `g.DrawString(..., Brushes.Red)` | `g.DrawString(..., new SolidBrush(ThemeColors.Error))` |
| `pen.Color = Color.FromArgb(0, 120, 215)` | `pen.Color = ThemeColors.Primary` |

---

## Troubleshooting

| Symptom | Cause | Fix |
|---------|-------|-----|
| Controls don't update on theme change | Not registered | Ensure `AutoRegister = true` or call `ThemeManager.Register()` |
| Custom palette not applying | Wrong token keys | Use exact keys from `ThemeColorKeys` |
| High contrast not working | OS setting override | Check `SystemParameters.HighContrast` |
| Analyzer warns about missing Theme | Theme not set explicitly | Set `ThemeManager.CurrentMode` at startup |
| Colors wrong in Designer | Design-time vs runtime | Use `DesignMode` check in `ApplyTheme` |

---

## API Reference

- [ThemeManager](xref:Podargus.UI.WinForms.Theming.ThemeManager)
- [ThemePalette](xref:Podargus.UI.WinForms.Theming.ThemePalette)
- [ThemePaletteBuilder](xref:Podargus.UI.WinForms.Theming.ThemePaletteBuilder)
- [ThemeColors](xref:Podargus.UI.WinForms.Theming.ThemeColors)
- [ThemeColorKeys](xref:Podargus.UI.WinForms.Theming.ThemeColorKeys)
- [IThemableControl](xref:Podargus.UI.WinForms.Theming.IThemableControl)
- [ThemableControlBase](xref:Podargus.UI.WinForms.Theming.ThemableControlBase)
- [ThemeMode](xref:Podargus.UI.WinForms.Theming.ThemeMode)
- [HighContrastMode](xref:Podargus.UI.WinForms.Theming.HighContrastMode)