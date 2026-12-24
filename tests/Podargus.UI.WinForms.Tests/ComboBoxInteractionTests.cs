using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using Podargus.UI.WinForms.ComboBox;
using Xunit;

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
}
