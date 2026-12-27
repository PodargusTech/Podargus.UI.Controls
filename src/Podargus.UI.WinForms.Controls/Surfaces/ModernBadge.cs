using System;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using Podargus.UI.WinForms.Core.Dpi;
using Podargus.UI.WinForms.Core.Rendering;
using Podargus.UI.WinForms.Core.Theming;

namespace Podargus.UI.WinForms.Surfaces;

/// <summary>
/// A compact semantic status badge or chip.
/// </summary>
[DebuggerStepThrough]
[ToolboxItem(true)]
[DefaultProperty("Text")]
[Description("A compact token-themed status badge or chip.")]
public class ModernBadge : TokenControl
{
    private BadgeVariant _variant = BadgeVariant.Neutral;
    private int _cornerRadius = -1;

    /// <summary>
    /// Initializes a new badge.
    /// </summary>
    public ModernBadge()
    {
        TabStop = false;
        AccessibleRole = AccessibleRole.StaticText;
        Size = new Size(72, 24);
    }

    /// <summary>
    /// Gets or sets the semantic color variant.
    /// </summary>
    [Category("Modern Badge")]
    [DefaultValue(BadgeVariant.Neutral)]
    [Description("Semantic badge variant: Neutral, Primary, Success, Warning, Error, or Info.")]
    public BadgeVariant Variant
    {
        get => _variant;
        set
        {
            if (_variant == value) return;
            _variant = value;
            Invalidate();
        }
    }

    /// <summary>
    /// Gets or sets the corner radius in logical pixels. A negative value uses a pill shape.
    /// </summary>
    [Category("Modern Badge")]
    [DefaultValue(-1)]
    [Description("Corner radius in logical pixels; a negative value renders a pill.")]
    public int CornerRadius
    {
        get => _cornerRadius;
        set
        {
            if (_cornerRadius == value) return;
            _cornerRadius = value;
            Invalidate();
        }
    }

    /// <inheritdoc />
    public override Size GetPreferredSize(Size proposedSize)
    {
        Size measured = TextRenderer.MeasureText(string.IsNullOrEmpty(Text) ? " " : Text, Font);
        int horizontalPadding = DpiHelper.Scale(this, 12) * 2;
        int height = Math.Max(DpiHelper.Scale(this, 24), measured.Height + DpiHelper.Scale(this, 6));
        return new Size(measured.Width + horizontalPadding, height);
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
        Rectangle bounds = new Rectangle(1, 1, Math.Max(0, Width - 2), Math.Max(0, Height - 2));
        if (bounds.Width <= 0 || bounds.Height <= 0) return;

        int radius = _cornerRadius < 0 ? bounds.Height / 2 : DpiHelper.Scale(this, _cornerRadius);
        Color background = ResolveBackground(tokens);
        if (Enabled && State.Hovered) background = ColorUtilities.Blend(background, tokens.TextPrimary, 0.08f);
        if (Enabled && State.Pressed) background = ColorUtilities.Blend(background, tokens.TextPrimary, 0.16f);

        Color foreground = ResolveForeground(tokens, background);
        using var path = GraphicsPathFactory.CreateRoundedRectangle(bounds, radius);
        using var backgroundBrush = new SolidBrush(background);
        graphics.FillPath(backgroundBrush, path);

        if (State.Focused && ShowFocusCues)
        {
            using var focusPen = new Pen(tokens.FocusRing, Math.Max(1f, DpiHelper.Scale(this, 1.5f)));
            graphics.DrawPath(focusPen, path);
        }

        if (!string.IsNullOrEmpty(Text))
        {
            Rectangle textBounds = Rectangle.Inflate(bounds, -DpiHelper.Scale(this, 4), 0);
            TextRenderer.DrawText(
                graphics,
                Text,
                Font,
                textBounds,
                foreground,
                TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis | TextFormatFlags.NoPrefix);
        }
    }

    private Color ResolveBackground(DesignTokens tokens)
    {
        if (!Enabled) return tokens.SurfaceDisabled;
        return _variant switch
        {
            BadgeVariant.Primary => tokens.Primary,
            BadgeVariant.Success => tokens.Success,
            BadgeVariant.Warning => tokens.Warning,
            BadgeVariant.Error => tokens.Error,
            BadgeVariant.Info => tokens.Info,
            _ => tokens.BackgroundTertiary
        };
    }

    private Color ResolveForeground(DesignTokens tokens, Color background)
    {
        if (!Enabled) return tokens.TextDisabled;
        return _variant switch
        {
            BadgeVariant.Neutral => tokens.TextPrimary,
            BadgeVariant.Primary => tokens.OnPrimary,
            _ => ColorUtilities.GetContrastText(background)
        };
    }

    private Color GetParentBackColor()
    {
        Color color = Parent?.BackColor ?? SystemColors.Control;
        return color.A == 0 ? SystemColors.Control : color;
    }
}
