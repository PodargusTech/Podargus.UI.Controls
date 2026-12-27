using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using Podargus.UI.WinForms.Core.Interaction;
using Podargus.UI.WinForms.Core.Rendering;
using GlobalThemeManager = Podargus.UI.WinForms.Theming.ThemeManager;

namespace Podargus.UI.WinForms.Core.Theming;

/// <summary>
/// Base class for custom-painted controls that consume Core design tokens and
/// follow the ambient or global Podargus theme unless a local override is set.
/// </summary>
public abstract class TokenControl : Control, IAmbientThemeControl
{
    private readonly ControlStateTracker _state = new ControlStateTracker();
    private ThemeMode? _themeMode;
    private DesignStyle? _designStyle;
    private bool _themeSubscribed;

    protected TokenControl()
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
        _state.StateChanged += (_, _) => Invalidate();
    }

    /// <summary>
    /// Local light/dark override. A null value follows the nearest themed parent,
    /// then <see cref="GlobalThemeManager.Instance"/>, and finally the light theme.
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
    /// Local visual design preset. A null value follows the nearest themed parent,
    /// then defaults to <see cref="Core.Theming.DesignStyle.DashboardPremium"/>.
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
    /// Effective theme mode after applying local, ambient, and global precedence.
    /// </summary>
    [Browsable(false)]
    public ThemeMode EffectiveThemeMode
    {
        get => AmbientThemeResolver.ResolveThemeMode(this, _themeMode);
    }

    /// <summary>
    /// Effective design preset after applying local, ambient, and default precedence.
    /// </summary>
    [Browsable(false)]
    public DesignStyle EffectiveDesignStyle
    {
        get => AmbientThemeResolver.ResolveDesignStyle(this, _designStyle);
    }

    /// <summary>
    /// Shared interaction state for this control.
    /// </summary>
    protected ControlStateTracker State => _state;

    /// <summary>
    /// Resolves the current semantic tokens for this control.
    /// </summary>
    public DesignTokens ResolveTokens()
    {
        return ThemeTokenResolver.Resolve(EffectiveThemeMode, EffectiveDesignStyle);
    }

    /// <summary>
    /// Invalidates the control after a theme or design preset change.
    /// </summary>
    protected virtual void OnThemeChanged()
    {
        Invalidate();
    }

    /// <summary>
    /// Applies shared anti-aliased GDI+ quality settings.
    /// </summary>
    protected static void PrepareGraphics(Graphics graphics)
    {
        if (graphics == null) throw new ArgumentNullException(nameof(graphics));
        GraphicsQuality.Prepare(graphics);
    }

    protected override void OnHandleCreated(EventArgs e)
    {
        base.OnHandleCreated(e);
        SubscribeThemeEvents();
        _state.SetEnabled(Enabled);
    }

    protected override void OnHandleDestroyed(EventArgs e)
    {
        UnsubscribeThemeEvents();
        base.OnHandleDestroyed(e);
    }

    protected override void OnParentChanged(EventArgs e)
    {
        base.OnParentChanged(e);
        Invalidate();
    }

    protected override void OnEnabledChanged(EventArgs e)
    {
        base.OnEnabledChanged(e);
        _state.SetEnabled(Enabled);
        if (!Enabled) _state.ResetTransient();
    }

    protected override void OnMouseEnter(EventArgs e)
    {
        base.OnMouseEnter(e);
        if (Enabled) _state.SetHovered(true);
    }

    protected override void OnMouseLeave(EventArgs e)
    {
        base.OnMouseLeave(e);
        _state.ResetTransient();
    }

    protected override void OnMouseDown(MouseEventArgs e)
    {
        base.OnMouseDown(e);
        if (Enabled && e.Button == MouseButtons.Left) _state.SetPressed(true);
    }

    protected override void OnMouseUp(MouseEventArgs e)
    {
        base.OnMouseUp(e);
        _state.SetPressed(false);
    }

    protected override void OnMouseCaptureChanged(EventArgs e)
    {
        base.OnMouseCaptureChanged(e);
        if (!Capture) _state.SetPressed(false);
    }

    protected override void OnGotFocus(EventArgs e)
    {
        base.OnGotFocus(e);
        _state.SetFocused(true);
    }

    protected override void OnLostFocus(EventArgs e)
    {
        base.OnLostFocus(e);
        _state.SetFocused(false);
        _state.SetPressed(false);
    }

    protected override void Dispose(bool disposing)
    {
        if (disposing)
        {
            UnsubscribeThemeEvents();
        }
        base.Dispose(disposing);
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
