# Actions & Inputs

[← Usage examples index](README.md) · [Suite README](../../src/Podargus.UI.WinForms/README.md)

Controls: `ModernButton`, `ModernDropDownButton`, `ModernTextBox`, `ModernComboBox`,
`ModernNumericBox`, `ModernCheckBox`, `ModernRadioButton`, `ModernToggle`.

---

## ModernButton

Hardware-accelerated rounded action button. Derives from `System.Windows.Forms.Button`,
so `Text`, `Click`, `DialogResult`, `Enabled`, and databinding all behave normally.

```csharp
using System.Drawing;
using System.Windows.Forms;
using Podargus.UI.WinForms.Button;
using Podargus.UI.WinForms.Button.Enums;

var save = new ModernButton
{
    Text = "Save Changes",
    Theme = ThemeMode.Dark,                        // Button.Enums.ThemeMode: Dark | Light
    ColorStyle = ButtonDesignStyle.DashboardPremium, // palette preset
    Style = ButtonAppearanceStyle.Standard,         // shape: Standard, Pill, Leaf, Hexagon, ...
    IsPrimary = true,                               // filled accent vs outlined
    BorderRadius = 8,
    Size = new Size(160, 42)
};
save.Click += (_, _) => MessageBox.Show("Saved.");
this.Controls.Add(save);
```

Custom colors (use with `ColorStyle = ButtonDesignStyle.Custom`):

```csharp
using System.Drawing;
using Podargus.UI.WinForms.Button;
using Podargus.UI.WinForms.Button.Enums;

var deploy = new ModernButton
{
    Text = "Deploy",
    ColorStyle = ButtonDesignStyle.Custom,
    CustomPrimaryColor = Color.FromArgb(88, 101, 242),
    CustomHoverColor = Color.FromArgb(120, 132, 250),
    CustomPressedColor = Color.FromArgb(66, 78, 200),
    CustomTextColor = Color.White,
    CustomBorderColor = Color.FromArgb(88, 101, 242)
};
```

**Key properties**: `Theme`, `ColorStyle`, `Style` (10 shapes), `IsPrimary`,
`BorderRadius`, `BorderWidth`, `CustomPrimaryColor`/`CustomHoverColor`/`CustomPressedColor`/
`CustomDisabledColor` + text/border variants.
**Events**: standard `Button` events (`Click`, `MouseEnter`, ...).
**Keyboard**: Space/Enter activate (native `ButtonBase` behavior).

---

## ModernDropDownButton

A button that opens a selectable dropdown list. Token-driven (v2).

```csharp
using System.Drawing;
using Podargus.UI.WinForms.Actions;
using Podargus.UI.WinForms.Core.Theming;

var sizeButton = new ModernDropDownButton
{
    Location = new Point(24, 24),
    Size = new Size(180, 36),
    ThemeMode = ThemeMode.Light,   // optional local override; null = ambient/global
    DesignStyle = DesignStyle.DashboardPremium,
    IsPrimary = false
};
sizeButton.Items.Add("Small");
sizeButton.Items.Add("Medium");
sizeButton.Items.Add("Large");
sizeButton.SelectedIndex = 1;

sizeButton.ItemClicked += (_, _) =>
    MessageBox.Show($"Chosen: {sizeButton.SelectedItem}");

this.Controls.Add(sizeButton);
```

**Key properties**: `Items` (`ObservableCollection<object>`), `SelectedIndex`,
`SelectedItem`, `Text` (overrides display text), `IsPrimary`, `DroppedDown`.
**Methods**: `OpenDropDown()`, `CloseDropDown()`.
**Events**: `ItemClicked`, `SelectedIndexChanged`.
**Keyboard**: F4 / Alt+↓ / Space / Enter open; Escape closes.

---

## ModernTextBox

Rounded text input with placeholder, icons, and password reveal. A `UserControl` —
add it to your form like any control; its `Text` property proxies the inner editor.

```csharp
using System;
using System.Drawing;
using Podargus.UI.WinForms.TextBox;
using Podargus.UI.WinForms.TextBox.Enums;

var search = new ModernTextBox
{
    Location = new Point(24, 24),
    Size = new Size(260, 38),
    PlaceholderText = "Search customers...",
    Type = TextBoxType.Search,     // Standard | Password | Search
    Style = TextBoxStyle.DashboardPremium,
    Theme = ThemeMode.Dark         // TextBox.Enums.ThemeMode: Dark | Light
};
search.TextChanged += (_, _) => Console.WriteLine($"Now: {search.Text}");

this.Controls.Add(search);
```

Password with reveal:

```csharp
using Podargus.UI.WinForms.TextBox;
using Podargus.UI.WinForms.TextBox.Enums;

var password = new ModernTextBox
{
    PlaceholderText = "Password",
    Type = TextBoxType.Password,
    Style = TextBoxStyle.MaterialFlat
};
```

**Key properties**: `Text`, `PlaceholderText`, `Type`, `Style`, `Theme`.
**Events**: `TextChanged` (re-declared on the control).

---

## ModernComboBox

Owner-drawn dropdown with search filtering and keyboard navigation.

```csharp
using System;
using System.Drawing;
using Podargus.UI.WinForms.ComboBox;
using Podargus.UI.WinForms.ComboBox.Enums;
// Alias avoids clashing with System.Windows.Forms.ComboBoxStyle
using ComboStyle = Podargus.UI.WinForms.ComboBox.Enums.ComboBoxStyle;

var combo = new ModernComboBox
{
    Location = new Point(24, 24),
    Size = new Size(220, 38),
    Theme = ThemeMode.Dark,          // ComboBox.Enums.ThemeMode: Dark | Light
    Style = ComboStyle.DashboardPremium,
    EnableSearch = true,             // type-to-filter
    MaxDropDownHeight = 240
};
combo.Items.Add("Washington");
combo.Items.Add("Oregon");
combo.Items.Add("California");
combo.SelectedIndex = 0;

combo.SelectedIndexChanged += (_, _) =>
    Console.WriteLine($"Selected: {combo.SelectedItem}");
combo.DropDownOpened += (_, _) => Console.WriteLine("opened");
combo.DropDownClosed += (_, _) => Console.WriteLine("closed");

this.Controls.Add(combo);
```

Object items with `DisplayMember`/`ValueMember` (resolved by reflection on each item):

```csharp
using Podargus.UI.WinForms.ComboBox;

var customers = new[]
{
    new { Id = 1, Name = "Acme Corp" },
    new { Id = 2, Name = "Northwind" }
};

var bound = new ModernComboBox { EnableSearch = true };
foreach (var customer in customers)
{
    bound.Items.Add(customer);
}
bound.DisplayMember = "Name";
bound.ValueMember = "Id";
bound.SelectedIndex = 0;

int customerId = (int)bound.SelectedValue; // 1
```

> `ModernComboBox` has no `DataSource` property — populate `Items` with your objects
> (or strings) and use `DisplayMember`/`ValueMember` for object display/key values.

**Key properties**: `Items`, `ItemsView` (read-only), `SelectedIndex`, `SelectedItem`,
`SelectedValue`, `DisplayMember`, `ValueMember`, `EnableSearch`, `MaxDropDownHeight`,
`DroppedDown`, `Theme`, `Style`, `Custom*`/`Surface*`/`Border*` colors.
**Events**: `SelectedIndexChanged`, `SelectedValueChanged`, `DropDownOpened`, `DropDownClosed`.
**Keyboard**: ↑/↓ navigate (open when closed), Enter/Space select, Escape closes, type-to-search.

---

## ModernNumericBox

Clamped decimal input with spinner buttons, keyboard stepping, and mouse wheel.

```csharp
using System;
using Podargus.UI.WinForms.Numeric;

var qty = new ModernNumericBox
{
    Location = new System.Drawing.Point(24, 24),
    Size = new System.Drawing.Size(150, 34),
    Minimum = 0,
    Maximum = 100,
    Increment = 5,
    DecimalPlaces = 0,
    Value = 25,
    ReadOnly = false
};
qty.ValueChanged += (_, _) => Console.WriteLine($"Value: {qty.Value}");

this.Controls.Add(qty);
```

**Key properties**: `Value` (decimal, clamped), `Minimum`, `Maximum`, `Increment`,
`DecimalPlaces`, `ReadOnly`.
**Events**: `ValueChanged` (raises only on real changes).
**Keyboard**: ↑/↓ step, Enter commits, Escape reverts while editing.

---

## ModernCheckBox

Vector-rendered checkbox deriving from `System.Windows.Forms.CheckBox` —
`Checked`, `CheckState`, `ThreeState`, and `CheckedChanged` all behave natively.

```csharp
using System;
using System.Drawing;
using Podargus.UI.WinForms.Core.Theming;
using Podargus.UI.WinForms.Selection;

var telemetry = new ModernCheckBox
{
    Text = "Enable telemetry",
    Checked = true,
    Size = new Size(190, 24),
    ThemeMode = ThemeMode.Light,   // optional; null inherits ambient/global theme
    DesignStyle = DesignStyle.DashboardPremium
};
telemetry.CheckedChanged += (_, _) => Console.WriteLine(telemetry.Checked);

this.Controls.Add(telemetry);
```

Three-state (indeterminate) checkbox:

```csharp
using Podargus.UI.WinForms.Selection;

var triState = new ModernCheckBox
{
    Text = "Partially configured",
    ThreeState = true,
    CheckState = System.Windows.Forms.CheckState.Indeterminate
};
```

**Key properties**: native `CheckBox` members + `ThemeMode`, `DesignStyle` (nullable overrides).
**Events**: `CheckedChanged`, `ThreeStateChanged` (native).
**Keyboard**: Space toggles; Tab reaches the control (focus ring drawn).

---

## ModernRadioButton

Vector-rendered radio button deriving from `System.Windows.Forms.RadioButton`.
Arrow-key navigation within a group (same parent container) is native WinForms behavior.

```csharp
using System;
using System.Drawing;
using Podargus.UI.WinForms.Selection;

var standard = new ModernRadioButton
{
    Text = "Standard shipping",
    Checked = true,
    Location = new Point(24, 24),
    Size = new Size(180, 24)
};
var express = new ModernRadioButton
{
    Text = "Express shipping",
    Location = new Point(24, 54),
    Size = new Size(180, 24)
};
express.CheckedChanged += (_, _) =>
{
    if (express.Checked) Console.WriteLine("Express selected");
};

this.Controls.Add(standard);
this.Controls.Add(express);
```

**Key properties**: native `RadioButton` members + `ThemeMode`, `DesignStyle`.
**Events**: `CheckedChanged` (native).
**Keyboard**: Space selects; ↑/↓/←/→ move within the radio group (same container); focus ring drawn.

---

## ModernToggle

60 FPS animated sliding switch deriving from `CheckBox` — same `Checked` semantics.

```csharp
using System;
using Podargus.UI.WinForms.Toggle;
using Podargus.UI.WinForms.Toggle.Enums;

var darkMode = new ModernToggle
{
    Text = "Dark mode",
    Checked = true,
    Location = new System.Drawing.Point(24, 24),
    Size = new System.Drawing.Size(140, 28),
    Theme = ThemeMode.Dark,     // Toggle.Enums.ThemeMode: Dark | Light
    Style = ToggleStyle.DashboardPremium
};
darkMode.CheckedChanged += (_, _) =>
    Console.WriteLine(darkMode.Checked ? "ON" : "OFF");

this.Controls.Add(darkMode);
```

Custom colors (`Style = ToggleStyle.Custom`):

```csharp
using System.Drawing;
using Podargus.UI.WinForms.Toggle;
using Podargus.UI.WinForms.Toggle.Enums;

var toggle = new ModernToggle
{
    Style = ToggleStyle.Custom,
    CustomOnColor = System.Drawing.Color.FromArgb(16, 185, 129),
    CustomOffColor = System.Drawing.Color.FromArgb(75, 85, 99),
    CustomThumbColor = System.Drawing.Color.White
};
```

**Key properties**: native `CheckBox` members + `Theme`, `Style` (5 presets + Custom),
`CustomOnColor`, `CustomOffColor`, `CustomThumbColor`.
**Events**: `CheckedChanged` (native).
**Keyboard**: Space toggles.
