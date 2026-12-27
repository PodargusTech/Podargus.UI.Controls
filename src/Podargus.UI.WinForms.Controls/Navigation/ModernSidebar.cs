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

namespace Podargus.UI.WinForms.Navigation;

/// <summary>
/// A token-themed vertical navigation sidebar with selection, keyboard support, and scrolling.
/// </summary>
[DebuggerStepThrough]
[ToolboxItem(true)]
[DefaultEvent("SelectedIndexChanged")]
[DefaultProperty("Items")]
[Description("A token-themed navigation sidebar with selectable items.")]
public class ModernSidebar : TokenControl
{
    private int _selectedIndex = -1;
    private int _hoverIndex = -1;
    private int _topIndex;
    private int _itemHeight = 38;
    private string _headerText = "Navigation";
    private bool _showHeader = true;

    /// <summary>
    /// Initializes a new sidebar.
    /// </summary>
    public ModernSidebar()
    {
        Items = new ObservableCollection<ModernSidebarItem>();
        Items.CollectionChanged += Items_CollectionChanged;
        TabStop = true;
        AccessibleRole = AccessibleRole.List;
        Size = new Size(220, 320);
    }

    /// <summary>
    /// Raised when <see cref="SelectedIndex"/> changes.
    /// </summary>
    public event EventHandler? SelectedIndexChanged;

    /// <summary>
    /// Gets the navigation item collection.
    /// </summary>
    [Browsable(false)]
    public ObservableCollection<ModernSidebarItem> Items { get; }

    /// <summary>
    /// Gets or sets the selected item index, or -1 when nothing is selected.
    /// </summary>
    [Category("Modern Sidebar")]
    [DefaultValue(-1)]
    [Description("Selected item index, or -1 when nothing is selected.")]
    public int SelectedIndex
    {
        get => _selectedIndex;
        set
        {
            int next = value < 0 || Items.Count == 0 ? -1 : Math.Min(value, Items.Count - 1);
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
    public ModernSidebarItem? SelectedItem
    {
        get => _selectedIndex >= 0 && _selectedIndex < Items.Count ? Items[_selectedIndex] : null;
        set => SelectedIndex = value == null ? -1 : Items.IndexOf(value);
    }

    /// <summary>
    /// Gets or sets the logical height of each item row.
    /// </summary>
    [Category("Modern Sidebar")]
    [DefaultValue(38)]
    public int ItemHeight
    {
        get => _itemHeight;
        set
        {
            int clamped = Math.Max(24, value);
            if (_itemHeight == clamped) return;
            _itemHeight = clamped;
            Invalidate();
        }
    }

    /// <summary>
    /// Gets or sets the optional header text.
    /// </summary>
    [Category("Modern Sidebar")]
    [DefaultValue("Navigation")]
    public string HeaderText
    {
        get => _headerText;
        set
        {
            string next = value ?? string.Empty;
            if (string.Equals(_headerText, next, StringComparison.Ordinal)) return;
            _headerText = next;
            Invalidate();
        }
    }

    /// <summary>
    /// Gets or sets whether the header is shown.
    /// </summary>
    [Category("Modern Sidebar")]
    [DefaultValue(true)]
    public bool ShowHeader
    {
        get => _showHeader;
        set
        {
            if (_showHeader == value) return;
            _showHeader = value;
            ClampTopIndex();
            Invalidate();
        }
    }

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
    public override Size GetPreferredSize(Size proposedSize)
    {
        int width = DpiHelper.Scale(this, 190);
        for (int i = 0; i < Items.Count; i++)
        {
            int textWidth = TextRenderer.MeasureText(Items[i].Text, Font).Width;
            int badgeWidth = string.IsNullOrEmpty(Items[i].BadgeText)
                ? 0
                : TextRenderer.MeasureText(Items[i].BadgeText, Font).Width + DpiHelper.Scale(this, 24);
            width = Math.Max(width, textWidth + badgeWidth + DpiHelper.Scale(this, 40));
        }
        int height = (ShowHeader ? DpiHelper.Scale(this, 44) : 0) + Items.Count * GetRowHeight() + DpiHelper.Scale(this, 8);
        return new Size(width, Math.Max(height, DpiHelper.Scale(this, 40)));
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
        Rectangle bounds = new Rectangle(0, 0, Math.Max(0, Width), Math.Max(0, Height));
        if (bounds.Width <= 0 || bounds.Height <= 0) return;

        using (var background = new SolidBrush(Enabled ? tokens.BackgroundSecondary : tokens.SurfaceDisabled))
        {
            graphics.FillRectangle(background, bounds);
        }

        using var headerFont = new Font(Font, FontStyle.Bold);
        int headerHeight = _showHeader ? DpiHelper.Scale(this, 44) : 0;
        if (_showHeader)
        {
            Rectangle headerRect = new Rectangle(DpiHelper.Scale(this, 14), 0, Math.Max(0, bounds.Width - DpiHelper.Scale(this, 24)), headerHeight);
            TextRenderer.DrawText(
                graphics,
                _headerText,
                headerFont,
                headerRect,
                Enabled ? tokens.TextPrimary : tokens.TextDisabled,
                TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis | TextFormatFlags.NoPrefix);
            using var divider = new Pen(tokens.Border, 1f);
            graphics.DrawLine(divider, 0, headerHeight - 1, bounds.Width, headerHeight - 1);
        }

        Rectangle content = new Rectangle(0, headerHeight, bounds.Width, Math.Max(0, bounds.Height - headerHeight));
        if (content.Height <= 0) return;

        int rowHeight = GetRowHeight();
        int visibleCount = Math.Max(1, content.Height / rowHeight);
        int maxTop = Math.Max(0, Items.Count - visibleCount);
        _topIndex = Math.Max(0, Math.Min(_topIndex, maxTop));
        bool hasScrollBar = Items.Count > visibleCount;
        int scrollInset = hasScrollBar ? DpiHelper.Scale(this, 10) : 0;

        GraphicsState state = graphics.Save();
        graphics.SetClip(content);
        using var itemFont = new Font(Font, FontStyle.Regular);
        using var badgeFont = new Font(Font, FontStyle.Bold);
        for (int row = 0; row < visibleCount; row++)
        {
            int index = _topIndex + row;
            if (index >= Items.Count) break;
            ModernSidebarItem item = Items[index];
            Rectangle rowRect = new Rectangle(content.Left, content.Top + row * rowHeight, Math.Max(0, content.Width - scrollInset), rowHeight);
            Rectangle pill = Rectangle.Inflate(rowRect, -DpiHelper.Scale(this, 6), -DpiHelper.Scale(this, 2));
            bool selected = index == _selectedIndex;
            bool hovered = index == _hoverIndex && Enabled && item.Enabled && !selected;
            bool itemEnabled = Enabled && item.Enabled;

            if (selected || hovered)
            {
                using GraphicsPath pillPath = GraphicsPathFactory.CreateRoundedRectangle(pill, DpiHelper.Scale(this, 6));
                Color fill = selected
                    ? (itemEnabled ? tokens.Primary : tokens.PrimaryDisabled)
                    : tokens.SurfaceHover;
                using var pillBrush = new SolidBrush(fill);
                graphics.FillPath(pillBrush, pillPath);
            }

            Color textColor = selected
                ? (itemEnabled ? tokens.OnPrimary : tokens.TextDisabled)
                : (itemEnabled ? tokens.TextPrimary : tokens.TextDisabled);
            int textLeft = pill.Left + DpiHelper.Scale(this, 12);
            int badgeReserve = 0;
            if (!string.IsNullOrEmpty(item.BadgeText))
            {
                Size badgeTextSize = TextRenderer.MeasureText(item.BadgeText, badgeFont);
                int badgeWidth = Math.Min(pill.Width / 2, badgeTextSize.Width + DpiHelper.Scale(this, 14));
                int badgeHeight = Math.Max(DpiHelper.Scale(this, 18), badgeTextSize.Height + DpiHelper.Scale(this, 2));
                Rectangle badgeRect = new Rectangle(
                    pill.Right - badgeWidth - DpiHelper.Scale(this, 8),
                    pill.Top + (pill.Height - badgeHeight) / 2,
                    badgeWidth,
                    badgeHeight);
                using GraphicsPath badgePath = GraphicsPathFactory.CreateRoundedRectangle(badgeRect, badgeHeight / 2f);
                using var badgeFill = new SolidBrush(selected ? tokens.OnPrimary : tokens.BackgroundTertiary);
                graphics.FillPath(badgeFill, badgePath);
                TextRenderer.DrawText(
                    graphics,
                    item.BadgeText,
                    badgeFont,
                    badgeRect,
                    selected ? tokens.Primary : tokens.TextSecondary,
                    TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis | TextFormatFlags.NoPrefix);
                badgeReserve = badgeWidth + DpiHelper.Scale(this, 16);
            }

            Rectangle textRect = new Rectangle(
                textLeft,
                pill.Top,
                Math.Max(0, pill.Right - textLeft - DpiHelper.Scale(this, 12) - badgeReserve),
                pill.Height);
            TextRenderer.DrawText(
                graphics,
                item.Text,
                itemFont,
                textRect,
                textColor,
                TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis | TextFormatFlags.NoPrefix);
        }
        graphics.Restore(state);

        if (hasScrollBar && Items.Count > 0)
        {
            DrawScrollBar(graphics, tokens, content, visibleCount, maxTop);
        }

        using var edge = new Pen(Enabled ? tokens.Border : tokens.BorderDisabled, 1f);
        graphics.DrawLine(edge, bounds.Width - 1, 0, bounds.Width - 1, bounds.Height);
        if (State.Focused && ShowFocusCues)
        {
            Rectangle focusRect = new Rectangle(2, 2, Math.Max(0, bounds.Width - 5), Math.Max(0, bounds.Height - 5));
            using GraphicsPath focusPath = GraphicsPathFactory.CreateRoundedRectangle(focusRect, DpiHelper.Scale(this, 4));
            using var focusPen = new Pen(tokens.FocusRing, Math.Max(1f, DpiHelper.Scale(this, 1.4f)));
            graphics.DrawPath(focusPen, focusPath);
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
            bool clickable = index >= 0 && index < Items.Count && Items[index].Enabled && Enabled;
            Cursor = clickable ? Cursors.Hand : Cursors.Default;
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
        if (index >= 0 && index < Items.Count && Items[index].Enabled)
        {
            SelectedIndex = index;
        }
    }

    /// <inheritdoc />
    protected override void OnMouseWheel(MouseEventArgs e)
    {
        base.OnMouseWheel(e);
        if (!Enabled || e.Delta == 0 || Items.Count == 0) return;
        int maxTop = Math.Max(0, Items.Count - GetVisibleCount());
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
        // Claim navigation keys so arrows/Home/End/PageUp/PageDown move the selection
        // instead of being filtered out for focus management.
        return KeyboardInput.IsNavigationKey(keyData) || base.IsInputKey(keyData);
    }

    /// <inheritdoc />
    protected override void OnKeyDown(KeyEventArgs e)
    {
        base.OnKeyDown(e);
        if (!Enabled || Items.Count == 0) return;

        int next;
        switch (e.KeyCode)
        {
            case Keys.Down:
                next = FindEnabledIndex(_selectedIndex, 1);
                break;
            case Keys.Up:
                next = FindEnabledIndex(_selectedIndex, -1);
                break;
            case Keys.Home:
                next = FindEnabledIndex(-1, 1);
                break;
            case Keys.End:
                next = FindEnabledIndex(Items.Count, -1);
                break;
            case Keys.PageDown:
                next = FindEnabledIndex(Math.Min(Items.Count - 1, Math.Max(0, _selectedIndex) + GetVisibleCount()), 1);
                break;
            case Keys.PageUp:
                next = FindEnabledIndex(Math.Max(0, Math.Max(0, _selectedIndex) - GetVisibleCount()), -1);
                break;
            default:
                return;
        }
        if (next >= 0) SelectedIndex = next;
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

    internal Rectangle GetItemBounds(int index)
    {
        if (index < _topIndex) return Rectangle.Empty;
        int headerHeight = _showHeader ? DpiHelper.Scale(this, 44) : 0;
        int rowHeight = GetRowHeight();
        int row = index - _topIndex;
        if (row < 0 || row >= GetVisibleCount()) return Rectangle.Empty;
        int width = Math.Max(0, Width - (HasScrollBar() ? DpiHelper.Scale(this, 10) : 0));
        return new Rectangle(0, headerHeight + row * rowHeight, width, rowHeight);
    }

    private void DrawScrollBar(Graphics graphics, DesignTokens tokens, Rectangle content, int visibleCount, int maxTop)
    {
        int trackWidth = DpiHelper.Scale(this, 5);
        Rectangle track = new Rectangle(content.Right - trackWidth - 5, content.Top + 6, trackWidth, Math.Max(1, content.Height - 12));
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

    private void Items_CollectionChanged(object? sender, NotifyCollectionChangedEventArgs e)
    {
        if (_selectedIndex >= Items.Count)
        {
            _selectedIndex = -1;
            OnSelectedIndexChanged(EventArgs.Empty);
        }
        ClampTopIndex();
        Invalidate();
    }

    private int HitTestItem(Point point)
    {
        if (!Enabled || Items.Count == 0) return -1;
        int headerHeight = _showHeader ? DpiHelper.Scale(this, 44) : 0;
        if (point.Y < headerHeight || point.Y >= Height) return -1;
        int row = (point.Y - headerHeight) / GetRowHeight();
        int index = _topIndex + row;
        return index >= 0 && index < Items.Count ? index : -1;
    }

    private int FindEnabledIndex(int start, int direction)
    {
        int index = start;
        for (int step = 0; step < Items.Count; step++)
        {
            index += direction;
            if (index < 0 && direction < 0) return -1;
            if (index >= Items.Count && direction > 0) return -1;
            if (index >= 0 && index < Items.Count && Items[index].Enabled) return index;
        }
        return _selectedIndex;
    }

    private int GetRowHeight()
    {
        return Math.Max(24, DpiHelper.Scale(this, _itemHeight));
    }

    private int GetVisibleCount()
    {
        int headerHeight = _showHeader ? DpiHelper.Scale(this, 44) : 0;
        int contentHeight = Math.Max(0, Height - headerHeight);
        return Math.Max(1, contentHeight / GetRowHeight());
    }

    private bool HasScrollBar()
    {
        return Items.Count > GetVisibleCount();
    }

    private void EnsureSelectionVisible()
    {
        int maxTop = Math.Max(0, Items.Count - GetVisibleCount());
        if (_selectedIndex < 0)
        {
            _topIndex = Math.Max(0, Math.Min(_topIndex, maxTop));
            return;
        }
        if (_selectedIndex < _topIndex) _topIndex = _selectedIndex;
        if (_selectedIndex >= _topIndex + GetVisibleCount()) _topIndex = _selectedIndex - GetVisibleCount() + 1;
        _topIndex = Math.Max(0, Math.Min(_topIndex, maxTop));
    }

    private void ClampTopIndex()
    {
        _topIndex = Math.Max(0, Math.Min(_topIndex, Math.Max(0, Items.Count - GetVisibleCount())));
    }

    private Color GetParentBackColor()
    {
        Color color = Parent?.BackColor ?? SystemColors.Control;
        return color.A == 0 ? SystemColors.Control : color;
    }
}
