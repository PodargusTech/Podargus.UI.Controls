# Surfaces & Feedback

[← Usage examples index](README.md) · [Suite README](../../src/Podargus.UI.WinForms/README.md)

Controls: `ModernSurfacePanel`, `ModernCard`, `ModernBadge`, `ModernBanner`,
`ModernSkeleton`, `ModernBusyOverlay`, `ModernProgressRing`.

---

## ModernSurfacePanel

Tokenized container surface with elevation (Flat / Raised / Sunken).

```csharp
using System.Drawing;
using System.Windows.Forms;
using Podargus.UI.WinForms.Core.Theming;
using Podargus.UI.WinForms.Surfaces;

var panel = new ModernSurfacePanel
{
    Location = new Point(24, 24),
    Size = new Size(320, 180),
    Elevation = SurfaceElevation.Raised,
    CornerRadius = 10,
    ShowBorder = true,
    ThemeMode = ThemeMode.Dark,        // optional local override (Core.Theming)
    DesignStyle = DesignStyle.DashboardPremium
};

var label = new Label { Text = "Panel content", Dock = DockStyle.Fill };
panel.Controls.Add(label);
this.Controls.Add(panel);
```

**Key properties**: `Elevation` (`SurfaceElevation`: Flat, Raised, Sunken),
`CornerRadius`, `ShowBorder`, `ThemeMode`, `DesignStyle` (nullable; null = ambient/global).

---

## ModernCard

Header card for dashboards — title/subtitle header plus hosted content.

```csharp
using System.Drawing;
using System.Windows.Forms;
using Podargus.UI.WinForms.Surfaces;

var card = new ModernCard
{
    Location = new Point(24, 24),
    Size = new Size(320, 180),
    Title = "Revenue",
    Subtitle = "Last 30 days",
    ShowHeader = true,
    ShowHeaderSeparator = true
};

var value = new Label
{
    Text = "$128,400",
    Dock = DockStyle.Fill,
    TextAlign = ContentAlignment.MiddleCenter,
    ForeColor = SystemColors.ControlText
};
card.Controls.Add(value);
this.Controls.Add(card);
```

**Key properties**: `Title`, `Subtitle`, `ShowHeader`, `HeaderHeight`,
`ShowHeaderSeparator`, plus `ThemeMode`/`DesignStyle` and hosted children via `Controls`.

---

## ModernBadge

Compact semantic status badge/chip.

```csharp
using Podargus.UI.WinForms.Surfaces;

var badge = new ModernBadge
{
    Text = "Active",
    Variant = BadgeVariant.Success,   // Neutral | Primary | Success | Warning | Error | Info
    Size = new System.Drawing.Size(90, 24)
};
this.Controls.Add(badge);
```

**Key properties**: `Text`, `Variant` (`BadgeVariant`), `CornerRadius`
(negative = pill shape), plus `ThemeMode`/`DesignStyle`.

---

## ModernBanner

Inline notification banner with semantic variants, icon, and close button.
Focusable — press **Escape** (or click ×) to dismiss.

```csharp
using System.Drawing;
using Podargus.UI.WinForms.Feedback;

var banner = new ModernBanner
{
    Location = new Point(24, 24),
    Size = new Size(440, 64),
    Title = "Deployment finished",
    Message = "All 12 services reported healthy.",
    Variant = BannerVariant.Success,   // Neutral | Info | Success | Warning | Error
    ShowIcon = true,
    ShowCloseButton = true
};
banner.Dismissed += (_, _) => banner.Visible = false;

this.Controls.Add(banner);
```

**Key properties**: `Title`, `Message`, `Variant` (`BannerVariant`), `ShowCloseButton`,
`ShowIcon`, plus `ThemeMode`/`DesignStyle`.
**Events**: `Dismissed` (close button or Escape).

---

## ModernSkeleton

Shimmer loading placeholder.

```csharp
using System.Drawing;
using Podargus.UI.WinForms.Feedback;

var line = new ModernSkeleton
{
    Location = new Point(24, 24),
    Size = new Size(220, 18),
    Shape = SkeletonShape.Rounded,     // Rectangle | Rounded | Circle
    IsAnimating = true,
    ShimmerDuration = 1400             // ms per full sweep
};
this.Controls.Add(line);

// Avatar placeholder
var avatar = new ModernSkeleton
{
    Location = new Point(24, 60),
    Size = new Size(48, 48),
    Shape = SkeletonShape.Circle
};
this.Controls.Add(avatar);
```

**Key properties**: `Shape` (`SkeletonShape`), `IsAnimating`, `ShimmerDuration`.
Static (non-animated) placeholders: set `IsAnimating = false`.

---

## ModernBusyOverlay

Dimmed backdrop + animated spinner + status message. Dock it over the region it guards.

```csharp
using System.Drawing;
using System.Windows.Forms;
using Podargus.UI.WinForms.Feedback;

var host = new Panel { Dock = DockStyle.Fill };
// ... add your page content to host ...

var busy = new ModernBusyOverlay
{
    Dock = DockStyle.Fill,
    IsBusy = true,
    Message = "Loading dashboard...",
    ShowCard = true
};
host.Controls.Add(busy);

busy.BusyChanged += (_, _) =>
{
    if (!busy.IsBusy) host.Controls.Remove(busy);
};

this.Controls.Add(host);
```

**Key properties**: `IsBusy`, `Message`, `ShowCard`, plus `ThemeMode`/`DesignStyle`.
**Events**: `BusyChanged`. The spinner animates while `IsBusy && Visible && Enabled`.

---

## ModernProgressRing

Dual-mode circular progress: determinate (0–100) or indeterminate spinner.

```csharp
using System;
using Podargus.UI.WinForms.ProgressRing;
using Podargus.UI.WinForms.ProgressRing.Enums;

var ring = new ModernProgressRing
{
    Location = new System.Drawing.Point(24, 24),
    Size = new System.Drawing.Size(96, 96),
    Minimum = 0,
    Maximum = 100,
    Value = 65,
    ShowPercentage = true,
    Animated = true,
    RingThickness = 8,
    ControlStyle = ProgressStyle.DashboardPremium,
    ThemeMode = ThemeMode.Dark         // ProgressRing.Enums.ThemeMode: Dark | Light
};
ring.ValueChanged += (_, _) => Console.WriteLine($"{ring.Value}%");

this.Controls.Add(ring);
```

Indeterminate spinner:

```csharp
using Podargus.UI.WinForms.ProgressRing;

var spinner = new ModernProgressRing
{
    IsIndeterminate = true,
    CustomText = "Working..."
};
```

**Key properties**: `Minimum`, `Maximum`, `Value`, `IsIndeterminate`, `Animated`,
`ShowPercentage`, `CustomText`, `RingThickness`, `StartAngle`, `ControlStyle`
(`ProgressStyle`), `ThemeMode`.
**Events**: `ValueChanged`.
