# ModernTrackBar.WinForms

[![NuGet](https://img.shields.io/nuget/v/ModernTrackBar.WinForms.svg)](https://www.nuget.org/packages/ModernTrackBar.WinForms)
[![NuGet Downloads](https://img.shields.io/nuget/dt/ModernTrackBar.WinForms.svg)](https://www.nuget.org/packages/ModernTrackBar.WinForms)
[![License](https://img.shields.io/badge/license-MIT-blue.svg)](https://opensource.org/licenses/MIT)
[![.NET](https://img.shields.io/badge/.NET-6.0%20%7C%208.0%20%7C%209.0-blueviolet.svg)](https://dotnet.microsoft.com/)
[![.NET Framework](https://img.shields.io/badge/.NET%20Framework-4.7.2%20%7C%204.8%20%7C%204.8.1-blue.svg)](https://dotnet.microsoft.com/en-us/download/dotnet-framework)

A highly polished, high-performance, and deeply customizable **TrackBar / Slider control** for Windows Forms. 

`ModernTrackBar.WinForms` replaces the legacy, rigid system `TrackBar` with ultra-smooth GDI+ anti-aliased rendering, beautiful linear gradients, hardware-friendly double buffering, dynamic floating value tooltips, and a comprehensive theme engine designed to match modern design systems.

---

## 🚀 Key Features

*   **✨ Advanced GDI+ Rendering:** Fully anti-aliased geometry with crisp rendering paths for a premium look and feel.
*   **🎨 Dynamic Linear Gradients:** Create gorgeous multi-color tracks that shift visually as the thumb moves.
*   **💬 Live Floating Value Display:** Interactive text engine that tracks and previews numeric values in real-time.
*   **⚡ Micro-Interactions & Hover States:** Micro-animations for hover, focus, and press states that mimic modern web/WPF controls.
*   **🎭 Full Theme Engine:** Ship immediately with beautiful preset styles or build your own design token mappings.
*   **🛠️ First-Class Designer Support:** Drop it directly into the Visual Studio Form Designer, with full serialized property mapping and custom Toolbox categorization.
*   **📦 Zero Dependencies:** Ultra-lightweight codebase requiring no heavy third-party UI framework wrappers.
*   **🔄 Broad Target Compatibility:** Native multi-targeting for classic `.NET Framework` up through modern `.NET 6.0/8.0/9.0 Windows`.

---

## 🎨 Built-in Themes

| Preset Name | Palette Profile | Visual Intent |
| :--- | :--- | :--- |
| `NeonBlue` | `#00F0FF`
| `EmeraldGreen` | `#00F260`
| `DarkMode` | `#2D2D30`
| `LightMode` | `#E0E0E0`
| `GRITSpecial` | Brand Signature | Premium, luxury dark-gold accents tailored for GRIT ecosystems |
| `Custom` | Fully Unlocked | Manually overwrite colors, radii, offsets, and fonts |

---

## 📦 Installation

### NuGet Package Manager
```powershell
Install-Package ModernTrackBar.WinForms
```

### .NET CLI
```bash
dotnet add package ModernTrackBar.WinForms
```

---

## ⚡ Quick Start

### 🏎️ Designer Workflow
1. Open your Windows Forms project in **Visual Studio**.
2. Open your target `Form` or `UserControl` in the **Design View**.
3. Open the **Toolbox** (`Ctrl + Alt + X`).
4. Locate the **GRIT UI Elements** tab, select **ModernTrackBar**, and drag it onto the canvas.
5. Customize visual states live within the **Properties Window**.

### 💻 Programmatic Workflow
```csharp
using System;
using System.Drawing;
using System.Windows.Forms;
using GRIT.UI.Controls.WinForms;

namespace MyDashboard App
{
    public partial class MainDashboard : Form
    {
        private ModernTrackBar _volumeSlider;

        public MainDashboard()
        {
            InitializeComponent();
            InitializeCustomControls();
        }

        private void InitializeCustomControls()
        {
            // Instantiate and configure
            _volumeSlider = new ModernTrackBar
            {
                Location = new Point(30, 45),
                Size = new Size(350, 60),
                Minimum = 0,
                Maximum = 100,
                Value = 75,
                Theme = TrackBarTheme.NeonBlue,
                ShowValueTooltip = true
            };

            // Register events
            _volumeSlider.ValueChanged += VolumeSlider_ValueChanged;

            // Mount to form control hierarchy
            Controls.Add(_volumeSlider);
        }

        private void VolumeSlider_ValueChanged(object sender, EventArgs e)
        {
            Console.WriteLine($"System Volume adjusted to: {_volumeSlider.Value}%");
        }
    }
}
```

## 📄 License

This software is distributed under the **MIT License**. Check out the `LICENSE` document file for strict copyright terms and usage limitations.
