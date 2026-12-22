# Podargus UI Analyzers

Roslyn analyzers for Podargus UI WinForms controls that catch common misuses at compile time.

## Installation

```bash
dotnet add package Podargus.UI.Analyzers
```

Or via Package Manager Console:
```powershell
Install-Package Podargus.UI.Analyzers
```

## Rules

| Rule ID | Title | Severity | Description |
|---------|-------|----------|-------------|
| **POD001** | Missing Theme assignment | Warning | Podargus controls should have explicit `Theme` property set (Dark or Light) |
| **POD002** | Missing Style assignment | Warning | Podargus controls should have explicit `Style` property set |
| **POD003** | Custom Style requires colors | Warning | When using `Style=Custom`, all custom color properties must be set |
| **POD004** | Nullable context required | Info | Files using Podargus controls should have nullable reference types enabled |
| **POD005** | Consider ThemeManager | Info | Multiple controls setting Theme individually; consider global ThemeManager |

## Examples

### POD001 - Missing Theme
```csharp
// ❌ Warning: Theme not set
var btn = new ModernButton { Text = "Click" };

// ✅ OK: Theme explicitly set
var btn = new ModernButton { Text = "Click", Theme = ThemeMode.Dark };
```

### POD002 - Missing Style
```csharp
// ❌ Warning: Style not set
var btn = new ModernButton { Theme = ThemeMode.Dark };

// ✅ OK: Style explicitly set
var btn = new ModernButton { Theme = ThemeMode.Dark, Style = ButtonDesignStyle.FluentGlass };
```

### POD003 - Custom Style requires colors
```csharp
// ❌ Warning: Custom style but no custom colors
var btn = new ModernButton
{
    Theme = ThemeMode.Dark,
    Style = ButtonDesignStyle.Custom  // Uses Custom but no colors!
};

// ✅ OK: Custom colors provided
var btn = new ModernButton
{
    Theme = ThemeMode.Dark,
    Style = ButtonDesignStyle.Custom,
    CustomBorderColor = Color.Blue,
    CustomBackColor = Color.White,
    CustomHoverColor = Color.LightBlue,
    CustomTextColor = Color.Black,
    // ... etc
};
```

### POD005 - Consider ThemeManager
```csharp
// ❌ Info: Setting Theme on many controls individually
var btn1 = new ModernButton { Theme = ThemeMode.Dark, Style = ButtonDesignStyle.DashboardPremium };
var btn2 = new ModernButton { Theme = ThemeMode.Dark, Style = ButtonDesignStyle.DashboardPremium };
var btn3 = new ModernButton { Theme = ThemeMode.Dark, Style = ButtonDesignStyle.DashboardPremium };

// ✅ Better: Use ThemeManager for global theme
ThemeManager.Instance.CurrentMode = ThemeMode.Dark;
// Controls auto-register and update when ThemeManager changes
```

## Suppressing Rules

In your `.editorconfig`:
```ini
[*.cs]
dotnet_diagnostic.POD001.severity = suggestion
dotnet_diagnostic.POD005.severity = none
```

Or with `#pragma`:
```csharp
#pragma warning disable POD001
var btn = new ModernButton { Text = "No theme" };
#pragma warning restore POD001
```

## Requirements

- .NET 6.0+ project with nullable reference types enabled (`<Nullable>enable</Nullable>`)
- Podargus.UI.WinForms package referenced