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
using Podargus.UI.WinForms.Navigation;

namespace Podargus.UI.WinForms.Overlays;

/// <summary>
/// A token-themed context menu that can be shown at a screen location or hosted directly.
/// </summary>
[DebuggerStepThrough]
[ToolboxItem(true)]
[DefaultEvent("ItemClicked")]
[DefaultProperty("Items")]
[Description("A token-themed context menu with keyboard navigation and item activation.")]
public class ModernContextMenu : TokenControl
{
    private int _hotIndex = -1;
    private ToolStripDropDown? _dropDown;
    private ToolStripControlHost? _host;

    /// <summary>
    /// Initializes a new context menu.
    /// </summary>
    public ModernContextMenu()
    {
        Items = new ObservableCollection<ModernMenuItem>();
        Items.CollectionChanged += Items_CollectionChanged;
        TabStop = true;
        AccessibleRole = AccessibleRole.MenuPopup;
        Size = new Size(220, 160);
    }

    /// <summary>
    /// Raised when a menu item is activated.
    /// </summary>
    public event EventHandler<ModernMenuItemClickedEventArgs>? ItemClicked;

    /// <summary>
    /// Gets the menu item collection.
    /// </summary>
    [Browsable(false)]
    public ObservableCollection<ModernMenuItem> Items { get; }

    /// <summary>
    /// Gets whether the menu is currently shown as a popup.
    /// </summary>
    [Browsable(false)]
    public bool IsOpen => _dropDown != null && _dropDown.Visible;

    /// <summary>
    /// Shows the menu as a popup relative to the supplied owner control.
    /// </summary>
    public void Show(Control owner, Point location)
    {
        if (owner == null) throw new ArgumentNullException(nameof(owner));
        if (IsOpen || Items.Count == 0) return;
        EnsureDropDown();
        Size = GetPreferredSize(Size.Empty);
        if (_host != null)
        {
            _host.Size = Size;
        }
        if (_dropDown != null)
        {
            _dropDown.Show(owner, location);
            Focus();
        }
        Invalidate();
    }

    /// <summary>
    /// Closes the popup menu if open.
    /// </summary>
    public void Close()
    {
        if (_dropDown != null && _dropDown.Visible)
        {
            _dropDown.Close();
        }
        _hotIndex = -1;
        Invalidate();
    }

    /// <summary>
    /// Raises the <see cref="ItemClicked"/> event.
    /// </summary>
    protected virtual void OnItemClicked(ModernMenuItemClickedEventArgs e)
    {
        ItemClicked?.Invoke(this, e);
    }

    /// <inheritdoc />
    public override Size GetPreferredSize(Size proposedSize)
    {
        int padding = DpiHelper.Scale(this, 6);
        int rowHeight = DpiHelper.Scale(this, 32);
        int separatorHeight = DpiHelper.Scale(this, 9);
        int width = DpiHelper.Scale(this, 180);
        int height = padding * 2;
        for (int i = 0; i < Items.Count; i++)
        {
            ModernMenuItem item = Items[i];
            if (item.IsSeparator)
            {
                height += separatorHeight;
                continue;
            }
            int textWidth = TextRenderer.MeasureText(item.Text, Font).Width;
            int shortcutWidth = string.IsNullOrEmpty(item.Shortcut)
                ? 0
                : TextRenderer.MeasureText(item.Shortcut, Font).Width + DpiHelper.Scale(this, 24);
            width = Math.Max(width, textWidth + shortcutWidth + DpiHelper.Scale(this, 52));
            height += rowHeight;
        }
        return new Size(width, Math.Max(height, DpiHelper.Scale(this, 32)));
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

        using GraphicsPath framePath = GraphicsPathFactory.CreateRoundedRectangle(bounds, tokens.SmallCornerRadius);
        using (var fill = new SolidBrush(Enabled ? tokens.SurfaceElevated : tokens.SurfaceDisabled))
        using (var border = new Pen(State.Focused ? tokens.BorderFocus : tokens.Border, State.Focused ? 1.5f : 1f))
        {
            graphics.FillPath(fill, framePath);
            graphics.DrawPath(border, framePath);
        }

        List<MenuSlot> slots = BuildLayout();
        GraphicsState state = graphics.Save();
        graphics.SetClip(framePath);
        using var shortcutFont = new Font(Font, FontStyle.Regular);
        for (int i = 0; i < slots.Count; i++)
        {
            MenuSlot slot = slots[i];
            ModernMenuItem item = Items[slot.Index];
            if (item.IsSeparator)
            {
                int y = slot.Bounds.Top + slot.Bounds.Height / 2;
                using var separator = new Pen(Enabled ? tokens.Border : tokens.BorderDisabled, 1f);
                graphics.DrawLine(separator, slot.Bounds.Left + DpiHelper.Scale(this, 8), y, slot.Bounds.Right - DpiHelper.Scale(this, 8), y);
                continue;
            }

            bool hot = slot.Index == _hotIndex && Enabled && item.Enabled;
            if (hot)
            {
                Rectangle pill = Rectangle.Inflate(slot.Bounds, -DpiHelper.Scale(this, 3), -1);
                using GraphicsPath pillPath = GraphicsPathFactory.CreateRoundedRectangle(pill, DpiHelper.Scale(this, 4));
                using var pillBrush = new SolidBrush(tokens.SurfaceHover);
                graphics.FillPath(pillBrush, pillPath);
            }

            Color textColor = Enabled && item.Enabled ? tokens.TextPrimary : tokens.TextDisabled;
            int left = slot.Bounds.Left + DpiHelper.Scale(this, 24);
            if (item.IsChecked)
            {
                using var checkPen = new Pen(textColor, Math.Max(1.5f, DpiHelper.Scale(this, 1.6f)))
                {
                    StartCap = LineCap.Round,
                    EndCap = LineCap.Round,
                    LineJoin = LineJoin.Round
                };
                float x = slot.Bounds.Left + DpiHelper.Scale(this, 9);
                float cy = slot.Bounds.Top + slot.Bounds.Height / 2f;
                float step = DpiHelper.Scale(this, 4f);
                graphics.DrawLines(checkPen, new[]
                {
                    new PointF(x, cy),
                    new PointF(x + step, cy + step),
                    new PointF(x + step * 2.4f, cy - step)
                });
            }

            int shortcutWidth = 0;
            if (!string.IsNullOrEmpty(item.Shortcut))
            {
                shortcutWidth = TextRenderer.MeasureText(item.Shortcut, shortcutFont).Width + DpiHelper.Scale(this, 14);
                Rectangle shortcutBounds = new Rectangle(
                    slot.Bounds.Right - shortcutWidth - DpiHelper.Scale(this, 8),
                    slot.Bounds.Top,
                    shortcutWidth,
                    slot.Bounds.Height);
                TextRenderer.DrawText(
                    graphics,
                    item.Shortcut,
                    shortcutFont,
                    shortcutBounds,
                    Enabled && item.Enabled ? tokens.TextSecondary : tokens.TextDisabled,
                    TextFormatFlags.Right | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis | TextFormatFlags.NoPrefix);
            }

            Rectangle textBounds = new Rectangle(
                left,
                slot.Bounds.Top,
                Math.Max(0, slot.Bounds.Right - DpiHelper.Scale(this, 8) - shortcutWidth - left),
                slot.Bounds.Height);
            TextRenderer.DrawText(
                graphics,
                item.Text,
                Font,
                textBounds,
                textColor,
                TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis | TextFormatFlags.NoPrefix);
        }
        graphics.Restore(state);
    }

    /// <inheritdoc />
    protected override void OnMouseMove(MouseEventArgs e)
    {
        base.OnMouseMove(e);
        int index = HitTestItem(e.Location, out bool invokable);
        if (_hotIndex != index)
        {
            _hotIndex = index;
            Cursor = invokable && Enabled ? Cursors.Hand : Cursors.Default;
            Invalidate();
        }
    }

    /// <inheritdoc />
    protected override void OnMouseLeave(EventArgs e)
    {
        base.OnMouseLeave(e);
        if (_hotIndex != -1)
        {
            _hotIndex = -1;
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
        Activate(index);
    }

    /// <inheritdoc />
    protected override bool IsInputKey(Keys keyData)
    {
        // While the popup is open, claim navigation, activation, and Escape so they move
        // or activate items and close the menu instead of being filtered for focus.
        Keys keyCode = KeyboardInput.KeyCode(keyData);
        if (IsOpen && (KeyboardInput.IsNavigationKey(keyData) || KeyboardInput.IsActivationKey(keyData) || keyCode == Keys.Escape))
        {
            return true;
        }
        return base.IsInputKey(keyData);
    }

    /// <inheritdoc />
    protected override void OnKeyDown(KeyEventArgs e)
    {
        base.OnKeyDown(e);
        if (!Enabled) return;
        switch (e.KeyCode)
        {
            case Keys.Down:
                MoveHot(1);
                e.Handled = true;
                break;
            case Keys.Up:
                MoveHot(-1);
                e.Handled = true;
                break;
            case Keys.Home:
                _hotIndex = FindEnabledIndex(-1, 1);
                Invalidate();
                e.Handled = true;
                break;
            case Keys.End:
                _hotIndex = FindEnabledIndex(Items.Count, -1);
                Invalidate();
                e.Handled = true;
                break;
            case Keys.Enter:
            case Keys.Space:
                if (_hotIndex >= 0 && _hotIndex < Items.Count)
                {
                    ModernMenuItem item = Items[_hotIndex];
                    if (item.Enabled && !item.IsSeparator) Activate(_hotIndex);
                }
                e.Handled = true;
                break;
            case Keys.Escape:
                if (IsOpen) Close();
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
            Close();
        }
        Invalidate();
    }

    /// <inheritdoc />
    protected override void Dispose(bool disposing)
    {
        if (disposing)
        {
            ToolStripDropDown? dropDown = _dropDown;
            _dropDown = null;
            _host = null;
            if (dropDown != null)
            {
                dropDown.Dispose();
            }
        }
        base.Dispose(disposing);
    }

    internal Rectangle GetItemBounds(int index)
    {
        List<MenuSlot> slots = BuildLayout();
        for (int i = 0; i < slots.Count; i++)
        {
            if (slots[i].Index == index) return slots[i].Bounds;
        }
        return Rectangle.Empty;
    }

    private void Activate(int index)
    {
        ModernMenuItem item = Items[index];
        if (!item.Enabled || item.IsSeparator) return;
        OnItemClicked(new ModernMenuItemClickedEventArgs(index, item));
        if (IsOpen)
        {
            Close();
        }
        Invalidate();
    }

    private void EnsureDropDown()
    {
        if (_dropDown != null) return;
        _host = new ToolStripControlHost(this)
        {
            AutoSize = false,
            Margin = Padding.Empty,
            Padding = Padding.Empty,
            Size = Size
        };
        _dropDown = new ToolStripDropDown
        {
            AutoSize = true,
            Padding = Padding.Empty,
            Margin = Padding.Empty,
            DropShadowEnabled = true
        };
        _dropDown.Items.Add(_host);
        _dropDown.Closed += (_, _) => Invalidate();
    }

    private void Items_CollectionChanged(object? sender, NotifyCollectionChangedEventArgs e)
    {
        if (_hotIndex >= Items.Count) _hotIndex = -1;
        Invalidate();
    }

    private void MoveHot(int direction)
    {
        int start = _hotIndex < 0 ? (direction > 0 ? -1 : Items.Count) : _hotIndex;
        int next = FindEnabledIndex(start, direction);
        if (next >= 0)
        {
            _hotIndex = next;
            Invalidate();
        }
    }

    private int FindEnabledIndex(int start, int direction)
    {
        int index = start;
        for (int step = 0; step < Items.Count; step++)
        {
            index += direction;
            if (index < 0 || index >= Items.Count) return -1;
            ModernMenuItem item = Items[index];
            if (item.Enabled && !item.IsSeparator) return index;
        }
        return -1;
    }

    private List<MenuSlot> BuildLayout()
    {
        var slots = new List<MenuSlot>();
        int padding = DpiHelper.Scale(this, 6);
        int width = Math.Max(0, Width - padding * 2);
        int y = padding;
        for (int i = 0; i < Items.Count; i++)
        {
            int height = Items[i].IsSeparator ? DpiHelper.Scale(this, 9) : DpiHelper.Scale(this, 32);
            slots.Add(new MenuSlot(i, new Rectangle(padding, y, width, height)));
            y += height;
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
