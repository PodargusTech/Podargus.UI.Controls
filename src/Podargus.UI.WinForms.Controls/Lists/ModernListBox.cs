using System;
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

namespace Podargus.UI.WinForms.Lists;

/// <summary>
/// A token-themed list box with keyboard navigation and smooth scrolling.
/// </summary>
[DebuggerStepThrough]
[ToolboxItem(true)]
[DefaultEvent("SelectedIndexChanged")]
[DefaultProperty("Items")]
[Description("A token-themed list box with hover, selection, and scrolling.")]
public class ModernListBox : TokenControl
{
    private const int ContentInset = 4;
    private int _itemHeight = 32;
    private int _selectedIndex = -1;
    private int _hoverIndex = -1;
    private int _topIndex;

    /// <summary>
    /// Initializes a new list box.
    /// </summary>
    public ModernListBox()
    {
        Items = new ObservableCollection<object>();
        Items.CollectionChanged += Items_CollectionChanged;
        TabStop = true;
        AccessibleRole = AccessibleRole.List;
        Size = new Size(220, 180);
    }

    /// <summary>
    /// Raised when <see cref="SelectedIndex"/> changes.
    /// </summary>
    public event EventHandler? SelectedIndexChanged;

    /// <summary>
    /// Gets the item collection.
    /// </summary>
    [Browsable(false)]
    public ObservableCollection<object> Items { get; }

    /// <summary>
    /// Gets or sets the selected item index, or -1 when nothing is selected.
    /// </summary>
    [Category("Modern List")]
    [DefaultValue(-1)]
    [Description("Selected item index, or -1 when nothing is selected.")]
    public int SelectedIndex
    {
        get => _selectedIndex;
        set
        {
            int next = value < 0 ? -1 : (Items.Count == 0 ? -1 : Math.Min(value, Items.Count - 1));
            if (_selectedIndex == next) return;
            _selectedIndex = next;
            EnsureSelectionVisible();
            OnSelectedIndexChanged(EventArgs.Empty);
            Invalidate();
        }
    }

    /// <summary>
    /// Gets or sets the selected item, or null when nothing is selected.
    /// </summary>
    [Browsable(false)]
    public object? SelectedItem
    {
        get => _selectedIndex >= 0 && _selectedIndex < Items.Count ? Items[_selectedIndex] : null;
        set => SelectedIndex = value == null ? -1 : Items.IndexOf(value);
    }

    /// <summary>
    /// Gets or sets the logical height of each item row.
    /// </summary>
    [Category("Modern List")]
    [DefaultValue(32)]
    [Description("Logical height of each item row.")]
    public int ItemHeight
    {
        get => _itemHeight;
        set
        {
            int clamped = Math.Max(18, value);
            if (_itemHeight == clamped) return;
            _itemHeight = clamped;
            Invalidate();
        }
    }

    /// <summary>
    /// Gets or sets the text shown when the list has no items.
    /// </summary>
    [Category("Modern List")]
    [DefaultValue("No items")]
    [Description("Text shown when the list has no items.")]
    public string EmptyText
    {
        get => _emptyText;
        set
        {
            string next = value ?? string.Empty;
            if (string.Equals(_emptyText, next, StringComparison.Ordinal)) return;
            _emptyText = next;
            Invalidate();
        }
    }

    private string _emptyText = "No items";

    /// <summary>
    /// Gets the first visible item index.
    /// </summary>
    [Browsable(false)]
    public int TopIndex => _topIndex;

    /// <summary>
    /// Raises the <see cref="SelectedIndexChanged"/> event.
    /// </summary>
    protected virtual void OnSelectedIndexChanged(EventArgs e)
    {
        SelectedIndexChanged?.Invoke(this, e);
    }

    /// <inheritdoc />
    public override void Refresh()
    {
        base.Refresh();
        Invalidate();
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

        using (GraphicsPath path = GraphicsPathFactory.CreateRoundedRectangle(bounds, tokens.SmallCornerRadius))
        using (var fill = new SolidBrush(Enabled ? tokens.Surface : tokens.SurfaceDisabled))
        using (var border = new Pen(State.Focused ? tokens.BorderFocus : tokens.Border, State.Focused ? 1.6f : 1f))
        {
            graphics.FillPath(fill, path);
            graphics.DrawPath(border, path);
        }

        Rectangle content = Rectangle.Inflate(bounds, -ContentInset, -ContentInset);
        if (content.Width <= 0 || content.Height <= 0) return;

        if (Items.Count == 0)
        {
            TextRenderer.DrawText(
                graphics,
                _emptyText,
                Font,
                content,
                Enabled ? tokens.TextSecondary : tokens.TextDisabled,
                TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis | TextFormatFlags.NoPrefix);
            return;
        }

        int rowHeight = GetRowHeight();
        int visibleCount = Math.Max(1, content.Height / rowHeight);
        int maxTop = Math.Max(0, Items.Count - visibleCount);
        _topIndex = Math.Max(0, Math.Min(_topIndex, maxTop));
        bool hasScrollBar = Items.Count > visibleCount;
        int textRightInset = hasScrollBar ? DpiHelper.Scale(this, 12) : 0;

        GraphicsState saved = graphics.Save();
        graphics.SetClip(content);
        for (int row = 0; row < visibleCount; row++)
        {
            int index = _topIndex + row;
            if (index >= Items.Count) break;
            Rectangle rowRect = new Rectangle(content.Left, content.Top + row * rowHeight, content.Width, rowHeight);
            Rectangle pillRect = Rectangle.Inflate(rowRect, -2, -1);
            bool selected = index == _selectedIndex;
            bool hovered = index == _hoverIndex && Enabled;

            if (selected)
            {
                using GraphicsPath pill = GraphicsPathFactory.CreateRoundedRectangle(pillRect, DpiHelper.Scale(this, 5));
                using var selectedBrush = new SolidBrush(Enabled ? tokens.Primary : tokens.PrimaryDisabled);
                graphics.FillPath(selectedBrush, pill);
            }
            else if (hovered)
            {
                using GraphicsPath pill = GraphicsPathFactory.CreateRoundedRectangle(pillRect, DpiHelper.Scale(this, 5));
                using var hoverBrush = new SolidBrush(tokens.SurfaceHover);
                graphics.FillPath(hoverBrush, pill);
            }

            Color textColor = selected
                ? (Enabled ? tokens.OnPrimary : tokens.TextDisabled)
                : (Enabled ? tokens.TextPrimary : tokens.TextDisabled);
            Rectangle textBounds = new Rectangle(
                rowRect.Left + DpiHelper.Scale(this, 10),
                rowRect.Top,
                Math.Max(0, rowRect.Width - DpiHelper.Scale(this, 20) - textRightInset),
                rowRect.Height);
            TextRenderer.DrawText(
                graphics,
                Items[index]?.ToString() ?? string.Empty,
                Font,
                textBounds,
                textColor,
                TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis | TextFormatFlags.NoPrefix);
        }
        graphics.Restore(saved);

        if (hasScrollBar && Items.Count > 0)
        {
            int trackWidth = DpiHelper.Scale(this, 5);
            Rectangle track = new Rectangle(bounds.Right - trackWidth - 5, bounds.Top + 6, trackWidth, Math.Max(1, bounds.Height - 12));
            using var trackBrush = new SolidBrush(tokens.SurfaceHover);
            using GraphicsPath trackPath = GraphicsPathFactory.CreateRoundedRectangle(track, trackWidth / 2f);
            graphics.FillPath(trackBrush, trackPath);

            int thumbHeight = Math.Max(DpiHelper.Scale(this, 18), track.Height * visibleCount / Math.Max(1, Items.Count));
            int travel = Math.Max(0, track.Height - thumbHeight);
            int thumbTop = track.Top + (maxTop == 0 ? 0 : travel * _topIndex / maxTop);
            Rectangle thumb = new Rectangle(track.X, thumbTop, track.Width, thumbHeight);
            using var thumbBrush = new SolidBrush(tokens.ScrollbarThumb);
            using GraphicsPath thumbPath = GraphicsPathFactory.CreateRoundedRectangle(thumb, trackWidth / 2f);
            graphics.FillPath(thumbBrush, thumbPath);
        }
    }

    /// <inheritdoc />
    protected override void OnMouseMove(MouseEventArgs e)
    {
        base.OnMouseMove(e);
        int index = HitTestItem(e.Location);
        if (_hoverIndex != index)
        {
            _hoverIndex = index;
            Cursor = index >= 0 && Enabled ? Cursors.Hand : Cursors.Default;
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
        int index = HitTestItem(e.Location);
        if (index >= 0) SelectedIndex = index;
    }

    /// <inheritdoc />
    protected override void OnMouseWheel(MouseEventArgs e)
    {
        base.OnMouseWheel(e);
        if (!Enabled || e.Delta == 0 || Items.Count == 0) return;
        int visibleCount = GetVisibleCount();
        int maxTop = Math.Max(0, Items.Count - visibleCount);
        int step = SystemInformation.MouseWheelScrollLines > 0 ? SystemInformation.MouseWheelScrollLines : 1;
        int next = e.Delta > 0 ? _topIndex - step : _topIndex + step;
        next = Math.Max(0, Math.Min(next, maxTop));
        if (next != _topIndex)
        {
            _topIndex = next;
            Invalidate();
        }
    }

    /// <inheritdoc />
    protected override bool IsInputKey(Keys keyData)
    {
        // Claim navigation keys so arrow/Home/End/PageUp/PageDown drive selection
        // instead of being filtered out for focus management.
        return KeyboardInput.IsNavigationKey(keyData) || base.IsInputKey(keyData);
    }

    /// <inheritdoc />
    protected override void OnKeyDown(KeyEventArgs e)
    {
        base.OnKeyDown(e);
        if (!Enabled || Items.Count == 0) return;
        int next = _selectedIndex;
        switch (e.KeyCode)
        {
            case Keys.Down:
                next = _selectedIndex < 0 ? 0 : Math.Min(Items.Count - 1, _selectedIndex + 1);
                break;
            case Keys.Up:
                next = _selectedIndex < 0 ? 0 : Math.Max(0, _selectedIndex - 1);
                break;
            case Keys.Home:
                next = 0;
                break;
            case Keys.End:
                next = Items.Count - 1;
                break;
            case Keys.PageDown:
                next = Math.Min(Items.Count - 1, Math.Max(0, _selectedIndex) + Math.Max(1, GetVisibleCount() - 1));
                break;
            case Keys.PageUp:
                next = Math.Max(0, Math.Max(0, _selectedIndex) - Math.Max(1, GetVisibleCount() - 1));
                break;
            default:
                return;
        }
        SelectedIndex = next;
        e.Handled = true;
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

    private void Items_CollectionChanged(object? sender, NotifyCollectionChangedEventArgs e)
    {
        if (_selectedIndex >= Items.Count)
        {
            _selectedIndex = -1;
            OnSelectedIndexChanged(EventArgs.Empty);
        }
        _topIndex = Math.Max(0, Math.Min(_topIndex, Math.Max(0, Items.Count - GetVisibleCount())));
        Invalidate();
    }

    private int HitTestItem(Point point)
    {
        if (!Enabled || Items.Count == 0) return -1;
        Rectangle bounds = new Rectangle(1, 1, Math.Max(0, Width - 3), Math.Max(0, Height - 3));
        Rectangle content = Rectangle.Inflate(bounds, -ContentInset, -ContentInset);
        if (!content.Contains(point)) return -1;
        int row = (point.Y - content.Top) / GetRowHeight();
        int index = _topIndex + row;
        return index >= 0 && index < Items.Count ? index : -1;
    }

    private int GetRowHeight()
    {
        return Math.Max(18, DpiHelper.Scale(this, _itemHeight));
    }

    private int GetVisibleCount()
    {
        Rectangle bounds = new Rectangle(1, 1, Math.Max(0, Width - 3), Math.Max(0, Height - 3));
        Rectangle content = Rectangle.Inflate(bounds, -ContentInset, -ContentInset);
        return Math.Max(1, content.Height / GetRowHeight());
    }

    private void EnsureSelectionVisible()
    {
        if (_selectedIndex < 0)
        {
            _topIndex = Math.Max(0, Math.Min(_topIndex, Math.Max(0, Items.Count - GetVisibleCount())));
            return;
        }
        int visibleCount = GetVisibleCount();
        if (_selectedIndex < _topIndex) _topIndex = _selectedIndex;
        if (_selectedIndex >= _topIndex + visibleCount) _topIndex = _selectedIndex - visibleCount + 1;
        _topIndex = Math.Max(0, Math.Min(_topIndex, Math.Max(0, Items.Count - visibleCount)));
    }

    private Color GetParentBackColor()
    {
        Color color = Parent?.BackColor ?? SystemColors.Control;
        return color.A == 0 ? SystemColors.Control : color;
    }
}
