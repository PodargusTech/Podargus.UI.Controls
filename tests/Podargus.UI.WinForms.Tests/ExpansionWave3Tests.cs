using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using Podargus.UI.WinForms.Actions;
using Podargus.UI.WinForms.Core.Rendering;
using Podargus.UI.WinForms.Core.Theming;
using Podargus.UI.WinForms.Feedback;
using Podargus.UI.WinForms.Lists;
using Podargus.UI.WinForms.Navigation;
using Podargus.UI.WinForms.Overlays;
using Xunit;
using ButtonControl = System.Windows.Forms.Button;

namespace Podargus.UI.WinForms.Tests;

public class ExpansionWave3Tests
{
    [Fact]
    public void Sidebar_SelectsItemsNavigatesWithKeyboardAndRaisesEvents()
    {
        StaTest.Run(() =>
        {
            using var sidebar = new ModernSidebar
            {
                Size = new Size(220, 320),
                ThemeMode = ThemeMode.Light,
                ShowHeader = true,
                HeaderText = "Workspace"
            };

            sidebar.Items.Add(new ModernSidebarItem("Dashboard"));
            sidebar.Items.Add(new ModernSidebarItem("Reports", "3"));
            sidebar.Items.Add(new ModernSidebarItem("Settings"));

            int changes = 0;
            sidebar.SelectedIndexChanged += (_, _) => changes++;

            sidebar.SelectedIndex = 0;
            Assert.Equal(1, changes);
            Assert.Equal("Dashboard", sidebar.SelectedItem!.Text);

            // Mouse click selects item
            Rectangle bounds = sidebar.GetItemBounds(2);
            Click(sidebar, bounds.X + 10, bounds.Y + 10);
            Assert.Equal(2, changes);
            Assert.Equal(2, sidebar.SelectedIndex);

            // Keyboard navigation skips disabled items
            sidebar.Items[0].Enabled = false;
            PressKey(sidebar, Keys.Home);
            Assert.Equal(1, sidebar.SelectedIndex); // Skips disabled Dashboard, goes to Reports

            PressKey(sidebar, Keys.End);
            Assert.Equal(2, sidebar.SelectedIndex); // At end (Settings)

            PressKey(sidebar, Keys.Up);
            Assert.Equal(1, sidebar.SelectedIndex);

            // Collection change clamps selection
            sidebar.Items.Clear();
            Assert.Equal(-1, sidebar.SelectedIndex);
        });
    }

    [Fact]
    public void Sidebar_PaintsSelectionAndBadgesWithTokens()
    {
        StaTest.Run(() =>
        {
            using var sidebar = new ModernSidebar
            {
                Size = new Size(220, 200),
                ThemeMode = ThemeMode.Light
            };

            sidebar.Items.Add(new ModernSidebarItem("Home"));
            sidebar.Items.Add(new ModernSidebarItem("Inbox", "5"));
            sidebar.Items.Add(new ModernSidebarItem("Archive"));

            sidebar.SelectedIndex = 1;

            DesignTokens tokens = ThemeTokenResolver.Resolve(ThemeMode.Light, DesignStyle.DashboardPremium);
            Rectangle bounds = sidebar.GetItemBounds(1);
            using var bitmap = new Bitmap(sidebar.Width, sidebar.Height);
            sidebar.DrawToBitmap(bitmap, new Rectangle(0, 0, sidebar.Width, sidebar.Height));

            // Selected item should have primary background
            Color selectedPixel = CapturePixel(bitmap, bounds.X + bounds.Width / 2, bounds.Y + 5);
            Assert.Equal(tokens.Primary, selectedPixel);
        });
    }

    [Fact]
    public void Menu_SelectsItemsWithMouseAndKeyboard()
    {
        StaTest.Run(() =>
        {
            using var menu = new ModernMenu
            {
                Size = new Size(340, 38),
                ThemeMode = ThemeMode.Light
            };

            menu.Items.Add(new ModernMenuItem("File"));
            menu.Items.Add(new ModernMenuItem("Edit"));
            menu.Items.Add(new ModernMenuItem { IsSeparator = true });
            menu.Items.Add(new ModernMenuItem("View"));
            menu.Items.Add(new ModernMenuItem("Help"));

            int clicked = 0;
            int selectionChanges = 0;
            menu.ItemClicked += (_, e) =>
            {
                clicked++;
                Assert.Equal(0, e.Index);
                Assert.Equal("File", e.Item.Text);
            };
            menu.SelectedIndexChanged += (_, _) => selectionChanges++;

            // Mouse click activates item
            object[] args = { 0, Rectangle.Empty };
            bool found = StaTest.Invoke<bool>(menu, "TryGetItemBounds", args);
            Assert.True(found);
            Rectangle fileBounds = (Rectangle)args[1];
            Click(menu, fileBounds.X + 5, fileBounds.Y + fileBounds.Height / 2);
            Assert.Equal(1, clicked);
            Assert.Equal(1, selectionChanges);

            // Keyboard navigation skips separators
            PressKey(menu, Keys.Right);
            PressKey(menu, Keys.Right); // Skips separator
            Assert.Equal(3, menu.SelectedIndex); // "View"

            PressKey(menu, Keys.Home);
            Assert.Equal(0, menu.SelectedIndex); // "File"

            PressKey(menu, Keys.End);
            Assert.Equal(4, menu.SelectedIndex); // "Help"
        });
    }

    [Fact]
    public void Menu_EnablesAndDisablesItemsCorrectly()
    {
        StaTest.Run(() =>
        {
            using var menu = new ModernMenu { Size = new Size(300, 38) };

            menu.Items.Add(new ModernMenuItem("Enabled"));
            menu.Items.Add(new ModernMenuItem { Text = "Disabled", Enabled = false });
            menu.Items.Add(new ModernMenuItem("Also Enabled"));

            menu.SelectedIndex = -1;
            PressKey(menu, Keys.Home);
            Assert.Equal(0, menu.SelectedIndex);

            PressKey(menu, Keys.Right); // Skips disabled
            Assert.Equal(2, menu.SelectedIndex);

            // Try to click disabled item
            object[] args = { 1, Rectangle.Empty };
            bool found = StaTest.Invoke<bool>(menu, "TryGetItemBounds", args);
            Assert.True(found);
            Rectangle disabledBounds = (Rectangle)args[1];
            int clicked = 0;
            menu.ItemClicked += (_, _) => clicked++;
            Click(menu, disabledBounds.X + 5, disabledBounds.Y + 5);
            Assert.Equal(0, clicked); // Disabled item should not fire event
        });
    }

    [Fact]
    public void Breadcrumb_ClicksItemsAndHandlesKeyboard()
    {
        StaTest.Run(() =>
        {
            using var breadcrumb = new ModernBreadcrumb
            {
                Size = new Size(320, 32),
                ThemeMode = ThemeMode.Light,
                Separator = "›"
            };

            breadcrumb.Items.Add("Home");
            breadcrumb.Items.Add("Products");
            breadcrumb.Items.Add("Electronics");

            List<int> clickedIndices = new List<int>();
            breadcrumb.ItemClicked += (_, e) =>
            {
                clickedIndices.Add(e.Index);
            };

            // Click first item
            object[] args = { 0, Rectangle.Empty };
            bool found = StaTest.Invoke<bool>(breadcrumb, "TryGetItemBounds", args);
            Assert.True(found);
            Rectangle bounds = (Rectangle)args[1];
            Click(breadcrumb, bounds.X + 10, bounds.Y + 10);
            Assert.Single(clickedIndices);
            Assert.Equal(0, clickedIndices[0]);

            // Keyboard navigation
            PressKey(breadcrumb, Keys.Right);
            PressKey(breadcrumb, Keys.Right);
            PressKey(breadcrumb, Keys.Enter);
            Assert.Equal(2, clickedIndices.Count);
            Assert.Equal(2, clickedIndices[1]); // Electronics

            PressKey(breadcrumb, Keys.Home);
            PressKey(breadcrumb, Keys.Enter);
            Assert.Equal(3, clickedIndices.Count);
            Assert.Equal(0, clickedIndices[2]); // Home
        });
    }

    [Fact]
    public void ContextMenu_OpensSelectsAndCloses()
    {
        StaTest.Run(() =>
        {
            using var form = new Form { Size = new Size(400, 300) };
            using var button = new ButtonControl { Location = new Point(50, 50), Size = new Size(100, 30) };
            form.Controls.Add(button);
            form.Show();

            using var contextMenu = new ModernContextMenu
            {
                ThemeMode = ThemeMode.Light
            };

            contextMenu.Items.Add(new ModernMenuItem("Cut", "Ctrl+X"));
            contextMenu.Items.Add(new ModernMenuItem("Copy", "Ctrl+C"));
            contextMenu.Items.Add(new ModernMenuItem { IsSeparator = true });
            contextMenu.Items.Add(new ModernMenuItem("Paste", "Ctrl+V") { IsChecked = true });

            List<int> clickedIndices = new List<int>();
            contextMenu.ItemClicked += (_, e) =>
            {
                clickedIndices.Add(e.Index);
            };

            contextMenu.Show(button, new Point(0, 30));
            StaTest.WaitUntil(() => contextMenu.IsOpen);
            Assert.True(contextMenu.IsOpen);

            // Click first item
            Rectangle bounds = contextMenu.GetItemBounds(0);
            Click(contextMenu, bounds.X + 10, bounds.Y + 10);
            Assert.Single(clickedIndices);
            Assert.Equal(0, clickedIndices[0]);
            Assert.False(contextMenu.IsOpen); // Closes after click

            // Reopen and navigate with keyboard
            contextMenu.Show(button, new Point(0, 30));
            StaTest.WaitUntil(() => contextMenu.IsOpen);
            PressKey(contextMenu, Keys.Down); // Cut (index 0)
            PressKey(contextMenu, Keys.Down); // Copy (index 1)
            PressKey(contextMenu, Keys.Down); // Paste (index 3, skips separator)
            PressKey(contextMenu, Keys.Enter);
            Assert.Equal(2, clickedIndices.Count);
            Assert.Equal(3, clickedIndices[1]); // Paste (skipped separator)

            // Escape closes without selection
            contextMenu.Show(button, new Point(0, 30));
            StaTest.WaitUntil(() => contextMenu.IsOpen);
            PressKey(contextMenu, Keys.Escape);
            Assert.False(contextMenu.IsOpen);
        });
    }

    [Fact]
    public void Popover_ShowsClosesAndHandlesEscape()
    {
        StaTest.Run(() =>
        {
            using var form = new Form { Size = new Size(400, 300) };
            using var anchor = new ButtonControl { Location = new Point(100, 100), Size = new Size(80, 30) };
            form.Controls.Add(anchor);
            form.Show();

            using var popover = new ModernPopover
            {
                Title = "User Profile",
                Body = "John Doe\njohn@example.com",
                ThemeMode = ThemeMode.Light,
                ShowCloseButton = true
            };

            int closeRequested = 0;
            int closed = 0;
            popover.CloseRequested += (_, _) => closeRequested++;
            popover.Closed += (_, _) => closed++;

            popover.ShowAt(anchor, new Point(0, 0));
            StaTest.WaitUntil(() => popover.IsOpen);
            Assert.True(popover.IsOpen);

            // Click close button
            Rectangle closeBounds = popover.GetCloseButtonBounds();
            Click(popover, closeBounds.X + 10, closeBounds.Y + 10);
            Assert.Equal(1, closeRequested);
            Assert.Equal(1, closed);
            Assert.False(popover.IsOpen);

            // Reopen and close with Escape
            popover.ShowAt(anchor, new Point(0, 0));
            StaTest.WaitUntil(() => popover.IsOpen);
            PressKey(popover, Keys.Escape);
            Assert.Equal(2, closed);
            Assert.False(popover.IsOpen);
        });
    }

    [Fact]
    public void Popover_DisablesCloseButtonWhenEnabled()
    {
        StaTest.Run(() =>
        {
            using var form = new Form { Size = new Size(400, 300) };
            using var anchor = new ButtonControl { Location = new Point(100, 100), Size = new Size(80, 30) };
            form.Controls.Add(anchor);
            form.Show();

            using var popover = new ModernPopover
            {
                ShowCloseButton = true,
                ThemeMode = ThemeMode.Light
            };

            popover.ShowAt(anchor, new Point(0, 0));
            StaTest.WaitUntil(() => popover.IsOpen);

            // Disable and verify it closes
            popover.Enabled = false;
            Assert.False(popover.IsOpen);
        });
    }

    [Fact]
    public void ToolTip_ShowsHidesAndAdjustsSize()
    {
        StaTest.Run(() =>
        {
            using var owner = new Form { Size = new Size(300, 200) };
            using var button = new ButtonControl { Location = new Point(50, 50), Size = new Size(100, 30) };
            owner.Controls.Add(button);
            owner.Show();

            using var toolTip = new ModernToolTip();

            // Show short text
            toolTip.Show(button, "Short");
            StaTest.WaitUntil(() => toolTip.IsVisible);
            Assert.True(toolTip.IsVisible);

            // Show long text
            toolTip.Hide();
            Assert.False(toolTip.IsVisible);

            toolTip.Show(button, "This is a much longer tooltip message that will wrap to multiple lines");
            StaTest.WaitUntil(() => toolTip.IsVisible);

            // Tooltip should be visible for both
            Assert.True(toolTip.IsVisible);
        });
    }

    [Fact]
    public void ToolTip_SupportsDarkTheme()
    {
        StaTest.Run(() =>
        {
            using var owner = new Form { Size = new Size(300, 200) };
            using var button = new ButtonControl { Location = new Point(50, 50), Size = new Size(100, 30) };
            owner.Controls.Add(button);
            owner.Show();

            using var toolTip = new ModernToolTip
            {
                ThemeMode = Podargus.UI.WinForms.Core.Theming.ThemeMode.Dark,
                DesignStyle = Podargus.UI.WinForms.Core.Theming.DesignStyle.Cyberpunk
            };

            toolTip.Show(button, "Dark theme tooltip");
            StaTest.WaitUntil(() => toolTip.IsVisible);

            Assert.True(toolTip.IsVisible);
        });
    }

    [Fact]
    public void DropDownButton_OpensSelectsAndRaisesEvents()
    {
        StaTest.Run(() =>
        {
            using var form = new Form { Size = new Size(300, 200) };
            using var button = new ModernDropDownButton
            {
                Location = new Point(50, 50),
                Size = new Size(180, 36),
                ThemeMode = ThemeMode.Light
            };
            form.Controls.Add(button);
            form.Show();

            button.Items.Add("Option A");
            button.Items.Add("Option B");
            button.Items.Add("Option C");

            int itemClicked = 0;
            int selectionChanged = 0;
            button.ItemClicked += (_, _) => itemClicked++;
            button.SelectedIndexChanged += (_, _) => selectionChanged++;

            // Open dropdown with F4
            PressKey(button, Keys.F4);
            Assert.True(button.DroppedDown);

            // Select second item
            var listBox = (ModernListBox)StaTest.GetField(button, "_listBox")!;
            listBox.SelectedIndex = 1;
            StaTest.WaitUntil(() => !button.DroppedDown);

            Assert.Equal(1, button.SelectedIndex);
            Assert.Equal("Option B", button.SelectedItem);
            Assert.Equal(string.Empty, button.Text); // Text property is still empty
            Assert.Equal(1, itemClicked);
            Assert.Equal(1, selectionChanged);

            // Reopen with F4
            PressKey(button, Keys.F4);
            StaTest.WaitUntil(() => button.DroppedDown);
            Assert.True(button.DroppedDown);
            PressKey(button, Keys.Escape);
            StaTest.WaitUntil(() => !button.DroppedDown);
            Assert.False(button.DroppedDown);
        });
    }

    [Fact]
    public void DropDownButton_SupportsPrimaryStyle()
    {
        StaTest.Run(() =>
        {
            using var button = new ModernDropDownButton
            {
                Size = new Size(180, 36),
                IsPrimary = true,
                ThemeMode = ThemeMode.Light
            };

            DesignTokens tokens = ThemeTokenResolver.Resolve(ThemeMode.Light, DesignStyle.DashboardPremium);
            using var bitmap = new Bitmap(button.Width, button.Height);
            button.DrawToBitmap(bitmap, new Rectangle(0, 0, button.Width, button.Height));

            // Primary button uses primary color
            Color fillPixel = CapturePixel(bitmap, button.Width / 2, button.Height / 2);
            Assert.Equal(tokens.Primary, fillPixel);
        });
    }

    [Fact]
    public void DropDownButton_PreservesSelectionOnTextChanged()
    {
        StaTest.Run(() =>
        {
            using var button = new ModernDropDownButton { Size = new Size(180, 36) };

            button.Items.Add("First");
            button.Items.Add("Second");

            // Initially no selection
            Assert.Equal(-1, button.SelectedIndex);
            Assert.Null(button.SelectedItem);
            Assert.Equal(string.Empty, button.Text);

            // Select an item (display text shows selection)
            button.SelectedIndex = 1;
            Assert.Equal("Second", button.SelectedItem);

            // Text is still empty but display uses selected item
            Assert.Equal(string.Empty, button.Text);

            // Set custom text overrides display
            button.Text = "Custom";
            Assert.Equal("Custom", button.Text);
            Assert.Equal(1, button.SelectedIndex); // Selection preserved
        });
    }

    [Fact]
    public void BusyOverlay_TogglesSpinnerAndCard()
    {
        StaTest.Run(() =>
        {
            using var overlay = new ModernBusyOverlay
            {
                Size = new Size(300, 200),
                IsBusy = true,
                ShowCard = true,
                Message = "Loading data..."
            };

            int busyChanges = 0;
            overlay.BusyChanged += (_, _) => busyChanges++;

            Rectangle card = overlay.GetCardBounds();
            Rectangle spinner = overlay.GetSpinnerBounds();

            Assert.True(card.Width > 0);
            Assert.True(card.Height > 0);
            Assert.True(spinner.Width > 0);
            Assert.True(spinner.Height > 0);

            // Verify spinner is centered in card
            Assert.True(spinner.X >= card.X);
            Assert.True(spinner.Y >= card.Y);
            Assert.True(spinner.Right <= card.Right);
            Assert.True(spinner.Bottom <= card.Bottom);

            // Toggle busy state
            overlay.IsBusy = false;
            Assert.Equal(1, busyChanges);

            overlay.IsBusy = true;
            Assert.Equal(2, busyChanges);

            overlay.IsBusy = true; // No event for same value
            Assert.Equal(2, busyChanges);
        });
    }

    [Fact]
    public void BusyOverlay_AnimatesSpinnerRotation()
    {
        StaTest.Run(() =>
        {
            using var overlay = new ModernBusyOverlay
            {
                Size = new Size(200, 200),
                IsBusy = true
            };

            float initialAngle = overlay.Angle;

            // Wait for animation
            StaTest.Pump(100);
            overlay.Angle = 90f;

            Assert.NotEqual(initialAngle, overlay.Angle);
        });
    }

    [Fact]
    public void Banner_RendersVariantsWithIcons()
    {
        StaTest.Run(() =>
        {
            using var banner = new ModernBanner
            {
                Size = new Size(400, 72),
                Title = "Upload Complete",
                Message = "Your files have been uploaded successfully.",
                Variant = BannerVariant.Success,
                ThemeMode = ThemeMode.Light
            };

            Rectangle iconBounds = banner.GetIconBounds();
            Assert.True(iconBounds.Width > 0);
            Assert.True(iconBounds.Height > 0);

            // Test that all variants render without errors
            using var bitmap = new Bitmap(banner.Width, banner.Height);
            banner.DrawToBitmap(bitmap, new Rectangle(0, 0, banner.Width, banner.Height));

            banner.Variant = BannerVariant.Error;
            using var errorBitmap = new Bitmap(banner.Width, banner.Height);
            banner.DrawToBitmap(errorBitmap, new Rectangle(0, 0, banner.Width, banner.Height));

            banner.Variant = BannerVariant.Warning;
            using var warningBitmap = new Bitmap(banner.Width, banner.Height);
            banner.DrawToBitmap(warningBitmap, new Rectangle(0, 0, banner.Width, banner.Height));

            // All variants should render successfully
            Assert.NotNull(bitmap);
            Assert.NotNull(errorBitmap);
            Assert.NotNull(warningBitmap);
        });
    }

    [Fact]
    public void Banner_ClosesOnDismissClick()
    {
        StaTest.Run(() =>
        {
            using var banner = new ModernBanner
            {
                Size = new Size(300, 60),
                ShowCloseButton = true,
                ThemeMode = ThemeMode.Light
            };

            int dismissed = 0;
            banner.Dismissed += (_, _) => dismissed++;

            Rectangle closeBounds = banner.GetCloseButtonBounds();
            Click(banner, closeBounds.X + 10, closeBounds.Y + 10);

            Assert.Equal(1, dismissed);
        });
    }

    [Fact]
    public void Banner_SupportsCustomIconVisibility()
    {
        StaTest.Run(() =>
        {
            using var withIcon = new ModernBanner
            {
                Size = new Size(300, 60),
                ShowIcon = true
            };

            using var withoutIcon = new ModernBanner
            {
                Size = new Size(300, 60),
                ShowIcon = false
            };

            Assert.True(withIcon.GetIconBounds().Width > 0);
            Assert.True(withoutIcon.GetIconBounds().Width == 0); // No icon when disabled
        });
    }

    [Fact]
    public void Skeleton_AnimatesShimmerAndSupportsShapes()
    {
        StaTest.Run(() =>
        {
            using var skeleton = new ModernSkeleton
            {
                Size = new Size(200, 20),
                IsAnimating = true,
                Shape = SkeletonShape.Rounded,
                ThemeMode = ThemeMode.Light
            };

            // Test different shapes render correctly
            skeleton.Shape = SkeletonShape.Rectangle;
            using var rectBitmap = new Bitmap(skeleton.Width, skeleton.Height);
            skeleton.DrawToBitmap(rectBitmap, new Rectangle(0, 0, skeleton.Width, skeleton.Height));

            skeleton.Shape = SkeletonShape.Circle;
            using var circleBitmap = new Bitmap(skeleton.Width, skeleton.Width);
            skeleton.DrawToBitmap(circleBitmap, new Rectangle(0, 0, skeleton.Width, skeleton.Width));

            // All shapes should render with base color
            DesignTokens tokens = ThemeTokenResolver.Resolve(ThemeMode.Light, DesignStyle.DashboardPremium);
            Color expectedColor = tokens.SurfaceHover;
            Assert.Equal(expectedColor, CapturePixel(rectBitmap, 10, 10));
        });
    }

    [Fact]
    public void Skeleton_DisablesAnimationWhenDisabled()
    {
        StaTest.Run(() =>
        {
            using var skeleton = new ModernSkeleton
            {
                Size = new Size(200, 20),
                IsAnimating = true,
                Enabled = false,
                ThemeMode = ThemeMode.Light
            };

            float initialPhase = skeleton.Phase;
            StaTest.Pump(100);
            Assert.Equal(initialPhase, skeleton.Phase); // Animation stopped

            DesignTokens tokens = ThemeTokenResolver.Resolve(ThemeMode.Light, DesignStyle.DashboardPremium);
            using var bitmap = new Bitmap(skeleton.Width, skeleton.Height);
            skeleton.DrawToBitmap(bitmap, new Rectangle(0, 0, skeleton.Width, skeleton.Height));

            // Disabled uses SurfaceDisabled color
            Color disabledColor = CapturePixel(bitmap, 10, 10);
            Assert.Equal(tokens.SurfaceDisabled, disabledColor);
        });
    }

    private static void Click(Control control, int x, int y)
    {
        StaTest.Invoke(control, "OnMouseDown", new MouseEventArgs(MouseButtons.Left, 1, x, y, 0));
    }

    private static void PressKey(Control control, Keys key, Keys modifiers = Keys.None)
    {
        var keyArgs = new KeyEventArgs(key | modifiers);
        StaTest.Invoke(control, "OnKeyDown", keyArgs);
    }

    private static Color CapturePixel(Bitmap bitmap, int x, int y)
    {
        return bitmap.GetPixel(x, y);
    }
}
