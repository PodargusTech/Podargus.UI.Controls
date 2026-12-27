using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using Podargus.UI.WinForms.Calendar;
using Podargus.UI.WinForms.Core.Theming;
using Podargus.UI.WinForms.Lists;
using Podargus.UI.WinForms.Navigation;
using Xunit;

namespace Podargus.UI.WinForms.Tests;

public class ExpansionWave2Tests
{
    [Fact]
    public void Calendar_SelectsDatesNavigatesMonthsAndRespectsBounds()
    {
        StaTest.Run(() =>
        {
            using var calendar = new ModernCalendar { Size = new Size(308, 280), ThemeMode = ThemeMode.Light };
            calendar.MinDate = new DateTime(2026, 1, 10);
            calendar.MaxDate = new DateTime(2026, 3, 20);
            calendar.DisplayMonth = new DateTime(2026, 2, 1);
            int selectedChanges = 0;
            int monthChanges = 0;
            calendar.SelectedDateChanged += (_, _) => selectedChanges++;
            calendar.DisplayMonthChanged += (_, _) => monthChanges++;

            calendar.SelectedDate = new DateTime(2026, 2, 15, 13, 45, 0);
            Assert.Equal(new DateTime(2026, 2, 15), calendar.SelectedDate);
            Assert.Equal(1, selectedChanges);
            calendar.SelectedDate = new DateTime(2026, 2, 15);
            Assert.Equal(1, selectedChanges);

            calendar.SelectedDate = new DateTime(2026, 1, 1);
            Assert.Equal(new DateTime(2026, 1, 10), calendar.SelectedDate);
            Assert.Equal(new DateTime(2026, 1, 1), calendar.DisplayMonth);
            Assert.Equal(2, selectedChanges);
            Assert.Equal(1, monthChanges);

            calendar.SelectedDate = new DateTime(2026, 6, 1);
            Assert.Equal(new DateTime(2026, 3, 20), calendar.SelectedDate);
            Assert.Equal(new DateTime(2026, 3, 1), calendar.DisplayMonth);
            Assert.Equal(3, selectedChanges);
            Assert.Equal(2, monthChanges);

            calendar.ChangeMonth(-1);
            Assert.Equal(new DateTime(2026, 2, 1), calendar.DisplayMonth);
            Assert.Equal(3, monthChanges);
            calendar.ChangeMonth(-5);
            Assert.Equal(new DateTime(2026, 1, 1), calendar.DisplayMonth);
            Assert.Equal(4, monthChanges);
            calendar.ChangeMonth(-1);
            Assert.Equal(new DateTime(2026, 1, 1), calendar.DisplayMonth);
            Assert.Equal(4, monthChanges);
            calendar.ChangeMonth(10);
            Assert.Equal(new DateTime(2026, 3, 1), calendar.DisplayMonth);
            Assert.Equal(5, monthChanges);

            calendar.SelectedDate = new DateTime(2026, 2, 15);
            Assert.Equal(4, selectedChanges);
            Assert.Equal(6, monthChanges);
            PressKey(calendar, Keys.Right);
            Assert.Equal(new DateTime(2026, 2, 16), calendar.SelectedDate);
            PressKey(calendar, Keys.Up);
            Assert.Equal(new DateTime(2026, 2, 9), calendar.SelectedDate);
            PressKey(calendar, Keys.PageDown);
            Assert.Equal(new DateTime(2026, 3, 1), calendar.DisplayMonth);
            Assert.Equal(new DateTime(2026, 2, 9), calendar.SelectedDate);
            PressKey(calendar, Keys.PageUp);
            Assert.Equal(new DateTime(2026, 2, 1), calendar.DisplayMonth);
            Assert.Equal(6, selectedChanges);
            Assert.Equal(8, monthChanges);

            calendar.MinDate = new DateTime(2026, 3, 25);
            Assert.Equal(new DateTime(2026, 3, 25), calendar.MaxDate);
            Assert.Equal(new DateTime(2026, 3, 25), calendar.SelectedDate);
            Assert.Equal(new DateTime(2026, 3, 1), calendar.DisplayMonth);
            Assert.Equal(7, selectedChanges);
            Assert.Equal(9, monthChanges);
        });
    }

    [Fact]
    public void Calendar_PaintsSelectedDateUsingResolvedThemeTokens()
    {
        StaTest.Run(() =>
        {
            using var calendar = new ModernCalendar { Size = new Size(308, 280), ThemeMode = ThemeMode.Light };
            calendar.DisplayMonth = new DateTime(2026, 2, 1);
            calendar.SelectedDate = new DateTime(2026, 2, 15);

            Rectangle day = StaTest.Invoke<Rectangle>(calendar, "GetDayBounds", new DateTime(2026, 2, 15));
            Assert.True(day.Width > 10);
            Assert.True(day.Height > 10);

            DesignTokens lightTokens = ThemeTokenResolver.Resolve(ThemeMode.Light, DesignStyle.DashboardPremium);
            Color lightSelected = CapturePixel(calendar, day.Left + day.Width / 2, day.Top + 6);
            Color lightSurface = CapturePixel(calendar, 2, day.Top + day.Height / 2);
            Assert.Equal(lightTokens.Primary, lightSelected);
            Assert.Equal(lightTokens.Surface, lightSurface);

            calendar.ThemeMode = ThemeMode.Dark;
            DesignTokens darkTokens = ThemeTokenResolver.Resolve(ThemeMode.Dark, DesignStyle.DashboardPremium);
            Assert.Equal(darkTokens.Primary, CapturePixel(calendar, day.Left + day.Width / 2, day.Top + 6));
            Assert.Equal(darkTokens.Surface, CapturePixel(calendar, 2, day.Top + day.Height / 2));
        });
    }

    [Fact]
    public void DatePicker_OpensCalendarSelectsDateAndRaisesValueChanged()
    {
        StaTest.Run(() =>
        {
            using var form = new Form { StartPosition = FormStartPosition.Manual, Location = new Point(100, 100), Size = new Size(340, 220) };
            using var picker = new ModernDatePicker
            {
                Location = new Point(20, 20),
                Size = new Size(200, 34),
                MinDate = new DateTime(2026, 1, 1),
                MaxDate = new DateTime(2026, 12, 31)
            };
            form.Controls.Add(picker);
            form.Show();
            Application.DoEvents();

            int changes = 0;
            picker.ValueChanged += (_, _) => changes++;
            picker.Value = new DateTime(2026, 5, 10);
            Assert.Equal(new DateTime(2026, 5, 10), picker.Value);
            Assert.Equal(1, changes);
            picker.Value = new DateTime(2025, 12, 31);
            Assert.Equal(new DateTime(2026, 1, 1), picker.Value);
            Assert.Equal(2, changes);
            picker.Value = new DateTime(2027, 1, 1);
            Assert.Equal(new DateTime(2026, 12, 31), picker.Value);
            Assert.Equal(3, changes);
            picker.Value = new DateTime(2026, 5, 10);
            Assert.Equal(4, changes);
            picker.Value = new DateTime(2026, 5, 10);
            Assert.Equal(4, changes);

            picker.OpenCalendar();
            StaTest.WaitUntil(() => picker.DroppedDown);
            var calendar = (ModernCalendar?)StaTest.GetField(picker, "_calendar");
            Assert.NotNull(calendar);
            Assert.Equal(new DateTime(2026, 5, 10), calendar!.SelectedDate);
            Assert.Equal(new DateTime(2026, 5, 1), calendar.DisplayMonth);
            Assert.Equal(new DateTime(2026, 1, 1), calendar.MinDate);
            Assert.Equal(new DateTime(2026, 12, 31), calendar.MaxDate);

            calendar.SelectedDate = new DateTime(2026, 6, 15);
            StaTest.WaitUntil(() => !picker.DroppedDown);
            Assert.Equal(new DateTime(2026, 6, 15), picker.Value);
            Assert.Equal(5, changes);

            PressKey(picker, Keys.F4);
            StaTest.WaitUntil(() => picker.DroppedDown);
            PressKey(picker, Keys.Escape);
            StaTest.WaitUntil(() => !picker.DroppedDown);
            Assert.Equal(5, changes);

            PressKey(picker, Keys.Space);
            StaTest.WaitUntil(() => picker.DroppedDown);
            picker.CloseCalendar();
            StaTest.WaitUntil(() => !picker.DroppedDown);

            picker.MinDate = new DateTime(2026, 8, 1);
            Assert.Equal(new DateTime(2026, 8, 1), picker.Value);
            Assert.Equal(6, changes);
            picker.MaxDate = new DateTime(2026, 7, 1);
            Assert.Equal(new DateTime(2026, 7, 1), picker.MinDate);
            Assert.Equal(new DateTime(2026, 7, 1), picker.Value);
            Assert.Equal(7, changes);

            picker.Value = new DateTime(2026, 7, 20);
            using var pickerBitmap = new Bitmap(200, 34);
            picker.DrawToBitmap(pickerBitmap, new Rectangle(0, 0, 200, 34));
            form.Close();
        });
    }

    [Fact]
    public void ListBox_SelectsItemsWithMouseKeyboardAndScrolls()
    {
        StaTest.Run(() =>
        {
            using var list = new ModernListBox
            {
                Size = new Size(200, 130),
                ItemHeight = 32,
                ThemeMode = ThemeMode.Light
            };
            for (int i = 0; i < 10; i++)
            {
                list.Items.Add("Item " + i);
            }

            int changes = 0;
            list.SelectedIndexChanged += (_, _) => changes++;

            list.SelectedIndex = 1;
            Assert.Equal(1, list.SelectedIndex);
            Assert.Equal("Item 1", list.SelectedItem);
            Assert.Equal(1, changes);
            list.SelectedIndex = 1;
            Assert.Equal(1, changes);

            DesignTokens tokens = ThemeTokenResolver.Resolve(ThemeMode.Light, DesignStyle.DashboardPremium);
            Assert.Equal(tokens.Primary, CapturePixel(list, 13, 5 + 32 + 16));

            list.SelectedIndex = 999;
            Assert.Equal(9, list.SelectedIndex);
            Assert.Equal(2, changes);
            Assert.True(list.TopIndex > 0);

            Click(list, 20, 5 + 16);
            Assert.Equal(7, list.SelectedIndex);
            Assert.Equal(3, changes);

            PressKey(list, Keys.End);
            Assert.Equal(9, list.SelectedIndex);
            Assert.Equal(4, changes);
            PressKey(list, Keys.Home);
            Assert.Equal(0, list.SelectedIndex);
            Assert.Equal(5, changes);
            PressKey(list, Keys.Down);
            Assert.Equal(1, list.SelectedIndex);
            Assert.Equal(6, changes);

            StaTest.Invoke(list, "OnMouseWheel", new MouseEventArgs(MouseButtons.None, 0, 10, 10, -120));
            Assert.True(list.TopIndex > 0);
            StaTest.Invoke(list, "OnMouseWheel", new MouseEventArgs(MouseButtons.None, 0, 10, 10, 120));
            Assert.Equal(0, list.TopIndex);

            list.Items.Clear();
            Assert.Equal(-1, list.SelectedIndex);
            Assert.Null(list.SelectedItem);
            Assert.Equal(7, changes);
            using var bitmap = new Bitmap(list.Width, list.Height);
            list.DrawToBitmap(bitmap, new Rectangle(Point.Empty, list.Size));
        });
    }

    [Fact]
    public void ListView_SupportsColumnsCheckBoxesSelectionAndKeyboard()
    {
        StaTest.Run(() =>
        {
            using var listView = new ModernListView
            {
                Size = new Size(300, 200),
                ThemeMode = ThemeMode.Light
            };
            listView.Columns.Add(new ModernListViewColumn("Name", 140));
            listView.Columns.Add(new ModernListViewColumn("Status", 90, HorizontalAlignment.Center));
            listView.Items.Add(new ModernListViewItem("Alpha", "Ready"));
            listView.Items.Add(new ModernListViewItem("Beta", "Pending"));
            listView.Items.Add(new ModernListViewItem("Gamma", "Done"));
            Assert.Equal(20, new ModernListViewColumn("Tiny", 1).Width);
            Assert.Equal(140, listView.Columns[0].Width);

            int changes = 0;
            listView.SelectedIndexChanged += (_, _) => changes++;

            listView.SelectedItem = listView.Items[1];
            Assert.Equal(1, listView.SelectedIndex);
            Assert.Equal("Beta", listView.SelectedItem?.Text);
            Assert.Equal(1, changes);

            listView.ShowCheckBoxes = true;
            Rectangle checkBox = StaTest.Invoke<Rectangle>(listView, "GetCheckBoxBounds", 1);
            Click(listView, checkBox.Left + checkBox.Width / 2, checkBox.Top + checkBox.Height / 2);
            Assert.True(listView.Items[1].Checked);
            Assert.Equal(1, listView.SelectedIndex);
            Assert.Equal(1, changes);

            Click(listView, 160, 35 + 16);
            Assert.Equal(0, listView.SelectedIndex);
            Assert.Equal(2, changes);
            PressKey(listView, Keys.Space);
            Assert.True(listView.Items[0].Checked);
            Assert.Equal(2, changes);

            PressKey(listView, Keys.Down);
            Assert.Equal(1, listView.SelectedIndex);
            PressKey(listView, Keys.End);
            Assert.Equal(2, listView.SelectedIndex);
            PressKey(listView, Keys.Home);
            Assert.Equal(0, listView.SelectedIndex);
            PressKey(listView, Keys.Up);
            Assert.Equal(0, listView.SelectedIndex);
            Assert.Equal(5, changes);

            DesignTokens tokens = ThemeTokenResolver.Resolve(ThemeMode.Light, DesignStyle.DashboardPremium);
            Assert.Equal(tokens.Primary, CapturePixel(listView, 6, 35 + 16));

            for (int i = 0; i < 8; i++)
            {
                listView.Items.Add(new ModernListViewItem("Extra " + i, "New"));
            }
            PressKey(listView, Keys.End);
            Assert.Equal(10, listView.SelectedIndex);
            Assert.True(listView.TopIndex > 0);
            PressKey(listView, Keys.Home);
            Assert.Equal(0, listView.SelectedIndex);
            Assert.Equal(0, listView.TopIndex);

            StaTest.Invoke(listView, "OnMouseWheel", new MouseEventArgs(MouseButtons.None, 0, 10, 10, -120));
            Assert.True(listView.TopIndex > 0);
            StaTest.Invoke(listView, "OnMouseWheel", new MouseEventArgs(MouseButtons.None, 0, 10, 10, 120));
            Assert.Equal(0, listView.TopIndex);

            listView.Items.Clear();
            listView.RefreshItems();
            Assert.Equal(-1, listView.SelectedIndex);
            Assert.Null(listView.SelectedItem);
            using var bitmap = new Bitmap(listView.Width, listView.Height);
            listView.DrawToBitmap(bitmap, new Rectangle(Point.Empty, listView.Size));
        });
    }

    [Fact]
    public void TreeView_ExpandsCollapsesSelectsAndHandlesKeyboardAndMouse()
    {
        StaTest.Run(() =>
        {
            using var tree = new ModernTreeView
            {
                Size = new Size(300, 200),
                RowHeight = 30,
                Indent = 18,
                ThemeMode = ThemeMode.Light
            };
            var rootA = new ModernTreeNode("Root A");
            var childA1 = new ModernTreeNode("A1");
            var grandChild = new ModernTreeNode("A1a");
            var childA2 = new ModernTreeNode("A2");
            var rootB = new ModernTreeNode("Root B");
            childA1.Nodes.Add(grandChild);
            rootA.Nodes.Add(childA1);
            rootA.Nodes.Add(childA2);
            tree.Nodes.Add(rootA);
            tree.Nodes.Add(rootB);

            int changes = 0;
            tree.SelectedNodeChanged += (_, _) => changes++;
            tree.SelectedNode = rootB;
            Assert.Same(rootB, tree.SelectedNode);
            Assert.Equal(1, changes);
            tree.SelectedNode = rootB;
            Assert.Equal(1, changes);

            tree.SelectedNode = childA1;
            Assert.True(rootA.IsExpanded);
            Assert.Equal(2, changes);
            IReadOnlyList<ModernTreeNode> visible = StaTest.Invoke<IReadOnlyList<ModernTreeNode>>(tree, "GetVisibleNodes");
            Assert.Equal(4, visible.Count);

            PressKey(tree, Keys.Down);
            Assert.Same(childA2, tree.SelectedNode);
            Assert.Equal(3, changes);
            PressKey(tree, Keys.Left);
            Assert.Same(rootA, tree.SelectedNode);
            Assert.Equal(4, changes);
            PressKey(tree, Keys.Left);
            Assert.False(rootA.IsExpanded);
            Assert.Equal(4, changes);
            PressKey(tree, Keys.Right);
            Assert.True(rootA.IsExpanded);
            PressKey(tree, Keys.Right);
            Assert.Same(childA1, tree.SelectedNode);
            Assert.Equal(5, changes);
            PressKey(tree, Keys.Enter);
            Assert.True(childA1.IsExpanded);
            PressKey(tree, Keys.Left);
            Assert.False(childA1.IsExpanded);
            PressKey(tree, Keys.Left);
            Assert.Same(rootA, tree.SelectedNode);
            Assert.Equal(6, changes);

            Rectangle rowBounds = StaTest.Invoke<Rectangle>(tree, "GetNodeRowBounds", rootA);
            int glyphX = rowBounds.Left + 14;
            int glyphY = rowBounds.Top + rowBounds.Height / 2;
            Click(tree, glyphX, glyphY);
            Assert.False(rootA.IsExpanded);
            Click(tree, glyphX, glyphY);
            Assert.True(rootA.IsExpanded);
            Assert.Same(rootA, tree.SelectedNode);
            Assert.Equal(6, changes);

            DesignTokens tokens = ThemeTokenResolver.Resolve(ThemeMode.Light, DesignStyle.DashboardPremium);
            Assert.Equal(tokens.Primary, CapturePixel(tree, 8, 4 + 15));

            tree.ExpandAll();
            Assert.True(rootA.IsExpanded);
            Assert.True(childA1.IsExpanded);
            tree.CollapseAll();
            Assert.False(rootA.IsExpanded);
            Assert.False(childA1.IsExpanded);

            var extraNodes = new List<ModernTreeNode>();
            for (int i = 0; i < 8; i++)
            {
                var node = new ModernTreeNode("R" + i);
                extraNodes.Add(node);
                tree.Nodes.Add(node);
            }
            tree.SelectedNode = extraNodes[7];
            Assert.Equal(7, changes);
            Assert.True(tree.TopRow > 0);
            PressKey(tree, Keys.Home);
            Assert.Same(rootA, tree.SelectedNode);
            Assert.Equal(0, tree.TopRow);
            Assert.Equal(8, changes);

            tree.SelectedNode = extraNodes[6];
            Assert.Equal(9, changes);
            tree.Nodes.Remove(extraNodes[6]);
            Assert.Null(tree.SelectedNode);
            Assert.Equal(10, changes);
            using var bitmap = new Bitmap(tree.Width, tree.Height);
            tree.DrawToBitmap(bitmap, new Rectangle(Point.Empty, tree.Size));
        });
    }

    [Fact]
    public void Pagination_NavigatesPagesAndRaisesEvents()
    {
        StaTest.Run(() =>
        {
            using var pagination = new ModernPagination { ThemeMode = ThemeMode.Light };
            int events = 0;
            PageChangedEventArgs? lastArgs = null;
            pagination.PageChanged += (_, e) =>
            {
                events++;
                lastArgs = e;
            };

            pagination.TotalItems = 95;
            pagination.PageSize = 10;
            Assert.Equal(10, pagination.PageCount);
            Assert.Equal(1, pagination.CurrentPage);
            Assert.False(pagination.HasPreviousPage);
            Assert.True(pagination.HasNextPage);

            pagination.CurrentPage = 5;
            Assert.Equal(1, events);
            Assert.Equal(1, lastArgs?.PreviousPage);
            Assert.Equal(5, lastArgs?.CurrentPage);
            pagination.CurrentPage = 5;
            Assert.Equal(1, events);

            pagination.GoToPage(999);
            Assert.Equal(10, pagination.CurrentPage);
            Assert.Equal(2, events);
            Assert.Equal(5, lastArgs?.PreviousPage);
            Assert.Equal(10, lastArgs?.CurrentPage);
            Assert.False(pagination.HasNextPage);
            pagination.NextPage();
            Assert.Equal(10, pagination.CurrentPage);
            Assert.Equal(2, events);
            pagination.PreviousPage();
            Assert.Equal(9, pagination.CurrentPage);
            Assert.Equal(3, events);
            pagination.GoToPage(-5);
            Assert.Equal(1, pagination.CurrentPage);
            Assert.Equal(4, events);

            pagination.CurrentPage = 3;
            Assert.Equal(5, events);
            pagination.TotalItems = 5;
            Assert.Equal(1, pagination.PageCount);
            Assert.Equal(1, pagination.CurrentPage);
            Assert.Equal(6, events);
            Assert.Equal(3, lastArgs?.PreviousPage);
            Assert.Equal(1, lastArgs?.CurrentPage);

            pagination.PageSize = 1;
            Assert.Equal(5, pagination.PageCount);
            Assert.Equal(6, events);
            pagination.GoToPage(5);
            Assert.Equal(7, events);
            pagination.PageSize = 0;
            Assert.Equal(1, pagination.PageSize);
            Assert.Equal(7, events);

            pagination.TotalItems = 95;
            pagination.PageSize = 10;
            pagination.CurrentPage = 1;
            Assert.Equal(8, events);
            int baseEvents = events;

            PressKey(pagination, Keys.Right);
            Assert.Equal(2, pagination.CurrentPage);
            PressKey(pagination, Keys.Left);
            Assert.Equal(1, pagination.CurrentPage);
            PressKey(pagination, Keys.End);
            Assert.Equal(10, pagination.CurrentPage);
            PressKey(pagination, Keys.Home);
            Assert.Equal(1, pagination.CurrentPage);
            Assert.Equal(baseEvents + 4, events);

            bool found = TryGetButtonBounds(pagination, "next", out Rectangle nextBounds);
            Assert.True(found);
            Click(pagination, nextBounds.Left + nextBounds.Width / 2, nextBounds.Top + nextBounds.Height / 2);
            Assert.Equal(2, pagination.CurrentPage);
            Assert.Equal(baseEvents + 5, events);

            Assert.True(TryGetButtonBounds(pagination, "page:5", out Rectangle page5Bounds));
            Click(pagination, page5Bounds.Left + page5Bounds.Width / 2, page5Bounds.Top + page5Bounds.Height / 2);
            Assert.Equal(5, pagination.CurrentPage);
            Assert.True(TryGetButtonBounds(pagination, "prev", out Rectangle prevBounds));
            Click(pagination, prevBounds.Left + prevBounds.Width / 2, prevBounds.Top + prevBounds.Height / 2);
            Assert.Equal(4, pagination.CurrentPage);
            Assert.True(TryGetButtonBounds(pagination, "last", out Rectangle lastBounds));
            Click(pagination, lastBounds.Left + lastBounds.Width / 2, lastBounds.Top + lastBounds.Height / 2);
            Assert.Equal(10, pagination.CurrentPage);
            Assert.True(TryGetButtonBounds(pagination, "first", out Rectangle firstBounds));
            Click(pagination, firstBounds.Left + firstBounds.Width / 2, firstBounds.Top + firstBounds.Height / 2);
            Assert.Equal(1, pagination.CurrentPage);
            Assert.Equal(baseEvents + 9, events);

            Size preferred = pagination.GetPreferredSize(Size.Empty);
            Assert.True(preferred.Width > 100);
            Assert.True(preferred.Height >= 34);
            Assert.True(TryGetButtonBounds(pagination, "page:1", out Rectangle page1Bounds));
            DesignTokens tokens = ThemeTokenResolver.Resolve(ThemeMode.Light, DesignStyle.DashboardPremium);
            Assert.Equal(tokens.Primary, CapturePixel(pagination, page1Bounds.Left + 6, page1Bounds.Top + page1Bounds.Height / 2));

            pagination.TotalItems = 0;
            Assert.Equal(1, pagination.PageCount);
            Assert.Equal(1, pagination.CurrentPage);
            using var bitmap = new Bitmap(pagination.Width, pagination.Height);
            pagination.DrawToBitmap(bitmap, new Rectangle(Point.Empty, pagination.Size));
        });
    }

    private static void PressKey(Control control, Keys key)
    {
        StaTest.Invoke(control, "OnKeyDown", new KeyEventArgs(key));
    }

    private static void Click(Control control, int x, int y)
    {
        StaTest.Invoke(control, "OnMouseDown", new MouseEventArgs(MouseButtons.Left, 1, x, y, 0));
    }

    private static bool TryGetButtonBounds(ModernPagination pagination, string key, out Rectangle bounds)
    {
        object[] args = { key, Rectangle.Empty };
        bool found = StaTest.Invoke<bool>(pagination, "TryGetButtonBounds", args);
        bounds = (Rectangle)args[1];
        return found;
    }

    private static Color CapturePixel(Control control, int x, int y)
    {
        using var bitmap = new Bitmap(control.Width, control.Height);
        control.DrawToBitmap(bitmap, new Rectangle(0, 0, control.Width, control.Height));
        return bitmap.GetPixel(x, y);
    }
}
