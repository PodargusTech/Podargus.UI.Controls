# Lists & Navigation

[← Usage examples index](README.md) · [Suite README](../../src/Podargus.UI.WinForms/README.md)

Controls: `ModernListBox`, `ModernListView`, `ModernTreeView`, `ModernPagination`,
`ModernSidebar`, `ModernMenu`, `ModernBreadcrumb`, `ModernTabControl`, `ModernExpander`.

All list controls are token-driven (v2): they accept `ThemeMode`/`DesignStyle` local
overrides (from `Podargus.UI.WinForms.Core.Theming`) and inherit ambient themes otherwise.
Selection scrolls into view automatically and focus is always visible.

---

## ModernListBox

Token-themed selection list with wheel scrolling.

```csharp
using System;
using System.Drawing;
using Podargus.UI.WinForms.Lists;

var pages = new ModernListBox
{
    Location = new Point(24, 24),
    Size = new Size(210, 180),
    ItemHeight = 32,
    EmptyText = "No pages yet"
};
pages.Items.Add("Dashboard");
pages.Items.Add("Reports");
pages.Items.Add("Invoices");
pages.SelectedIndex = 1;

pages.SelectedIndexChanged += (_, _) =>
    Console.WriteLine($"Selected: {pages.SelectedItem}");

this.Controls.Add(pages);
```

**Key properties**: `Items` (`ObservableCollection<object>`), `SelectedIndex`,
`SelectedItem`, `ItemHeight`, `EmptyText`, `TopIndex` (read).
**Events**: `SelectedIndexChanged`.
**Keyboard**: ↑/↓ move selection, Home/End jump, PageUp/PageDown page; selection stays
scrolled into view.

---

## ModernListView

Column list view with optional row checkboxes and grid lines.

```csharp
using System;
using System.Drawing;
using System.Windows.Forms;
using Podargus.UI.WinForms.Lists;

var grid = new ModernListView
{
    Location = new Point(24, 24),
    Size = new Size(460, 200),
    ShowCheckBoxes = true,
    ShowGridLines = true,
    ShowHeader = true
};
grid.Columns.Add(new ModernListViewColumn("Customer", 180));
grid.Columns.Add(new ModernListViewColumn("Status", 110, HorizontalAlignment.Center));
grid.Columns.Add(new ModernListViewColumn("Amount", 90, HorizontalAlignment.Right));
grid.Items.Add(new ModernListViewItem("Acme Corp", "Active", "$12,400"));
grid.Items.Add(new ModernListViewItem("Northwind", "Pending", "$8,150"));
grid.Items.Add(new ModernListViewItem("Contoso", "Active", "$21,900"));
grid.SelectedIndex = 0;

grid.SelectedIndexChanged += (_, _) =>
    Console.WriteLine($"Row: {grid.SelectedItem?.Text}");

this.Controls.Add(grid);
```

**Key properties**: `Columns`, `Items`, `SelectedIndex`, `SelectedItem`, `ShowCheckBoxes`,
`ShowGridLines`, `ShowHeader`, `HeaderHeight`, `RowHeight`, `EmptyText`.
**Methods**: `RefreshItems()` after mutating row/column properties.
**Events**: `SelectedIndexChanged`.
**Keyboard**: ↑/↓/Home/End/PageUp/PageDown move selection; **Space toggles the row
checkbox** (when `ShowCheckBoxes = true`).

---

## ModernTreeView

Hierarchical tree with expand/collapse.

```csharp
using System.Drawing;
using Podargus.UI.WinForms.Lists;

var tree = new ModernTreeView
{
    Location = new Point(24, 24),
    Size = new Size(260, 200)
};

var workspace = new ModernTreeNode("Workspace") { IsExpanded = true };
var documents = new ModernTreeNode("Documents") { IsExpanded = true };
documents.Nodes.Add(new ModernTreeNode("Invoices"));
documents.Nodes.Add(new ModernTreeNode("Contracts"));
workspace.Nodes.Add(documents);
workspace.Nodes.Add(new ModernTreeNode("Reports"));
workspace.Nodes.Add(new ModernTreeNode("Archive"));
tree.Nodes.Add(workspace);
tree.SelectedNode = documents.Nodes[0];

this.Controls.Add(tree);
```

**Key members**: `Nodes` (`ModernTreeNodeCollection`), `SelectedNode`;
`ModernTreeNode(string text)` with `IsExpanded`, `Nodes`, `Text`.
**Keyboard**: ↑/↓ move through visible nodes, → expands or enters the first child,
← collapses or returns to the parent, Home/End jump, PageUp/PageDown page.

---

## ModernPagination

Page navigation bar with numbered buttons and ellipses.

```csharp
using System;
using System.Drawing;
using Podargus.UI.WinForms.Navigation;

var pager = new ModernPagination
{
    Location = new Point(24, 24),
    Size = new Size(520, 38),
    TotalItems = 95,
    PageSize = 10,
    CurrentPage = 3
};
pager.PageChanged += (_, e) =>
    Console.WriteLine($"Page {e.PreviousPage} -> {e.CurrentPage} of {pager.PageCount} ({pager.TotalItems} items)");

this.Controls.Add(pager);
```

**Key properties**: `TotalItems`, `PageSize`, `CurrentPage` (clamped), `PageCount` (read).
**Events**: `PageChanged` (`PageChangedEventArgs` with `CurrentPage`, `PreviousPage`).
**Keyboard**: ←/→ and PageUp/PageDown step pages, Home/End jump to first/last.

---

## ModernSidebar

Vertical navigation sidebar with badges, selection, and scrolling.

```csharp
using System;
using System.Drawing;
using Podargus.UI.WinForms.Navigation;

var sidebar = new ModernSidebar
{
    Location = new Point(0, 0),
    Size = new Size(220, 400),
    HeaderText = "Workspace",
    ShowHeader = true,
    ItemHeight = 38
};
sidebar.Items.Add(new ModernSidebarItem("Dashboard"));
sidebar.Items.Add(new ModernSidebarItem("Inbox", "5"));   // second arg = badge text
sidebar.Items.Add(new ModernSidebarItem("Reports"));
sidebar.Items.Add(new ModernSidebarItem("Settings"));
sidebar.SelectedIndex = 0;

sidebar.SelectedIndexChanged += (_, _) =>
    Console.WriteLine($"Nav: {sidebar.SelectedItem?.Text}");

this.Controls.Add(sidebar);
```

**Key properties**: `Items` (`ObservableCollection<ModernSidebarItem>`), `SelectedIndex`,
`SelectedItem`, `ItemHeight`, `HeaderText`, `ShowHeader`, `TopIndex` (read).
**Events**: `SelectedIndexChanged`.
**Keyboard**: ↑/↓ move, Home/End jump, PageUp/PageDown page (disabled items skipped).

---

## ModernMenu

Horizontal menu bar with separators and activation events.

```csharp
using System;
using System.Drawing;
using Podargus.UI.WinForms.Navigation;

var menu = new ModernMenu
{
    Location = new Point(0, 0),
    Size = new Size(420, 38)
};
menu.Items.Add(new ModernMenuItem("File"));
menu.Items.Add(new ModernMenuItem("Edit"));
menu.Items.Add(new ModernMenuItem { IsSeparator = true });
menu.Items.Add(new ModernMenuItem("View"));
menu.Items.Add(new ModernMenuItem("Help"));

menu.ItemClicked += (_, e) =>
    Console.WriteLine($"Clicked: {e.Item.Text} (index {e.Index})");
menu.SelectedIndexChanged += (_, _) =>
    Console.WriteLine($"Selected: {menu.SelectedIndex}");

this.Controls.Add(menu);
```

**Key properties**: `Items` (`ObservableCollection<ModernMenuItem>`), `SelectedIndex`.
`ModernMenuItem(string text, string? shortcut = null)` with `Enabled`, `IsSeparator`,
`IsChecked`, `Tag`.
**Events**: `ItemClicked` (`ModernMenuItemClickedEventArgs`), `SelectedIndexChanged`.
**Keyboard**: ←/→ move (separators skipped), Home/End jump, Enter/Space activate.

---

## ModernBreadcrumb

Clickable breadcrumb trail with a customizable separator.

```csharp
using System;
using System.Drawing;
using Podargus.UI.WinForms.Navigation;

var trail = new ModernBreadcrumb
{
    Location = new Point(24, 24),
    Size = new Size(360, 32),
    Separator = "›"
};
trail.Items.Add("Home");
trail.Items.Add("Products");
trail.Items.Add("Electronics");

trail.ItemClicked += (_, e) =>
    Console.WriteLine($"Navigate to: {e.Text} (index {e.Index})");

this.Controls.Add(trail);
```

**Key properties**: `Items` (`ObservableCollection<string>`), `Separator`.
**Events**: `ItemClicked` (`ModernBreadcrumbItemClickedEventArgs` with `Index`, `Text`).
**Keyboard**: ←/→ move the active crumb, Home/End jump, Enter/Space activate.

---

## ModernTabControl

Animated tabs with underline, pill, and sidebar layouts. Derives from
`System.Windows.Forms.TabControl` — `TabPages`, `SelectedTab`, and page content work natively.

```csharp
using System.Drawing;
using Podargus.UI.WinForms.TabControl;
using Podargus.UI.WinForms.TabControl.Enums;

var tabs = new ModernTabControl
{
    Dock = DockStyle.Fill,
    Theme = ThemeMode.Dark,            // TabControl.Enums.ThemeMode: Dark | Light
    Style = TabDesignStyle.DashboardPremium,
    LayoutStyle = TabLayoutStyle.TopPill  // TopUnderline | TopPill | Sidebar
};

var home = new TabPage("Home") { BackColor = Color.FromArgb(24, 24, 30) };
var settings = new TabPage("Settings") { BackColor = Color.FromArgb(24, 24, 30) };
tabs.TabPages.Add(home);
tabs.TabPages.Add(settings);

this.Controls.Add(tabs);
```

**Key properties**: `Theme`, `Style` (`TabDesignStyle`), `LayoutStyle` (`TabLayoutStyle`)
+ native `TabControl` members (`TabPages`, `SelectedTab`, `SelectedIndex`).
**Keyboard**: native TabControl behavior (Ctrl+Tab cycles pages; arrows navigate the
page strip).

---

## ModernExpander

Animated collapsible panel with rotating chevron and child hosting.

```csharp
using System;
using System.Drawing;
using System.Windows.Forms;
using Podargus.UI.WinForms.Expander;
using Podargus.UI.WinForms.Expander.Enums;

var expander = new ModernExpander
{
    Location = new Point(24, 24),
    Size = new Size(320, 220),
    PrimaryText = "Advanced settings",
    SecondaryText = "Proxy, caching, and telemetry",
    IsExpanded = true,
    AnimationDuration = 200,
    Theme = ThemeMode.Dark,          // Expander.Enums.ThemeMode: Dark | Light
    Style = ExpanderStyle.DashboardPremium
};

var content = new Label
{
    Text = "Child controls host inside the expander body.",
    Dock = DockStyle.Fill,
    ForeColor = Color.White
};
expander.Controls.Add(content);

expander.ExpandedChanged += (_, _) =>
    Console.WriteLine(expander.IsExpanded ? "expanded" : "collapsed");

this.Controls.Add(expander);
```

**Key properties**: `IsExpanded`, `PrimaryText`, `SecondaryText`, `AccentColor`,
`HeaderHeight`, `ExpandedHeight`, `BorderRadius`, `AnimationDuration`, `Theme`, `Style`,
`Custom*` colors + child hosting via `Controls`.
**Events**: `ExpandedChanged`.
**Keyboard**: Enter/Space toggle when focused.
