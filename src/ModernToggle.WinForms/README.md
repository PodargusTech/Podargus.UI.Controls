# ModernToggle.WinForms

[![NuGet Version](https://img.shields.io/nuget/v/ModernToggle.WinForms?style=for-the-badge)](https://www.nuget.org/packages/ModernToggle.WinForms/)
[![NuGet Downloads](https://img.shields.io/nuget/dt/ModernToggle.WinForms?style=for-the-badge)](https://www.nuget.org/packages/ModernToggle.WinForms/)
[![License: MIT](https://img.shields.io/badge/License-MIT-blue.svg?style=for-the-badge)](https://opensource.org/licenses/MIT)
[![.NET Target](https://img.shields.io/badge/.NET-6.0%2B-512BD4.svg?style=for-the-badge)](https://dotnet.microsoft.com/)
[![.NET Framework Target](https://img.shields.io/badge/.NET_Framework-4.7.2%2B-0078D7.svg?style=for-the-badge)](https://dotnet.microsoft.com/en-us/download/dotnet-framework)

**Stop using legacy square WinForms checkboxes. Upgrade to a 60 FPS hardware-accelerated animated toggle switch.**

![ModernToggle Showcase](https://raw.githubusercontent.com/COxRIPMIZO/Podargus.UI.Controls.Assets/main/WinForms/ModernToggle.WinForms/ModernToggleDemo.gif)

---

## 🛑 The Problem with Standard WinForms CheckBoxes
Windows Forms completely lacks a modern `Toggle Switch`. Developers are stuck with the 1995 square `CheckBox` control, which breaks modern dark mode UI layouts and looks out of place in modern desktop applications.

## 🟢 The Podargus Solution
`ModernToggle.WinForms` is a zero-dependency, anti-aliased sliding switch. It delivers smooth 60 FPS ease-out sliding transitions and full Dark/Light mode integration while inheriting directly from `System.Windows.Forms.CheckBox`—meaning your `Checked` bindings, events, and logic work out of the box!

---

## 🚀 Key Features

* **🏎️ 60 FPS Sliding Animation:** Smooth ease-out interpolation engine built natively in GDI+.
* **📦 Native CheckBox Inheritance:** Perfect compatibility with standard WinForms data-binding, `Checked` properties, and `CheckedChanged` events.
* **🏢 Custom Color Overrides:** Set `Style = ToggleStyle.Custom` to assign your exact corporate ON/OFF hex colors.
* **🌗 Native Dark Mode:** Adapts contrast automatically between Light and Dark mode.
* **🎭 5 Core Styles:** Full support for DashboardPremium, FluentGlass, MaterialFlat, SoftNeumorphic, and Cyberpunk presets.

---

## 📦 Installation

### Package Manager Console
```powershell
Install-Package ModernToggle.WinForms
```

### .NET CLI
```bash
dotnet add package ModernToggle.WinForms
```

---

## ⚡ Quick Start

```csharp
using Podargus.UI.Controls.WinForms.ModernToggle;
using Podargus.UI.Controls.WinForms.ModernToggle.Enums;

var toggle = new ModernToggle
{
    Checked = true,
    Theme = ThemeMode.Dark,
    Style = ToggleStyle.DashboardPremium,
    Size = new Size(52, 28)
};

toggle.CheckedChanged += (s, e) =>
{
    Console.WriteLine($"Toggle is now: {toggle.Checked}");
};

this.Controls.Add(toggle);
```

---

## 🎨 Theme & Style Matrix

| Design Style | Aesthetic Concept | Key Visual Characteristics |
| :--- | :--- | :--- |
| **`DashboardPremium`** | Modern Executive Suite | Smooth cyan/blue active pill with dark slate track (Default). |
| **`FluentGlass`** | Windows 11 Fluent | High-contrast neon blue active track with translucent off-state. |
| **`MaterialFlat`** | Elevated Material Flat | Flat purple active track with sharp contrast. |
| **`SoftNeumorphic`** | Soft Embossed Surfaces | Warm coral/orange accent with soft 3D thumb shadow. |
| **`Cyberpunk`** | High-Voltage Industrial | Sharp 0px-radius square slider with neon emerald border glow. |
| **`Custom`** | Unlocked Enterprise | Full manual control over CustomOnColor, CustomOffColor, and CustomThumbColor. |

---

## ⚙️ Specifications

| Technical Metric | Underlying Architecture Profile |
| :--- | :--- |
| **Package Identity** | `ModernToggle.WinForms` |
| **Component Type** | Hardware-Accelerated Animated Toggle Switch |
| **Base Type** | `System.Windows.Forms.CheckBox` |
| **Language Target** | C# (Optimized for .NET Framework 4.7.2+ & .NET 6.0/8.0+) |
| **Rendering Engine** | Anti-Aliased Surface Vector Paint Mapping (GDI+) |
| **Target Platforms** | Microsoft Windows Desktop Environment (WinForms) |
| **Dependencies** | None (`System.Windows.Forms` Base Assembly Only) |

---

## 📄 License

Distributed under the **MIT License**. See the repository `LICENSE` file for details.

---

### Maintained by Podargus
**Build Incredible**  
*Building zero-dependency, ultra-performance developer workflows and hardware-accelerated UI components.*