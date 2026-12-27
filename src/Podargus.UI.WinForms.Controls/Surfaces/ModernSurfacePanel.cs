using System;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using Podargus.UI.WinForms.Core.Rendering;
using Podargus.UI.WinForms.Core.Theming;
using GlobalThemeManager = Podargus.UI.WinForms.Theming.ThemeManager;

namespace Podargus.UI.WinForms.Surfaces;

/// <summary>
/// A themed container surface with configurable corner radius, border, and elevation.
/// Child controls can be hosted inside the surface.
/// </summary>
[DebuggerStepThrough]
[ToolboxItem(true)]
[Description("A themed surface container with rounded corners and elevation.")]
public class ModernSurfacePanel : Panel, IAmbientThemeControl
{
    private ThemeMode? _themeMode;
    private DesignStyle? _designStyle;
    private SurfaceElevation _elevation = SurfaceElevation.Flat;
    private int _cornerRadius = 10;
    private bool _showBorder = true;
    private bool _themeSubscribed;

    /// <summary>
    /// Initializes a new surface panel.
    /// </summary>
    public ModernSurfacePanel()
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
        TabStop = false;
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
            OnThemeChanged();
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
            OnThemeChanged();
        }
    }

    /// <summary>
    /// Gets or sets the elevation treatment of the surface.
    /// </summary>
    [Category("Modern Appearance")]
    [DefaultValue(SurfaceElevation.Flat)]
    [Description("Elevation treatment: Flat, Raised, or Sunken.")]
    public SurfaceElevation Elevation
    {
        get => _elevation;
        set
        {
            if (_elevation == value) return;
            _elevation = value;
            Invalidate();
        }
    }

    /// <summary>
    /// Gets or sets the corner radius in logical pixels.
    /// </summary>
    [Category("Modern Appearance")]
    [DefaultValue(10)]
    [Description("Corner radius in logical pixels.")]
    public int CornerRadius
    {
        get => _cornerRadius;
        set
        {
            int clamped = Math.Max(0, value);
            if (_cornerRadius == clamped) return;
            _cornerRadius = clamped;
            Invalidate();
        }
    }

    /// <summary>
    /// Gets or sets whether the surface border is drawn.
    /// </summary>
    [Category("Modern Appearance")]
    [DefaultValue(true)]
    [Description("Whether to draw the surface border.")]
    public bool ShowBorder
    {
        get => _showBorder;
        set
        {
            if (_showBorder == value) return;
            _showBorder = value;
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
    /// Resolves the semantic design tokens for this surface.
    /// </summary>
    public DesignTokens ResolveTokens()
    {
        return ThemeTokenResolver.Resolve(EffectiveThemeMode, EffectiveDesignStyle);
    }

    /// <inheritdoc />
    protected override void OnPaintBackground(PaintEventArgs e)
    {
        if (e == null) throw new ArgumentNullException(nameof(e));
        e.Graphics.Clear(GetParentBackColor());
    }

    /// <inheritdoc />
    protected override void OnPaint(PaintEventArgs e)
    {
        if (e == null) throw new ArgumentNullException(nameof(e));
        PaintSurface(e.Graphics);
        base.OnPaint(e);
    }

    /// <summary>
    /// Paints the surface background and optional elevation shadow.
    /// </summary>
    protected virtual void PaintSurface(Graphics graphics)
    {
        if (graphics == null) throw new ArgumentNullException(nameof(graphics));
        graphics.SmoothingMode = SmoothingMode.AntiAlias;
        graphics.PixelOffsetMode = PixelOffsetMode.HighQuality;

        DesignTokens tokens = ResolveTokens();
        RectangleF bounds = new RectangleF(2f, 2f, Math.Max(0f, Width - 4f), Math.Max(0f, Height - 5f));
        if (bounds.Width <= 0f || bounds.Height <= 0f) return;

        if (_elevation == SurfaceElevation.Raised)
        {
            RectangleF shadow = new RectangleF(bounds.X, bounds.Y + 2f, bounds.Width, bounds.Height);
            using GraphicsPath shadowPath = GraphicsPathFactory.CreateRoundedRectangle(shadow, _cornerRadius);
            using var shadowBrush = new SolidBrush(tokens.Shadow);
            graphics.FillPath(shadowBrush, shadowPath);
        }

        Color fill = _elevation switch
        {
            SurfaceElevation.Raised => tokens.SurfaceElevated,
            SurfaceElevation.Sunken => tokens.BackgroundSecondary,
            _ => tokens.Surface
        };

        using (GraphicsPath path = GraphicsPathFactory.CreateRoundedRectangle(bounds, _cornerRadius))
        using (var fillBrush = new SolidBrush(fill))
        {
            graphics.FillPath(fillBrush, path);
            if (_showBorder)
            {
                using var borderPen = new Pen(tokens.Border, 1f);
                graphics.DrawPath(borderPen, path);
            }
        }
    }

    /// <summary>
    /// Invalidates the surface after a theme change.
    /// </summary>
    protected virtual void OnThemeChanged()
    {
        Invalidate();
    }

    /// <inheritdoc />
    protected override void OnHandleCreated(EventArgs e)
    {
        base.OnHandleCreated(e);
        SubscribeThemeEvents();
    }

    /// <inheritdoc />
    protected override void OnHandleDestroyed(EventArgs e)
    {
        UnsubscribeThemeEvents();
        base.OnHandleDestroyed(e);
    }

    /// <inheritdoc />
    protected override void OnParentChanged(EventArgs e)
    {
        base.OnParentChanged(e);
        Invalidate();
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
            OnThemeChanged();
        }
    }
}
