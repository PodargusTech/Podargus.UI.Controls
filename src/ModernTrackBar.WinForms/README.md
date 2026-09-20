# ModernTrackBar.WinForms

[![NuGet Version](https://img.shields.io/nuget/v/ModernTrackBar.WinForms.svg)](https://www.nuget.org/packages/ModernTrackBar.WinForms/)
[![NuGet Downloads](https://img.shields.io/nuget/dt/ModernTrackBar.WinForms.svg)](https://www.nuget.org/packages/ModernTrackBar.WinForms/)
[![License: MIT](https://img.shields.io/badge/License-MIT-blue.svg)](https://opensource.org/licenses/MIT)
[![.NET Target](https://img.shields.io/badge/.NET-6.0%2B-512BD4.svg)](https://dotnet.microsoft.com/)
[![.NET Framework Target](https://img.shields.io/badge/.NET_Framework-4.7.2%2B-0078D7.svg)](https://dotnet.microsoft.com/en-us/download/dotnet-framework)

![ModernTrackBar Demo](https://raw.githubusercontent.com/COxRIPMIZO/Podargus.UI.Controls.Assets/main/WinForms/ModernTrackBar.WinForms/ModernTrackerBar.gif)

**A highly polished, high-performance, and deeply customizable TrackBar / Slider control for Windows Forms applications.**

`ModernTrackBar.WinForms` completely replaces the legacy, rigid system control with ultra-smooth, anti-aliased GDI+ vector mapping, beautiful linear gradients, hardware-friendly double buffering, dynamic value displays, and a robust theme engine built for modern desktop design ecosystems.

[Themes](#-built-in-themes) • [Installation](#-installation) • [Quick Start](#-quick-start) • [API Reference](#-api-reference)

---

## 🚀 Key Features

* **✨ Advanced GDI+ Drawing:** Fully anti-aliased geometry with crisp, hardware-accelerated double-buffered painting to entirely eliminate control flicker.
* **🎨 Dynamic Linear Gradients:** Create gorgeous multi-color tracks that shift visually alongside the slider's thumb.
* **💬 Live Floating Value Display:** An interactive real-time text layout engine that tracks and previews numeric value changes dynamically.
* **⚡ Responsive Micro-Interactions:** Polished visual feedback animations engineered for hover, focus, press, and active control states.
* **🎭 Flexible Theme Engine:** Ship instantly using beautiful built-in visual profiles or unlock full custom token configurations.
* **🛠️ First-Class Designer Support:** Drop it directly into the Visual Studio Forms Designer canvas with full property serialization support.
* **📦 Zero External Dependencies:** Built natively using standard `.NET`, `System.Drawing`, and WinForms APIs without heavy UI wrappers.
* **🔄 Broad Target Compatibility:** Native multi-targeting for classic `.NET Framework` up through modern `.NET Windows` environments.

---

## 🎨 Built-in Themes

| Theme Profile | Palette Concept | Recommended Context / Visual Intent |
| :--- | :--- | :--- |
| **`NeonBlue`** | `#00F0FF` / Cyan Core | Futuristic, technical dashboards, gaming overlays, and cyber-style interfaces. |
| **`EmeraldGreen`** | `#00F260` / Eco Accent | Modern interfaces requiring crisp, vibrant energy or state configurations. |
| **`DarkMode`** | `#2D2D30` / Matte Gray | Minimalist dark layouts engineered specifically for dark-mode environments. |
| **`LightMode`** | `#E0E0E0` / Soft Platinum | Clean, accessible traditional light Windows Forms interface panels. |
| **`PodargusSpecial`** | Brand Signature | Premium, luxury dark-gold accents explicitly tailored for Podargus UI designs. |
| **`Custom`** | Fully Unlocked | Manually overwrite colors, corner radii, track offsets, and custom typography. |

---

## 📦 Installation

### .NET CLI
```bash
dotnet add package ModernTrackBar.WinForms
```

### Package Manager Console
```powershell
Install-Package ModernTrackBar.WinForms
```

### Visual Studio GUI
1. Right-click your project solution and select **Manage NuGet Packages**.
2. Search for `ModernTrackBar.WinForms` under the Browse tab.
3. Select the latest stable version and click **Install**.

---

## ⚡ Quick Start

### 🏎️ Designer Workflow
1. Open your Windows Forms project workspace in **Visual Studio**.
2. Open your target `Form` or `UserControl` file within the **Design View** canvas.
3. Open your **Toolbox** (`Ctrl + Alt + X`) and locate **ModernTrackBar**.
4. Drag and drop the control directly onto the design interface canvas.
5. Tailor performance and visual style properties live directly through the native **Properties Window**.

### 💻 Programmatic Workflow
```csharp
using System;
using System.Drawing;
using System.Windows.Forms;
using Podargus.UI.Controls.WinForms;

namespace MyDashboardApp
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
            // Instantiate and configure visual parameters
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

            // Bind native state interactions 
            _volumeSlider.ValueChanged += VolumeSlider_ValueChanged;

            // Mount directly into the form control tree hierarchy
            Controls.Add(_volumeSlider);
        }

        private void VolumeSlider_ValueChanged(object sender, EventArgs e)
        {
            Console.WriteLine($"System Volume adjusted to: {_volumeSlider.Value}%");
        }
    }
}
```

---

## 🔧 API Reference

### Configuring the Range Matrix
Easily define control limitations, track boundaries, and baseline default offsets directly:
```csharp
_volumeSlider.Minimum = 0;   // Define the lowest baseline bounds value
_volumeSlider.Maximum = 1000; // Define the absolute target peak value
_volumeSlider.Value = 500;   // Assign the active slider handle location value
```

### Theme Engine Control
Instantly swap presets programmatic tracking behaviors seamlessly:
```csharp
// Apply pre-configured visual style mappings
_volumeSlider.Theme = TrackBarTheme.EmeraldGreen;

// Explicitly unlock structural theme properties for runtime overrides
_volumeSlider.Theme = TrackBarTheme.Custom;
```

### Floating Tooltip Interactivity
Toggle the real-time layout value indicator tracking behavior during user drag interaction steps:
```csharp
_volumeSlider.ShowValueTooltip = true;  // Renders the floating tooltip on interaction
_volumeSlider.ShowValueTooltip = false; // Hides the tooltip completely
```

---

## ⚙️ Specifications

| Technical Metric | Underlying Architecture Profile |
| :--- | :--- |
| **Package Identity** | `ModernTrackBar.WinForms` |
| **Component Type** | Windows Forms UI Custom Control Framework |
| **Language Target** | C# (Optimized for .NET Framework 4.7.2+ & .NET 6.0+) |
| **Rendering Engine** | Anti-Aliased Surface Vector Paint Mapping (GDI+) |
| **Target Platforms** | Microsoft Windows Desktop Environment (WinForms) |
| **Dependencies** | None (`System.Windows.Forms` Base Assembly Only) |

---

## 📄 License

This framework utility is securely distributed under the **MIT License**. Check out the accompanying `LICENSE` document asset within the repository for commercial application rights and legal usage boundaries.

---

## 📝 Release Notes

### v2.0.0
* **Rebrand:** Transitioned under Podargus (formerly GRIT).
* **Namespace:** Root namespace updated to `Podargus.UI.WinForms`.
* **Performance:** Performance and rendering pipeline stability enhancements.

---

### Developed under the Podargus
*Building zero-dependency, ultra-performance developer workflows and premium component layouts.*

> 📢 **Brand Notice:** This package has officially transitioned from **GRIT** to **Podargus**. All future updates, performance enhancements, and developer tooling are maintained under the official **Podargus**.