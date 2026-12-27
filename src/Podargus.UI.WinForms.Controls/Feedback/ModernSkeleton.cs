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
/// A token-themed loading placeholder with optional shimmer animation.
/// </summary>
[DebuggerStepThrough]
[ToolboxItem(true)]
[DefaultProperty("Shape")]
[Description("A token-themed skeleton placeholder with optional shimmer animation.")]
public class ModernSkeleton : TokenControl
{
    private SkeletonShape _shape = SkeletonShape.Rounded;
    private bool _isAnimating = true;
    private int _shimmerSpeedMs = 1400;
    private float _phase;

    /// <summary>
    /// Initializes a new skeleton placeholder.
    /// </summary>
    public ModernSkeleton()
    {
        TabStop = false;
        AccessibleRole = AccessibleRole.StaticText;
        Size = new Size(180, 18);
        _phase = 0f;
    }

    /// <summary>
    /// Gets or sets the placeholder shape.
    /// </summary>
    [Category("Modern Skeleton")]
    [DefaultValue(SkeletonShape.Rounded)]
    public SkeletonShape Shape
    {
        get => _shape;
        set
        {
            if (_shape == value) return;
            _shape = value;
            Invalidate();
        }
    }

    /// <summary>
    /// Gets or sets whether the shimmer highlight animates across the placeholder.
    /// </summary>
    [Category("Modern Skeleton")]
    [DefaultValue(true)]
    public bool IsAnimating
    {
        get => _isAnimating;
        set
        {
            if (_isAnimating == value) return;
            _isAnimating = value;
            UpdateTicker();
            Invalidate();
        }
    }

    /// <summary>
    /// Gets or sets the duration of one full shimmer sweep in milliseconds.
    /// </summary>
    [Category("Modern Skeleton")]
    [DefaultValue(1400)]
    public int ShimmerDuration
    {
        get => _shimmerSpeedMs;
        set
        {
            int clamped = Math.Max(200, value);
            if (_shimmerSpeedMs == clamped) return;
            _shimmerSpeedMs = clamped;
            Invalidate();
        }
    }

    internal float Phase
    {
        get => _phase;
        set
        {
            _phase = value - (float)Math.Floor(value);
            Invalidate();
        }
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
        if (bounds.Width <= 0 || bounds.Height <= 0) return;

        Color baseColor = Enabled ? tokens.SurfaceHover : tokens.SurfaceDisabled;
        using GraphicsPath clipPath = ResolveShapePath(bounds, tokens);
        FillShape(graphics, bounds, clipPath, baseColor);
        if (!Enabled || !_isAnimating)
        {
            return;
        }

        Color highlight = ColorUtilities.Blend(baseColor, tokens.Surface, 0.65f);

        GraphicsState state = graphics.Save();
        if (_shape == SkeletonShape.Rectangle)
        {
            graphics.SetClip(bounds);
        }
        else
        {
            graphics.SetClip(clipPath);
        }
        float bandWidth = Math.Max(24f, bounds.Width * 0.35f);
        float travel = bounds.Width + bandWidth * 2f;
        float bandLeft = -bandWidth + _phase * travel;
        RectangleF band = new RectangleF(bandLeft, 0f, bandWidth, bounds.Height);
        if (band.Right > 0f && band.Left < bounds.Width)
        {
            using var gradient = new LinearGradientBrush(
                band,
                Color.FromArgb(0, highlight),
                Color.FromArgb(0, highlight),
                LinearGradientMode.Horizontal);
            ColorBlend blend = new ColorBlend
            {
                Colors = new[]
                {
                    Color.FromArgb(0, highlight),
                    Color.FromArgb(190, highlight),
                    Color.FromArgb(0, highlight)
                },
                Positions = new[] { 0f, 0.5f, 1f }
            };
            gradient.InterpolationColors = blend;
            graphics.FillRectangle(gradient, band);
        }
        graphics.Restore(state);
    }

    private void UpdateTicker()
    {
        if (IsDisposed)
        {
            StopTicker();
            return;
        }
        if (_isAnimating && IsHandleCreated && Visible && Enabled)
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
        if (!_isAnimating || !Visible || !Enabled) return;
        float seconds = (float)elapsed.TotalSeconds;
        _phase += (seconds * 1000f) / Math.Max(200, _shimmerSpeedMs);
        _phase -= (float)Math.Floor(_phase);
        Invalidate();
    }

    private GraphicsPath ResolveShapePath(Rectangle bounds, DesignTokens tokens)
    {
        switch (_shape)
        {
            case SkeletonShape.Rectangle:
                return new GraphicsPath();
            case SkeletonShape.Circle:
                {
                    var path = new GraphicsPath();
                    path.AddEllipse(bounds);
                    return path;
                }
            default:
                return GraphicsPathFactory.CreateRoundedRectangle(bounds, Math.Max(4f, DpiHelper.Scale(this, 6f)));
        }
    }

    private void FillShape(Graphics graphics, Rectangle bounds, GraphicsPath path, Color color)
    {
        using var brush = new SolidBrush(color);
        if (_shape == SkeletonShape.Rectangle)
        {
            graphics.FillRectangle(brush, bounds);
        }
        else
        {
            graphics.FillPath(brush, path);
        }
    }

    private Color GetParentBackColor()
    {
        Color color = Parent?.BackColor ?? SystemColors.Control;
        return color.A == 0 ? SystemColors.Control : color;
    }
}
