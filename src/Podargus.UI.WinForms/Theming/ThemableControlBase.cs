using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace Podargus.UI.WinForms.Theming;

/// <summary>
/// Base class for themable controls providing automatic theme registration
/// and a standardized ApplyTheme implementation pattern.
/// </summary>
public abstract class ThemableControlBase : Control, IThemableControl
{
    private bool _autoRegister = true;
    private bool _registered = false;

    protected ThemableControlBase()
    {
        SetStyle(ControlStyles.UserPaint |
                 ControlStyles.AllPaintingInWmPaint |
                 ControlStyles.OptimizedDoubleBuffer |
                 ControlStyles.ResizeRedraw |
                 ControlStyles.SupportsTransparentBackColor, true);
        DoubleBuffered = true;

        HandleCreated += OnHandleCreated;
        HandleDestroyed += OnHandleDestroyed;
    }

    /// <summary>
    /// Whether to automatically register with ThemeManager on handle creation.
    /// </summary>
    [Category("Modern Theme")]
    [DefaultValue(true)]
    [Description("Automatically register with ThemeManager for theme updates.")]
    public bool AutoRegister
    {
        get => _autoRegister;
        set => _autoRegister = value;
    }

    /// <summary>
    /// Applies the current theme palette to this control.
    /// Override in derived classes to consume theme colors.
    /// </summary>
    public virtual void ApplyTheme(ThemePalette palette)
    {
        // Default: update BackColor/ForeColor from palette if not explicitly set
        if (!BackColorSetByUser)
        {
            BackColor = palette.TryGetValue(ThemeColorKeys.Surface, out var bg) ? bg : BackColor;
        }
        if (!ForeColorSetByUser)
        {
            ForeColor = palette.TryGetValue(ThemeColorKeys.TextPrimary, out var fg) ? fg : ForeColor;
        }

        Invalidate();
    }

    /// <summary>
    /// Gets a color from the current theme palette, with fallback.
    /// </summary>
    protected Color GetThemeColor(string key, Color fallback = default)
    {
        if (ThemeManager.Instance.CurrentPalette.TryGetValue(key, out var color))
            return color;
        return fallback;
    }

    /// <summary>
    /// Gets a color with alpha applied.
    /// </summary>
    protected Color GetThemeColor(string key, byte alpha, Color fallback = default)
    {
        if (ThemeManager.Instance.CurrentPalette.TryGetValue(key, out var color))
            return Color.FromArgb(alpha, color);
        return fallback;
    }

    private void OnHandleCreated(object? sender, EventArgs e)
    {
        if (_autoRegister && !_registered)
        {
            ThemeManager.Instance.Register(this);
            _registered = true;
            ApplyTheme(ThemeManager.Instance.CurrentPalette);
        }
    }

    private void OnHandleDestroyed(object? sender, EventArgs e)
    {
        if (_registered)
        {
            ThemeManager.Instance.Unregister(this);
            _registered = false;
        }
    }

    protected override void Dispose(bool disposing)
    {
        if (disposing && _registered)
        {
            ThemeManager.Instance.Unregister(this);
            _registered = false;
        }
        base.Dispose(disposing);
    }

    // Track if user explicitly set BackColor/ForeColor (vs theme default)
    private bool _backColorSet = false;
    private bool _foreColorSet = false;

    [Browsable(false)]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    protected bool BackColorSetByUser => _backColorSet;

    [Browsable(false)]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    protected bool ForeColorSetByUser => _foreColorSet;

    public override Color BackColor
    {
        get => base.BackColor;
        set
        {
            _backColorSet = true;
            base.BackColor = value;
        }
    }

    public override Color ForeColor
    {
        get => base.ForeColor;
        set
        {
            _foreColorSet = true;
            base.ForeColor = value;
        }
    }

    /// <summary>
    /// Resets BackColor to theme default.
    /// </summary>
    public void ResetThemeBackColor()
    {
        _backColorSet = false;
        ApplyTheme(ThemeManager.Instance.CurrentPalette);
    }

    /// <summary>
    /// Resets ForeColor to theme default.
    /// </summary>
    public void ResetThemeForeColor()
    {
        _foreColorSet = false;
        ApplyTheme(ThemeManager.Instance.CurrentPalette);
    }
}
