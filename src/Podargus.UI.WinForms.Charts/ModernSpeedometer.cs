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

namespace Podargus.UI.WinForms.Charts;

/// <summary>
/// A token-themed speedometer-style gauge with animated needle.
/// </summary>
[DebuggerStepThrough]
[ToolboxItem(true)]
[DefaultProperty("Value")]
[Description("A token-themed speedometer gauge with animated needle and tick marks.")]
public class ModernSpeedometer : TokenControl
{
    private double _minimum;
    private double _maximum = 100;
    private double _value;
    private double _displayValue;
    private string _unit = string.Empty;
    private int _tickCount = 10;
    private int _startAngle = 180;
    private int _sweepAngle = 180;

    /// <summary>
    /// Initializes a new speedometer.
    /// </summary>
    public ModernSpeedometer()
    {
        TabStop = false;
        AccessibleRole = AccessibleRole.ProgressBar;
        Size = new Size(200, 140);
        _displayValue = _value;
    }

    /// <summary>
    /// Gets or sets the minimum value.
    /// </summary>
    [Category("Modern Speedometer")]
    [DefaultValue(0.0)]
    public double Minimum
    {
        get => _minimum;
        set
        {
            if (_minimum == value) return;
            _minimum = value;
            if (_value < _minimum) _value = _minimum;
            AnimateToValue();
        }
    }

    /// <summary>
    /// Gets or sets the maximum value.
    /// </summary>
    [Category("Modern Speedometer")]
    [DefaultValue(100.0)]
    public double Maximum
    {
        get => _maximum;
        set
        {
            if (_maximum == value) return;
            _maximum = value;
            if (_value > _maximum) _value = _maximum;
            AnimateToValue();
        }
    }

    /// <summary>
    /// Gets or sets the current value.
    /// </summary>
    [Category("Modern Speedometer")]
    [DefaultValue(0.0)]
    public double Value
    {
        get => _value;
        set
        {
            double clamped = Math.Max(_minimum, Math.Min(_maximum, value));
            if (_value == clamped) return;
            _value = clamped;
            AnimateToValue();
        }
    }

    /// <summary>
    /// Gets or sets the unit label.
    /// </summary>
    [Category("Modern Speedometer")]
    [DefaultValue("")]
    public string Unit
    {
        get => _unit;
        set
        {
            string next = value ?? string.Empty;
            if (string.Equals(_unit, next, StringComparison.Ordinal)) return;
            _unit = next;
            Invalidate();
        }
    }

    /// <summary>
    /// Gets or sets the number of major tick marks.
    /// </summary>
    [Category("Modern Speedometer")]
    [DefaultValue(10)]
    public int TickCount
    {
        get => _tickCount;
        set
        {
            int clamped = Math.Max(2, Math.Min(100, value));
            if (_tickCount == clamped) return;
            _tickCount = clamped;
            Invalidate();
        }
    }

    /// <summary>
    /// Gets or sets the start angle in degrees.
    /// </summary>
    [Category("Modern Speedometer")]
    [DefaultValue(180)]
    public int StartAngle
    {
        get => _startAngle;
        set
        {
            if (_startAngle == value) return;
            _startAngle = value;
            Invalidate();
        }
    }

    /// <summary>
    /// Gets or sets the sweep angle in degrees.
    /// </summary>
    [Category("Modern Speedometer")]
    [DefaultValue(180)]
    public int SweepAngle
    {
        get => _sweepAngle;
        set
        {
            if (_sweepAngle == value) return;
            _sweepAngle = Math.Max(0, Math.Min(360, value));
            Invalidate();
        }
    }

    /// <inheritdoc />
    protected override void OnHandleCreated(EventArgs e)
    {
        base.OnHandleCreated(e);
        AnimationScheduler.StartTicker(this, this, OnAnimationTick);
    }

    /// <inheritdoc />
    protected override void OnHandleDestroyed(EventArgs e)
    {
        AnimationScheduler.StopTicker(this, this);
        base.OnHandleDestroyed(e);
    }

    /// <inheritdoc />
    protected override void Dispose(bool disposing)
    {
        if (disposing)
        {
            AnimationScheduler.StopTicker(this, this);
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
        Rectangle bounds = new Rectangle(0, 0, Width, Height);
        if (bounds.Width <= 0 || bounds.Height <= 0) return;

        int centerX = bounds.Left + bounds.Width / 2;
        int centerY = bounds.Top + bounds.Height - DpiHelper.Scale(this, 30);
        int radius = Math.Min(bounds.Width / 2 - DpiHelper.Scale(this, 20), centerY - DpiHelper.Scale(this, 10));

        if (radius <= 0) return;

        // Draw arc background
        Rectangle arcBounds = new Rectangle(
            centerX - radius,
            centerY - radius,
            radius * 2,
            radius * 2);

        using (var backgroundPen = new Pen(tokens.SurfaceHover, DpiHelper.Scale(this, 8))
        {
            StartCap = LineCap.Round,
            EndCap = LineCap.Round
        })
        {
            graphics.DrawArc(backgroundPen, arcBounds, _startAngle, _sweepAngle);
        }

        // Draw tick marks
        DrawTickMarks(graphics, tokens, centerX, centerY, radius);

        // Draw needle
        DrawNeedle(graphics, tokens, centerX, centerY, radius);

        // Draw center dot
        int dotSize = DpiHelper.Scale(this, 8);
        using (var dotBrush = new SolidBrush(Enabled ? tokens.Primary : tokens.PrimaryDisabled))
        {
            graphics.FillEllipse(dotBrush, centerX - dotSize / 2, centerY - dotSize / 2, dotSize, dotSize);
        }

        // Draw value text
        string valueText = _displayValue.ToString("F1");
        if (!string.IsNullOrEmpty(_unit))
        {
            valueText += " " + _unit;
        }

        using var valueFont = new Font(Font, FontStyle.Bold);
        Size measured = TextRenderer.MeasureText(valueText, valueFont);
        Rectangle textBounds = new Rectangle(
            centerX - measured.Width / 2,
            centerY + DpiHelper.Scale(this, 15),
            measured.Width,
            measured.Height);

        TextRenderer.DrawText(
            graphics,
            valueText,
            valueFont,
            textBounds,
            Enabled ? tokens.TextPrimary : tokens.TextDisabled,
            TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPrefix);
    }

    private void DrawTickMarks(Graphics graphics, DesignTokens tokens, int centerX, int centerY, int radius)
    {
        int tickLength = DpiHelper.Scale(this, 8);
        int innerRadius = radius - tickLength;

        for (int i = 0; i <= _tickCount; i++)
        {
            float percentage = (float)i / _tickCount;
            float angle = _startAngle + percentage * _sweepAngle;
            float radians = angle * (float)Math.PI / 180f;

            int x1 = centerX + (int)(innerRadius * (float)Math.Cos(radians));
            int y1 = centerY + (int)(innerRadius * (float)Math.Sin(radians));
            int x2 = centerX + (int)(radius * (float)Math.Cos(radians));
            int y2 = centerY + (int)(radius * (float)Math.Sin(radians));

            using var tickPen = new Pen(Enabled ? tokens.Border : tokens.BorderDisabled, DpiHelper.Scale(this, 1.5f));
            graphics.DrawLine(tickPen, x1, y1, x2, y2);
        }
    }

    private void DrawNeedle(Graphics graphics, DesignTokens tokens, int centerX, int centerY, int radius)
    {
        double range = _maximum - _minimum;
        float percentage = range > 0 ? (float)((_displayValue - _minimum) / range) : 0f;
        float angle = _startAngle + percentage * _sweepAngle;
        float radians = angle * (float)Math.PI / 180f;

        int needleLength = radius - DpiHelper.Scale(this, 15);
        int needleX = centerX + (int)(needleLength * (float)Math.Cos(radians));
        int needleY = centerY + (int)(needleLength * (float)Math.Sin(radians));

        using var needlePen = new Pen(Enabled ? tokens.Primary : tokens.PrimaryDisabled, DpiHelper.Scale(this, 3f))
        {
            StartCap = LineCap.Triangle,
            EndCap = LineCap.Round
        };
        graphics.DrawLine(needlePen, centerX, centerY, needleX, needleY);
    }

    private void AnimateToValue()
    {
        AnimationScheduler.Animate(
            this,
            "Needle",
            (float)_displayValue,
            (float)_value,
            TimeSpan.FromMilliseconds(300),
            value =>
            {
                _displayValue = value;
                Invalidate();
            });
    }

    private void OnAnimationTick(TimeSpan elapsed)
    {
        // Ticker for potential future continuous animations
    }

    private Color GetParentBackColor()
    {
        Color color = Parent?.BackColor ?? SystemColors.Control;
        return color.A == 0 ? SystemColors.Control : color;
    }
}
