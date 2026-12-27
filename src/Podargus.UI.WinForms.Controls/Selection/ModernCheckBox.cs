using System;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using Podargus.UI.WinForms.Core.Dpi;
using Podargus.UI.WinForms.Core.Interaction;
using Podargus.UI.WinForms.Core.Rendering;
using Podargus.UI.WinForms.Core.Theming;
using GlobalThemeManager = Podargus.UI.WinForms.Theming.ThemeManager;

namespace Podargus.UI.WinForms.Selection;

/// <summary>
/// A token-themed checkbox with custom vector rendering and shared interaction states.
/// </summary>
[DebuggerStepThrough]
[ToolboxItem(true)]
[DefaultEvent("CheckedChanged")]
[DefaultProperty("Checked")]
[Description("A token-themed checkbox with anti-aliased vector rendering.")]
public class ModernCheckBox : System.Windows.Forms.CheckBox, IAmbientThemeControl
{
    private readonly ControlStateTracker _state = new ControlStateTracker();
    private ThemeMode? _themeMode;
    private DesignStyle? _designStyle;
    private bool _themeSubscribed;

    /// <summary>
    /// Initializes a new checkbox.
    /// </summary>
    public ModernCheckBox()
    {
        SetStyle(
            ControlStyles.UserPaint |
            ControlStyles.AllPaintingInWmPaint |
            ControlStyles.OptimizedDoubleBuffer |
            ControlStyles.ResizeRedraw |
            ControlStyles.SupportsTransparentBackColor,
            true);
        DoubleBuffered = true;
        BackColor = Color.Transparent;
        AutoSize = false;
        Size = new Size(160, 24);
        Cursor = Cursors.Hand;
        _state.StateChanged += (_, _) => Invalidate();
    }

    /// <summary>
    /// Local light/dark override. Null follows the ambient or global theme.
    /// </summary>
    [Category("Modern Appearance")]
    [DefaultValue(null)]
    [Description("Local theme mode override. Null follows the ambient/global theme.")]
    public ThemeMode? ThemeMode
    {
        get => _themeMode;
        set
        {
            if (_themeMode == value) return;
            _themeMode = value;
            Invalidate();
        }
    }

    /// <summary>
    /// Local visual design preset. Null follows the ambient preset or DashboardPremium.
    /// </summary>
    [Category("Modern Appearance")]
    [DefaultValue(null)]
    [Description("Local design preset override. Null follows the ambient preset or DashboardPremium.")]
    public DesignStyle? DesignStyle
    {
        get => _designStyle;
        set
        {
            if (_designStyle == value) return;
            _designStyle = value;
            Invalidate();
        }
    }

    /// <summary>
    /// Resolves the effective theme mode after local, ambient, and global precedence.
    /// </summary>
    [Browsable(false)]
    public ThemeMode EffectiveThemeMode
    {
        get => AmbientThemeResolver.ResolveThemeMode(this, _themeMode);
    }

    /// <summary>
    /// Resolves the effective design preset.
    /// </summary>
    [Browsable(false)]
    public DesignStyle EffectiveDesignStyle
    {
        get => AmbientThemeResolver.ResolveDesignStyle(this, _designStyle);
    }

    /// <summary>
    /// Resolves the semantic design tokens for this checkbox.
    /// </summary>
    public DesignTokens ResolveTokens()
    {
        return ThemeTokenResolver.Resolve(EffectiveThemeMode, EffectiveDesignStyle);
    }

    /// <inheritdoc />
    protected override void OnPaint(PaintEventArgs e)
    {
        if (e == null) throw new ArgumentNullException(nameof(e));
        base.OnPaint(e);

        Graphics graphics = e.Graphics;
        graphics.SmoothingMode = SmoothingMode.AntiAlias;
        graphics.PixelOffsetMode = PixelOffsetMode.HighQuality;
        graphics.Clear(GetParentBackColor());

        DesignTokens tokens = ResolveTokens();
        int boxSize = DpiHelper.Scale(this, 18);
        boxSize = Math.Max(12, Math.Min(boxSize, Height - 4));
        Rectangle box = new Rectangle(DpiHelper.Scale(this, 2), Math.Max(1, (Height - boxSize) / 2), boxSize, boxSize);
        bool indeterminate = CheckState == CheckState.Indeterminate;
        bool active = Checked || indeterminate;

        Color background = active
            ? (Enabled ? (_state.Pressed ? tokens.PrimaryPressed : _state.Hovered ? tokens.PrimaryHover : tokens.Primary) : tokens.PrimaryDisabled)
            : (Enabled ? (_state.Pressed ? tokens.SurfacePressed : _state.Hovered ? tokens.SurfaceHover : tokens.Surface) : tokens.SurfaceDisabled);
        Color border = active
            ? background
            : (Enabled ? (_state.Hovered ? tokens.BorderHover : tokens.Border) : tokens.BorderDisabled);

        using (GraphicsPath path = GraphicsPathFactory.CreateRoundedRectangle(box, DpiHelper.Scale(this, 4)))
        using (var backgroundBrush = new SolidBrush(background))
        using (var borderPen = new Pen(border, Math.Max(1f, DpiHelper.Scale(this, 1.4f))))
        {
            graphics.FillPath(backgroundBrush, path);
            graphics.DrawPath(borderPen, path);
        }

        if (_state.Focused && ShowFocusCues)
        {
            Rectangle focus = Rectangle.Inflate(box, DpiHelper.Scale(this, 2), DpiHelper.Scale(this, 2));
            using GraphicsPath focusPath = GraphicsPathFactory.CreateRoundedRectangle(focus, DpiHelper.Scale(this, 6));
            using var focusPen = new Pen(tokens.FocusRing, Math.Max(1f, DpiHelper.Scale(this, 1.5f)));
            graphics.DrawPath(focusPen, focusPath);
        }

        if (active)
        {
            Color glyphColor = Enabled ? tokens.OnPrimary : tokens.TextDisabled;
            using var glyphPen = new Pen(glyphColor, Math.Max(2f, DpiHelper.Scale(this, 2.1f)))
            {
                StartCap = LineCap.Round,
                EndCap = LineCap.Round,
                LineJoin = LineJoin.Round
            };

            if (indeterminate)
            {
                float y = box.Top + box.Height * 0.5f;
                float inset = box.Width * 0.24f;
                graphics.DrawLine(glyphPen, box.Left + inset, y, box.Right - inset, y);
            }
            else
            {
                PointF[] check =
                {
                    new PointF(box.Left + box.Width * 0.23f, box.Top + box.Height * 0.52f),
                    new PointF(box.Left + box.Width * 0.43f, box.Top + box.Height * 0.72f),
                    new PointF(box.Left + box.Width * 0.78f, box.Top + box.Height * 0.29f)
                };
                graphics.DrawLines(glyphPen, check);
            }
        }

        if (!string.IsNullOrEmpty(Text))
        {
            int textLeft = box.Right + DpiHelper.Scale(this, 8);
            Rectangle textBounds = new Rectangle(textLeft, 0, Math.Max(0, Width - textLeft - 2), Height);
            Color textColor = Enabled ? tokens.TextPrimary : tokens.TextDisabled;
            TextRenderer.DrawText(
                graphics,
                Text,
                Font,
                textBounds,
                textColor,
                TextFormatFlags.VerticalCenter | TextFormatFlags.Left | TextFormatFlags.EndEllipsis | TextFormatFlags.NoPrefix);
        }
    }

    /// <inheritdoc />
    protected override void OnHandleCreated(EventArgs e)
    {
        base.OnHandleCreated(e);
        SubscribeThemeEvents();
        _state.SetEnabled(Enabled);
    }

    /// <inheritdoc />
    protected override void OnHandleDestroyed(EventArgs e)
    {
        UnsubscribeThemeEvents();
        base.OnHandleDestroyed(e);
    }

    /// <inheritdoc />
    protected override void OnEnabledChanged(EventArgs e)
    {
        base.OnEnabledChanged(e);
        _state.SetEnabled(Enabled);
        if (!Enabled) _state.ResetTransient();
    }

    /// <inheritdoc />
    protected override void OnMouseEnter(EventArgs e)
    {
        base.OnMouseEnter(e);
        if (Enabled) _state.SetHovered(true);
    }

    /// <inheritdoc />
    protected override void OnMouseLeave(EventArgs e)
    {
        base.OnMouseLeave(e);
        _state.ResetTransient();
    }

    /// <inheritdoc />
    protected override void OnMouseDown(MouseEventArgs e)
    {
        base.OnMouseDown(e);
        if (Enabled && e.Button == MouseButtons.Left) _state.SetPressed(true);
    }

    /// <inheritdoc />
    protected override void OnMouseUp(MouseEventArgs e)
    {
        base.OnMouseUp(e);
        _state.SetPressed(false);
    }

    /// <inheritdoc />
    protected override void OnMouseCaptureChanged(EventArgs e)
    {
        base.OnMouseCaptureChanged(e);
        if (!Capture) _state.SetPressed(false);
    }

    /// <inheritdoc />
    protected override void OnGotFocus(EventArgs e)
    {
        base.OnGotFocus(e);
        _state.SetFocused(true);
    }

    /// <inheritdoc />
    protected override void OnLostFocus(EventArgs e)
    {
        base.OnLostFocus(e);
        _state.SetFocused(false);
        _state.SetPressed(false);
    }

    /// <inheritdoc />
    protected override void Dispose(bool disposing)
    {
        if (disposing) UnsubscribeThemeEvents();
        base.Dispose(disposing);
    }

    private Color GetParentBackColor()
    {
        Color color = Parent?.BackColor ?? SystemColors.Control;
        return color.A == 0 ? SystemColors.Control : color;
    }

    private void SubscribeThemeEvents()
    {
        if (_themeSubscribed) return;
        GlobalThemeManager.Instance.PropertyChanged += OnGlobalThemePropertyChanged;
        _themeSubscribed = true;
    }

    private void UnsubscribeThemeEvents()
    {
        if (!_themeSubscribed) return;
        GlobalThemeManager.Instance.PropertyChanged -= OnGlobalThemePropertyChanged;
        _themeSubscribed = false;
    }

    private void OnGlobalThemePropertyChanged(object? sender, PropertyChangedEventArgs e)
    {
        if (e.PropertyName == nameof(GlobalThemeManager.CurrentMode)
            || e.PropertyName == nameof(GlobalThemeManager.CurrentPalette))
        {
            Invalidate();
        }
    }
}
