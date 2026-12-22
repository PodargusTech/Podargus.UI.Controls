---
title: Accessibility Guide
description: Make Podargus UI applications accessible - high contrast, keyboard navigation, screen readers
ms.topic: conceptual
ms.prod: podargus-ui
ms.technology: winforms
---

# Accessibility Guide

Podargus UI is designed with accessibility in mind. This guide covers built-in features and best practices for creating inclusive applications.

## Built-in Accessibility Features

### High Contrast Mode
Two WCAG AA compliant presets:

```csharp
// White on Black (for users preferring dark)
ThemeManager.Instance.HighContrastMode = HighContrastMode.WhiteOnBlack;

// Black on White (for users preferring light)
ThemeManager.Instance.HighContrastMode = HighContrastMode.BlackOnWhite;

// Auto-detect OS setting
SystemEvents.UserPreferenceChanged += (s, e) =>
{
    if (e.Category == UserPreferenceCategory.Accessibility)
    {
        ThemeManager.Instance.HighContrastMode = 
            SystemParameters.HighContrast ? HighContrastMode.WhiteOnBlack : HighContrastMode.Off;
    }
};
```

### Keyboard Navigation

| Control | Keys |
|---------|------|
| `ModernButton` | `Tab` focus, `Enter`/`Space` activate |
| `ModernToggle` | `Tab` focus, `Space` toggle |
| `ModernTextBox` | `Tab` focus, standard editing keys |
| `ModernTabControl` | `Tab` focus, `Left`/`Right` navigate tabs, `Ctrl+Tab` cycle |
| `ModernTrackBar` | `Tab` focus, `Left`/`Right` adjust, `Home`/`End` min/max |
| `ModernComboBox` | `Tab` focus, `Alt+Down` open, `Up`/`Down` navigate, `Enter` select, `Esc` close |
| `ModernDataGridView` | `Tab` focus, arrows navigate, `Enter` edit, `Ctrl+C` copy |

### Focus Indicators
All controls show a visible focus ring using `ThemeColors.FocusRing`:

```csharp
// Customize focus ring (in custom controls)
protected override void OnPaint(PaintEventArgs e)
{
    if (Focused)
    {
        using var pen = new Pen(ThemeColors.FocusRing, 2);
        var rect = ClientRectangle;
        rect.Inflate(-2, -2);
        e.Graphics.DrawRectangle(pen, rect);
    }
    base.OnPaint(e);
}
```

### Screen Reader Support

| Control | ARIA Role | Name | State |
|---------|-----------|------|-------|
| `ModernButton` | `button` | `Text` | `pressed` when down |
| `ModernToggle` | `checkbox` | `Text` | `checked`/`unchecked` |
| `ModernTextBox` | `textbox` | `PlaceholderText` or `AccessibleName` | `readonly` if applicable |
| `ModernTabControl` | `tablist` | `TabPage.Text` | `selected` on active |
| `ModernComboBox` | `combobox` | `AccessibleName` | `expanded` when open |
| `ModernProgressRing` | `progressbar` | `AccessibleName` | `value` 0-100 |

Set accessible names for controls without visible text:
```csharp
btnSearch.AccessibleName = "Search";
txtEmail.AccessibleName = "Email address";
```

### Scaling & DPI

All controls respect system DPI scaling:

```csharp
// In Program.cs (before Application.Run)
Application.SetHighDpiMode(HighDpiMode.PerMonitorV2);
Application.EnableVisualStyles();
Application.SetCompatibleTextRenderingDefault(false);
```

Test at 100%, 125%, 150%, 200% scaling.

---

## Best Practices

### Color Contrast
Podargus presets meet WCAG AA (4.5:1 for text, 3:1 for UI). For Custom styles:

```csharp
// Verify contrast ratio
public static float GetContrastRatio(Color fg, Color bg)
{
    var l1 = GetLuminance(fg);
    var l2 = GetLuminance(bg);
    return (Math.Max(l1, l2) + 0.05f) / (Math.Min(l1, l2) + 0.05f);
}

private static float GetLuminance(Color c)
{
    float rs = c.R / 255f, gs = c.G / 255f, bs = c.B / 255f;
    rs = rs <= 0.03928f ? rs / 12.92f : (float)Math.Pow((rs + 0.055f) / 1.055f, 2.4f);
    gs = gs <= 0.03928f ? gs / 12.92f : (float)Math.Pow((gs + 0.055f) / 1.055f, 2.4f);
    bs = bs <= 0.03928f ? bs / 12.92f : (float)Math.Pow((bs + 0.055f) / 1.055f, 2.4f);
    return 0.2126f * rs + 0.7152f * gs + 0.0722f * bs;
}
```

### Keyboard-Only Testing
1. Unplug mouse
2. Navigate entire app with `Tab`, `Shift+Tab`, arrows
3. Verify all interactive elements reachable
4. Verify focus order is logical
5. Verify focus visible at all times

### Screen Reader Testing
1. Enable **Narrator** (Win+Ctrl+Enter) or **NVDA** (free)
2. Navigate app, verify:
   - Control names announced
   - States announced (checked, selected, expanded)
   - Instructions/errors announced
3. Test with **VoiceOver** (Mac) if cross-platform

### Reduced Motion
Respect `SystemParameters.MinimizeAnimation`:

```csharp
// In custom controls
protected override void OnPaint(PaintEventArgs e)
{
    if (!SystemParameters.MinimizeAnimation)
    {
        // Run animations
    }
    else
    {
        // Jump to final state
    }
}
```

---

## WCAG 2.1 Checklist

| Criterion | Level | Podargus Support |
|-----------|-------|------------------|
| 1.1.1 Non-text Content | A | ✅ Icons have accessible names |
| 1.3.1 Info and Relationships | A | ✅ Semantic roles, labels |
| 1.3.3 Sensory Characteristics | A | ✅ Not shape-only |
| 1.4.1 Use of Color | A | ✅ Color + shape/text |
| 1.4.3 Contrast (Minimum) | AA | ✅ Presets meet 4.5:1 |
| 1.4.4 Resize Text | AA | ✅ DPI scaling |
| 1.4.10 Reflow | AA | ✅ Responsive layout |
| 1.4.11 Non-text Contrast | AA | ✅ Focus rings 3:1 |
| 1.4.13 Content on Hover/Focus | AA | ✅ Tooltips accessible |
| 2.1.1 Keyboard | A | ✅ All controls |
| 2.1.2 No Keyboard Trap | A | ✅ Tab exits |
| 2.1.4 Character Key Shortcuts | A | ✅ No conflicts |
| 2.4.3 Focus Order | A | ✅ Logical Tab order |
| 2.4.7 Focus Visible | AA | ✅ Focus rings |
| 3.2.1 On Focus | A | ✅ No auto-actions |
| 3.2.2 On Input | A | ✅ No auto-submit |
| 3.3.2 Labels or Instructions | A | ✅ Placeholders, labels |
| 4.1.2 Name, Role, Value | A | ✅ UIA properties |

---

## Testing Tools

| Tool | Purpose |
|------|---------|
| **Accessibility Insights** (Windows) | Automated + manual testing |
| **NVDA** (Free) | Screen reader testing |
| **Narrator** (Built-in) | Quick Windows testing |
| **Colour Contrast Analyser** (TPGi) | Contrast verification |
| **axe-core** | Automated CI testing |

---

## Common Issues & Fixes

| Issue | Fix |
|-------|-----|
| Focus ring not visible | Ensure `Focused` check in `OnPaint`, use `ThemeColors.FocusRing` |
| Screen reader silent on custom control | Implement `IRawElementProviderFragment` or set `AccessibleName/Role` |
| Tab order wrong | Set `TabIndex` explicitly, use `ContainerControl` for groups |
| High contrast not applying | Call `ThemeManager.Instance.InvalidateAll()` after mode change |
| Animations cause seizures | Check `SystemParameters.MinimizeAnimation` |

---

## Resources

- [WCAG 2.1 Guidelines](https://www.w3.org/WAI/WCAG21/quickref/)
- [Windows Accessibility](https://learn.microsoft.com/en-us/windows/apps/design/accessibility/)
- [UI Automation](https://learn.microsoft.com/en-us/dotnet/framework/ui-automation/)
- [WinForms Accessibility](https://learn.microsoft.com/en-us/dotnet/desktop/winforms/advanced/accessibility-in-windows-forms)