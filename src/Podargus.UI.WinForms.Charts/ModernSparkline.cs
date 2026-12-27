using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Windows.Forms;
using Podargus.UI.WinForms.Core.Dpi;
using Podargus.UI.WinForms.Core.Rendering;
using Podargus.UI.WinForms.Core.Theming;

namespace Podargus.UI.WinForms.Charts;

/// <summary>
/// A token-themed inline sparkline chart for displaying data trends in compact spaces.
/// </summary>
[DebuggerStepThrough]
[ToolboxItem(true)]
[Description("A token-themed inline sparkline for displaying data trends.")]
public class ModernSparkline : TokenControl
{
    private readonly List<double> _data = new List<double>();
    private SparklineStyle _style = SparklineStyle.Line;
    private bool _showArea = true;
    private Color? _lineColor;
    private Color? _areaColor;

    /// <summary>
    /// Initializes a new sparkline.
    /// </summary>
    public ModernSparkline()
    {
        TabStop = false;
        AccessibleRole = AccessibleRole.Graphic;
        Size = new Size(120, 40);
    }

    /// <summary>
    /// Gets the data points collection.
    /// </summary>
    [Browsable(false)]
    public IList<double> Data => _data;

    /// <summary>
    /// Gets or sets the sparkline style.
    /// </summary>
    [Category("Modern Sparkline")]
    [DefaultValue(SparklineStyle.Line)]
    public SparklineStyle Style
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
    /// Gets or sets whether to show the filled area under the line.
    /// </summary>
    [Category("Modern Sparkline")]
    [DefaultValue(true)]
    public bool ShowArea
    {
        get => _showArea;
        set
        {
            if (_showArea == value) return;
            _showArea = value;
            Invalidate();
        }
    }

    /// <summary>
    /// Gets or sets the custom line color, or null to use theme tokens.
    /// </summary>
    [Category("Modern Sparkline")]
    [DefaultValue(null)]
    public Color? LineColor
    {
        get => _lineColor;
        set
        {
            if (_lineColor == value) return;
            _lineColor = value;
            Invalidate();
        }
    }

    /// <summary>
    /// Gets or sets the custom area fill color, or null to use theme tokens.
    /// </summary>
    [Category("Modern Sparkline")]
    [DefaultValue(null)]
    public Color? AreaColor
    {
        get => _areaColor;
        set
        {
            if (_areaColor == value) return;
            _areaColor = value;
            Invalidate();
        }
    }

    /// <summary>
    /// Adds a data point.
    /// </summary>
    public void AddPoint(double value)
    {
        _data.Add(value);
        Invalidate();
    }

    /// <summary>
    /// Removes all data points.
    /// </summary>
    public void Clear()
    {
        _data.Clear();
        Invalidate();
    }

    /// <summary>
    /// Removes all data points and adds new ones.
    /// </summary>
    public void SetData(IEnumerable<double> values)
    {
        _data.Clear();
        _data.AddRange(values);
        Invalidate();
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
        if (bounds.Width <= 0 || bounds.Height <= 0 || _data.Count < 2) return;

        Color lineColor = _lineColor ?? (Enabled ? tokens.Primary : tokens.PrimaryDisabled);
        Color areaFillColor = _areaColor ?? ColorUtilities.WithAlpha(lineColor, 60);

        double min = _data.Min();
        double max = _data.Max();
        double range = max - min;
        if (range <= 0) range = 1;

        float pointSpacing = (float)bounds.Width / (_data.Count - 1);
        var points = new PointF[_data.Count];

        for (int i = 0; i < _data.Count; i++)
        {
            float x = bounds.Left + i * pointSpacing;
            float normalized = (float)((_data[i] - min) / range);
            float y = bounds.Bottom - normalized * bounds.Height;
            points[i] = new PointF(x, y);
        }

        if (_style == SparklineStyle.Line && _showArea && _data.Count >= 2)
        {
            // Draw filled area
            using var areaPath = new GraphicsPath();
            areaPath.AddLine(points[0].X, bounds.Bottom, points[0].X, points[0].Y);
            for (int i = 1; i < points.Length; i++)
            {
                areaPath.AddLine(points[i - 1].X, points[i - 1].Y, points[i].X, points[i].Y);
            }
            areaPath.AddLine(points[points.Length - 1].X, points[points.Length - 1].Y, points[points.Length - 1].X, bounds.Bottom);
            areaPath.AddLine(points[points.Length - 1].X, bounds.Bottom, points[0].X, bounds.Bottom);
            areaPath.CloseFigure();

            using var areaBrush = new SolidBrush(areaFillColor);
            graphics.FillPath(areaBrush, areaPath);
        }

        if (_style == SparklineStyle.Line && _data.Count >= 2)
        {
            // Draw line
            using var linePen = new Pen(lineColor, DpiHelper.Scale(this, 2f))
            {
                StartCap = LineCap.Round,
                EndCap = LineCap.Round,
                LineJoin = LineJoin.Round
            };
            graphics.DrawLines(linePen, points);
        }
        else if (_style == SparklineStyle.Bar)
        {
            // Draw bars
            float barWidth = pointSpacing * 0.7f;
            using var barBrush = new SolidBrush(lineColor);
            for (int i = 0; i < _data.Count; i++)
            {
                float normalized = (float)((_data[i] - min) / range);
                float barHeight = normalized * bounds.Height;
                Rectangle barBounds = new Rectangle(
                    (int)(points[i].X - barWidth / 2),
                    (int)(bounds.Bottom - barHeight),
                    (int)barWidth,
                    (int)barHeight);
                graphics.FillRectangle(barBrush, barBounds);
            }
        }
    }

    private Color GetParentBackColor()
    {
        Color color = Parent?.BackColor ?? SystemColors.Control;
        return color.A == 0 ? SystemColors.Control : color;
    }
}

/// <summary>
/// Specifies the visual style of a sparkline control.
/// </summary>
public enum SparklineStyle
{
    /// <summary>Line chart style.</summary>
    Line,

    /// <summary>Bar chart style.</summary>
    Bar
}
