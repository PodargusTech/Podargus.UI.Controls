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
/// A token-themed breadcrumb trail with clickable items and keyboard navigation.
/// </summary>
[DebuggerStepThrough]
[ToolboxItem(true)]
[DefaultEvent("ItemClicked")]
[DefaultProperty("Items")]
[Description("A token-themed breadcrumb trail.")]
public class ModernBreadcrumb : TokenControl
{
    private string _separator = "/";
    private int _hoverIndex = -1;
    private int _activeIndex = -1;

    /// <summary>
    /// Initializes a new breadcrumb control.
    /// </summary>
    public ModernBreadcrumb()
    {
        Items = new ObservableCollection<string>();
        Items.CollectionChanged += Items_CollectionChanged;
        TabStop = true;
        AccessibleRole = AccessibleRole.Pane;
        Size = new Size(320, 32);
    }

    /// <summary>
    /// Raised when a breadcrumb item is clicked or activated with the keyboard.
    /// </summary>
    public event EventHandler<ModernBreadcrumbItemClickedEventArgs>? ItemClicked;

    /// <summary>
    /// Gets the breadcrumb item collection.
    /// </summary>
    [Browsable(false)]
    public ObservableCollection<string> Items { get; }

    /// <summary>
    /// Gets or sets the separator text drawn between items.
    /// </summary>
    [Category("Modern Breadcrumb")]
    [DefaultValue("/")]
    public string Separator
    {
        get => _separator;
        set
        {
            string next = value ?? string.Empty;
            if (string.Equals(_separator, next, StringComparison.Ordinal)) return;
            _separator = next;
            Invalidate();
        }
    }

    /// <summary>
    /// Raises the <see cref="ItemClicked"/> event.
    /// </summary>
    protected virtual void OnItemClicked(ModernBreadcrumbItemClickedEventArgs e)
    {
        ItemClicked?.Invoke(this, e);
    }

    /// <inheritdoc />
    public override Size GetPreferredSize(Size proposedSize)
    {
        int height = Math.Max(DpiHelper.Scale(this, 28), Font.Height + DpiHelper.Scale(this, 14));
        int padding = DpiHelper.Scale(this, 8);
        int gap = DpiHelper.Scale(this, 6);
        int width = padding * 2;
        int separatorWidth = string.IsNullOrEmpty(_separator) ? 0 : TextRenderer.MeasureText(_separator, Font).Width;
        for (int i = 0; i < Items.Count; i++)
        {
            width += Math.Min(DpiHelper.Scale(this, 240), TextRenderer.MeasureText(Items[i] ?? string.Empty, Font).Width) + DpiHelper.Scale(this, 12);
            if (i < Items.Count - 1) width += separatorWidth + gap * 2;
        }
        return new Size(Math.Max(DpiHelper.Scale(this, 60), width), height);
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

        List<BreadcrumbSlot> slots = BuildLayout();
        if (slots.Count == 0) return;

        int hover = _hoverIndex >= 0 && _hoverIndex < Items.Count ? _hoverIndex : -1;
        for (int i = 0; i < slots.Count; i++)
        {
            BreadcrumbSlot slot = slots[i];
            bool isLast = i == slots.Count - 1;
            bool highlighted = Enabled && (i == hover || i == _activeIndex) && slot.Bounds.Width > 0;
            if (highlighted)
            {
                Rectangle pill = Rectangle.Inflate(slot.Bounds, -1, -1);
                using GraphicsPath pillPath = GraphicsPathFactory.CreateRoundedRectangle(pill, Math.Max(4f, tokens.SmallCornerRadius));
                using var pillBrush = new SolidBrush(tokens.SurfaceHover);
                graphics.FillPath(pillBrush, pillPath);
            }

            Color textColor = !Enabled
                ? tokens.TextDisabled
                : isLast || highlighted ? tokens.TextPrimary : tokens.TextSecondary;
            TextRenderer.DrawText(
                graphics,
                slot.Text,
                Font,
                slot.Bounds,
                textColor,
                TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis | TextFormatFlags.NoPrefix);

            if (slot.SeparatorBounds.Width > 0)
            {
                TextRenderer.DrawText(
                    graphics,
                    _separator,
                    Font,
                    slot.SeparatorBounds,
                    Enabled ? tokens.TextDisabled : tokens.TextDisabled,
                    TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPrefix);
            }
        }

        if (State.Focused && ShowFocusCues)
        {
            using GraphicsPath focusPath = GraphicsPathFactory.CreateRoundedRectangle(bounds, Math.Max(4f, tokens.SmallCornerRadius));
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
        if (index < 0 || index >= Items.Count) return;
        _activeIndex = index;
        OnItemClicked(new ModernBreadcrumbItemClickedEventArgs(index, Items[index] ?? string.Empty));
        Invalidate();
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
                SetActiveIndex(_activeIndex <= 0 ? 0 : _activeIndex - 1);
                e.Handled = true;
                break;
            case Keys.Right:
                SetActiveIndex(_activeIndex < 0 ? 0 : Math.Min(Items.Count - 1, _activeIndex + 1));
                e.Handled = true;
                break;
            case Keys.Home:
                SetActiveIndex(0);
                e.Handled = true;
                break;
            case Keys.End:
                SetActiveIndex(Items.Count - 1);
                e.Handled = true;
                break;
            case Keys.Enter:
            case Keys.Space:
                if (_activeIndex >= 0 && _activeIndex < Items.Count)
                {
                    OnItemClicked(new ModernBreadcrumbItemClickedEventArgs(_activeIndex, Items[_activeIndex] ?? string.Empty));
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
        List<BreadcrumbSlot> slots = BuildLayout();
        if (index >= 0 && index < slots.Count)
        {
            bounds = slots[index].Bounds;
            return true;
        }
        bounds = Rectangle.Empty;
        return false;
    }

    private void Items_CollectionChanged(object? sender, NotifyCollectionChangedEventArgs e)
    {
        if (_activeIndex >= Items.Count) _activeIndex = -1;
        _hoverIndex = -1;
        Invalidate();
    }

    private void SetActiveIndex(int index)
    {
        if (_activeIndex == index) return;
        _activeIndex = index;
        Invalidate();
    }

    private List<BreadcrumbSlot> BuildLayout()
    {
        var slots = new List<BreadcrumbSlot>();
        int padding = DpiHelper.Scale(this, 8);
        int gap = DpiHelper.Scale(this, 6);
        int separatorWidth = string.IsNullOrEmpty(_separator) ? 0 : TextRenderer.MeasureText(_separator, Font).Width;
        int itemHeight = Math.Max(DpiHelper.Scale(this, 24), Height - DpiHelper.Scale(this, 6));
        int y = Math.Max(0, (Height - itemHeight) / 2);
        int x = padding;
        int maxItemWidth = Math.Max(DpiHelper.Scale(this, 60), DpiHelper.Scale(this, 240));

        for (int i = 0; i < Items.Count; i++)
        {
            string text = Items[i] ?? string.Empty;
            int measured = TextRenderer.MeasureText(text, Font).Width;
            int width = Math.Min(maxItemWidth, measured + DpiHelper.Scale(this, 12));
            Rectangle itemBounds = new Rectangle(x, y, width, itemHeight);
            Rectangle separatorBounds = Rectangle.Empty;
            x += width;
            if (i < Items.Count - 1)
            {
                separatorBounds = new Rectangle(x + gap, y, Math.Max(separatorWidth, DpiHelper.Scale(this, 8)), itemHeight);
                x = separatorBounds.Right + gap;
            }
            slots.Add(new BreadcrumbSlot(text, itemBounds, separatorBounds));
        }
        return slots;
    }

    private int HitTestItem(Point point)
    {
        if (!Enabled) return -1;
        List<BreadcrumbSlot> slots = BuildLayout();
        for (int i = 0; i < slots.Count; i++)
        {
            if (slots[i].Bounds.Contains(point)) return i;
        }
        return -1;
    }

    private Color GetParentBackColor()
    {
        Color color = Parent?.BackColor ?? SystemColors.Control;
        return color.A == 0 ? SystemColors.Control : color;
    }

    private sealed class BreadcrumbSlot
    {
        public BreadcrumbSlot(string text, Rectangle bounds, Rectangle separatorBounds)
        {
            Text = text;
            Bounds = bounds;
            SeparatorBounds = separatorBounds;
        }

        public string Text { get; }

        public Rectangle Bounds { get; }

        public Rectangle SeparatorBounds { get; }
    }
}
