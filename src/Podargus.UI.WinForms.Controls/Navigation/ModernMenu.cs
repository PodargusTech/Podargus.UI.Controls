using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using Podargus.UI.WinForms.Core.Dpi;
using Podargus.UI.WinForms.Core.Interaction;
using Podargus.UI.WinForms.Core.Rendering;
using Podargus.UI.WinForms.Core.Theming;

namespace Podargus.UI.WinForms.Navigation;

/// <summary>
/// A token-themed horizontal menu bar with hover, keyboard navigation, and item activation.
/// </summary>
[DebuggerStepThrough]
[ToolboxItem(true)]
[DefaultEvent("ItemClicked")]
[DefaultProperty("Items")]
[Description("A token-themed horizontal menu bar.")]
public class ModernMenu : TokenControl
{
    private int _selectedIndex = -1;
    private int _hoverIndex = -1;

    /// <summary>
    /// Initializes a new menu bar.
    /// </summary>
    public ModernMenu()
    {
        Items = new ObservableCollection<ModernMenuItem>();
        Items.CollectionChanged += Items_CollectionChanged;
        TabStop = true;
        AccessibleRole = AccessibleRole.MenuBar;
        Size = new Size(340, 38);
    }

    /// <summary>
    /// Raised when a menu item is activated.
    /// </summary>
    public event EventHandler<ModernMenuItemClickedEventArgs>? ItemClicked;

    /// <summary>
    /// Raised when <see cref="SelectedIndex"/> changes.
    /// </summary>
    public event EventHandler? SelectedIndexChanged;

    /// <summary>
    /// Gets the menu item collection.
    /// </summary>
    [Browsable(false)]
    public ObservableCollection<ModernMenuItem> Items { get; }

    /// <summary>
    /// Gets or sets the keyboard-selected item index, or -1 when none is selected.
    /// </summary>
    [Category("Modern Menu")]
    [DefaultValue(-1)]
    public int SelectedIndex
    {
        get => _selectedIndex;
        set
        {
            int next = value < 0 || value >= Items.Count ? -1 : value;
            if (_selectedIndex == next) return;
            _selectedIndex = next;
            OnSelectedIndexChanged(EventArgs.Empty);
            Invalidate();
        }
    }

    /// <summary>
    /// Raises the <see cref="ItemClicked"/> event.
    /// </summary>
    protected virtual void OnItemClicked(ModernMenuItemClickedEventArgs e)
    {
        ItemClicked?.Invoke(this, e);
    }

    /// <summary>
    /// Raises the <see cref="SelectedIndexChanged"/> event.
    /// </summary>
    protected virtual void OnSelectedIndexChanged(EventArgs e)
    {
        SelectedIndexChanged?.Invoke(this, e);
    }

    /// <inheritdoc />
    public override Size GetPreferredSize(Size proposedSize)
    {
        int width = DpiHelper.Scale(this, 12);
        for (int i = 0; i < Items.Count; i++)
        {
            width += Items[i].IsSeparator
                ? DpiHelper.Scale(this, 14)
                : TextRenderer.MeasureText(Items[i].Text, Font).Width + DpiHelper.Scale(this, 24);
        }
        int height = Math.Max(DpiHelper.Scale(this, 32), Font.Height + DpiHelper.Scale(this, 18));
        return new Size(Math.Max(DpiHelper.Scale(this, 80), width), height);
    }

    /// <inheritdoc />
    protected override void OnPaint(PaintEventArgs e)
    {
        if (e == null) throw new ArgumentNullException(nameof(e));
        base.OnPaint(e);

        Graphics graphics = e.Graphics;
        PrepareGraphics(graphics);
        graphics.Clear(GetParentBackColor());

        DesignTokens tokens = ResolveTokens();
        Rectangle bounds = new Rectangle(1, 1, Math.Max(0, Width - 3), Math.Max(0, Height - 3));
        if (bounds.Width <= 0 || bounds.Height <= 0) return;

        using (GraphicsPath framePath = GraphicsPathFactory.CreateRoundedRectangle(bounds, tokens.SmallCornerRadius))
        using (var fill = new SolidBrush(Enabled ? tokens.Surface : tokens.SurfaceDisabled))
        using (var border = new Pen(State.Focused ? tokens.BorderFocus : tokens.Border, State.Focused ? 1.6f : 1f))
        {
            graphics.FillPath(fill, framePath);
            graphics.DrawPath(border, framePath);
        }

        List<MenuSlot> slots = BuildLayout();
        for (int i = 0; i < slots.Count; i++)
        {
            MenuSlot slot = slots[i];
            ModernMenuItem item = Items[slot.Index];
            if (item.IsSeparator)
            {
                int lineX = slot.Bounds.Left + slot.Bounds.Width / 2;
                using var separator = new Pen(Enabled ? tokens.Border : tokens.BorderDisabled, 1f);
                graphics.DrawLine(separator, lineX, slot.Bounds.Top + DpiHelper.Scale(this, 7), lineX, slot.Bounds.Bottom - DpiHelper.Scale(this, 7));
                continue;
            }

            bool selected = slot.Index == _selectedIndex;
            bool hovered = slot.Index == _hoverIndex && Enabled && item.Enabled && !selected;
            if (selected || hovered)
            {
                Rectangle pill = Rectangle.Inflate(slot.Bounds, -1, -1);
                using GraphicsPath pillPath = GraphicsPathFactory.CreateRoundedRectangle(pill, DpiHelper.Scale(this, 5));
                Color pillColor = selected ? (item.Enabled ? tokens.Primary : tokens.PrimaryDisabled) : tokens.SurfaceHover;
                using var pillBrush = new SolidBrush(pillColor);
                graphics.FillPath(pillBrush, pillPath);
            }

            Color textColor = selected
                ? (item.Enabled ? tokens.OnPrimary : tokens.TextDisabled)
                : (Enabled && item.Enabled ? tokens.TextPrimary : tokens.TextDisabled);
            TextRenderer.DrawText(
                graphics,
                item.Text,
                Font,
                slot.Bounds,
                textColor,
                TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis | TextFormatFlags.NoPrefix);
        }
    }

    /// <inheritdoc />
    protected override void OnMouseMove(MouseEventArgs e)
    {
        base.OnMouseMove(e);
        int index = HitTestItem(e.Location, out bool invokable);
        if (_hoverIndex != index)
        {
            _hoverIndex = index;
            Cursor = invokable && Enabled ? Cursors.Hand : Cursors.Default;
            Invalidate();
        }
    }

    /// <inheritdoc />
    protected override void OnMouseLeave(EventArgs e)
    {
        base.OnMouseLeave(e);
        if (_hoverIndex != -1)
        {
            _hoverIndex = -1;
            Cursor = Cursors.Default;
            Invalidate();
        }
    }

    /// <inheritdoc />
    protected override void OnMouseDown(MouseEventArgs e)
    {
        base.OnMouseDown(e);
        if (!Enabled || e.Button != MouseButtons.Left) return;
        Focus();
        int index = HitTestItem(e.Location, out bool invokable);
        if (index < 0 || !invokable) return;
        SelectedIndex = index;
        OnItemClicked(new ModernMenuItemClickedEventArgs(index, Items[index]));
    }

    /// <inheritdoc />
    protected override bool IsInputKey(Keys keyData)
    {
        // Claim navigation and activation keys so they drive item selection/activation
        // instead of being filtered out for focus management.
        return KeyboardInput.IsNavigationKey(keyData)
            || KeyboardInput.IsActivationKey(keyData)
            || base.IsInputKey(keyData);
    }

    /// <inheritdoc />
    protected override void OnKeyDown(KeyEventArgs e)
    {
        base.OnKeyDown(e);
        if (!Enabled || Items.Count == 0) return;
        switch (e.KeyCode)
        {
            case Keys.Left:
                MoveSelection(-1);
                e.Handled = true;
                break;
            case Keys.Right:
                MoveSelection(1);
                e.Handled = true;
                break;
            case Keys.Home:
                SelectFirstEnabled();
                e.Handled = true;
                break;
            case Keys.End:
                SelectLastEnabled();
                e.Handled = true;
                break;
            case Keys.Enter:
            case Keys.Space:
                if (_selectedIndex >= 0 && _selectedIndex < Items.Count)
                {
                    ModernMenuItem item = Items[_selectedIndex];
                    if (item.Enabled && !item.IsSeparator)
                    {
                        OnItemClicked(new ModernMenuItemClickedEventArgs(_selectedIndex, item));
                    }
                }
                e.Handled = true;
                break;
        }
    }

    /// <inheritdoc />
    protected override void OnEnabledChanged(EventArgs e)
    {
        base.OnEnabledChanged(e);
        if (!Enabled)
        {
            _hoverIndex = -1;
            Cursor = Cursors.Default;
        }
        Invalidate();
    }

    internal bool TryGetItemBounds(int index, out Rectangle bounds)
    {
        List<MenuSlot> slots = BuildLayout();
        for (int i = 0; i < slots.Count; i++)
        {
            if (slots[i].Index == index)
            {
                bounds = slots[i].Bounds;
                return true;
            }
        }
        bounds = Rectangle.Empty;
        return false;
    }

    private void Items_CollectionChanged(object? sender, NotifyCollectionChangedEventArgs e)
    {
        if (_selectedIndex >= Items.Count) _selectedIndex = -1;
        if (_hoverIndex >= Items.Count) _hoverIndex = -1;
        Invalidate();
    }

    private void MoveSelection(int direction)
    {
        int count = Items.Count;
        int start = _selectedIndex < 0 ? (direction > 0 ? -1 : 0) : _selectedIndex;
        for (int step = 1; step <= count; step++)
        {
            int candidate = ((start + direction * step) % count + count) % count;
            ModernMenuItem item = Items[candidate];
            if (item.Enabled && !item.IsSeparator)
            {
                SelectedIndex = candidate;
                return;
            }
        }
    }

    private void SelectFirstEnabled()
    {
        for (int i = 0; i < Items.Count; i++)
        {
            if (Items[i].Enabled && !Items[i].IsSeparator)
            {
                SelectedIndex = i;
                return;
            }
        }
    }

    private void SelectLastEnabled()
    {
        for (int i = Items.Count - 1; i >= 0; i--)
        {
            if (Items[i].Enabled && !Items[i].IsSeparator)
            {
                SelectedIndex = i;
                return;
            }
        }
    }

    private List<MenuSlot> BuildLayout()
    {
        var slots = new List<MenuSlot>();
        int height = Math.Max(DpiHelper.Scale(this, 24), Height - DpiHelper.Scale(this, 8));
        int y = Math.Max(0, (Height - height) / 2);
        int x = DpiHelper.Scale(this, 6);
        for (int i = 0; i < Items.Count; i++)
        {
            ModernMenuItem item = Items[i];
            int width = item.IsSeparator
                ? DpiHelper.Scale(this, 14)
                : Math.Min(DpiHelper.Scale(this, 220), TextRenderer.MeasureText(item.Text, Font).Width) + DpiHelper.Scale(this, 24);
            slots.Add(new MenuSlot(i, new Rectangle(x, y, width, height)));
            x += width;
        }
        return slots;
    }

    private int HitTestItem(Point point, out bool invokable)
    {
        invokable = false;
        if (!Enabled) return -1;
        List<MenuSlot> slots = BuildLayout();
        for (int i = 0; i < slots.Count; i++)
        {
            if (slots[i].Bounds.Contains(point))
            {
                ModernMenuItem item = Items[slots[i].Index];
                invokable = item.Enabled && !item.IsSeparator;
                return slots[i].Index;
            }
        }
        return -1;
    }

    private Color GetParentBackColor()
    {
        Color color = Parent?.BackColor ?? SystemColors.Control;
        return color.A == 0 ? SystemColors.Control : color;
    }

    private sealed class MenuSlot
    {
        public MenuSlot(int index, Rectangle bounds)
        {
            Index = index;
            Bounds = bounds;
        }

        public int Index { get; }

        public Rectangle Bounds { get; }
    }
}
