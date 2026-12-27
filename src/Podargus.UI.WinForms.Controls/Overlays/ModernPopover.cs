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

namespace Podargus.UI.WinForms.Overlays;

/// <summary>
/// A token-themed popover surface that can be shown next to an anchor control.
/// </summary>
[DebuggerStepThrough]
[ToolboxItem(true)]
[DefaultEvent("Closed")]
[Description("A token-themed popover with title, body, and close button.")]
public class ModernPopover : TokenControl
{
    private string _title = "Popover";
    private string _body = string.Empty;
    private bool _showCloseButton = true;
    private bool _hotClose;
    private ToolStripDropDown? _dropDown;
    private ToolStripControlHost? _host;

    /// <summary>
    /// Initializes a new popover.
    /// </summary>
    public ModernPopover()
    {
        TabStop = true;
        AccessibleRole = AccessibleRole.Pane;
        Size = new Size(280, 150);
    }

    /// <summary>
    /// Raised when the user clicks the close button.
    /// </summary>
    public event EventHandler? CloseRequested;

    /// <summary>
    /// Raised when the popup closes.
    /// </summary>
    public event EventHandler? Closed;

    /// <summary>
    /// Gets or sets the header title.
    /// </summary>
    [Category("Modern Popover")]
    [DefaultValue("Popover")]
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
    /// Gets or sets the body text.
    /// </summary>
    [Category("Modern Popover")]
    [DefaultValue("")]
    public string Body
    {
        get => _body;
        set
        {
            string next = value ?? string.Empty;
            if (string.Equals(_body, next, StringComparison.Ordinal)) return;
            _body = next;
            Invalidate();
        }
    }

    /// <summary>
    /// Gets or sets whether the close button is displayed.
    /// </summary>
    [Category("Modern Popover")]
    [DefaultValue(true)]
    public bool ShowCloseButton
    {
        get => _showCloseButton;
        set
        {
            if (_showCloseButton == value) return;
            _showCloseButton = value;
            Invalidate();
        }
    }

    /// <summary>
    /// Gets whether the popover is currently open as a popup.
    /// </summary>
    [Browsable(false)]
    public bool IsOpen => _dropDown != null && _dropDown.Visible;

    /// <summary>
    /// Shows the popover relative to the supplied anchor control.
    /// </summary>
    public void ShowAt(Control anchor, Point offset)
    {
        if (anchor == null) throw new ArgumentNullException(nameof(anchor));
        if (IsOpen)
        {
            _dropDown?.Close();
        }
        EnsureDropDown();
        if (_host != null) _host.Size = Size;
        if (_dropDown != null)
        {
            _dropDown.Show(anchor, offset);
            Focus();
        }
        Invalidate();
    }

    /// <summary>
    /// Closes the popover if open.
    /// </summary>
    public void Close()
    {
        if (_dropDown != null && _dropDown.Visible)
        {
            _dropDown.Close();
        }
        _hotClose = false;
        Invalidate();
    }

    /// <summary>
    /// Raises the <see cref="CloseRequested"/> event.
    /// </summary>
    protected virtual void OnCloseRequested(EventArgs e)
    {
        CloseRequested?.Invoke(this, e);
    }

    /// <summary>
    /// Raises the <see cref="Closed"/> event.
    /// </summary>
    protected virtual void OnClosed(EventArgs e)
    {
        Closed?.Invoke(this, e);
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

        using (GraphicsPath path = GraphicsPathFactory.CreateRoundedRectangle(bounds, tokens.CornerRadius))
        using (var fill = new SolidBrush(Enabled ? tokens.SurfaceElevated : tokens.SurfaceDisabled))
        using (var border = new Pen(State.Focused ? tokens.BorderFocus : tokens.Border, State.Focused ? 1.5f : 1f))
        {
            graphics.FillPath(fill, path);
            graphics.DrawPath(border, path);
        }

        bool hasHeader = !string.IsNullOrEmpty(_title) || _showCloseButton;
        int headerHeight = hasHeader ? DpiHelper.Scale(this, 38) : 0;
        if (hasHeader)
        {
            using var headerFont = new Font(Font, FontStyle.Bold);
            int rightReserve = _showCloseButton ? DpiHelper.Scale(this, 34) : DpiHelper.Scale(this, 10);
            Rectangle titleBounds = new Rectangle(
                bounds.Left + DpiHelper.Scale(this, 14),
                bounds.Top + DpiHelper.Scale(this, 4),
                Math.Max(0, bounds.Width - DpiHelper.Scale(this, 14) - rightReserve),
                headerHeight - DpiHelper.Scale(this, 8));
            TextRenderer.DrawText(
                graphics,
                _title,
                headerFont,
                titleBounds,
                Enabled ? tokens.TextPrimary : tokens.TextDisabled,
                TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis | TextFormatFlags.NoPrefix);

            using var divider = new Pen(tokens.Border, 1f);
            graphics.DrawLine(divider, bounds.Left + DpiHelper.Scale(this, 10), bounds.Top + headerHeight - 1, bounds.Right - DpiHelper.Scale(this, 10), bounds.Top + headerHeight - 1);

            if (_showCloseButton)
            {
                Rectangle closeBounds = GetCloseButtonBounds();
                if (_hotClose && Enabled)
                {
                    using GraphicsPath closePath = GraphicsPathFactory.CreateRoundedRectangle(closeBounds, DpiHelper.Scale(this, 4));
                    using var closeBrush = new SolidBrush(tokens.SurfaceHover);
                    graphics.FillPath(closeBrush, closePath);
                }
                Color glyphColor = Enabled ? tokens.TextSecondary : tokens.TextDisabled;
                using var glyphPen = new Pen(glyphColor, Math.Max(1.3f, DpiHelper.Scale(this, 1.5f)))
                {
                    StartCap = LineCap.Round,
                    EndCap = LineCap.Round
                };
                int inset = DpiHelper.Scale(this, 7);
                graphics.DrawLine(glyphPen, closeBounds.Left + inset, closeBounds.Top + inset, closeBounds.Right - inset, closeBounds.Bottom - inset);
                graphics.DrawLine(glyphPen, closeBounds.Right - inset, closeBounds.Top + inset, closeBounds.Left + inset, closeBounds.Bottom - inset);
            }
        }

        Rectangle bodyBounds = new Rectangle(
            bounds.Left + DpiHelper.Scale(this, 14),
            bounds.Top + headerHeight + DpiHelper.Scale(this, 8),
            Math.Max(0, bounds.Width - DpiHelper.Scale(this, 28)),
            Math.Max(0, bounds.Height - headerHeight - DpiHelper.Scale(this, 16)));
        if (bodyBounds.Width > 0 && bodyBounds.Height > 0)
        {
            TextRenderer.DrawText(
                graphics,
                _body,
                Font,
                bodyBounds,
                Enabled ? tokens.TextPrimary : tokens.TextDisabled,
                TextFormatFlags.Left | TextFormatFlags.Top | TextFormatFlags.WordBreak | TextFormatFlags.EndEllipsis | TextFormatFlags.NoPrefix);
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
        Focus();
        if (_showCloseButton && GetCloseButtonBounds().Contains(e.Location))
        {
            OnCloseRequested(EventArgs.Empty);
            Close();
        }
    }

    /// <inheritdoc />
    protected override bool IsInputKey(Keys keyData)
    {
        // Escape closes the open popover; when closed it must still cancel the form.
        return (IsOpen && KeyboardInput.KeyCode(keyData) == Keys.Escape) || base.IsInputKey(keyData);
    }

    /// <inheritdoc />
    protected override void OnKeyDown(KeyEventArgs e)
    {
        base.OnKeyDown(e);
        if (e.KeyCode == Keys.Escape && IsOpen)
        {
            Close();
            e.Handled = true;
        }
    }

    /// <inheritdoc />
    protected override void OnEnabledChanged(EventArgs e)
    {
        base.OnEnabledChanged(e);
        if (!Enabled)
        {
            Close();
        }
        Invalidate();
    }

    /// <inheritdoc />
    protected override void Dispose(bool disposing)
    {
        if (disposing)
        {
            ToolStripDropDown? dropDown = _dropDown;
            _dropDown = null;
            _host = null;
            if (dropDown != null)
            {
                dropDown.Dispose();
            }
        }
        base.Dispose(disposing);
    }

    internal Rectangle GetCloseButtonBounds()
    {
        DesignTokens tokens = ResolveTokens();
        Rectangle bounds = new Rectangle(1, 1, Math.Max(0, Width - 3), Math.Max(0, Height - 3));
        int headerHeight = (!string.IsNullOrEmpty(_title) || _showCloseButton) ? DpiHelper.Scale(this, 38) : 0;
        int size = DpiHelper.Scale(this, 26);
        int top = bounds.Top + (headerHeight > 0 ? (headerHeight - size) / 2 : DpiHelper.Scale(this, 8));
        return new Rectangle(bounds.Right - size - DpiHelper.Scale(this, 8), top, size, size);
    }

    private void EnsureDropDown()
    {
        if (_dropDown != null) return;
        _host = new ToolStripControlHost(this)
        {
            AutoSize = false,
            Margin = Padding.Empty,
            Padding = Padding.Empty,
            Size = Size
        };
        _dropDown = new ToolStripDropDown
        {
            AutoSize = true,
            Padding = Padding.Empty,
            Margin = Padding.Empty,
            DropShadowEnabled = true
        };
        _dropDown.Items.Add(_host);
        _dropDown.Closed += (_, _) =>
        {
            _hotClose = false;
            Cursor = Cursors.Default;
            Invalidate();
            OnClosed(EventArgs.Empty);
        };
    }

    private Color GetParentBackColor()
    {
        Color color = Parent?.BackColor ?? SystemColors.Control;
        return color.A == 0 ? SystemColors.Control : color;
    }
}
