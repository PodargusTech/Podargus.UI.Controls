# AdvancedImageViewer.WinForms

[![NuGet Version](https://img.shields.io/nuget/v/AdvancedImageViewer.WinForms?style=for-the-badge)](https://www.nuget.org/packages/AdvancedImageViewer.WinForms)
[![NuGet Downloads](https://img.shields.io/nuget/dt/AdvancedImageViewer.WinForms?style=for-the-badge)](https://www.nuget.org/packages/AdvancedImageViewer.WinForms)
[![License: MIT](https://img.shields.io/badge/License-MIT-blue.svg?style=for-the-badge)](https://opensource.org/licenses/MIT)
[![.NET Target](https://img.shields.io/badge/.NET-6.0%2B-512BD4.svg?style=for-the-badge)](https://dotnet.microsoft.com/)
[![.NET Framework Target](https://img.shields.io/badge/.NET_Framework-4.7.2%2B-0078D7.svg?style=for-the-badge)](https://dotnet.microsoft.com/en-us/download/dotnet-framework)

**High-performance image viewer for Windows Forms with smooth pan, precision zoom, dynamic scaling, themes, and optimized rendering.**

## Advanced Image Viewer Demo Theme Demo
![Advanced Image Viewer Demo Theme Demo](https://raw.githubusercontent.com/COxRIPMIZO/Podargus.UI.Controls.Assets/main/WinForms/AdvancedImageViewer.WinForm/Theme&Style.gif)

## Advanced Image Viewer Demo Other Demo
![Advanced Image Viewer Demo Other Demo](https://raw.githubusercontent.com/COxRIPMIZO/Podargus.UI.Controls.Assets/main/WinForms/AdvancedImageViewer.WinForm/ImageLoad&Features.gif)

---

## Overview

`AdvancedImageViewer` is a modern, high-performance replacement for the standard WinForms `PictureBox`.

It provides smooth image navigation, high-resolution rendering, customizable themes, and programmatic control over zooming, panning, and overlays.

Built for:
* .NET Framework 4.7.2+
* .NET 6.0
* .NET 8.0+

---

## Features

### Performance
* Double-buffered rendering
* Premultiplied-ARGB image caching
* Reduced flickering during panning
* Optimized rendering for large images
* Smooth interaction with HD, 4K, and 8K images

### Zoom & Pan
* Scroll-wheel zoom
* Mouse drag panning
* Zoom range from `5%` to `10000%`
* Automatic image fitting
* Programmatic zoom control
* Programmatic panning

### Built-in Styles & Themes
* **Styles:** `DashboardPremium`, `FluentGlass`, `MaterialFlat`, `SoftNeumorphic`, `Cyberpunk`
* **Themes:** Built-in Light and Dark mode support.

### HUD & Visuals
* Zoom percentage, Image dimensions, and Cursor X/Y coordinates
* Optional Crosshair and Scanlines
* Enhanced image scaling (smooth vs. sharp pixel rendering)

---

## Installation

### Package Manager Console
```powershell
Install-Package AdvancedImageViewer.WinForms
```

### .NET CLI
```bash
dotnet add package AdvancedImageViewer.WinForms
```

---

## Quick Start

### Create Viewer
```csharp
using Podargus.UI.WinForms;

var viewer = new AdvancedImageViewer();
viewer.Dock = DockStyle.Fill;
this.Controls.Add(viewer);
```

### Load Image
```csharp
// Load synchronously
viewer.LoadFromFile(@"C:\photos\sample.jpg");

// For large images, use asynchronous loading
await viewer.LoadFromFileAsync(@"C:\photos\massive_image.png");
```

---

## Customization

### Theme & Style
```csharp
viewer.ThemeMode = ThemeMode.Dark;
viewer.ControlStyle = ViewerStyle.Cyberpunk;
```

### HUD & Image Quality
```csharp
viewer.ShowHud = true;
viewer.ShowCrosshair = true;
viewer.ShowScanlines = true;
viewer.EnhanceImage = true; // true = smooth scaling, false = sharper pixels
```

---

## Viewport Controls (Zoom & Pan)

```csharp
viewer.AutoFit();       // Automatically scale and center image
viewer.Zoom = 1.5f;     // Set zoom to 150%
viewer.PanBy(100, 0);   // Move viewport horizontally
```

---

## Custom Overlays

Use `OverlayPaint` to draw custom graphics over the image. The viewer automatically converts image coordinates to screen coordinates, so your overlay follows zoom and pan seamlessly.

```csharp
viewer.OverlayPaint += (s, e) =>
{
    // Define rectangle using RAW image coordinates
    Rectangle rawFaceRect = new Rectangle(500, 200, 300, 300);

    // Convert image coordinates to screen coordinates
    RectangleF screenRect = viewer.ImageToScreenF(rawFaceRect);

    // Draw overlay
    using (Pen pen = new Pen(e.Palette.Accent, 2f))
    {
        e.Graphics.DrawRectangle(pen, screenRect.X, screenRect.Y, screenRect.Width, screenRect.Height);
    }
};
```

---

## Why AdvancedImageViewer?

| Capability | PictureBox | AdvancedImageViewer |
| :--- | :---: | :---: |
| Image display | Yes | **Yes** |
| Smooth pan | No | **Yes** |
| Mouse scroll zoom | No | **Yes** |
| 5%–10000% zoom | No | **Yes** |
| Auto fit | No | **Yes** |
| Programmatic pan | No | **Yes** |
| Multiple UI Styles | No | **Yes** |
| Light/Dark themes | No | **Yes** |
| Informational HUD | No | **Yes** |
| Custom overlays | Limited | **Yes** |
| Coordinate conversion | No | **Yes** |
| Async loading | No | **Yes** |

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