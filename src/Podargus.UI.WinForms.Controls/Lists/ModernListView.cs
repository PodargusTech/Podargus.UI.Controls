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
/// A token-themed column list view with headers, optional checkboxes, grid lines, and keyboard navigation.
/// </summary>
[DebuggerStepThrough]
[ToolboxItem(true)]
[DefaultEvent("SelectedIndexChanged")]
[DefaultProperty("Items")]
[Description("A token-themed list view with columns, rows, checkboxes, and scrolling.")]
public class ModernListView : TokenControl
{
    private int _selectedIndex = -1;
    private int _hoverIndex = -1;
    private int _topIndex;
    private int _headerHeight = 34;
    private int _rowHeight = 32;
    private bool _showGridLines = true;
    private bool _showHeader = true;
    private bool _showCheckBoxes;
    private string _emptyText = "No items";

    /// <summary>
    /// Initializes a new list view.
    /// </summary>
    public ModernListView()
    {
        Columns = new ObservableCollection<ModernListViewColumn>();
        Items = new ObservableCollection<ModernListViewItem>();
        Columns.CollectionChanged += Collections_CollectionChanged;
        Items.CollectionChanged += Collections_CollectionChanged;
        TabStop = true;
        AccessibleRole = AccessibleRole.List;
        Size = new Size(360, 220);
    }

    /// <summary>
    /// Raised when <see cref="SelectedIndex"/> changes.
    /// </summary>
    public event EventHandler? SelectedIndexChanged;

    /// <summary>
    /// Gets the column collection.
    /// </summary>
    [Browsable(false)]
    public ObservableCollection<ModernListViewColumn> Columns { get; }

    /// <summary>
    /// Gets the row collection.
    /// </summary>
    [Browsable(false)]
    public ObservableCollection<ModernListViewItem> Items { get; }

    /// <summary>
    /// Gets or sets the selected row index, or -1 when nothing is selected.
    /// </summary>
    [Category("Modern List View")]
    [DefaultValue(-1)]
    [Description("Selected row index, or -1 when nothing is selected.")]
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
    /// Gets or sets the selected row, or null when nothing is selected.
    /// </summary>
    [Browsable(false)]
    public ModernListViewItem? SelectedItem
    {
        get => _selectedIndex >= 0 && _selectedIndex < Items.Count ? Items[_selectedIndex] : null;
        set => SelectedIndex = value == null ? -1 : Items.IndexOf(value);
    }

    /// <summary>
    /// Gets or sets the logical header height.
    /// </summary>
    [Category("Modern List View")]
    [DefaultValue(34)]
    [Description("Logical header height.")]
    public int HeaderHeight
    {
        get => _headerHeight;
        set
        {
            int clamped = Math.Max(20, value);
            if (_headerHeight == clamped) return;
            _headerHeight = clamped;
            Invalidate();
        }
    }

    /// <summary>
    /// Gets or sets the logical row height.
    /// </summary>
    [Category("Modern List View")]
    [DefaultValue(32)]
    [Description("Logical row height.")]
    public int RowHeight
    {
        get => _rowHeight;
        set
        {
            int clamped = Math.Max(18, value);
            if (_rowHeight == clamped) return;
            _rowHeight = clamped;
            Invalidate();
        }
    }

    /// <summary>
    /// Gets or sets whether the column header is shown.
    /// </summary>
    [Category("Modern List View")]
    [DefaultValue(true)]
    public bool ShowHeader
    {
        get => _showHeader;
        set
        {
            if (_showHeader == value) return;
            _showHeader = value;
            Invalidate();
        }
    }

    /// <summary>
    /// Gets or sets whether grid lines are painted.
    /// </summary>
    [Category("Modern List View")]
    [DefaultValue(true)]
    public bool ShowGridLines
    {
        get => _showGridLines;
        set
        {
            if (_showGridLines == value) return;
            _showGridLines = value;
            Invalidate();
        }
    }

    /// <summary>
    /// Gets or sets whether row checkboxes are shown.
    /// </summary>
    [Category("Modern List View")]
    [DefaultValue(false)]
    public bool ShowCheckBoxes
    {
        get => _showCheckBoxes;
        set
        {
            if (_showCheckBoxes == value) return;
            _showCheckBoxes = value;
            Invalidate();
        }
    }

    /// <summary>
    /// Gets or sets the text shown when the list view has no rows.
    /// </summary>
    [Category("Modern List View")]
    [DefaultValue("No items")]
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

    /// <summary>
    /// Gets the first visible row index.
    /// </summary>
    [Browsable(false)]
    public int TopIndex => _topIndex;

    /// <summary>
    /// Invalidates the list view after mutating row or column properties.
    /// </summary>
    public void RefreshItems()
    {
        if (_selectedIndex >= Items.Count)
        {
            _selectedIndex = -1;
            OnSelectedIndexChanged(EventArgs.Empty);
        }
        Invalidate();
    }

    /// <summary>
    /// Raises the <see cref="SelectedIndexChanged"/> event.
    /// </summary>
    protected virtual void OnSelectedIndexChanged(EventArgs e)
    {
        SelectedIndexChanged?.Invoke(this, e);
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
        using (var fill = new SolidBrush(Enabled ? tokens.Surface : tokens.SurfaceDisabled))
        {
            graphics.FillPath(fill, framePath);
        }

        int headerHeight = _showHeader ? DpiHelper.Scale(this, _headerHeight) : 0;
        Rectangle body = new Rectangle(bounds.Left, bounds.Top + headerHeight, bounds.Width, Math.Max(0, bounds.Height - headerHeight));

        GraphicsState frameState = graphics.Save();
        graphics.SetClip(framePath);
        if (_showHeader)
        {
            Rectangle headerRect = new Rectangle(bounds.Left, bounds.Top, bounds.Width, headerHeight);
            using var headerBrush = new SolidBrush(Enabled ? tokens.BackgroundSecondary : tokens.SurfaceDisabled);
            graphics.FillRectangle(headerBrush, headerRect);
            DrawHeader(graphics, tokens, headerRect);
            if (_showGridLines)
            {
                using var linePen = new Pen(tokens.Border, 1f);
                graphics.DrawLine(linePen, headerRect.Left, headerRect.Bottom - 1, headerRect.Right, headerRect.Bottom - 1);
            }
        }

        if (body.Width > 0 && body.Height > 0)
        {
            if (Items.Count == 0)
            {
                TextRenderer.DrawText(
                    graphics,
                    _emptyText,
                    Font,
                    body,
                    Enabled ? tokens.TextSecondary : tokens.TextDisabled,
                    TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis | TextFormatFlags.NoPrefix);
            }
            else
            {
                DrawRows(graphics, tokens, body);
            }
        }
        graphics.Restore(frameState);

        using var borderPen = new Pen(State.Focused ? tokens.BorderFocus : tokens.Border, State.Focused ? 1.6f : 1f);
        graphics.DrawPath(borderPen, framePath);
    }

    /// <inheritdoc />
    protected override void OnMouseMove(MouseEventArgs e)
    {
        base.OnMouseMove(e);
        int index = HitTestRow(e.Location);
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
        int index = HitTestRow(e.Location);
        if (index < 0) return;
        if (_showCheckBoxes && GetCheckBoxBounds(index).Contains(e.Location))
        {
            SelectedIndex = index;
            Items[index].Checked = !Items[index].Checked;
            Invalidate();
            return;
        }
        SelectedIndex = index;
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
        // Claim navigation keys and Space (toggles the row checkbox) so they drive
        // selection instead of being filtered out for focus management.
        return KeyboardInput.IsNavigationKey(keyData)
            || KeyboardInput.KeyCode(keyData) == Keys.Space
            || base.IsInputKey(keyData);
    }

    /// <inheritdoc />
    protected override void OnKeyDown(KeyEventArgs e)
    {
        base.OnKeyDown(e);
        if (!Enabled || Items.Count == 0) return;
        if (e.KeyCode == Keys.Space && _showCheckBoxes && _selectedIndex >= 0 && _selectedIndex < Items.Count)
        {
            Items[_selectedIndex].Checked = !Items[_selectedIndex].Checked;
            Invalidate();
            e.Handled = true;
            return;
        }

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

    internal Rectangle GetCheckBoxBounds(int itemIndex)
    {
        if (!_showCheckBoxes || itemIndex < _topIndex) return Rectangle.Empty;
        int visibleCount = GetVisibleCount();
        int row = itemIndex - _topIndex;
        if (row < 0 || row >= visibleCount) return Rectangle.Empty;
        Rectangle bounds = new Rectangle(1, 1, Math.Max(0, Width - 3), Math.Max(0, Height - 3));
        int headerHeight = _showHeader ? DpiHelper.Scale(this, _headerHeight) : 0;
        int rowHeight = GetRowHeight();
        int size = DpiHelper.Scale(this, 16);
        int top = bounds.Top + headerHeight + row * rowHeight + (rowHeight - size) / 2;
        return new Rectangle(bounds.Left + DpiHelper.Scale(this, 8), top, size, size);
    }

    private void DrawHeader(Graphics graphics, DesignTokens tokens, Rectangle headerRect)
    {
        int x = headerRect.Left + (_showCheckBoxes ? DpiHelper.Scale(this, 28) : 0);
        if (Columns.Count == 0) return;

        using var headerFont = new Font(Font, FontStyle.Bold);
        int rightLimit = headerRect.Right - DpiHelper.Scale(this, 8);
        for (int i = 0; i < Columns.Count; i++)
        {
            ModernListViewColumn column = Columns[i];
            int width = DpiHelper.Scale(this, column.Width);
            Rectangle cell = new Rectangle(x, headerRect.Top, Math.Max(0, Math.Min(width, rightLimit - x)), headerRect.Height);
            if (cell.Width <= 0) break;

            Rectangle textBounds = Rectangle.Inflate(cell, -DpiHelper.Scale(this, 8), 0);
            TextFormatFlags flags = TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis | TextFormatFlags.NoPrefix | ToTextFormatFlags(column.TextAlign);
            TextRenderer.DrawText(graphics, column.Text, headerFont, textBounds, Enabled ? tokens.TextPrimary : tokens.TextDisabled, flags);

            x += width;
            if (_showGridLines && i < Columns.Count - 1)
            {
                using var separator = new Pen(BlendAlpha(tokens.Border, 110), 1f);
                graphics.DrawLine(separator, x, headerRect.Top + 6, x, headerRect.Bottom - 6);
            }
        }
    }

    private void DrawRows(Graphics graphics, DesignTokens tokens, Rectangle body)
    {
        int rowHeight = GetRowHeight();
        int visibleCount = Math.Max(1, body.Height / rowHeight);
        int maxTop = Math.Max(0, Items.Count - visibleCount);
        _topIndex = Math.Max(0, Math.Min(_topIndex, maxTop));
        bool hasScrollBar = Items.Count > visibleCount;
        int contentWidth = Math.Max(0, body.Width - (hasScrollBar ? DpiHelper.Scale(this, 10) : 0));

        for (int row = 0; row < visibleCount; row++)
        {
            int index = _topIndex + row;
            if (index >= Items.Count) break;
            ModernListViewItem item = Items[index];
            Rectangle rowRect = new Rectangle(body.Left, body.Top + row * rowHeight, contentWidth, rowHeight);
            bool selected = index == _selectedIndex;
            bool hovered = index == _hoverIndex && Enabled && !selected;

            if (selected || hovered)
            {
                Rectangle pill = Rectangle.Inflate(rowRect, -2, -1);
                using GraphicsPath pillPath = GraphicsPathFactory.CreateRoundedRectangle(pill, DpiHelper.Scale(this, 4));
                using var pillBrush = new SolidBrush(selected ? (Enabled ? tokens.Primary : tokens.PrimaryDisabled) : tokens.SurfaceHover);
                graphics.FillPath(pillBrush, pillPath);
            }

            if (_showCheckBoxes)
            {
                DrawCheckBox(graphics, tokens, GetCheckBoxBounds(index), item.Checked);
            }

            Color textColor = selected
                ? (Enabled ? tokens.OnPrimary : tokens.TextDisabled)
                : (Enabled ? tokens.TextPrimary : tokens.TextDisabled);
            int x = body.Left + (_showCheckBoxes ? DpiHelper.Scale(this, 28) : 0);
            int rightLimit = rowRect.Right - DpiHelper.Scale(this, 6);

            if (Columns.Count == 0)
            {
                DrawCellText(graphics, tokens, item.Text, new Rectangle(x, rowRect.Top, Math.Max(0, rightLimit - x), rowRect.Height), textColor, HorizontalAlignment.Left);
            }
            else
            {
                for (int columnIndex = 0; columnIndex < Columns.Count; columnIndex++)
                {
                    ModernListViewColumn column = Columns[columnIndex];
                    int width = DpiHelper.Scale(this, column.Width);
                    Rectangle cell = new Rectangle(x, rowRect.Top, Math.Max(0, Math.Min(width, rightLimit - x)), rowRect.Height);
                    if (cell.Width <= 0) break;
                    string text = columnIndex == 0
                        ? item.Text
                        : (columnIndex - 1 < item.SubItems.Count ? item.SubItems[columnIndex - 1] : string.Empty);
                    DrawCellText(graphics, tokens, text, cell, textColor, column.TextAlign);
                    x += width;
                    if (_showGridLines && columnIndex < Columns.Count - 1)
                    {
                        using var separator = new Pen(BlendAlpha(tokens.Border, 80), 1f);
                        graphics.DrawLine(separator, x, rowRect.Top + 4, x, rowRect.Bottom - 4);
                    }
                }
            }

            if (_showGridLines && row < visibleCount - 1)
            {
                using var line = new Pen(BlendAlpha(tokens.Border, 70), 1f);
                int y = rowRect.Bottom - 1;
                graphics.DrawLine(line, body.Left + 2, y, body.Right - 2, y);
            }
        }

        if (hasScrollBar)
        {
            DrawScrollBar(graphics, tokens, body, visibleCount, maxTop);
        }
    }

    private void DrawCellText(Graphics graphics, DesignTokens tokens, string text, Rectangle cell, Color color, HorizontalAlignment alignment)
    {
        Rectangle textBounds = Rectangle.Inflate(cell, -DpiHelper.Scale(this, 8), 0);
        TextFormatFlags flags = TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis | TextFormatFlags.NoPrefix | ToTextFormatFlags(alignment);
        TextRenderer.DrawText(graphics, text ?? string.Empty, Font, textBounds, color, flags);
    }

    private void DrawCheckBox(Graphics graphics, DesignTokens tokens, Rectangle box, bool isChecked)
    {
        if (box.Width <= 0 || box.Height <= 0) return;
        using GraphicsPath path = GraphicsPathFactory.CreateRoundedRectangle(box, Math.Max(2f, DpiHelper.Scale(this, 3f)));
        using var fill = new SolidBrush(isChecked ? tokens.Primary : tokens.Surface);
        using var border = new Pen(isChecked ? tokens.Primary : tokens.Border, Math.Max(1f, DpiHelper.Scale(this, 1.3f)));
        graphics.FillPath(fill, path);
        graphics.DrawPath(border, path);
        if (!isChecked) return;

        using var checkPen = new Pen(tokens.OnPrimary, Math.Max(1.5f, DpiHelper.Scale(this, 1.8f)))
        {
            StartCap = LineCap.Round,
            EndCap = LineCap.Round,
            LineJoin = LineJoin.Round
        };
        PointF[] points =
        {
            new PointF(box.Left + box.Width * 0.22f, box.Top + box.Height * 0.52f),
            new PointF(box.Left + box.Width * 0.42f, box.Top + box.Height * 0.72f),
            new PointF(box.Left + box.Width * 0.78f, box.Top + box.Height * 0.30f)
        };
        graphics.DrawLines(checkPen, points);
    }

    private void DrawScrollBar(Graphics graphics, DesignTokens tokens, Rectangle body, int visibleCount, int maxTop)
    {
        int trackWidth = DpiHelper.Scale(this, 5);
        Rectangle track = new Rectangle(body.Right - trackWidth - 5, body.Top + 4, trackWidth, Math.Max(1, body.Height - 8));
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

    private void Collections_CollectionChanged(object? sender, NotifyCollectionChangedEventArgs e)
    {
        if (_selectedIndex >= Items.Count)
        {
            _selectedIndex = -1;
            OnSelectedIndexChanged(EventArgs.Empty);
        }
        _topIndex = Math.Max(0, Math.Min(_topIndex, Math.Max(0, Items.Count - GetVisibleCount())));
        Invalidate();
    }

    private int HitTestRow(Point point)
    {
        if (!Enabled || Items.Count == 0) return -1;
        Rectangle bounds = new Rectangle(1, 1, Math.Max(0, Width - 3), Math.Max(0, Height - 3));
        int headerHeight = _showHeader ? DpiHelper.Scale(this, _headerHeight) : 0;
        Rectangle body = new Rectangle(bounds.Left, bounds.Top + headerHeight, bounds.Width, Math.Max(0, bounds.Height - headerHeight));
        if (!body.Contains(point)) return -1;
        int row = (point.Y - body.Top) / GetRowHeight();
        int index = _topIndex + row;
        return index >= 0 && index < Items.Count ? index : -1;
    }

    private int GetRowHeight()
    {
        return Math.Max(18, DpiHelper.Scale(this, _rowHeight));
    }

    private int GetVisibleCount()
    {
        Rectangle bounds = new Rectangle(1, 1, Math.Max(0, Width - 3), Math.Max(0, Height - 3));
        int headerHeight = _showHeader ? DpiHelper.Scale(this, _headerHeight) : 0;
        int bodyHeight = Math.Max(0, bounds.Height - headerHeight);
        return Math.Max(1, bodyHeight / GetRowHeight());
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

    private static TextFormatFlags ToTextFormatFlags(HorizontalAlignment alignment)
    {
        switch (alignment)
        {
            case HorizontalAlignment.Center:
                return TextFormatFlags.HorizontalCenter;
            case HorizontalAlignment.Right:
                return TextFormatFlags.Right;
            default:
                return TextFormatFlags.Left;
        }
    }

    private static Color BlendAlpha(Color color, int alpha)
    {
        return Color.FromArgb(alpha, color.R, color.G, color.B);
    }

    private Color GetParentBackColor()
    {
        Color color = Parent?.BackColor ?? SystemColors.Control;
        return color.A == 0 ? SystemColors.Control : color;
    }
}
