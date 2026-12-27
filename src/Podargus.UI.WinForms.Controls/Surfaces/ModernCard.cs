using System;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using Podargus.UI.WinForms.Core.Theming;

namespace Podargus.UI.WinForms.Surfaces;

/// <summary>
/// A themed card container with an optional title/subtitle header and content host area.
/// </summary>
[DebuggerStepThrough]
[ToolboxItem(true)]
[Description("A themed card with an optional header, subtitle, and surface elevation.")]
public class ModernCard : ModernSurfacePanel
{
    private string _title = string.Empty;
    private string _subtitle = string.Empty;
    private bool _showHeader = true;
    private int _headerHeight = 58;
    private bool _showHeaderSeparator = true;

    /// <summary>
    /// Initializes a new card with raised elevation.
    /// </summary>
    public ModernCard()
    {
        Elevation = SurfaceElevation.Raised;
    }

    /// <summary>
    /// Gets or sets the card title shown in the header.
    /// </summary>
    [Category("Modern Card")]
    [DefaultValue("")]
    [Description("Optional card title shown in the header.")]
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
    /// Gets or sets the secondary subtitle shown beneath the title.
    /// </summary>
    [Category("Modern Card")]
    [DefaultValue("")]
    [Description("Optional secondary subtitle shown beneath the title.")]
    public string Subtitle
    {
        get => _subtitle;
        set
        {
            string next = value ?? string.Empty;
            if (string.Equals(_subtitle, next, StringComparison.Ordinal)) return;
            _subtitle = next;
            Invalidate();
        }
    }

    /// <summary>
    /// Gets or sets whether the header area is painted.
    /// </summary>
    [Category("Modern Card")]
    [DefaultValue(true)]
    [Description("Whether to paint the card header.")]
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
    /// Gets or sets the header height in logical pixels.
    /// </summary>
    [Category("Modern Card")]
    [DefaultValue(58)]
    [Description("Header height in logical pixels.")]
    public int HeaderHeight
    {
        get => _headerHeight;
        set
        {
            int clamped = Math.Max(24, value);
            if (_headerHeight == clamped) return;
            _headerHeight = clamped;
            Invalidate();
        }
    }

    /// <summary>
    /// Gets or sets whether a separator line is drawn below the header.
    /// </summary>
    [Category("Modern Card")]
    [DefaultValue(true)]
    [Description("Whether to draw a separator below the header.")]
    public bool ShowHeaderSeparator
    {
        get => _showHeaderSeparator;
        set
        {
            if (_showHeaderSeparator == value) return;
            _showHeaderSeparator = value;
            Invalidate();
        }
    }

    /// <inheritdoc />
    protected override void PaintSurface(Graphics graphics)
    {
        base.PaintSurface(graphics);
        if (!_showHeader) return;

        DesignTokens tokens = ResolveTokens();
        int inset = 16;
        bool hasTitle = !string.IsNullOrWhiteSpace(_title);
        bool hasSubtitle = !string.IsNullOrWhiteSpace(_subtitle);

        if (hasTitle || hasSubtitle)
        {
            using var titleFont = new Font(Font, FontStyle.Bold);
            if (hasTitle && hasSubtitle)
            {
                Rectangle titleBounds = new Rectangle(inset, 8, Math.Max(0, Width - inset * 2), 26);
                Rectangle subtitleBounds = new Rectangle(inset, 32, Math.Max(0, Width - inset * 2), Math.Max(0, _headerHeight - 34));
                TextRenderer.DrawText(
                    graphics,
                    _title,
                    titleFont,
                    titleBounds,
                    tokens.TextPrimary,
                    TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis | TextFormatFlags.NoPrefix);
                TextRenderer.DrawText(
                    graphics,
                    _subtitle,
                    Font,
                    subtitleBounds,
                    tokens.TextSecondary,
                    TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis | TextFormatFlags.NoPrefix);
            }
            else
            {
                Rectangle headerBounds = new Rectangle(inset, 4, Math.Max(0, Width - inset * 2), Math.Max(0, _headerHeight - 8));
                string text = hasTitle ? _title : _subtitle;
                Color color = hasTitle ? tokens.TextPrimary : tokens.TextSecondary;
                TextRenderer.DrawText(
                    graphics,
                    text,
                    hasTitle ? titleFont : Font,
                    headerBounds,
                    color,
                    TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis | TextFormatFlags.NoPrefix);
            }
        }

        if (_showHeaderSeparator)
        {
            int y = _headerHeight;
            using var separatorPen = new Pen(tokens.Border, 1f) { DashStyle = DashStyle.Solid };
            graphics.DrawLine(separatorPen, inset, y, Math.Max(inset, Width - inset), y);
        }
    }
}
