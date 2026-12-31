# Dialogs & Overlays

[← Usage examples index](README.md) · [Suite README](../../src/Podargus.UI.WinForms/README.md)

Controls: `ModernMessageBox`, `ModernToast`, `ModernToolTip`, `ModernPopover`,
`ModernContextMenu`.

---

## ModernMessageBox

Themed, owner-drawn message box. Static API — no form instance needed.

```csharp
using System.Windows.Forms;
using Podargus.UI.WinForms.ModernDialogs;
using Podargus.UI.WinForms.ModernDialogs.Enums;

ModernDialogResult result = ModernMessageBox.Show(
    "Delete this item permanently?",
    "Confirm deletion",
    MessageBoxButtons.YesNo,
    ModernMessageIcon.Warning);

if (result == ModernDialogResult.Yes)
{
    // perform delete
}
```

With custom options and global dialog theming:

```csharp
using Podargus.UI.WinForms.ModernDialogs;
using Podargus.UI.WinForms.ModernDialogs.Enums;
using Podargus.UI.WinForms.ModernDialogs.Helpers;

// One-time global look & feel for message boxes and toasts
ModernNotificationConfig.Theme = NotificationThemeMode.Dark;   // Light | Dark
ModernNotificationConfig.Style = NotificationDesignStyle.DashboardPremium;

var options = new ModernMessageBoxOptions
{
    Placement = ModernMessageBoxPlacement.CenterScreen, // CenterParent | CenterScreen | Manual
    Width = 420,
    AutoSize = false,
    WrapText = true,
    AccentColor = System.Drawing.Color.FromArgb(0, 120, 212)
};

ModernMessageBox.Show(
    "The selected report exceeds the export limit.",
    "Export",
    MessageBoxButtons.OK,
    ModernMessageIcon.Info,
    options);
```

**API**: `ModernMessageBox.Show(message, title, buttons, icon)` and the overload taking
`ModernMessageBoxOptions?`. Returns `ModernDialogResult` (`None`, `OK`, `Cancel`, `Yes`,
`No`, `Abort`, `Retry`, `Ignore`). Icons: `ModernMessageIcon.None/Info/Warning/Error/Success/Question`.
**Options** (`ModernDialogOptions` base): `BackgroundColor`, `ForegroundColor`,
`SecondaryTextColor`, `BorderColor`, `AccentColor`, `Width`, `Height`, `AutoSize`,
`WrapText`, `FontFamily`, `FontSize`, `FontStyle`, `TitleFontStyle`; message-box specific:
`Placement`, `Location`.
**Keyboard**: Escape cancels, Enter accepts (native dialog handling).

---

## ModernToast

Non-blocking, stacking toast notifications.

```csharp
using Podargus.UI.WinForms.ModernDialogs;
using Podargus.UI.WinForms.ModernDialogs.Enums;

ModernToast.Show("Saved", "Your changes were saved successfully.", ToasterType.Success);
ModernToast.Show("Warning", "Disk space is running low.", ToasterType.Warning, 5000);
ModernToast.Show("Error", "Upload failed — retry scheduled.", ToasterType.Error, 6000);
```

Custom placement/styling:

```csharp
using Podargus.UI.WinForms.ModernDialogs;
using Podargus.UI.WinForms.ModernDialogs.Enums;

var options = new ModernToastOptions
{
    Placement = ModernToastPlacement.TopRight, // BottomRight | BottomLeft | TopRight | TopLeft | Center
    WrapText = true
};
ModernToast.Show("Build", "Pipeline finished in 42s.", ToasterType.Info, 3000, options);
```

**API**: `ModernToast.Show(title, message, type, duration)` (+ options overload).
Types: `ToasterType.Info/Success/Warning/Error`. Toasts respect
`ModernNotificationConfig` (see above).

---

## ModernToolTip

Token-themed tooltip popup (a `Component` — instantiate and show relative to any control).

```csharp
using System.Drawing;
using System.Windows.Forms;
using Podargus.UI.WinForms.Overlays;

var tip = new ModernToolTip();

var button = new Button
{
    Text = "Hover me",
    Location = new Point(24, 24),
    Size = new Size(140, 36)
};
button.MouseEnter += (_, _) => tip.Show(button, "Hardware-accelerated GDI+ rendering");
button.MouseLeave += (_, _) => tip.Hide();

this.Controls.Add(button);
```

Explicit position + theme override:

```csharp
using System.Drawing;
using System.Windows.Forms;
using Podargus.UI.WinForms.Core.Theming;
using Podargus.UI.WinForms.Overlays;

var tip = new ModernToolTip
{
    ThemeMode = ThemeMode.Dark,            // optional local override
    DesignStyle = DesignStyle.Cyberpunk
};
var button = new Button { Text = "Hover me", Location = new Point(24, 24), Size = new Size(140, 36) };
tip.Show(button, "Multi-line tooltip text\nshown below the control.", new Point(0, button.Height + 4));
```

**API**: `Show(owner, text)`, `Show(owner, text, location)`, `Hide()`, `IsVisible`,
`Text`, `ThemeMode`, `DesignStyle`.

---

## ModernPopover

Anchored popover surface with title, body, and close button.

```csharp
using System;
using System.Drawing;
using System.Windows.Forms;
using Podargus.UI.WinForms.Overlays;

var popover = new ModernPopover
{
    Title = "Profile",
    Body = "John Doe\nSoftware Engineer\nNew York, NY",
    ShowCloseButton = true,
    Size = new Size(260, 140)
};

var anchor = new Button
{
    Text = "Show profile",
    Location = new Point(24, 24),
    Size = new Size(150, 36)
};
anchor.Click += (_, _) => popover.ShowAt(anchor, new Point(0, anchor.Height));

popover.CloseRequested += (_, _) => Console.WriteLine("user clicked close");
popover.Closed += (_, _) => Console.WriteLine("popover closed");

this.Controls.Add(anchor);
```

**Key properties**: `Title`, `Body`, `ShowCloseButton`, `IsOpen`, `ThemeMode`, `DesignStyle`.
**Methods**: `ShowAt(anchor, offset)`, `Close()`.
**Events**: `CloseRequested`, `Closed`.
**Keyboard**: Escape closes while open.

---

## ModernContextMenu

Token-themed context menu with shortcuts, check marks, and keyboard navigation.

```csharp
using System;
using System.Drawing;
using System.Windows.Forms;
using Podargus.UI.WinForms.Navigation;
using Podargus.UI.WinForms.Overlays;

var menu = new ModernContextMenu();
menu.Items.Add(new ModernMenuItem("Cut", "Ctrl+X"));
menu.Items.Add(new ModernMenuItem("Copy", "Ctrl+C"));
menu.Items.Add(new ModernMenuItem { IsSeparator = true });
var paste = new ModernMenuItem("Paste", "Ctrl+V") { IsChecked = true };
menu.Items.Add(paste);

var target = new Button
{
    Text = "Right-click me",
    Location = new Point(24, 24),
    Size = new Size(160, 36)
};
target.MouseUp += (_, e) =>
{
    if (e.Button == MouseButtons.Right)
    {
        menu.Show(target, e.Location);
    }
};
menu.ItemClicked += (_, e) => Console.WriteLine($"Menu action: {e.Item.Text}");

this.Controls.Add(target);
```

**Key properties**: `Items` (`ObservableCollection<ModernMenuItem>`), `IsOpen`,
`ThemeMode`, `DesignStyle`.
**Methods**: `Show(owner, location)`, `Close()`.
**Events**: `ItemClicked` (`ModernMenuItemClickedEventArgs` with `Index`, `Item`).
**Keyboard** (while open): ↑/↓ move, Home/End jump, Enter/Space activate, Escape closes.
