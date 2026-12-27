using System;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using Podargus.UI.WinForms.Core.Dpi;
using Podargus.UI.WinForms.Core.Rendering;
using Podargus.UI.WinForms.Core.Theming;

namespace Podargus.UI.WinForms.Charts;

/// <summary>
/// A token-themed circular gauge control for displaying values in a configurable range.
/// </summary>
[DebuggerStepThrough]
[ToolboxItem(true)]
[DefaultProperty("Value")]
[Description("A token-themed circular gauge with configurable range and semantic zones.")]
public class ModernGauge : TokenControl
{
    private double _minimum;
    private double _maximum = 100;
    private double _value;
    private string _unit = string.Empty;
    private GaugeStyle _style = GaugeStyle.Arc;
    private int _startAngle = 135;
    private int _sweepAngle = 270;
    private int _thickness = 12;

    /// <summary>
    /// Initializes a new gauge.
    /// </summary>
    public ModernGauge()
    {
        TabStop = false;
        AccessibleRole = AccessibleRole.ProgressBar;
        Size = new Size(160, 160);
    }

    /// <summary>
    /// Gets or sets the minimum value.
    /// </summary>
    [Category("Modern Gauge")]
    [DefaultValue(0.0)]
    public double Minimum
    {
        get => _minimum;
        set
        {
            if (_minimum == value) return;
            _minimum = value;
            if (_value < _minimum) _value = _minimum;
            Invalidate();
        }
    }

    /// <summary>
    /// Gets or sets the maximum value.
    /// </summary>
    [Category("Modern Gauge")]
    [DefaultValue(100.0)]
    public double Maximum
    {
        get => _maximum;
        set
        {
            if (_maximum == value) return;
            _maximum = value;
            if (_value > _maximum) _value = _maximum;
            Invalidate();
        }
    }

    /// <summary>
    /// Gets or sets the current value.
    /// </summary>
    [Category("Modern Gauge")]
    [DefaultValue(0.0)]
    public double Value
    {
        get => _value;
        set
        {
            double clamped = Math.Max(_minimum, Math.Min(_maximum, value));
            if (_value == clamped) return;
            _value = clamped;
            Invalidate();
        }
    }

    /// <summary>
    /// Gets or sets the unit label displayed below the value.
    /// </summary>
    [Category("Modern Gauge")]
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
    /// Gets or sets the gauge style.
    /// </summary>
    [Category("Modern Gauge")]
    [DefaultValue(GaugeStyle.Arc)]
    public GaugeStyle Style
    {
        get => _style;
        set
        {
            if (_style == value) return;
            _style = value;
            Invalidate();
        }
    }

    /// <summary>
    /// Gets or sets the start angle in degrees.
    /// </summary>
    [Category("Modern Gauge")]
    [DefaultValue(135)]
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
    [Category("Modern Gauge")]
    [DefaultValue(270)]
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

    /// <summary>
    /// Gets or sets the arc thickness in logical pixels.
    /// </summary>
    [Category("Modern Gauge")]
    [DefaultValue(12)]
    public int Thickness
    {
        get => _thickness;
        set
        {
            int clamped = Math.Max(2, value);
            if (_thickness == clamped) return;
            _thickness = clamped;
            Invalidate();
        }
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

        int size = Math.Min(bounds.Width, bounds.Height);
        int centerX = bounds.Left + bounds.Width / 2;
        int centerY = bounds.Top + bounds.Height / 2;
        int radius = size / 2 - DpiHelper.Scale(this, _thickness);

        Rectangle arcBounds = new Rectangle(
            centerX - radius,
            centerY - radius,
            radius * 2,
            radius * 2);

        // Draw background arc
        using (var backgroundPen = new Pen(tokens.SurfaceHover, DpiHelper.Scale(this, _thickness))
        {
            StartCap = LineCap.Round,
            EndCap = LineCap.Round
        })
        {
            graphics.DrawArc(backgroundPen, arcBounds, _startAngle, _sweepAngle);
        }

        // Draw value arc
        double range = _maximum - _minimum;
        float percentage = range > 0 ? (float)((_value - _minimum) / range) : 0f;
        int valueSweep = (int)(percentage * _sweepAngle);

        using (var valuePen = new Pen(Enabled ? tokens.Primary : tokens.PrimaryDisabled, DpiHelper.Scale(this, _thickness))
        {
            StartCap = LineCap.Round,
            EndCap = LineCap.Round
        })
        {
            graphics.DrawArc(valuePen, arcBounds, _startAngle, valueSweep);
        }

        // Draw value text
        string valueText = _value.ToString("F1");
        if (!string.IsNullOrEmpty(_unit))
        {
            valueText += " " + _unit;
        }

        using var valueFont = new Font(Font, FontStyle.Bold);
        Size measured = TextRenderer.MeasureText(valueText, valueFont);
        Rectangle textBounds = new Rectangle(
            centerX - measured.Width / 2,
            centerY - measured.Height / 2,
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

    private Color GetParentBackColor()
    {
        Color color = Parent?.BackColor ?? SystemColors.Control;
        return color.A == 0 ? SystemColors.Control : color;
    }
}

/// <summary>
/// Specifies the visual style of a gauge control.
/// </summary>
public enum GaugeStyle
{
    /// <summary>Arc style gauge (default).</summary>
    Arc,

    /// <summary>Linear bar style gauge.</summary>
    Linear
}
