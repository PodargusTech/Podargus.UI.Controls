using System;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using Podargus.UI.WinForms.Core.Dpi;
using Podargus.UI.WinForms.Core.Rendering;
using Podargus.UI.WinForms.Core.Theming;
using CoreDesignStyle = Podargus.UI.WinForms.Core.Theming.DesignStyle;
using CoreThemeMode = Podargus.UI.WinForms.Core.Theming.ThemeMode;
using GlobalThemeManager = Podargus.UI.WinForms.Theming.ThemeManager;

namespace Podargus.UI.WinForms.Overlays;

/// <summary>
/// A token-themed tooltip component that displays text in a lightweight popup.
/// </summary>
[DebuggerStepThrough]
[ToolboxItem(true)]
[DefaultProperty("Text")]
[Description("A token-themed tooltip popup.")]
public sealed class ModernToolTip : Component
{
    private string _text = string.Empty;
    private ToolStripDropDown? _dropDown;
    private ToolStripControlHost? _host;
    private ToolTipSurface? _surface;

    /// <summary>
    /// Initializes a new tooltip component.
    /// </summary>
    public ModernToolTip()
    {
        _surface = new ToolTipSurface();
    }

    /// <summary>
    /// Gets or sets the tooltip text.
    /// </summary>
    [Category("Modern ToolTip")]
    [DefaultValue("")]
    public string Text
    {
        get => _text;
        set => _text = value ?? string.Empty;
    }

    /// <summary>
    /// Gets or sets the local theme override.
    /// </summary>
    [Category("Modern ToolTip")]
    [DefaultValue(null)]
    public CoreThemeMode? ThemeMode { get; set; }

    /// <summary>
    /// Gets or sets the local design preset override.
    /// </summary>
    [Category("Modern ToolTip")]
    [DefaultValue(null)]
    public CoreDesignStyle? DesignStyle { get; set; }

    /// <summary>
    /// Gets whether the tooltip is currently visible.
    /// </summary>
    [Browsable(false)]
    public bool IsVisible => _dropDown != null && _dropDown.Visible;

    /// <summary>
    /// Shows the tooltip for the supplied owner control.
    /// </summary>
    public void Show(Control owner, string text)
    {
        if (owner == null) throw new ArgumentNullException(nameof(owner));
        Show(owner, text, new Point(0, owner.Height + 4));
    }

    /// <summary>
    /// Shows the tooltip for the supplied owner control at a location relative to the owner.
    /// </summary>
    public void Show(Control owner, string text, Point location)
    {
        if (owner == null) throw new ArgumentNullException(nameof(owner));
        _text = text ?? string.Empty;
        EnsurePopup();
        if (_surface == null || _host == null || _dropDown == null) return;

        CoreThemeMode mode = ThemeMode ?? (GlobalThemeManager.Instance.CurrentMode == Podargus.UI.WinForms.Theming.ThemeMode.Dark
            ? CoreThemeMode.Dark
            : CoreThemeMode.Light);
        CoreDesignStyle style = DesignStyle ?? CoreDesignStyle.DashboardPremium;
        _surface.ThemeMode = mode;
        _surface.DesignStyle = style;
        _surface.ToolTipText = _text;

        int maxWidth = DpiHelper.Scale(_surface, 300);
        Size measured = TextRenderer.MeasureText(
            _text,
            _surface.Font,
            new Size(maxWidth, int.MaxValue),
            TextFormatFlags.WordBreak | TextFormatFlags.NoPrefix);
        int width = Math.Max(DpiHelper.Scale(_surface, 72), Math.Min(maxWidth, measured.Width)) + DpiHelper.Scale(_surface, 20);
        int height = Math.Max(DpiHelper.Scale(_surface, 24), measured.Height + DpiHelper.Scale(_surface, 12));
        _surface.Size = new Size(width, height);
        _host.Size = _surface.Size;

        if (_dropDown.Visible)
        {
            _dropDown.Close();
        }
        _dropDown.Show(owner, location);
    }

    /// <summary>
    /// Hides the tooltip if visible.
    /// </summary>
    public void Hide()
    {
        if (_dropDown != null && _dropDown.Visible)
        {
            _dropDown.Close();
        }
    }

    /// <inheritdoc />
    protected override void Dispose(bool disposing)
    {
        if (disposing)
        {
            ToolStripDropDown? dropDown = _dropDown;
            _dropDown = null;
            _host = null;
            _surface = null;
            if (dropDown != null)
            {
                dropDown.Dispose();
            }
        }
        base.Dispose(disposing);
    }

    private void EnsurePopup()
    {
        if (_dropDown != null) return;
        _surface ??= new ToolTipSurface();
        _host = new ToolStripControlHost(_surface)
        {
            AutoSize = false,
            Margin = Padding.Empty,
            Padding = Padding.Empty,
            Size = _surface.Size
        };
        _dropDown = new ToolStripDropDown
        {
            AutoSize = true,
            Padding = Padding.Empty,
            Margin = Padding.Empty,
            DropShadowEnabled = true
        };
        _dropDown.Items.Add(_host);
    }

    private sealed class ToolTipSurface : TokenControl
    {
        private string _toolTipText = string.Empty;

        public ToolTipSurface()
        {
            Size = new Size(120, 28);
            TabStop = false;
        }

        public string ToolTipText
        {
            get => _toolTipText;
            set => _toolTipText = value ?? string.Empty;
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            if (e == null) throw new ArgumentNullException(nameof(e));
            base.OnPaint(e);

            Graphics graphics = e.Graphics;
            PrepareGraphics(graphics);
            graphics.Clear(SystemColors.Control);

            DesignTokens tokens = ResolveTokens();
            Rectangle bounds = new Rectangle(1, 1, Math.Max(0, Width - 3), Math.Max(0, Height - 3));
            if (bounds.Width <= 0 || bounds.Height <= 0) return;

            using GraphicsPath path = GraphicsPathFactory.CreateRoundedRectangle(bounds, tokens.SmallCornerRadius);
            using var fill = new SolidBrush(tokens.SurfaceElevated);
            using var border = new Pen(tokens.Border, 1f);
            graphics.FillPath(fill, path);
            graphics.DrawPath(border, path);

            Rectangle textBounds = new Rectangle(
                bounds.Left + DpiHelper.Scale(this, 10),
                bounds.Top + DpiHelper.Scale(this, 6),
                Math.Max(0, bounds.Width - DpiHelper.Scale(this, 20)),
                Math.Max(0, bounds.Height - DpiHelper.Scale(this, 12)));
            if (textBounds.Width <= 0 || textBounds.Height <= 0) return;
            TextRenderer.DrawText(
                graphics,
                _toolTipText,
                Font,
                textBounds,
                tokens.TextPrimary,
                TextFormatFlags.Left | TextFormatFlags.Top | TextFormatFlags.WordBreak | TextFormatFlags.EndEllipsis | TextFormatFlags.NoPrefix);
        }
    }
}
