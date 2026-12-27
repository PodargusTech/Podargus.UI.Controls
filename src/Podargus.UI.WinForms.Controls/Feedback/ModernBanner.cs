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

namespace Podargus.UI.WinForms.Feedback;

/// <summary>
/// A token-themed inline banner for informational, success, warning, and error messages.
/// </summary>
[DebuggerStepThrough]
[ToolboxItem(true)]
[DefaultEvent("Dismissed")]
[DefaultProperty("Message")]
[Description("A token-themed inline banner with variant accent, title, message, and optional close button.")]
public class ModernBanner : TokenControl
{
    private string _title = string.Empty;
    private string _message = string.Empty;
    private BannerVariant _variant = BannerVariant.Info;
    private bool _showCloseButton = true;
    private bool _showIcon = true;
    private bool _hotClose;

    /// <summary>
    /// Initializes a new banner.
    /// </summary>
    public ModernBanner()
    {
        TabStop = true;
        AccessibleRole = AccessibleRole.StaticText;
        Size = new Size(440, 72);
    }

    /// <summary>
    /// Raised when the close button is clicked.
    /// </summary>
    public event EventHandler? Dismissed;

    /// <summary>
    /// Gets or sets the optional bold title.
    /// </summary>
    [Category("Modern Banner")]
    [DefaultValue("")]
    public string Title
    {
        get => _title;
        set
        {
            string next = value ?? string.Empty;
            if (string.Equals(_title, next, StringComparison.Ordinal)) return;
            _title = next;
            Invalidate();
        }
    }

    /// <summary>
    /// Gets or sets the banner message body.
    /// </summary>
    [Category("Modern Banner")]
    [DefaultValue("")]
    public string Message
    {
        get => _message;
        set
        {
            string next = value ?? string.Empty;
            if (string.Equals(_message, next, StringComparison.Ordinal)) return;
            _message = next;
            Invalidate();
        }
    }

    /// <summary>
    /// Gets or sets the semantic color variant.
    /// </summary>
    [Category("Modern Banner")]
    [DefaultValue(BannerVariant.Info)]
    public BannerVariant Variant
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
    /// Gets or sets whether the close button is displayed.
    /// </summary>
    [Category("Modern Banner")]
    [DefaultValue(true)]
    public bool ShowCloseButton
    {
        get => _showCloseButton;
        set
        {
            if (_showCloseButton == value) return;
            _showCloseButton = value;
            if (!value) _hotClose = false;
            Invalidate();
        }
    }

    /// <summary>
    /// Gets or sets whether the semantic icon is displayed.
    /// </summary>
    [Category("Modern Banner")]
    [DefaultValue(true)]
    public bool ShowIcon
    {
        get => _showIcon;
        set
        {
            if (_showIcon == value) return;
            _showIcon = value;
            Invalidate();
        }
    }

    /// <summary>
    /// Raises the <see cref="Dismissed"/> event.
    /// </summary>
    protected virtual void OnDismissed(EventArgs e)
    {
        Dismissed?.Invoke(this, e);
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

        Color accent = ResolveAccent(tokens);
        Color background = Enabled
            ? ColorUtilities.Blend(tokens.Surface, accent, 0.12f)
            : tokens.SurfaceDisabled;
        Color border = Enabled ? ColorUtilities.Blend(tokens.Border, accent, 0.35f) : tokens.BorderDisabled;

        using (GraphicsPath path = GraphicsPathFactory.CreateRoundedRectangle(bounds, tokens.SmallCornerRadius))
        using (var fill = new SolidBrush(background))
        using (var borderPen = new Pen(border, 1f))
        {
            graphics.FillPath(fill, path);
            graphics.DrawPath(borderPen, path);
        }

        int accentWidth = Math.Max(3, DpiHelper.Scale(this, 4));
        Rectangle accentBar = new Rectangle(bounds.Left + 1, bounds.Top + 8, accentWidth, Math.Max(0, bounds.Height - 16));
        if (accentBar.Height > 0)
        {
            using GraphicsPath accentPath = GraphicsPathFactory.CreateRoundedRectangle(accentBar, accentWidth / 2f);
            using var accentBrush = new SolidBrush(Enabled ? accent : tokens.BorderDisabled);
            graphics.FillPath(accentBrush, accentPath);
        }

        int contentLeft = bounds.Left + DpiHelper.Scale(this, 16);
        int rightReserve = _showCloseButton ? DpiHelper.Scale(this, 40) : DpiHelper.Scale(this, 14);
        if (_showIcon)
        {
            int iconSize = DpiHelper.Scale(this, 20);
            Rectangle iconBounds = new Rectangle(contentLeft, bounds.Top + DpiHelper.Scale(this, 14), iconSize, iconSize);
            DrawIcon(graphics, tokens, accent, iconBounds);
            contentLeft = iconBounds.Right + DpiHelper.Scale(this, 10);
        }

        int textWidth = Math.Max(0, bounds.Right - rightReserve - contentLeft);
        int titleHeight = 0;
        if (!string.IsNullOrEmpty(_title))
        {
            using var titleFont = new Font(Font, FontStyle.Bold);
            titleHeight = titleFont.Height + DpiHelper.Scale(this, 4);
            Rectangle titleBounds = new Rectangle(contentLeft, bounds.Top + DpiHelper.Scale(this, 10), textWidth, titleHeight);
            TextRenderer.DrawText(
                graphics,
                _title,
                titleFont,
                titleBounds,
                Enabled ? tokens.TextPrimary : tokens.TextDisabled,
                TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis | TextFormatFlags.NoPrefix);
        }

        int messageTop = bounds.Top + DpiHelper.Scale(this, 10) + (titleHeight > 0 ? titleHeight : 0);
        Rectangle messageBounds = new Rectangle(
            contentLeft,
            messageTop,
            textWidth,
            Math.Max(0, bounds.Bottom - DpiHelper.Scale(this, 10) - messageTop));
        if (messageBounds.Width > 0 && messageBounds.Height > 0 && !string.IsNullOrEmpty(_message))
        {
            TextRenderer.DrawText(
                graphics,
                _message,
                Font,
                messageBounds,
                Enabled ? tokens.TextSecondary : tokens.TextDisabled,
                TextFormatFlags.Left | TextFormatFlags.Top | TextFormatFlags.WordBreak | TextFormatFlags.EndEllipsis | TextFormatFlags.NoPrefix);
        }

        if (_showCloseButton)
        {
            Rectangle closeBounds = GetCloseButtonBounds();
            if (_hotClose && Enabled)
            {
                using GraphicsPath closePath = GraphicsPathFactory.CreateRoundedRectangle(closeBounds, DpiHelper.Scale(this, 4));
                using var closeBrush = new SolidBrush(tokens.SurfaceHover);
                graphics.FillPath(closeBrush, closePath);
            }
            using var glyphPen = new Pen(Enabled ? tokens.TextSecondary : tokens.TextDisabled, Math.Max(1.2f, DpiHelper.Scale(this, 1.4f)))
            {
                StartCap = LineCap.Round,
                EndCap = LineCap.Round
            };
            int inset = DpiHelper.Scale(this, 7);
            graphics.DrawLine(glyphPen, closeBounds.Left + inset, closeBounds.Top + inset, closeBounds.Right - inset, closeBounds.Bottom - inset);
            graphics.DrawLine(glyphPen, closeBounds.Right - inset, closeBounds.Top + inset, closeBounds.Left + inset, closeBounds.Bottom - inset);
        }

        if (State.Focused && ShowFocusCues)
        {
            using GraphicsPath focusPath = GraphicsPathFactory.CreateRoundedRectangle(bounds, tokens.SmallCornerRadius);
            using var focusPen = new Pen(tokens.FocusRing, Math.Max(1f, DpiHelper.Scale(this, 1.5f)));
            graphics.DrawPath(focusPen, focusPath);
        }
    }

    /// <inheritdoc />
    protected override bool IsInputKey(Keys keyData)
    {
        // Escape dismisses the banner.
        return KeyboardInput.KeyCode(keyData) == Keys.Escape || base.IsInputKey(keyData);
    }

    /// <inheritdoc />
    protected override void OnKeyDown(KeyEventArgs e)
    {
        base.OnKeyDown(e);
        if (!Enabled) return;
        if (e.KeyCode == Keys.Escape)
        {
            OnDismissed(EventArgs.Empty);
            e.Handled = true;
        }
    }

    /// <inheritdoc />
    protected override void OnMouseMove(MouseEventArgs e)
    {
        base.OnMouseMove(e);
        bool hot = Enabled && _showCloseButton && GetCloseButtonBounds().Contains(e.Location);
        if (_hotClose != hot)
        {
            _hotClose = hot;
            Cursor = hot ? Cursors.Hand : Cursors.Default;
            Invalidate();
        }
    }

    /// <inheritdoc />
    protected override void OnMouseLeave(EventArgs e)
    {
        base.OnMouseLeave(e);
        if (_hotClose)
        {
            _hotClose = false;
            Cursor = Cursors.Default;
            Invalidate();
        }
    }

    /// <inheritdoc />
    protected override void OnMouseDown(MouseEventArgs e)
    {
        base.OnMouseDown(e);
        if (!Enabled || e.Button != MouseButtons.Left) return;
        if (_showCloseButton && GetCloseButtonBounds().Contains(e.Location))
        {
            OnDismissed(EventArgs.Empty);
        }
    }

    /// <inheritdoc />
    protected override void OnEnabledChanged(EventArgs e)
    {
        base.OnEnabledChanged(e);
        if (!Enabled)
        {
            _hotClose = false;
            Cursor = Cursors.Default;
        }
        Invalidate();
    }

    internal Rectangle GetCloseButtonBounds()
    {
        int size = DpiHelper.Scale(this, 24);
        return new Rectangle(
            Math.Max(0, Width - size - DpiHelper.Scale(this, 12)),
            DpiHelper.Scale(this, 10),
            size,
            size);
    }

    internal Rectangle GetIconBounds()
    {
        if (!_showIcon) return Rectangle.Empty;
        int contentLeft = 1 + DpiHelper.Scale(this, 16);
        int iconSize = DpiHelper.Scale(this, 20);
        return new Rectangle(contentLeft, 1 + DpiHelper.Scale(this, 14), iconSize, iconSize);
    }

    private void DrawIcon(Graphics graphics, DesignTokens tokens, Color accent, Rectangle bounds)
    {
        using var circle = new SolidBrush(Enabled ? accent : tokens.BorderDisabled);
        graphics.FillEllipse(circle, bounds);

        Color glyph = Enabled ? ColorUtilities.GetContrastText(accent) : tokens.TextDisabled;
        float cx = bounds.Left + bounds.Width / 2f;
        float cy = bounds.Top + bounds.Height / 2f;
        using var pen = new Pen(glyph, Math.Max(1.4f, DpiHelper.Scale(this, 1.6f)))
        {
            StartCap = LineCap.Round,
            EndCap = LineCap.Round,
            LineJoin = LineJoin.Round
        };

        float unit = bounds.Width / 20f;
        switch (_variant)
        {
            case BannerVariant.Success:
                graphics.DrawLines(pen, new[]
                {
                    new PointF(cx - 4.2f * unit, cy),
                    new PointF(cx - 1.2f * unit, cy + 3.2f * unit),
                    new PointF(cx + 4.6f * unit, cy - 3.4f * unit)
                });
                break;
            case BannerVariant.Error:
                graphics.DrawLine(pen, cx - 3.4f * unit, cy - 3.4f * unit, cx + 3.4f * unit, cy + 3.4f * unit);
                graphics.DrawLine(pen, cx + 3.4f * unit, cy - 3.4f * unit, cx - 3.4f * unit, cy + 3.4f * unit);
                break;
            case BannerVariant.Warning:
                graphics.DrawLine(pen, cx, cy - 4.2f * unit, cx, cy + 0.8f * unit);
                using (var dot = new SolidBrush(glyph))
                {
                    float dotRadius = Math.Max(0.9f, 1.2f * unit);
                    graphics.FillEllipse(dot, cx - dotRadius, cy + 2.8f * unit - dotRadius, dotRadius * 2f, dotRadius * 2f);
                }
                break;
            case BannerVariant.Info:
                graphics.DrawLine(pen, cx, cy - 0.4f * unit, cx, cy + 4.2f * unit);
                using (var dot = new SolidBrush(glyph))
                {
                    float dotRadius = Math.Max(0.9f, 1.2f * unit);
                    graphics.FillEllipse(dot, cx - dotRadius, cy - 3.6f * unit - dotRadius, dotRadius * 2f, dotRadius * 2f);
                }
                break;
            default:
                graphics.DrawLine(pen, cx - 3.4f * unit, cy, cx + 3.4f * unit, cy);
                break;
        }
    }

    private Color ResolveAccent(DesignTokens tokens)
    {
        return _variant switch
        {
            BannerVariant.Success => tokens.Success,
            BannerVariant.Warning => tokens.Warning,
            BannerVariant.Error => tokens.Error,
            BannerVariant.Info => tokens.Info,
            _ => tokens.Secondary
        };
    }

    private Color GetParentBackColor()
    {
        Color color = Parent?.BackColor ?? SystemColors.Control;
        return color.A == 0 ? SystemColors.Control : color;
    }
}
