using System;
using System.Collections.Generic;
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
/// A token-themed pagination control with page numbers, navigation buttons, and keyboard support.
/// </summary>
[DebuggerStepThrough]
[ToolboxItem(true)]
[DefaultEvent("PageChanged")]
[DefaultProperty("CurrentPage")]
[Description("A token-themed pagination control.")]
public class ModernPagination : TokenControl
{
    private int _totalItems;
    private int _pageSize = 10;
    private int _currentPage = 1;
    private bool _showFirstLast = true;
    private bool _showPageNumbers = true;
    private int _maxVisiblePages = 5;
    private int _buttonWidth = 34;
    private string? _hoverKey;

    /// <summary>
    /// Initializes a new pagination control.
    /// </summary>
    public ModernPagination()
    {
        TabStop = true;
        AccessibleRole = AccessibleRole.Pane;
        Size = new Size(520, 38);
    }

    /// <summary>
    /// Raised when <see cref="CurrentPage"/> changes.
    /// </summary>
    public event EventHandler<PageChangedEventArgs>? PageChanged;

    /// <summary>
    /// Gets or sets the total number of items to paginate.
    /// </summary>
    [Category("Modern Pagination")]
    [DefaultValue(0)]
    public int TotalItems
    {
        get => _totalItems;
        set
        {
            int next = Math.Max(0, value);
            if (_totalItems == next) return;
            _totalItems = next;
            if (_currentPage > PageCount)
            {
                SetCurrentPage(PageCount);
            }
            Invalidate();
        }
    }

    /// <summary>
    /// Gets or sets the number of items per page.
    /// </summary>
    [Category("Modern Pagination")]
    [DefaultValue(10)]
    public int PageSize
    {
        get => _pageSize;
        set
        {
            int next = Math.Max(1, value);
            if (_pageSize == next) return;
            _pageSize = next;
            if (_currentPage > PageCount)
            {
                SetCurrentPage(PageCount);
            }
            Invalidate();
        }
    }

    /// <summary>
    /// Gets the total number of pages based on <see cref="TotalItems"/> and <see cref="PageSize"/>.
    /// </summary>
    [Browsable(false)]
    public int PageCount => Math.Max(1, (_totalItems + _pageSize - 1) / _pageSize);

    /// <summary>
    /// Gets or sets the current 1-based page number.
    /// </summary>
    [Category("Modern Pagination")]
    [DefaultValue(1)]
    public int CurrentPage
    {
        get => _currentPage;
        set => SetCurrentPage(value);
    }

    /// <summary>
    /// Gets whether a previous page exists.
    /// </summary>
    [Browsable(false)]
    public bool HasPreviousPage => _currentPage > 1;

    /// <summary>
    /// Gets whether a next page exists.
    /// </summary>
    [Browsable(false)]
    public bool HasNextPage => _currentPage < PageCount;

    /// <summary>
    /// Gets or sets whether first/last buttons are shown.
    /// </summary>
    [Category("Modern Pagination")]
    [DefaultValue(true)]
    public bool ShowFirstLast
    {
        get => _showFirstLast;
        set
        {
            if (_showFirstLast == value) return;
            _showFirstLast = value;
            Invalidate();
        }
    }

    /// <summary>
    /// Gets or sets whether numeric page buttons are shown.
    /// </summary>
    [Category("Modern Pagination")]
    [DefaultValue(true)]
    public bool ShowPageNumbers
    {
        get => _showPageNumbers;
        set
        {
            if (_showPageNumbers == value) return;
            _showPageNumbers = value;
            Invalidate();
        }
    }

    /// <summary>
    /// Gets or sets the maximum number of visible numeric page buttons.
    /// </summary>
    [Category("Modern Pagination")]
    [DefaultValue(5)]
    public int MaxVisiblePages
    {
        get => _maxVisiblePages;
        set
        {
            int clamped = Math.Max(1, value);
            if (_maxVisiblePages == clamped) return;
            _maxVisiblePages = clamped;
            Invalidate();
        }
    }

    /// <summary>
    /// Gets or sets the logical width of each pagination button.
    /// </summary>
    [Category("Modern Pagination")]
    [DefaultValue(34)]
    public int ButtonWidth
    {
        get => _buttonWidth;
        set
        {
            int clamped = Math.Max(20, value);
            if (_buttonWidth == clamped) return;
            _buttonWidth = clamped;
            Invalidate();
        }
    }

    /// <summary>
    /// Navigates to the specified page, clamping it to the valid range.
    /// </summary>
    public void GoToPage(int page)
    {
        CurrentPage = page;
    }

    /// <summary>
    /// Navigates to the next page when available.
    /// </summary>
    public void NextPage()
    {
        if (HasNextPage) CurrentPage = _currentPage + 1;
    }

    /// <summary>
    /// Navigates to the previous page when available.
    /// </summary>
    public void PreviousPage()
    {
        if (HasPreviousPage) CurrentPage = _currentPage - 1;
    }

    /// <summary>
    /// Raises the <see cref="PageChanged"/> event.
    /// </summary>
    protected virtual void OnPageChanged(PageChangedEventArgs e)
    {
        PageChanged?.Invoke(this, e);
    }

    /// <inheritdoc />
    public override Size GetPreferredSize(Size proposedSize)
    {
        List<PaginationItem> items = BuildItems(Point.Empty);
        int width = 12;
        for (int i = 0; i < items.Count; i++)
        {
            width += items[i].Bounds.Width + DpiHelper.Scale(this, 6);
        }
        int height = Math.Max(DpiHelper.Scale(this, 34), Font.Height + DpiHelper.Scale(this, 16));
        return new Size(Math.Max(60, width), height);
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

        List<PaginationItem> items = BuildItems(new Point(bounds.Left, bounds.Top));
        int radius = Math.Max(4, tokens.SmallCornerRadius);
        using var font = new Font(Font, FontStyle.Regular);

        for (int i = 0; i < items.Count; i++)
        {
            PaginationItem item = items[i];
            bool selected = item.IsPage && item.PageNumber == _currentPage;
            bool disabled = IsDisabled(item);
            bool hovered = Enabled && !disabled && !selected && string.Equals(_hoverKey, item.Key, StringComparison.Ordinal);

            Color fill = selected
                ? (Enabled ? tokens.Primary : tokens.PrimaryDisabled)
                : (hovered ? tokens.SurfaceHover : tokens.Surface);
            Color border = selected ? fill : (Enabled ? tokens.Border : tokens.BorderDisabled);
            Color foreground = selected
                ? (Enabled ? tokens.OnPrimary : tokens.TextDisabled)
                : (disabled ? tokens.TextDisabled : tokens.TextPrimary);

            using GraphicsPath path = GraphicsPathFactory.CreateRoundedRectangle(item.Bounds, radius);
            using var fillBrush = new SolidBrush(fill);
            using var borderPen = new Pen(border, selected ? 1.5f : 1f);
            graphics.FillPath(fillBrush, path);
            graphics.DrawPath(borderPen, path);

            if (item.IsEllipsis)
            {
                TextRenderer.DrawText(
                    graphics,
                    "...",
                    font,
                    item.Bounds,
                    tokens.TextSecondary,
                    TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPrefix);
            }
            else if (item.IsPage)
            {
                TextRenderer.DrawText(
                    graphics,
                    item.PageNumber.ToString(System.Globalization.CultureInfo.CurrentCulture),
                    font,
                    item.Bounds,
                    foreground,
                    TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPrefix);
            }
            else
            {
                using var pen = new Pen(foreground, Math.Max(1.5f, DpiHelper.Scale(this, 1.6f)))
                {
                    StartCap = LineCap.Round,
                    EndCap = LineCap.Round,
                    LineJoin = LineJoin.Round
                };
                DrawNavigationGlyph(graphics, pen, item.Bounds, item.Key);
            }
        }
    }

    /// <inheritdoc />
    protected override void OnMouseMove(MouseEventArgs e)
    {
        base.OnMouseMove(e);
        string? key = HitTestKey(e.Location);
        if (!string.Equals(_hoverKey, key, StringComparison.Ordinal))
        {
            _hoverKey = key;
            Cursor = key != null && Enabled ? Cursors.Hand : Cursors.Default;
            Invalidate();
        }
    }

    /// <inheritdoc />
    protected override void OnMouseLeave(EventArgs e)
    {
        base.OnMouseLeave(e);
        if (_hoverKey != null)
        {
            _hoverKey = null;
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
        List<PaginationItem> items = BuildItems(new Point(1, 1));
        for (int i = 0; i < items.Count; i++)
        {
            PaginationItem item = items[i];
            if (item.IsEllipsis || !item.Bounds.Contains(e.Location) || IsDisabled(item)) continue;
            if (item.IsPage) CurrentPage = item.PageNumber;
            else if (item.Key == "first") CurrentPage = 1;
            else if (item.Key == "prev") PreviousPage();
            else if (item.Key == "next") NextPage();
            else if (item.Key == "last") CurrentPage = PageCount;
            return;
        }
    }

    /// <inheritdoc />
    protected override bool IsInputKey(Keys keyData)
    {
        // Claim navigation keys so arrows/PageUp/PageDown/Home/End change the page
        // instead of being filtered out for focus management.
        return KeyboardInput.IsNavigationKey(keyData) || base.IsInputKey(keyData);
    }

    /// <inheritdoc />
    protected override void OnKeyDown(KeyEventArgs e)
    {
        base.OnKeyDown(e);
        if (!Enabled) return;
        if (e.KeyCode == Keys.Left || e.KeyCode == Keys.PageUp)
        {
            PreviousPage();
            e.Handled = true;
        }
        else if (e.KeyCode == Keys.Right || e.KeyCode == Keys.PageDown)
        {
            NextPage();
            e.Handled = true;
        }
        else if (e.KeyCode == Keys.Home)
        {
            CurrentPage = 1;
            e.Handled = true;
        }
        else if (e.KeyCode == Keys.End)
        {
            CurrentPage = PageCount;
            e.Handled = true;
        }
    }

    /// <inheritdoc />
    protected override void OnEnabledChanged(EventArgs e)
    {
        base.OnEnabledChanged(e);
        if (!Enabled)
        {
            _hoverKey = null;
            Cursor = Cursors.Default;
        }
        Invalidate();
    }

    internal bool TryGetButtonBounds(string key, out Rectangle bounds)
    {
        List<PaginationItem> items = BuildItems(new Point(1, 1));
        for (int i = 0; i < items.Count; i++)
        {
            if (string.Equals(items[i].Key, key, StringComparison.Ordinal))
            {
                bounds = items[i].Bounds;
                return true;
            }
        }
        bounds = Rectangle.Empty;
        return false;
    }

    private void SetCurrentPage(int value)
    {
        int next = Math.Max(1, Math.Min(PageCount, value));
        if (_currentPage == next) return;
        int previous = _currentPage;
        _currentPage = next;
        OnPageChanged(new PageChangedEventArgs(previous, next));
        Invalidate();
    }

    private List<PaginationItem> BuildItems(Point origin)
    {
        var items = new List<PaginationItem>();
        int buttonWidth = DpiHelper.Scale(this, _buttonWidth);
        int gap = DpiHelper.Scale(this, 6);
        int height = Math.Max(DpiHelper.Scale(this, 24), Height - DpiHelper.Scale(this, 8));

        if (_showFirstLast) items.Add(new PaginationItem("first", buttonWidth, height));
        items.Add(new PaginationItem("prev", buttonWidth, height));

        if (_showPageNumbers)
        {
            int pageCount = PageCount;
            int maxVisible = Math.Max(1, _maxVisiblePages);
            if (pageCount <= maxVisible)
            {
                for (int page = 1; page <= pageCount; page++) items.Add(PaginationItem.ForPage(page, buttonWidth, height));
            }
            else
            {
                int start = Math.Max(1, _currentPage - maxVisible / 2);
                int end = Math.Min(pageCount, start + maxVisible - 1);
                start = Math.Max(1, end - maxVisible + 1);
                if (start > 1)
                {
                    items.Add(PaginationItem.ForPage(1, buttonWidth, height));
                    if (start > 2) items.Add(PaginationItem.ForEllipsis("ellipsis-start", buttonWidth, height));
                }
                for (int page = start; page <= end; page++) items.Add(PaginationItem.ForPage(page, buttonWidth, height));
                if (end < pageCount)
                {
                    if (end < pageCount - 1) items.Add(PaginationItem.ForEllipsis("ellipsis-end", buttonWidth, height));
                    items.Add(PaginationItem.ForPage(pageCount, buttonWidth, height));
                }
            }
        }

        items.Add(new PaginationItem("next", buttonWidth, height));
        if (_showFirstLast) items.Add(new PaginationItem("last", buttonWidth, height));

        int totalWidth = 0;
        for (int i = 0; i < items.Count; i++)
        {
            totalWidth += items[i].Width + (i > 0 ? gap : 0);
        }
        int x = origin.X + Math.Max(0, (Width - 3 - totalWidth) / 2);
        int y = origin.Y + Math.Max(0, (Height - 3 - height) / 2);
        for (int i = 0; i < items.Count; i++)
        {
            items[i].Bounds = new Rectangle(x, y, items[i].Width, height);
            x += items[i].Width + gap;
        }
        return items;
    }

    private string? HitTestKey(Point point)
    {
        List<PaginationItem> items = BuildItems(new Point(1, 1));
        for (int i = 0; i < items.Count; i++)
        {
            if (items[i].IsEllipsis || IsDisabled(items[i])) continue;
            if (items[i].Bounds.Contains(point)) return items[i].Key;
        }
        return null;
    }

    private bool IsDisabled(PaginationItem item)
    {
        if (!Enabled) return true;
        if (item.Key == "first" || item.Key == "prev") return !HasPreviousPage;
        if (item.Key == "next" || item.Key == "last") return !HasNextPage;
        return false;
    }

    private static void DrawNavigationGlyph(Graphics graphics, Pen pen, Rectangle bounds, string key)
    {
        float cx = bounds.Left + bounds.Width / 2f;
        float cy = bounds.Top + bounds.Height / 2f;
        float size = Math.Min(bounds.Width, bounds.Height) / 4f;
        if (key == "prev" || key == "first")
        {
            graphics.DrawLines(pen, new[]
            {
                new PointF(cx + size / 2f, cy - size),
                new PointF(cx - size / 2f, cy),
                new PointF(cx + size / 2f, cy + size)
            });
            if (key == "first") graphics.DrawLine(pen, cx - size, cy - size, cx - size, cy + size);
        }
        else
        {
            graphics.DrawLines(pen, new[]
            {
                new PointF(cx - size / 2f, cy - size),
                new PointF(cx + size / 2f, cy),
                new PointF(cx - size / 2f, cy + size)
            });
            if (key == "last") graphics.DrawLine(pen, cx + size, cy - size, cx + size, cy + size);
        }
    }

    private Color GetParentBackColor()
    {
        Color color = Parent?.BackColor ?? SystemColors.Control;
        return color.A == 0 ? SystemColors.Control : color;
    }

    private sealed class PaginationItem
    {
        public PaginationItem(string key, int width, int height)
        {
            Key = key;
            Width = width;
            Height = height;
        }

        public string Key { get; }

        public int Width { get; }

        public int Height { get; }

        public int PageNumber { get; private set; }

        public bool IsPage => PageNumber > 0;

        public bool IsEllipsis { get; private set; }

        public Rectangle Bounds { get; set; }

        public static PaginationItem ForPage(int page, int width, int height)
        {
            return new PaginationItem("page:" + page.ToString(System.Globalization.CultureInfo.InvariantCulture), width, height)
            {
                PageNumber = page
            };
        }

        public static PaginationItem ForEllipsis(string key, int width, int height)
        {
            return new PaginationItem(key, width, height)
            {
                IsEllipsis = true
            };
        }
    }
}
