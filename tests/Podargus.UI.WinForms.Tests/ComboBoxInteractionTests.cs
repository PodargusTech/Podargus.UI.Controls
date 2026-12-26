using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using Podargus.UI.WinForms.ComboBox;
using Podargus.UI.WinForms.ComboBox.Enums;
using Xunit;
using ComboBoxStyleEnum = Podargus.UI.WinForms.ComboBox.Enums.ComboBoxStyle;

namespace Podargus.UI.WinForms.Tests;

public class ModernComboBoxInteractionTests
{
    private static Form CreateHost(ModernComboBox combo)
    {
        var form = new Form { StartPosition = FormStartPosition.Manual, Location = new Point(100, 100), Size = new Size(500, 400) };
        combo.Location = new Point(20, 20);
        combo.Size = new Size(250, 36);
        form.Controls.Add(combo);
        form.Show();
        Application.DoEvents();
        return form;
    }

    [Fact]
    public void Dropdown_ItemsAddedAfterConstruction_ShowsItemsAndRespectsMaxDropDownHeight()
    {
        StaTest.Run(() =>
        {
            using var combo = new ModernComboBox { MaxDropDownHeight = 100 };
            for (int i = 0; i < 12; i++) combo.Items.Add($"Item {i}");

            using var form = CreateHost(combo);
            combo.DroppedDown = true;
            StaTest.Pump(80);

            Assert.True(combo.DroppedDown);
            var filtered = (System.Collections.IEnumerable)StaTest.GetField(combo, "_filteredIndices")!;
            Assert.Equal(12, filtered.Cast<object>().Count());
            var dropdown = (Control)StaTest.GetField(combo, "_dropdownControl")!;
            Assert.True(dropdown.Height <= 102, $"Expected dropdown height limited by MaxDropDownHeight, got {dropdown.Height}");

            combo.DroppedDown = false;
            StaTest.Pump(50);
            Assert.False(combo.DroppedDown);
        });
    }

    [Fact]
    public void Dropdown_KeyboardDown_WithDynamicallyAddedItems_DoesNotThrowAndSelectsFirst()
    {
        StaTest.Run(() =>
        {
            using var combo = new ModernComboBox();
            combo.Items.Add("Alpha");
            combo.Items.Add("Beta");
            using var form = CreateHost(combo);

            combo.DroppedDown = true;
            StaTest.Pump(50);
            StaTest.Invoke(combo, "OnKeyDown", new KeyEventArgs(Keys.Down));
            Assert.Equal(0, combo.SelectedIndex);
            Assert.Equal("Alpha", combo.SelectedItem);

            StaTest.Invoke(combo, "OnKeyDown", new KeyEventArgs(Keys.Down));
            Assert.Equal(1, combo.SelectedIndex);
            combo.DroppedDown = false;
        });
    }

    [Fact]
    public void Search_NoMatches_PreservesSelectionAndEscapeRestoresOriginalSelection()
    {
        StaTest.Run(() =>
        {
            using var combo = new ModernComboBox { EnableSearch = true };
            combo.Items.Add("Alpha");
            combo.Items.Add("Beta");
            combo.Items.Add("Gamma");
            combo.SelectedIndex = 1;
            using var form = CreateHost(combo);

            combo.DroppedDown = true;
            StaTest.Pump(50);
            StaTest.Invoke(combo, "OnKeyPress", new KeyPressEventArgs('z'));
            StaTest.Pump(20);

            Assert.Equal(1, combo.SelectedIndex);
            var filtered = (System.Collections.IEnumerable)StaTest.GetField(combo, "_filteredIndices")!;
            Assert.Empty(filtered.Cast<object>());

            // Pressing Down on an empty filtered result must be a safe no-op.
            StaTest.Invoke(combo, "OnKeyDown", new KeyEventArgs(Keys.Down));
            Assert.Equal(1, combo.SelectedIndex);

            StaTest.Invoke(combo, "OnKeyDown", new KeyEventArgs(Keys.Down));
            // The search was reset after a no-match? Selection still valid; now test Escape after navigation.
            combo.SelectedIndex = 2;
            StaTest.Invoke(combo, "OnKeyDown", new KeyEventArgs(Keys.Escape));
            Assert.Equal(1, combo.SelectedIndex);
            Assert.False(combo.DroppedDown);
        });
    }

    [Fact]
    public void DropDownClosed_FiresOnce_WhenClosedProgrammatically()
    {
        StaTest.Run(() =>
        {
            using var combo = new ModernComboBox();
            combo.Items.Add("One");
            combo.Items.Add("Two");
            using var form = CreateHost(combo);

            int opened = 0, closed = 0;
            combo.DropDownOpened += (_, _) => opened++;
            combo.DropDownClosed += (_, _) => closed++;

            combo.DroppedDown = true;
            StaTest.Pump(50);
            combo.DroppedDown = false;
            StaTest.Pump(50);

            Assert.Equal(1, opened);
            Assert.Equal(1, closed);
        });
    }

    [Fact]
    public void SelectionProperties_HandleInvalidValuesAndClearingConsistently()
    {
        StaTest.Run(() =>
        {
            using var combo = new ModernComboBox();
            combo.Items.Add("One");
            combo.Items.Add("Two");
            int changes = 0;
            combo.SelectedIndexChanged += (_, _) => changes++;

            combo.SelectedIndex = 5; // out of range ignored
            Assert.Equal(-1, combo.SelectedIndex);
            Assert.Equal(0, changes);

            combo.SelectedIndex = 1;
            Assert.Equal(1, combo.SelectedIndex);
            Assert.Equal("Two", combo.SelectedItem);
            Assert.Equal(1, changes);

            combo.SelectedIndex = 1; // unchanged must not raise duplicate event
            Assert.Equal(1, changes);

            combo.SelectedItem = "missing"; // unknown object ignored instead of corrupting state
            Assert.Equal(1, combo.SelectedIndex);
            Assert.Equal("Two", combo.SelectedItem);

            combo.SelectedItem = null;
            Assert.Equal(-1, combo.SelectedIndex);
            Assert.Null(combo.SelectedItem);
            Assert.Equal(2, changes);

            combo.SelectedIndex = 0;
            combo.SelectedValue = null;
            Assert.Equal(-1, combo.SelectedIndex);
            Assert.Null(combo.SelectedValue);
        });
    }

    [Fact]
    public void Dropdown_RendersToBitmap_WithItems()
    {
        StaTest.Run(() =>
        {
            using var combo = new ModernComboBox { MaxDropDownHeight = 200 };
            for (int i = 0; i < 20; i++) combo.Items.Add($"Row {i}");
            using var form = CreateHost(combo);

            combo.DroppedDown = true;
            StaTest.Pump(50);
            var dropdown = (Control)StaTest.GetField(combo, "_dropdownControl")!;
            using var bmp = new Bitmap(Math.Max(1, dropdown.Width), Math.Max(1, dropdown.Height));
            dropdown.DrawToBitmap(bmp, new Rectangle(0, 0, bmp.Width, bmp.Height));

            Assert.True(bmp.Width >= 200);
            Assert.True(bmp.Height > 32);
            combo.DroppedDown = false;
        });
    }

    [Fact]
    public void Keyboard_ClosedArrows_ChangeSelectionWithoutOpening_AndHandleEmptyItems()
    {
        StaTest.Run(() =>
        {
            using var combo = new ModernComboBox();
            using var form = CreateHost(combo);

            var emptyDown = new KeyEventArgs(Keys.Down);
            StaTest.Invoke(combo, "OnKeyDown", emptyDown);
            Assert.True(emptyDown.Handled);
            Assert.False(combo.DroppedDown);
            Assert.Equal(-1, combo.SelectedIndex);

            combo.Items.Add("Alpha");
            combo.Items.Add("Beta");
            combo.Items.Add("Gamma");

            var firstDown = new KeyEventArgs(Keys.Down);
            StaTest.Invoke(combo, "OnKeyDown", firstDown);
            Assert.True(firstDown.Handled);
            Assert.False(combo.DroppedDown);
            Assert.Equal(0, combo.SelectedIndex);

            StaTest.Invoke(combo, "OnKeyDown", new KeyEventArgs(Keys.Down));
            Assert.Equal(1, combo.SelectedIndex);

            StaTest.Invoke(combo, "OnKeyDown", new KeyEventArgs(Keys.Up));
            Assert.Equal(0, combo.SelectedIndex);

            StaTest.Invoke(combo, "OnKeyDown", new KeyEventArgs(Keys.Up));
            Assert.Equal(0, combo.SelectedIndex);

            combo.SelectedIndex = 2;
            StaTest.Invoke(combo, "OnKeyDown", new KeyEventArgs(Keys.Down));
            Assert.Equal(2, combo.SelectedIndex);
            Assert.False(combo.DroppedDown);
        });
    }

    [Fact]
    public void Keyboard_EnterAndSpace_OpenAndConfirmSelection()
    {
        StaTest.Run(() =>
        {
            using var combo = new ModernComboBox();
            combo.Items.Add("Alpha");
            combo.Items.Add("Beta");
            combo.Items.Add("Gamma");
            using var form = CreateHost(combo);

            var openWithEnter = new KeyEventArgs(Keys.Enter);
            StaTest.Invoke(combo, "OnKeyDown", openWithEnter);
            Assert.True(openWithEnter.Handled);
            Assert.True(combo.DroppedDown);
            StaTest.Pump(20);

            StaTest.Invoke(combo, "OnKeyDown", new KeyEventArgs(Keys.Down));
            StaTest.Invoke(combo, "OnKeyDown", new KeyEventArgs(Keys.Down));
            Assert.Equal(1, combo.SelectedIndex);

            var confirmWithEnter = new KeyEventArgs(Keys.Enter);
            StaTest.Invoke(combo, "OnKeyDown", confirmWithEnter);
            Assert.True(confirmWithEnter.Handled);
            Assert.False(combo.DroppedDown);
            Assert.Equal(1, combo.SelectedIndex);

            var openWithSpace = new KeyEventArgs(Keys.Space);
            StaTest.Invoke(combo, "OnKeyDown", openWithSpace);
            Assert.True(openWithSpace.Handled);
            Assert.True(combo.DroppedDown);

            StaTest.Invoke(combo, "OnKeyDown", new KeyEventArgs(Keys.Down));
            Assert.Equal(2, combo.SelectedIndex);

            var confirmWithSpace = new KeyEventArgs(Keys.Space);
            StaTest.Invoke(combo, "OnKeyDown", confirmWithSpace);
            Assert.True(confirmWithSpace.Handled);
            Assert.False(combo.DroppedDown);
            Assert.Equal(2, combo.SelectedIndex);
        });
    }

    [Fact]
    public void Keyboard_Escape_RestoresOriginalSelection_ClosesAndKeepsFocus()
    {
        StaTest.Run(() =>
        {
            using var combo = new ModernComboBox();
            combo.Items.Add("Alpha");
            combo.Items.Add("Beta");
            combo.Items.Add("Gamma");
            combo.Items.Add("Delta");
            combo.SelectedIndex = 2;
            using var form = CreateHost(combo);

            form.Activate();
            combo.Focus();
            StaTest.Pump(30);
            Assert.True(combo.Focused);

            combo.DroppedDown = true;
            StaTest.Pump(30);
            Assert.True(combo.Focused);

            StaTest.Invoke(combo, "OnKeyDown", new KeyEventArgs(Keys.Down));
            Assert.Equal(3, combo.SelectedIndex);

            var escape = new KeyEventArgs(Keys.Escape);
            StaTest.Invoke(combo, "OnKeyDown", escape);
            Assert.True(escape.Handled);
            Assert.False(combo.DroppedDown);
            Assert.Equal(2, combo.SelectedIndex);
            Assert.True(combo.Focused);

            combo.SelectedIndex = -1;
            combo.DroppedDown = true;
            StaTest.Pump(20);
            StaTest.Invoke(combo, "OnKeyDown", new KeyEventArgs(Keys.Down));
            Assert.Equal(0, combo.SelectedIndex);

            StaTest.Invoke(combo, "OnKeyDown", new KeyEventArgs(Keys.Escape));
            Assert.False(combo.DroppedDown);
            Assert.Equal(-1, combo.SelectedIndex);
            Assert.True(combo.Focused);
        });
    }

    [Fact]
    public void Search_FiltersAndSpaceConfirms_AndTabIsNotAnInputKey()
    {
        StaTest.Run(() =>
        {
            using var combo = new ModernComboBox { EnableSearch = true };
            combo.Items.Add("Alpha");
            combo.Items.Add("Beta");
            combo.Items.Add("Gamma");
            combo.SelectedIndex = 2;
            using var form = CreateHost(combo);

            combo.DroppedDown = true;
            StaTest.Pump(20);

            Assert.False(StaTest.Invoke<bool>(combo, "IsInputKey", Keys.Tab));
            Assert.False(StaTest.Invoke<bool>(combo, "IsInputKey", Keys.Tab | Keys.Shift));
            Assert.True(StaTest.Invoke<bool>(combo, "IsInputKey", Keys.Up));
            Assert.True(StaTest.Invoke<bool>(combo, "IsInputKey", Keys.Down));
            Assert.True(StaTest.Invoke<bool>(combo, "IsInputKey", Keys.Enter));
            Assert.True(StaTest.Invoke<bool>(combo, "IsInputKey", Keys.Space));
            Assert.True(StaTest.Invoke<bool>(combo, "IsInputKey", Keys.Escape));

            StaTest.Invoke(combo, "OnKeyPress", new KeyPressEventArgs('m'));
            var filtered = (System.Collections.IEnumerable)StaTest.GetField(combo, "_filteredIndices")!;
            Assert.Equal(new[] { 2 }, filtered.Cast<int>().ToArray());
            Assert.Equal(2, combo.SelectedIndex);

            StaTest.Invoke(combo, "OnKeyPress", new KeyPressEventArgs((char)Keys.Back));
            filtered = (System.Collections.IEnumerable)StaTest.GetField(combo, "_filteredIndices")!;
            Assert.Equal(3, filtered.Cast<int>().Count());

            StaTest.Invoke(combo, "OnKeyPress", new KeyPressEventArgs('e'));
            filtered = (System.Collections.IEnumerable)StaTest.GetField(combo, "_filteredIndices")!;
            Assert.Equal(new[] { 1 }, filtered.Cast<int>().ToArray());

            StaTest.Invoke(combo, "OnKeyDown", new KeyEventArgs(Keys.Down));
            Assert.Equal(1, combo.SelectedIndex);

            var space = new KeyEventArgs(Keys.Space);
            StaTest.Invoke(combo, "OnKeyDown", space);
            Assert.True(space.Handled);
            Assert.False(combo.DroppedDown);
            Assert.Equal(1, combo.SelectedIndex);

            combo.DroppedDown = true;
            StaTest.Pump(20);
            Assert.True(combo.DroppedDown);
            combo.DroppedDown = false;

            Assert.False(StaTest.Invoke<bool>(combo, "IsInputKey", Keys.Escape));
        });
    }

    [Fact]
    public void Mouse_BodyAndArrowClicks_ToggleOnce_AndClickingOwnerWhileOpenDoesNotReopen()
    {
        StaTest.Run(() =>
        {
            using var combo = new ModernComboBox();
            combo.Items.Add("Alpha");
            combo.Items.Add("Beta");
            using var form = CreateHost(combo);
            form.Activate();
            combo.Focus();
            StaTest.Pump(20);

            int opened = 0, closed = 0;
            combo.DropDownOpened += (_, _) => opened++;
            combo.DropDownClosed += (_, _) => closed++;

            var body = new Point(combo.Width / 2, combo.Height / 2);
            StaTest.Invoke(combo, "OnMouseDown", new MouseEventArgs(MouseButtons.Left, 1, body.X, body.Y, 0));
            StaTest.Pump(20);
            Assert.True(combo.DroppedDown);
            Assert.Equal(1, opened);

            StaTest.Invoke(combo, "OnMouseUp", new MouseEventArgs(MouseButtons.Left, 1, body.X, body.Y, 0));
            StaTest.Invoke(combo, "OnMouseDown", new MouseEventArgs(MouseButtons.Left, 1, body.X, body.Y, 0));
            StaTest.Pump(20);
            Assert.False(combo.DroppedDown);
            Assert.Equal(1, closed);
            Assert.Equal(1, opened);

            var arrow = (Rectangle)StaTest.GetField(combo, "_arrowBounds")!;
            var arrowPoint = new Point(arrow.Left + arrow.Width / 2, arrow.Top + arrow.Height / 2);
            StaTest.Invoke(combo, "OnMouseDown", new MouseEventArgs(MouseButtons.Left, 1, arrowPoint.X, arrowPoint.Y, 0));
            StaTest.Pump(20);
            Assert.True(combo.DroppedDown);
            Assert.Equal(2, opened);

            StaTest.Invoke(combo, "OnMouseUp", new MouseEventArgs(MouseButtons.Left, 1, arrowPoint.X, arrowPoint.Y, 0));
            StaTest.Invoke(combo, "OnMouseDown", new MouseEventArgs(MouseButtons.Left, 1, arrowPoint.X, arrowPoint.Y, 0));
            StaTest.Pump(20);
            Assert.False(combo.DroppedDown);
            Assert.Equal(2, closed);
        });
    }

    [Fact]
    public void Mouse_OutsideClickHelper_AndFilterRegistration_TrackDropdownState()
    {
        StaTest.Run(() =>
        {
            using var combo = new ModernComboBox();
            combo.Items.Add("Alpha");
            combo.Items.Add("Beta");
            using var form = CreateHost(combo);

            combo.DroppedDown = true;
            StaTest.Pump(30);
            Assert.True(combo.DroppedDown);

            var dropdown = (Control)StaTest.GetField(combo, "_dropdownControl")!;
            var ownerScreen = combo.RectangleToScreen(combo.ClientRectangle);
            var popupScreen = dropdown.RectangleToScreen(dropdown.ClientRectangle);
            var insideOwner = new Point(ownerScreen.Left + 4, ownerScreen.Top + 4);
            var insidePopup = new Point(popupScreen.Left + 4, popupScreen.Top + 4);
            var outside = new Point(popupScreen.Right + 40, popupScreen.Bottom + 40);

            Assert.False(StaTest.Invoke<bool>(combo, "ShouldCloseForOutsideMouseDown", insideOwner));
            Assert.False(StaTest.Invoke<bool>(combo, "ShouldCloseForOutsideMouseDown", insidePopup));
            Assert.True(StaTest.Invoke<bool>(combo, "ShouldCloseForOutsideMouseDown", outside));
            Assert.True((bool)StaTest.GetField(combo, "_messageFilterRegistered")!);
            Assert.NotNull(StaTest.GetField(combo, "_dropdownMessageFilter"));

            combo.DroppedDown = false;
            StaTest.Pump(20);
            Assert.False((bool)StaTest.GetField(combo, "_messageFilterRegistered")!);
        });
    }

    [Fact]
    public void Mouse_DropdownItem_HoverAndClick_SelectsAndCloses()
    {
        StaTest.Run(() =>
        {
            using var combo = new ModernComboBox();
            combo.Items.Add("Alpha");
            combo.Items.Add("Beta");
            combo.Items.Add("Gamma");
            combo.SelectedIndex = 0;
            using var form = CreateHost(combo);

            int closed = 0;
            combo.DropDownClosed += (_, _) => closed++;

            combo.DroppedDown = true;
            StaTest.Pump(30);
            var dropdown = (Control)StaTest.GetField(combo, "_dropdownControl")!;

            StaTest.Invoke(dropdown, "OnMouseMove", new MouseEventArgs(MouseButtons.None, 0, 40, 2 + 32 + 16, 0));
            Assert.Equal(1, (int)StaTest.GetField(combo, "_hoveredItemIndex")!);

            StaTest.Invoke(dropdown, "OnMouseLeave", EventArgs.Empty);
            Assert.Equal(-1, (int)StaTest.GetField(combo, "_hoveredItemIndex")!);

            StaTest.Invoke(dropdown, "OnMouseDown", new MouseEventArgs(MouseButtons.Left, 1, 40, 2 + 32 + 16, 0));
            StaTest.Pump(20);
            Assert.Equal(1, combo.SelectedIndex);
            Assert.Equal("Beta", combo.SelectedItem);
            Assert.False(combo.DroppedDown);
            Assert.Equal(1, closed);
        });
    }

    [Fact]
    public void FocusLeave_DisableDeactivateAndDispose_CloseDropdownIdempotently()
    {
        StaTest.Run(() =>
        {
            using var combo = new ModernComboBox();
            combo.Items.Add("Alpha");
            combo.Items.Add("Beta");
            using var form = CreateHost(combo);
            using var other = new System.Windows.Forms.TextBox { Location = new Point(320, 20), Size = new Size(100, 24) };
            form.Controls.Add(other);

            int closed = 0;
            combo.DropDownClosed += (_, _) => closed++;

            form.Activate();
            combo.Focus();
            StaTest.Pump(20);
            combo.DroppedDown = true;
            StaTest.Pump(20);

            other.Focus();
            StaTest.Pump(30);
            Assert.False(combo.DroppedDown);
            Assert.Equal(1, closed);

            combo.Focus();
            combo.DroppedDown = true;
            StaTest.Pump(20);
            combo.Enabled = false;
            Assert.False(combo.DroppedDown);
            Assert.Equal(2, closed);
            combo.DroppedDown = true;
            Assert.False(combo.DroppedDown);
            combo.Enabled = true;

            combo.DroppedDown = true;
            StaTest.Pump(20);
            StaTest.Invoke(form, "OnDeactivate", EventArgs.Empty);
            Assert.False(combo.DroppedDown);
            Assert.Equal(3, closed);
            Assert.False((bool)StaTest.GetField(combo, "_messageFilterRegistered")!);

            combo.DroppedDown = true;
            StaTest.Pump(20);
            combo.Dispose();
            Assert.False(combo.DroppedDown);
            Assert.Equal(4, closed);
            Assert.False((bool)StaTest.GetField(combo, "_messageFilterRegistered")!);
        });
    }

    [Fact]
    public void Rendering_AllStylesThemesAndStates_UseModernPaletteAndCustomColors()
    {
        StaTest.Run(() =>
        {
            using var combo = new ModernComboBox { MaxDropDownHeight = 160 };
            combo.Items.Add("Alpha");
            combo.Items.Add("Beta");
            combo.Items.Add("Gamma");
            using var form = CreateHost(combo);
            combo.Size = new Size(240, 36);

            foreach (ComboBoxStyleEnum style in Enum.GetValues(typeof(ComboBoxStyleEnum)))
            {
                foreach (ThemeMode theme in Enum.GetValues(typeof(ThemeMode)))
                {
                    combo.Style = style;
                    combo.Theme = theme;
                    using var bmp = new Bitmap(combo.Width, combo.Height);
                    combo.DrawToBitmap(bmp, new Rectangle(0, 0, bmp.Width, bmp.Height));
                    Color pixel = bmp.GetPixel(combo.Width / 2, 4);
                    Assert.Equal(255, pixel.A);
                    Assert.NotEqual(Color.FromArgb(0, 0, 0, 0), pixel);
                }
            }

            combo.Style = ComboBoxStyleEnum.DashboardPremium;
            combo.Theme = ThemeMode.Light;
            combo.Refresh();
            using (var bmp = new Bitmap(combo.Width, combo.Height))
            {
                combo.DrawToBitmap(bmp, new Rectangle(0, 0, bmp.Width, bmp.Height));
                Assert.Equal(Color.FromArgb(248, 250, 252), bmp.GetPixel(combo.Width / 2, 4));
            }

            combo.Theme = ThemeMode.Dark;
            using (var bmp = new Bitmap(combo.Width, combo.Height))
            {
                combo.DrawToBitmap(bmp, new Rectangle(0, 0, bmp.Width, bmp.Height));
                Assert.Equal(Color.FromArgb(32, 32, 38), bmp.GetPixel(combo.Width / 2, 4));
            }

            combo.Style = ComboBoxStyleEnum.Cyberpunk;
            using (var bmp = new Bitmap(combo.Width, combo.Height))
            {
                combo.DrawToBitmap(bmp, new Rectangle(0, 0, bmp.Width, bmp.Height));
                Assert.Equal(Color.FromArgb(12, 12, 14), bmp.GetPixel(combo.Width / 2, 4));
            }

            combo.Style = ComboBoxStyleEnum.Custom;
            combo.CustomBackColor = Color.FromArgb(10, 80, 40);
            combo.CustomSelectedColor = Color.FromArgb(220, 40, 90);
            combo.CustomBorderColor = Color.FromArgb(30, 160, 90);
            using (var bmp = new Bitmap(combo.Width, combo.Height))
            {
                combo.DrawToBitmap(bmp, new Rectangle(0, 0, bmp.Width, bmp.Height));
                Assert.Equal(Color.FromArgb(10, 80, 40), bmp.GetPixel(combo.Width / 2, 4));
                Assert.NotEqual(Color.FromArgb(10, 80, 40), bmp.GetPixel(combo.Width / 2, 1));
            }

            combo.Style = ComboBoxStyleEnum.DashboardPremium;
            combo.Theme = ThemeMode.Light;
            StaTest.SetField(combo, "_isHovered", true);
            using (var bmp = new Bitmap(combo.Width, combo.Height))
            {
                combo.DrawToBitmap(bmp, new Rectangle(0, 0, bmp.Width, bmp.Height));
                Assert.NotEqual(Color.FromArgb(248, 250, 252), bmp.GetPixel(combo.Width / 2, 4));
            }
            StaTest.SetField(combo, "_isHovered", false);

            StaTest.SetField(combo, "_isPressed", true);
            using (var bmp = new Bitmap(combo.Width, combo.Height))
            {
                combo.DrawToBitmap(bmp, new Rectangle(0, 0, bmp.Width, bmp.Height));
                Assert.NotEqual(Color.FromArgb(248, 250, 252), bmp.GetPixel(combo.Width / 2, 4));
            }
            StaTest.SetField(combo, "_isPressed", false);

            StaTest.SetField(combo, "_isFocused", true);
            using (var bmp = new Bitmap(combo.Width, combo.Height))
            {
                combo.DrawToBitmap(bmp, new Rectangle(0, 0, bmp.Width, bmp.Height));
                Assert.Equal(Color.FromArgb(0, 120, 212), bmp.GetPixel(combo.Width / 2, 1));
            }
            StaTest.SetField(combo, "_isFocused", false);

            combo.Enabled = false;
            using (var bmp = new Bitmap(combo.Width, combo.Height))
            {
                combo.DrawToBitmap(bmp, new Rectangle(0, 0, bmp.Width, bmp.Height));
                Assert.NotEqual(Color.FromArgb(248, 250, 252), bmp.GetPixel(combo.Width / 2, 4));
            }
            combo.Enabled = true;

            combo.SelectedIndex = 0;
            combo.DroppedDown = true;
            StaTest.Pump(30);
            var dropdown = (Control)StaTest.GetField(combo, "_dropdownControl")!;
            StaTest.Invoke(dropdown, "OnMouseMove", new MouseEventArgs(MouseButtons.None, 0, 40, 2 + 32 + 16, 0));

            using (var bmp = new Bitmap(Math.Max(1, dropdown.Width), Math.Max(1, dropdown.Height)))
            {
                dropdown.DrawToBitmap(bmp, new Rectangle(0, 0, bmp.Width, bmp.Height));
                Assert.Equal(Color.FromArgb(0, 120, 212), bmp.GetPixel(dropdown.Width - 10, 2 + 16));
                Assert.NotEqual(Color.FromArgb(255, 255, 255), bmp.GetPixel(dropdown.Width - 10, 2 + 32 + 16));
                Assert.Equal(Color.FromArgb(255, 255, 255), bmp.GetPixel(2, 2 + 16));
            }

            combo.DroppedDown = false;
        });
    }
}
