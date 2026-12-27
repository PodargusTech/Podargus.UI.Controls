using System;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using Podargus.UI.WinForms.Core.Animation;
using Podargus.UI.WinForms.Core.Dpi;
using Podargus.UI.WinForms.Core.Rendering;
using Podargus.UI.WinForms.Core.Theming;

namespace Podargus.UI.WinForms.Feedback;

/// <summary>
/// A token-themed busy overlay with a dimmed backdrop, animated spinner, and status message.
/// </summary>
[DebuggerStepThrough]
[ToolboxItem(true)]
[DefaultEvent("BusyChanged")]
[DefaultProperty("IsBusy")]
[Description("A token-themed busy overlay with a spinner and status message.")]
public class ModernBusyOverlay : TokenControl
{
    private const float SweepDegrees = 260f;
    private const float RotationSpeed = 220f;
    private bool _isBusy;
    private string _message = "Loading...";
    private bool _showCard = true;
    private float _angle;

    /// <summary>
    /// Initializes a new busy overlay.
    /// </summary>
    public ModernBusyOverlay()
    {
        TabStop = false;
        AccessibleRole = AccessibleRole.ProgressBar;
        Size = new Size(360, 220);
    }

    /// <summary>
    /// Raised when <see cref="IsBusy"/> changes.
    /// </summary>
    public event EventHandler? BusyChanged;

    /// <summary>
    /// Gets or sets whether the overlay shows the busy state.
    /// </summary>
    [Category("Modern Busy Overlay")]
    [DefaultValue(false)]
    public bool IsBusy
    {
        get => _isBusy;
        set
        {
            if (_isBusy == value) return;
            _isBusy = value;
            UpdateTicker();
            OnBusyChanged(EventArgs.Empty);
            Invalidate();
        }
    }

    /// <summary>
    /// Gets or sets the status message shown beneath the spinner.
    /// </summary>
    [Category("Modern Busy Overlay")]
    [DefaultValue("Loading...")]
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
    /// Gets or sets whether the centered card around the spinner is displayed.
    /// </summary>
    [Category("Modern Busy Overlay")]
    [DefaultValue(true)]
    public bool ShowCard
    {
        get => _showCard;
        set
        {
            if (_showCard == value) return;
            _showCard = value;
            Invalidate();
        }
    }

    internal float Angle
    {
        get => _angle;
        set
        {
            _angle = value % 360f;
            Invalidate();
        }
    }

    /// <summary>
    /// Raises the <see cref="BusyChanged"/> event.
    /// </summary>
    protected virtual void OnBusyChanged(EventArgs e)
    {
        BusyChanged?.Invoke(this, e);
    }

    /// <inheritdoc />
    protected override void OnHandleCreated(EventArgs e)
    {
        base.OnHandleCreated(e);
        UpdateTicker();
    }

    /// <inheritdoc />
    protected override void OnHandleDestroyed(EventArgs e)
    {
        StopTicker();
        base.OnHandleDestroyed(e);
    }

    /// <inheritdoc />
    protected override void OnVisibleChanged(EventArgs e)
    {
        base.OnVisibleChanged(e);
        UpdateTicker();
    }

    /// <inheritdoc />
    protected override void OnEnabledChanged(EventArgs e)
    {
        base.OnEnabledChanged(e);
        UpdateTicker();
        Invalidate();
    }

    /// <inheritdoc />
    protected override void Dispose(bool disposing)
    {
        if (disposing)
        {
            StopTicker();
        }
        base.Dispose(disposing);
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
        Rectangle bounds = new Rectangle(0, 0, Math.Max(0, Width), Math.Max(0, Height));
        if (bounds.Width <= 0 || bounds.Height <= 0 || !_isBusy) return;

        Color backdrop = ColorUtilities.Blend(GetParentBackColor(), tokens.Background, 0.78f);
        using (var backdropBrush = new SolidBrush(backdrop))
        {
            graphics.FillRectangle(backdropBrush, bounds);
        }

        Rectangle card = GetCardBounds();
        if (_showCard && card.Width > 0 && card.Height > 0)
        {
            using GraphicsPath cardPath = GraphicsPathFactory.CreateRoundedRectangle(card, tokens.CornerRadius);
            using var cardFill = new SolidBrush(tokens.SurfaceElevated);
            using var cardBorder = new Pen(tokens.Border, 1f);
            graphics.FillPath(cardFill, cardPath);
            graphics.DrawPath(cardBorder, cardPath);
        }

        Rectangle spinner = GetSpinnerBounds();
        if (spinner.Width > 0 && spinner.Height > 0)
        {
            float thickness = Math.Max(2.4f, DpiHelper.Scale(this, 3f));
            RectangleF arcBounds = new RectangleF(
                spinner.Left + thickness / 2f,
                spinner.Top + thickness / 2f,
                Math.Max(0f, spinner.Width - thickness),
                Math.Max(0f, spinner.Height - thickness));
            using var trackPen = new Pen(tokens.SurfaceHover, thickness)
            {
                StartCap = LineCap.Round,
                EndCap = LineCap.Round
            };
            graphics.DrawArc(trackPen, arcBounds, 0f, 360f);

            using var arcPen = new Pen(Enabled ? tokens.Primary : tokens.PrimaryDisabled, thickness)
            {
                StartCap = LineCap.Round,
                EndCap = LineCap.Round
            };
            graphics.DrawArc(arcPen, arcBounds, _angle, SweepDegrees);
        }

        if (!string.IsNullOrEmpty(_message))
        {
            int textTop = spinner.Bottom + DpiHelper.Scale(this, 12);
            int textWidth = Math.Min(bounds.Width - DpiHelper.Scale(this, 24), Math.Max(card.Width - DpiHelper.Scale(this, 24), DpiHelper.Scale(this, 160)));
            Rectangle textBounds = new Rectangle(
                (bounds.Width - textWidth) / 2,
                textTop,
                Math.Max(0, textWidth),
                Math.Max(0, card.Bottom - DpiHelper.Scale(this, 12) - textTop));
            if (textBounds.Width > 0 && textBounds.Height > 0)
            {
                TextRenderer.DrawText(
                    graphics,
                    _message,
                    Font,
                    textBounds,
                    Enabled ? tokens.TextPrimary : tokens.TextDisabled,
                    TextFormatFlags.HorizontalCenter | TextFormatFlags.Top | TextFormatFlags.EndEllipsis | TextFormatFlags.NoPrefix);
            }
        }
    }

    internal Rectangle GetSpinnerBounds()
    {
        Rectangle card = GetCardBounds();
        int spinnerSize = DpiHelper.Scale(this, 34);
        int messageHeight = string.IsNullOrEmpty(_message) ? 0 : DpiHelper.Scale(this, 24);
        int contentHeight = spinnerSize + (messageHeight > 0 ? DpiHelper.Scale(this, 12) + messageHeight : 0);
        int top = card.Top + Math.Max(DpiHelper.Scale(this, 12), (card.Height - contentHeight) / 2);
        return new Rectangle(card.Left + (card.Width - spinnerSize) / 2, top, spinnerSize, spinnerSize);
    }

    internal Rectangle GetCardBounds()
    {
        int width = Math.Min(Math.Max(DpiHelper.Scale(this, 180), (int)(Width * 0.7f)), Math.Max(0, Width - DpiHelper.Scale(this, 24)));
        bool hasMessage = !string.IsNullOrEmpty(_message);
        int height = _showCard
            ? DpiHelper.Scale(this, 34) + (hasMessage ? DpiHelper.Scale(this, 12) + DpiHelper.Scale(this, 24) : 0) + DpiHelper.Scale(this, 28)
            : Math.Max(DpiHelper.Scale(this, 48), Height);
        width = Math.Max(0, width);
        height = Math.Min(Math.Max(0, height), Math.Max(0, Height));
        if (!_showCard)
        {
            width = Math.Max(0, Width);
            return new Rectangle(0, 0, width, Math.Max(0, Height));
        }
        return new Rectangle((Width - width) / 2, (Height - height) / 2, width, height);
    }

    private void UpdateTicker()
    {
        if (IsDisposed)
        {
            StopTicker();
            return;
        }
        if (_isBusy && IsHandleCreated && Visible && Enabled)
        {
            AnimationScheduler.StartTicker(this, this, OnAnimationTick);
        }
        else
        {
            StopTicker();
        }
    }

    private void StopTicker()
    {
        AnimationScheduler.StopTicker(this, this);
    }

    private void OnAnimationTick(TimeSpan elapsed)
    {
        if (!_isBusy || !Visible || !Enabled) return;
        _angle = (_angle + (float)elapsed.TotalSeconds * RotationSpeed) % 360f;
        Invalidate();
    }

    private Color GetParentBackColor()
    {
        Color color = Parent?.BackColor ?? SystemColors.Control;
        return color.A == 0 ? SystemColors.Control : color;
    }
}
