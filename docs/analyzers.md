---
title: Roslyn Analyzers Reference
description: Complete reference for Podargus UI analyzers (POD001-POD005)
ms.topic: reference
ms.prod: podargus-ui
ms.technology: winforms
---

# Roslyn Analyzers Reference

The `Podargus.UI.Analyzers` package provides 5 Roslyn analyzers that catch common misuses of Podargus UI controls at compile time.

## Installation

```bash
dotnet add package Podargus.UI.Analyzers
```

Requires:
- `<Nullable>enable</Nullable>` in your `.csproj`
- `Podargus.UI.WinForms` package referenced

## Rules Summary

| Rule ID | Title | Severity | Category | Auto-fix |
|---------|-------|----------|----------|----------|
| **POD001** | Missing Theme assignment | Warning | Usage | ❌ |
| **POD002** | Missing Style assignment | Warning | Usage | ❌ |
| **POD003** | Custom Style requires colors | Warning | Usage | ❌ |
| **POD004** | Nullable context required | Info | Usage | ❌ |
| **POD005** | Consider ThemeManager | Info | Design | ❌ |

---

## POD001: Missing Theme Assignment

**Severity**: Warning  
**Message**: `Podargus control '{0}' should have explicit Theme property set (Dark or Light)`

### What it catches
Object creation of any Podargus control without explicit `Theme` property in the object initializer.

### Why it matters
Without explicit Theme, controls may render inconsistently across your application, especially when mixed with global `ThemeManager` settings.

### Examples

```csharp
// ❌ Triggers POD001
var btn = new ModernButton { Text = "Click" };

// ✅ Passes
var btn = new ModernButton { Text = "Click", Theme = ThemeMode.Dark };

// ✅ Also passes (using ThemeManager global)
ThemeManager.Instance.CurrentMode = ThemeMode.Dark;
var btn = new ModernButton { Text = "Click" }; // Still warns - be explicit
```

### Fix
Always set `Theme` explicitly in object initializers:
```csharp
var btn = new ModernButton 
{ 
    Text = "Deploy", 
    Theme = ThemeMode.Dark,  // or ThemeMode.Light
    ColorStyle = ButtonDesignStyle.DashboardPremium 
};
```

---

## POD002: Missing Style Assignment

**Severity**: Warning  
**Message**: `Podargus control '{0}' should have explicit Style property set`

### What it catches
Object creation of any Podargus control without explicit `Style` property in the object initializer.

### Why it matters
Without explicit Style, controls fall back to default styling which may not match your application's design language.

### Examples

```csharp
// ❌ Triggers POD002
var btn = new ModernButton { Theme = ThemeMode.Dark };

// ✅ Passes
var btn = new ModernButton 
{ 
    Theme = ThemeMode.Dark, 
    ColorStyle = ButtonDesignStyle.FluentGlass 
};

// ✅ Also passes with Custom (but then POD003 applies)
var btn = new ModernButton 
{ 
    Theme = ThemeMode.Dark, 
    ColorStyle = ButtonDesignStyle.Custom,
    CustomBorderColor = Color.Blue,
    // ... other custom colors
};
```

### Fix
Always set `Style` explicitly:
```csharp
var btn = new ModernButton 
{ 
    Theme = ThemeMode.Dark, 
    ColorStyle = ButtonDesignStyle.DashboardPremium  // or your preferred style
};
```

---

## POD003: Custom Style Requires Colors

**Severity**: Warning  
**Message**: `Control '{0}' uses Style=Custom but is missing custom color property assignments`

### What it catches
When `Style = Custom` is set but none of the custom color override properties are assigned.

### Why it matters
`Style=Custom` enables full manual color control. Without explicit color overrides, the control falls back to default colors, defeating the purpose of Custom mode.

### Custom Color Properties by Control

| Control | Required Custom Properties |
|---------|---------------------------|
| `ModernButton` | `CustomBorderColor`, `CustomBackColor`, `CustomHoverColor`, `CustomSelectedColor`, `CustomTextColor`, `CustomDisabledColor`, `CustomArrowColor` |
| `ModernToggle` | `CustomOnColor`, `CustomOffColor`, `CustomThumbColor` |
| `ModernProgressRing` | `CustomProgressColor`, `CustomBackgroundColor`, `CustomTextColor` |
| `ModernTextBox` | `CustomBorderColor`, `CustomBackColor`, `CustomFocusColor`, `CustomTextColor`, `CustomPlaceholderColor` |
| `ModernTabControl` | `CustomSelectedColor`, `CustomHoverColor`, `CustomTextColor`, `CustomBorderColor` |
| `ModernTrackBar` | `CustomTrackerGradientStart`, `CustomTrackerGradientEnd`, `CustomTrackEmptyColor`, `CustomThumbColor`, `CustomThumbBorderColor`, `CustomValueTextColor`, `CustomMinMaxTextColor` |
| `ModernComboBox` | `CustomBorderColor`, `CustomBackColor`, `CustomHoverColor`, `CustomSelectedColor`, `CustomTextColor`, `CustomDisabledColor`, `CustomArrowColor` |

### Examples

```csharp
// ❌ Triggers POD003 - Custom style but no colors
var btn = new ModernButton
{
    Theme = ThemeMode.Dark,
    ColorStyle = ButtonDesignStyle.Custom
};

// ✅ Passes - Custom colors provided
var btn = new ModernButton
{
    Theme = ThemeMode.Dark,
    ColorStyle = ButtonDesignStyle.Custom,
    CustomBorderColor = Color.FromArgb(100, 100, 120),
    CustomBackColor = Color.White,
    CustomHoverColor = Color.FromArgb(240, 240, 250),
    CustomSelectedColor = Color.DodgerBlue,
    CustomTextColor = Color.FromArgb(30, 30, 40),
    CustomDisabledColor = Color.FromArgb(180, 180, 190),
    CustomArrowColor = Color.FromArgb(80, 80, 100)
};
```

### Fix
Provide all required custom color properties when using `Style = Custom`:
```csharp
var btn = new ModernButton
{
    Theme = ThemeMode.Dark,
    ColorStyle = ButtonDesignStyle.Custom,
    CustomBorderColor = Color.FromArgb(100, 100, 120),
    CustomBackColor = Color.White,
    CustomHoverColor = Color.FromArgb(240, 240, 250),
    CustomSelectedColor = Color.DodgerBlue,
    CustomTextColor = Color.FromArgb(30, 30, 40),
    CustomDisabledColor = Color.FromArgb(180, 180, 190),
    CustomArrowColor = Color.FromArgb(80, 80, 100)
};
```

> **Tip**: Copy the default theme colors from `ThemePresets.Light` or `ThemePresets.Dark` as a starting point, then modify only what you need.

---

## POD004: Nullable Context Required

**Severity**: Info  
**Message**: `File containing Podargus control '{0}' should have nullable reference types enabled`

### What it catches
Files that use Podargus controls but have nullable reference types disabled (`#nullable disable` or `<Nullable>disable</Nullable>`).

### Why it matters
Podargus UI libraries are built with nullable reference types enabled. Using them without nullable context can lead to:
- Missed null-check warnings
- Runtime NullReferenceExceptions
- Incomplete IDE IntelliSense

### Examples

```csharp
// ❌ Triggers POD004 - nullable disabled
#nullable disable
var btn = new ModernButton { Theme = ThemeMode.Dark };

// ✅ Passes - nullable enabled (default in modern projects)
var btn = new ModernButton { Theme = ThemeMode.Dark };

// ✅ Passes - explicit enable
#nullable enable
var btn = new ModernButton { Theme = ThemeMode.Dark };
```

### Fix
Enable nullable reference types in your project file:
```xml
<PropertyGroup>
  <Nullable>enable</Nullable>
</PropertyGroup>
```

Or per-file:
```csharp
#nullable enable
// Your code here
```

---

## POD005: Consider ThemeManager

**Severity**: Info  
**Message**: `Multiple Podargus controls set Theme individually; consider using ThemeManager.Instance.CurrentMode for global theme switching`

### What it catches
When more than 3 Podargus controls in a compilation set their `Theme` property individually instead of using the global `ThemeManager`.

### Why it matters
Setting Theme on each control individually:
- Creates maintenance burden when changing themes
- Prevents runtime theme switching
- Increases code duplication
- Makes high-contrast mode harder to implement

### Examples

```csharp
// ❌ Triggers POD005 (4 controls with individual Theme)
var btn1 = new ModernButton { Theme = ThemeMode.Dark, ColorStyle = ButtonDesignStyle.DashboardPremium };
var btn2 = new ModernButton { Theme = ThemeMode.Dark, ColorStyle = ButtonDesignStyle.DashboardPremium };
var btn3 = new ModernButton { Theme = ThemeMode.Dark, ColorStyle = ButtonDesignStyle.DashboardPremium };
var btn4 = new ModernButton { Theme = ThemeMode.Dark, ColorStyle = ButtonDesignStyle.DashboardPremium };

// ✅ Passes - Use ThemeManager
ThemeManager.Instance.CurrentMode = ThemeMode.Dark;

var btn1 = new ModernButton { ColorStyle = ButtonDesignStyle.DashboardPremium };
var btn2 = new ModernButton { ColorStyle = ButtonDesignStyle.DashboardPremium };
var btn3 = new ModernButton { ColorStyle = ButtonDesignStyle.DashboardPremium };
var btn4 = new ModernButton { ColorStyle = ButtonDesignStyle.DashboardPremium };

// Controls auto-register with ThemeManager and update on theme change
```

### Fix
Set global theme once at application startup:
```csharp
// Program.cs or App.xaml.cs
ThemeManager.Instance.CurrentMode = ThemeMode.Dark; // or Light

// Remove individual Theme assignments from controls
var btn = new ModernButton 
{ 
    ColorStyle = ButtonDesignStyle.DashboardPremium 
    // Theme inherited from ThemeManager
};
```

---

## Configuration

### EditorConfig
Configure severity in `.editorconfig`:
```ini
[*.cs]
# Disable POD005 (ThemeManager suggestion)
dotnet_diagnostic.POD005.severity = none

# Make POD001 an error instead of warning
dotnet_diagnostic.POD001.severity = error

# Suppress POD004 in test files
[*Tests*.cs]
dotnet_diagnostic.POD004.severity = none
```

### Suppress with Pragmas
```csharp
#pragma warning disable POD001
var btn = new ModernButton { Text = "Legacy - no theme" };
#pragma warning restore POD001

// Or for specific line
var btn = new ModernButton { Text = "No style" }; // POD002 OK here
```

### Suppress with Attributes
```csharp
[System.Diagnostics.CodeAnalysis.SuppressMessage("Usage", "POD003:Custom Style requires colors")]
var btn = new ModernButton { ColorStyle = ButtonDesignStyle.Custom }; // Intentional for dynamic theming
```

---

## Integration with CI/CD

### GitHub Actions
```yaml
- name: Run Analyzers
  run: dotnet build --warnaserror
```

### GitHub Actions with SARIF
```yaml
- name: Run Analyzers with SARIF
  run: |
    dotnet build --warnaserror --no-restore
    dotnet format --verify-no-changes
```

---

## Troubleshooting

| Issue | Solution |
|-------|----------|
| Analyzers not running | Ensure `<Nullable>enable</Nullable>` in `.csproj` |
| False positives on generated code | Add `#pragma warning disable` or configure `generated_code` in `.editorconfig` |
| POD005 fires on 2 controls | Threshold is 3; adjust or suppress if intentional |
| Analyzer not loading | Rebuild solution; check `Podargus.UI.Analyzers` package version |
| POD003 on dynamic colors | Suppress with `#pragma` if colors set at runtime |

---

## Extending Analyzers

Want to add custom rules? The analyzer project is at `src/Podargus.UI.Analyzers/`. Key files:

- `PodargusUIAnalyzers.cs` — All 5 rules implementation
- `PodargusUIAnalyzers.csproj` — Package configuration
- `README.md` — This documentation

To add a new rule:
1. Create new class inheriting `DiagnosticAnalyzer`
2. Register in `Initialize()` with `RegisterSyntaxNodeAction`
3. Add diagnostic descriptor with unique ID (POD006+)
4. Update this documentation

---

## Related Documentation

- [Getting Started](getting-started.md) — Install and configure analyzers
- [Theming Guide](theming.md) — ThemeManager, custom palettes
- [Migration Guide](migration.md) — From standard WinForms