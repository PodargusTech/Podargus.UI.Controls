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

namespace Podargus.UI.WinForms.Lists;

/// <summary>
/// A token-themed tree view with expand/collapse, keyboard navigation, and scrolling.
/// </summary>
[DebuggerStepThrough]
[ToolboxItem(true)]
[DefaultEvent("SelectedNodeChanged")]
[DefaultProperty("Nodes")]
[Description("A token-themed hierarchical tree view with keyboard and mouse navigation.")]
public class ModernTreeView : TokenControl
{
    private ModernTreeNode? _selectedNode;
    private ModernTreeNode? _hoverNode;
    private int _topRow;
    private int _rowHeight = 30;
    private int _indent = 18;
    private bool _showLines = true;
    private string _emptyText = "No nodes";

    /// <summary>
    /// Initializes a new tree view.
    /// </summary>
    public ModernTreeView()
    {
        Nodes = new ModernTreeNodeCollection(this);
        TabStop = true;
        AccessibleRole = AccessibleRole.Outline;
        Size = new Size(260, 220);
    }

    /// <summary>
    /// Raised when <see cref="SelectedNode"/> changes.
    /// </summary>
    public event EventHandler? SelectedNodeChanged;

    /// <summary>
    /// Gets the root node collection.
    /// </summary>
    [Browsable(false)]
    public ModernTreeNodeCollection Nodes { get; }

    /// <summary>
    /// Gets or sets the selected node, or null when nothing is selected.
    /// </summary>
    [Category("Modern Tree View")]
    [DefaultValue(null)]
    [Description("Selected tree node, or null when no node is selected.")]
    public ModernTreeNode? SelectedNode
    {
        get => _selectedNode;
        set
        {
            if (value != null && !ContainsNode(value)) return;
            if (ReferenceEquals(_selectedNode, value)) return;
            _selectedNode = value;
            if (value != null) EnsureNodeVisible(value);
            OnSelectedNodeChanged(EventArgs.Empty);
            Invalidate();
        }
    }

    /// <summary>
    /// Gets or sets the logical row height.
    /// </summary>
    [Category("Modern Tree View")]
    [DefaultValue(30)]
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
    /// Gets or sets the logical indentation per tree depth level.
    /// </summary>
    [Category("Modern Tree View")]
    [DefaultValue(18)]
    public int Indent
    {
        get => _indent;
        set
        {
            int clamped = Math.Max(8, value);
            if (_indent == clamped) return;
            _indent = clamped;
            Invalidate();
        }
    }

    /// <summary>
    /// Gets or sets whether connector lines are drawn for nested nodes.
    /// </summary>
    [Category("Modern Tree View")]
    [DefaultValue(true)]
    public bool ShowLines
    {
        get => _showLines;
        set
        {
            if (_showLines == value) return;
            _showLines = value;
            Invalidate();
        }
    }

    /// <summary>
    /// Gets or sets the text shown when the tree has no nodes.
    /// </summary>
    [Category("Modern Tree View")]
    [DefaultValue("No nodes")]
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
    public int TopRow => _topRow;

    /// <summary>
    /// Expands every node in the tree.
    /// </summary>
    public void ExpandAll()
    {
        ExpandAllCore(Nodes);
        Invalidate();
    }

    /// <summary>
    /// Collapses every node in the tree.
    /// </summary>
    public void CollapseAll()
    {
        CollapseAllCore(Nodes);
        _topRow = 0;
        Invalidate();
    }

    /// <summary>
    /// Raises the <see cref="SelectedNodeChanged"/> event.
    /// </summary>
    protected virtual void OnSelectedNodeChanged(EventArgs e)
    {
        SelectedNodeChanged?.Invoke(this, e);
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

        IReadOnlyList<ModernTreeNode> visible = GetVisibleNodes();
        if (visible.Count == 0)
        {
            TextRenderer.DrawText(
                graphics,
                _emptyText,
                Font,
                bounds,
                Enabled ? tokens.TextSecondary : tokens.TextDisabled,
                TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis | TextFormatFlags.NoPrefix);
        }
        else
        {
            Rectangle content = Rectangle.Inflate(bounds, -3, -3);
            GraphicsState state = graphics.Save();
            graphics.SetClip(content);
            int rowHeight = GetRowHeight();
            int visibleCount = Math.Max(1, content.Height / rowHeight);
            int maxTop = Math.Max(0, visible.Count - visibleCount);
            _topRow = Math.Max(0, Math.Min(_topRow, maxTop));
            bool hasScrollBar = visible.Count > visibleCount;
            int rightInset = hasScrollBar ? DpiHelper.Scale(this, 10) : 0;

            for (int row = 0; row < visibleCount; row++)
            {
                int index = _topRow + row;
                if (index >= visible.Count) break;
                ModernTreeNode node = visible[index];
                int depth = GetDepth(node);
                Rectangle rowRect = new Rectangle(content.Left, content.Top + row * rowHeight, Math.Max(0, content.Width - rightInset), rowHeight);
                bool selected = ReferenceEquals(node, _selectedNode);
                bool hovered = ReferenceEquals(node, _hoverNode) && Enabled && !selected;

                if (selected || hovered)
                {
                    Rectangle pill = Rectangle.Inflate(rowRect, -1, -1);
                    using GraphicsPath pillPath = GraphicsPathFactory.CreateRoundedRectangle(pill, DpiHelper.Scale(this, 4));
                    using var pillBrush = new SolidBrush(selected ? (Enabled ? tokens.Primary : tokens.PrimaryDisabled) : tokens.SurfaceHover);
                    graphics.FillPath(pillBrush, pillPath);
                }

                int baseX = rowRect.Left + DpiHelper.Scale(this, 6) + depth * DpiHelper.Scale(this, _indent);
                if (_showLines && depth > 0)
                {
                    int lineX = baseX - DpiHelper.Scale(this, _indent) + DpiHelper.Scale(this, 8);
                    using var connectorPen = new Pen(BlendAlpha(tokens.Border, 120), 1f);
                    graphics.DrawLine(connectorPen, lineX, rowRect.Top, lineX, rowRect.Bottom);
                }

                Color foreground = selected
                    ? (Enabled ? tokens.OnPrimary : tokens.TextDisabled)
                    : (Enabled ? tokens.TextPrimary : tokens.TextDisabled);

                if (node.Nodes.Count > 0)
                {
                    Rectangle glyph = GetExpandGlyphBounds(rowRect, depth);
                    using var glyphPen = new Pen(selected ? (Enabled ? tokens.OnPrimary : tokens.TextDisabled) : tokens.TextSecondary, Math.Max(1.4f, DpiHelper.Scale(this, 1.5f)))
                    {
                        StartCap = LineCap.Round,
                        EndCap = LineCap.Round,
                        LineJoin = LineJoin.Round
                    };
                    float cx = glyph.Left + glyph.Width / 2f;
                    float cy = glyph.Top + glyph.Height / 2f;
                    float half = DpiHelper.Scale(this, 4f);
                    PointF[] points = node.IsExpanded
                        ? new[]
                        {
                            new PointF(cx - half, cy - half / 2f),
                            new PointF(cx, cy + half / 2f),
                            new PointF(cx + half, cy - half / 2f)
                        }
                        : new[]
                        {
                            new PointF(cx - half / 2f, cy - half),
                            new PointF(cx + half / 2f, cy),
                            new PointF(cx - half / 2f, cy + half)
                        };
                    graphics.DrawLines(glyphPen, points);
                }

                int textLeft = baseX + DpiHelper.Scale(this, 18);
                Rectangle textBounds = new Rectangle(textLeft, rowRect.Top, Math.Max(0, rowRect.Right - textLeft - DpiHelper.Scale(this, 4)), rowRect.Height);
                TextRenderer.DrawText(
                    graphics,
                    node.Text,
                    Font,
                    textBounds,
                    foreground,
                    TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis | TextFormatFlags.NoPrefix);
            }
            graphics.Restore(state);

            if (hasScrollBar)
            {
                DrawScrollBar(graphics, tokens, bounds, visibleCount, maxTop, visible.Count);
            }
        }

        using var borderPen = new Pen(State.Focused ? tokens.BorderFocus : tokens.Border, State.Focused ? 1.6f : 1f);
        graphics.DrawPath(borderPen, framePath);
    }

    /// <inheritdoc />
    protected override void OnMouseMove(MouseEventArgs e)
    {
        base.OnMouseMove(e);
        ModernTreeNode? node = HitTestNode(e.Location, out _);
        if (!ReferenceEquals(_hoverNode, node))
        {
            _hoverNode = node;
            Cursor = node != null && Enabled ? Cursors.Hand : Cursors.Default;
            Invalidate();
        }
    }

    /// <inheritdoc />
    protected override void OnMouseLeave(EventArgs e)
    {
        base.OnMouseLeave(e);
        if (_hoverNode != null)
        {
            _hoverNode = null;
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
        ModernTreeNode? node = HitTestNode(e.Location, out _);
        if (node == null) return;
        SelectedNode = node;
        Rectangle glyph = GetExpandGlyphBounds(GetNodeRowBounds(node), GetDepth(node));
        if (node.Nodes.Count > 0 && glyph.Contains(e.Location))
        {
            node.IsExpanded = !node.IsExpanded;
        }
    }

    /// <inheritdoc />
    protected override void OnMouseDoubleClick(MouseEventArgs e)
    {
        base.OnMouseDoubleClick(e);
        if (!Enabled || e.Button != MouseButtons.Left) return;
        ModernTreeNode? node = HitTestNode(e.Location, out _);
        if (node != null && node.Nodes.Count > 0)
        {
            SelectedNode = node;
            node.IsExpanded = !node.IsExpanded;
        }
    }

    /// <inheritdoc />
    protected override void OnMouseWheel(MouseEventArgs e)
    {
        base.OnMouseWheel(e);
        if (!Enabled || e.Delta == 0) return;
        IReadOnlyList<ModernTreeNode> visible = GetVisibleNodes();
        int visibleCount = GetVisibleCount();
        int maxTop = Math.Max(0, visible.Count - visibleCount);
        int step = SystemInformation.MouseWheelScrollLines > 0 ? SystemInformation.MouseWheelScrollLines : 1;
        int next = e.Delta > 0 ? _topRow - step : _topRow + step;
        next = Math.Max(0, Math.Min(next, maxTop));
        if (next != _topRow)
        {
            _topRow = next;
            Invalidate();
        }
    }

    /// <inheritdoc />
    /// <inheritdoc />
    protected override bool IsInputKey(Keys keyData)
    {
        // Claim navigation and activation keys so arrows/Home/End/PageUp/PageDown move
        // the selection and Enter/Space expand, collapse, or select instead of being
        // filtered out for focus management.
        return KeyboardInput.IsNavigationKey(keyData)
            || KeyboardInput.IsActivationKey(keyData)
            || base.IsInputKey(keyData);
    }

    protected override void OnKeyDown(KeyEventArgs e)
    {
        base.OnKeyDown(e);
        if (!Enabled) return;
        IReadOnlyList<ModernTreeNode> visible = GetVisibleNodes();
        if (visible.Count == 0) return;

        int index = IndexOfNode(visible, _selectedNode);
        switch (e.KeyCode)
        {
            case Keys.Down:
                SelectVisibleIndex(visible, index < 0 ? 0 : Math.Min(visible.Count - 1, index + 1));
                break;
            case Keys.Up:
                SelectVisibleIndex(visible, index < 0 ? 0 : Math.Max(0, index - 1));
                break;
            case Keys.Home:
                SelectVisibleIndex(visible, 0);
                break;
            case Keys.End:
                SelectVisibleIndex(visible, visible.Count - 1);
                break;
            case Keys.PageDown:
                SelectVisibleIndex(visible, Math.Min(visible.Count - 1, Math.Max(0, index) + GetVisibleCount()));
                break;
            case Keys.PageUp:
                SelectVisibleIndex(visible, Math.Max(0, Math.Max(0, index) - GetVisibleCount()));
                break;
            case Keys.Right:
                if (_selectedNode != null)
                {
                    if (_selectedNode.Nodes.Count > 0 && !_selectedNode.IsExpanded)
                    {
                        _selectedNode.IsExpanded = true;
                    }
                    else if (_selectedNode.IsExpanded && _selectedNode.Nodes.Count > 0)
                    {
                        SelectedNode = _selectedNode.Nodes[0];
                    }
                }
                break;
            case Keys.Left:
                if (_selectedNode != null)
                {
                    if (_selectedNode.IsExpanded && _selectedNode.Nodes.Count > 0)
                    {
                        _selectedNode.IsExpanded = false;
                    }
                    else if (_selectedNode.Parent != null)
                    {
                        SelectedNode = _selectedNode.Parent;
                    }
                }
                break;
            case Keys.Enter:
            case Keys.Space:
                if (_selectedNode != null && _selectedNode.Nodes.Count > 0)
                {
                    _selectedNode.IsExpanded = !_selectedNode.IsExpanded;
                }
                break;
            default:
                return;
        }
        e.Handled = true;
    }

    /// <inheritdoc />
    protected override void OnEnabledChanged(EventArgs e)
    {
        base.OnEnabledChanged(e);
        if (!Enabled)
        {
            _hoverNode = null;
            Cursor = Cursors.Default;
        }
        Invalidate();
    }

    /// <inheritdoc />
    protected override void OnResize(EventArgs e)
    {
        base.OnResize(e);
        ClampTopRow();
    }

    internal void NotifyNodesChanged()
    {
        if (_selectedNode != null && !ContainsNode(_selectedNode))
        {
            _selectedNode = null;
            OnSelectedNodeChanged(EventArgs.Empty);
        }
        ClampTopRow();
        Invalidate();
    }

    internal IReadOnlyList<ModernTreeNode> GetVisibleNodes()
    {
        var result = new List<ModernTreeNode>();
        CollectVisible(Nodes, result);
        return result;
    }

    internal Rectangle GetNodeRowBounds(ModernTreeNode node)
    {
        IReadOnlyList<ModernTreeNode> visible = GetVisibleNodes();
        int index = IndexOfNode(visible, node);
        if (index < 0 || index < _topRow) return Rectangle.Empty;
        Rectangle bounds = new Rectangle(1, 1, Math.Max(0, Width - 3), Math.Max(0, Height - 3));
        Rectangle content = Rectangle.Inflate(bounds, -3, -3);
        int rowHeight = GetRowHeight();
        int row = index - _topRow;
        if (row >= Math.Max(1, content.Height / rowHeight)) return Rectangle.Empty;
        return new Rectangle(content.Left, content.Top + row * rowHeight, content.Width, rowHeight);
    }

    internal Rectangle GetExpandGlyphBounds(ModernTreeNode node)
    {
        return GetExpandGlyphBounds(GetNodeRowBounds(node), GetDepth(node));
    }

    private Rectangle GetExpandGlyphBounds(Rectangle rowRect, int depth)
    {
        int baseX = rowRect.Left + DpiHelper.Scale(this, 6) + depth * DpiHelper.Scale(this, _indent);
        int size = DpiHelper.Scale(this, 16);
        return new Rectangle(baseX, rowRect.Top + (rowRect.Height - size) / 2, size, size);
    }

    private ModernTreeNode? HitTestNode(Point point, out int visibleIndex)
    {
        visibleIndex = -1;
        if (!Enabled) return null;
        IReadOnlyList<ModernTreeNode> visible = GetVisibleNodes();
        if (visible.Count == 0) return null;
        Rectangle bounds = new Rectangle(1, 1, Math.Max(0, Width - 3), Math.Max(0, Height - 3));
        Rectangle content = Rectangle.Inflate(bounds, -3, -3);
        if (!content.Contains(point)) return null;
        int row = (point.Y - content.Top) / GetRowHeight();
        int index = _topRow + row;
        if (index < 0 || index >= visible.Count) return null;
        visibleIndex = index;
        return visible[index];
    }

    private void SelectVisibleIndex(IReadOnlyList<ModernTreeNode> visible, int index)
    {
        if (index < 0 || index >= visible.Count) return;
        SelectedNode = visible[index];
    }

    private void EnsureNodeVisible(ModernTreeNode node)
    {
        ModernTreeNode? ancestor = node.Parent;
        while (ancestor != null)
        {
            if (!ancestor.IsExpanded) ancestor.IsExpanded = true;
            ancestor = ancestor.Parent;
        }
        IReadOnlyList<ModernTreeNode> visible = GetVisibleNodes();
        int index = IndexOfNode(visible, node);
        if (index < 0) return;
        int visibleCount = GetVisibleCount();
        if (index < _topRow) _topRow = index;
        if (index >= _topRow + visibleCount) _topRow = index - visibleCount + 1;
        ClampTopRow(visible.Count);
    }

    private void ClampTopRow()
    {
        ClampTopRow(GetVisibleNodes().Count);
    }

    private void ClampTopRow(int totalVisible)
    {
        int maxTop = Math.Max(0, totalVisible - GetVisibleCount());
        _topRow = Math.Max(0, Math.Min(_topRow, maxTop));
    }

    private int GetVisibleCount()
    {
        Rectangle bounds = new Rectangle(1, 1, Math.Max(0, Width - 3), Math.Max(0, Height - 3));
        Rectangle content = Rectangle.Inflate(bounds, -3, -3);
        return Math.Max(1, content.Height / GetRowHeight());
    }

    private int GetRowHeight()
    {
        return Math.Max(18, DpiHelper.Scale(this, _rowHeight));
    }

    private int GetDepth(ModernTreeNode node)
    {
        int depth = 0;
        ModernTreeNode? parent = node.Parent;
        while (parent != null)
        {
            depth++;
            parent = parent.Parent;
        }
        return depth;
    }

    private bool ContainsNode(ModernTreeNode node)
    {
        return ContainsNodeCore(Nodes, node);
    }

    private static bool ContainsNodeCore(ModernTreeNodeCollection nodes, ModernTreeNode target)
    {
        for (int i = 0; i < nodes.Count; i++)
        {
            ModernTreeNode node = nodes[i];
            if (ReferenceEquals(node, target) || ContainsNodeCore(node.Nodes, target)) return true;
        }
        return false;
    }

    private static void CollectVisible(ModernTreeNodeCollection nodes, List<ModernTreeNode> result)
    {
        for (int i = 0; i < nodes.Count; i++)
        {
            ModernTreeNode node = nodes[i];
            result.Add(node);
            if (node.IsExpanded && node.Nodes.Count > 0)
            {
                CollectVisible(node.Nodes, result);
            }
        }
    }

    private static int IndexOfNode(IReadOnlyList<ModernTreeNode> visible, ModernTreeNode? target)
    {
        if (target == null) return -1;
        for (int i = 0; i < visible.Count; i++)
        {
            if (ReferenceEquals(visible[i], target)) return i;
        }
        return -1;
    }

    private static void ExpandAllCore(ModernTreeNodeCollection nodes)
    {
        for (int i = 0; i < nodes.Count; i++)
        {
            ModernTreeNode node = nodes[i];
            if (node.Nodes.Count > 0)
            {
                node.IsExpanded = true;
                ExpandAllCore(node.Nodes);
            }
        }
    }

    private static void CollapseAllCore(ModernTreeNodeCollection nodes)
    {
        for (int i = 0; i < nodes.Count; i++)
        {
            ModernTreeNode node = nodes[i];
            if (node.Nodes.Count > 0)
            {
                CollapseAllCore(node.Nodes);
                node.IsExpanded = false;
            }
        }
    }

    private void DrawScrollBar(Graphics graphics, DesignTokens tokens, Rectangle bounds, int visibleCount, int maxTop, int totalCount)
    {
        int trackWidth = DpiHelper.Scale(this, 5);
        Rectangle track = new Rectangle(bounds.Right - trackWidth - 5, bounds.Top + 6, trackWidth, Math.Max(1, bounds.Height - 12));
        using var trackBrush = new SolidBrush(tokens.SurfaceHover);
        using GraphicsPath trackPath = GraphicsPathFactory.CreateRoundedRectangle(track, trackWidth / 2f);
        graphics.FillPath(trackBrush, trackPath);

        int thumbHeight = Math.Max(DpiHelper.Scale(this, 18), track.Height * visibleCount / Math.Max(1, totalCount));
        int travel = Math.Max(0, track.Height - thumbHeight);
        int thumbTop = track.Top + (maxTop == 0 ? 0 : travel * _topRow / maxTop);
        Rectangle thumb = new Rectangle(track.X, thumbTop, track.Width, thumbHeight);
        using var thumbBrush = new SolidBrush(tokens.ScrollbarThumb);
        using GraphicsPath thumbPath = GraphicsPathFactory.CreateRoundedRectangle(thumb, trackWidth / 2f);
        graphics.FillPath(thumbBrush, thumbPath);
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
