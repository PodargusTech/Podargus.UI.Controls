---
title: Getting Started
description: Install Podargus UI and create your first modern WinForms application
ms.topic: how-to
ms.prod: podargus-ui
ms.technology: winforms
---

# Getting Started with Podargus UI

This guide walks you through installing Podargus UI, adding your first control, and applying global theming.

## Prerequisites

- **Visual Studio 2022** (17.8+) or **VS Code** with C# Dev Kit
- **.NET 8.0 SDK** or **.NET Framework 4.7.2+**
- Windows 10/11 (WinForms requirement)

## Step 1: Create a WinForms Project

### Visual Studio
1. File → New Project → **Windows Forms App** (.NET 8.0 or .NET Framework 4.8)
2. Name your project and click Create

### .NET CLI
```bash
dotnet new winforms -n MyPodargusApp
cd MyPodargusApp
```

## Step 2: Install Podargus UI

### Package Manager Console
```powershell
Install-Package Podargus.UI.WinForms
```

### .NET CLI
```bash
dotnet add package Podargus.UI.WinForms
```

> **Optional**: Install analyzers to catch common mistakes at compile time:
> ```bash
> dotnet add package Podargus.UI.Analyzers
> ```

## Step 3: Add Your First Control

### Option A: Visual Studio Designer (Recommended)
1. Build the project (`Ctrl+Shift+B`) to populate the Toolbox
2. Open `Form1.cs` in Designer view
3. Find **Podargus UI** section in Toolbox
4. Drag a **ModernButton** onto the form
5. In Properties window, set:
   - `Text` = "Click Me"
   - `Theme` = `Dark`
   - `Style` = `DashboardPremium`
   - `IsPrimary` = `True`

### Option B: Code-Behind
```csharp
using Podargus.UI.WinForms.Button;
using Podargus.UI.WinForms.Button.Enums;

public partial class Form1 : Form
{
    public Form1()
    {
        InitializeComponent();
        
        var btn = new ModernButton
        {
            Text = "Deploy System",
            Theme = ThemeMode.Dark,
            ColorStyle = ButtonDesignStyle.DashboardPremium,
            IsPrimary = true,
            Location = new Point(50, 50),
            Size = new Size(180, 44)
        };
        
        btn.Click += (s, e) => MessageBox.Show("Deployment started!");
        this.Controls.Add(btn);
    }
}
```

## Step 4: Apply Global Theming

Instead of setting Theme on every control individually, use **ThemeManager**:

```csharp
using Podargus.UI.WinForms.Theming;

public partial class Form1 : Form
{
    public Form1()
    {
        InitializeComponent();
        
        // Set global theme - all controls update automatically
        ThemeManager.Instance.CurrentMode = ThemeMode.Dark;
        
        // Optional: Listen for theme changes
        ThemeManager.Instance.PropertyChanged += (s, e) =>
        {
            if (e.PropertyName == nameof(ThemeManager.CurrentMode))
            {
                this.Invalidate(); // Refresh custom drawing
            }
        };
    }
}
```

Now every Podargus control you add will automatically use the Dark theme!

## Step 5: Run and Verify

Press `F5` to run. You should see:
- A modern, rounded button with hover/tap animations
- Dark theme applied consistently
- Smooth 60 FPS interactions

## Next Steps

| Topic | Description |
|-------|-------------|
| [Controls Reference](controls/modern-button.md) | Deep dive into each control's properties |
| [Theming Guide](theming.md) | Custom palettes, ThemeManager, high contrast |
| [Analyzers](analyzers.md) | Enable POD001-POD005 for compile-time safety |
| [Migration](migration.md) | Replace standard WinForms controls |

## Common Issues

| Issue | Solution |
|-------|----------|
| Controls don't appear in Toolbox | Build the project first (`Ctrl+Shift+B`) |
| Theme not applying | Ensure `ThemeManager.Instance.CurrentMode` is set before adding controls |
| Analyzer warnings not showing | Enable `<Nullable>enable</Nullable>` in `.csproj` |
| Designer errors | Clean and rebuild; ensure .NET 8.0 SDK installed |

## Example: Complete Themed Form

```csharp
using Podargus.UI.WinForms.Button;
using Podargus.UI.WinForms.Button.Enums;
using Podargus.UI.WinForms.TextBox;
using Podargus.UI.WinForms.TextBox.Enums;
using Podargus.UI.WinForms.Toggle;
using Podargus.UI.WinForms.Toggle.Enums;
using Podargus.UI.WinForms.Theming;

public partial class DashboardForm : Form
{
    public DashboardForm()
    {
        InitializeComponent();
        
        // Global theme
        ThemeManager.Instance.CurrentMode = ThemeMode.Dark;
        
        // Header
        var lblTitle = new Label
        {
            Text = "🚀 Podargus Dashboard",
            Font = new Font("Segoe UI", 18, FontStyle.Bold),
            ForeColor = Color.FromArgb(0, 240, 255),
            AutoSize = true,
            Location = new Point(20, 20)
        };
        
        // Primary action button
        var btnStart = new ModernButton
        {
            Text = "Start Process",
            Theme = ThemeMode.Dark,
            ColorStyle = ButtonDesignStyle.DashboardPremium,
            IsPrimary = true,
            Location = new Point(20, 70),
            Size = new Size(180, 44)
        };
        btnStart.Click += (s, e) => ToggleProcess();
        
        // Search textbox
        var txtSearch = new ModernTextBox
        {
            Theme = ThemeMode.Dark,
            Style = TextBoxStyle.DashboardPremium,
            PlaceholderText = "Search...",
            Location = new Point(220, 75),
            Size = new Size(250, 40)
        };
        
        // Settings toggle
        var togDarkMode = new ModernToggle
        {
            Theme = ThemeMode.Dark,
            Style = ToggleStyle.DashboardPremium,
            Checked = true,
            Location = new Point(490, 78)
        };
        var lblDark = new Label
        {
            Text = "Dark Mode",
            ForeColor = Color.White,
            Location = new Point(550, 83),
            AutoSize = true
        };
        togDarkMode.CheckedChanged += (s, e) => 
            ThemeManager.Instance.CurrentMode = togDarkMode.Checked ? ThemeMode.Dark : ThemeMode.Light;
        
        this.Controls.AddRange(new Control[] { lblTitle, btnStart, txtSearch, togDarkMode, lblDark });
    }
    
    private void ToggleProcess() { /* ... */ }
}
```

## Summary

You've now:
1. ✅ Created a WinForms project
2. ✅ Installed `Podargus.UI.WinForms`
3. ✅ Added your first `ModernButton`
4. ✅ Applied global Dark theme via `ThemeManager`
5. ✅ Run and verified the modern UI

Continue to [Controls Reference](controls/modern-button.md) to explore all available controls and their properties.