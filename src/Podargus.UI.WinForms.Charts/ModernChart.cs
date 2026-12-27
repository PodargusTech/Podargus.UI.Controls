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
/// A token-themed basic charting control with line and bar series support.
/// </summary>
[DebuggerStepThrough]
[ToolboxItem(true)]
[Description("A token-themed basic chart with line and bar series.")]
public class ModernChart : TokenControl
{
    private readonly List<ChartSeries> _series = new List<ChartSeries>();
    private ChartType _chartType = ChartType.Line;
    private bool _showGrid = true;
    private bool _showLegend = true;
    private string _title = string.Empty;

    /// <summary>
    /// Initializes a new chart.
    /// </summary>
    public ModernChart()
    {
        TabStop = false;
        AccessibleRole = AccessibleRole.Graphic;
        Size = new Size(400, 250);
    }

    /// <summary>
    /// Gets the series collection.
    /// </summary>
    [Browsable(false)]
    public IList<ChartSeries> Series => _series;

    /// <summary>
    /// Gets or sets the chart type.
    /// </summary>
    [Category("Modern Chart")]
    [DefaultValue(ChartType.Line)]
    public ChartType ChartType
    {
        get => _chartType;
        set
        {
            if (_chartType == value) return;
            _chartType = value;
            Invalidate();
        }
    }

    /// <summary>
    /// Gets or sets whether to show the grid.
    /// </summary>
    [Category("Modern Chart")]
    [DefaultValue(true)]
    public bool ShowGrid
    {
        get => _showGrid;
        set
        {
            if (_showGrid == value) return;
            _showGrid = value;
            Invalidate();
        }
    }

    /// <summary>
    /// Gets or sets whether to show the legend.
    /// </summary>
    [Category("Modern Chart")]
    [DefaultValue(true)]
    public bool ShowLegend
    {
        get => _showLegend;
        set
        {
            if (_showLegend == value) return;
            _showLegend = value;
            Invalidate();
        }
    }

    /// <summary>
    /// Gets or sets the chart title.
    /// </summary>
    [Category("Modern Chart")]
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
    /// Adds a new series to the chart.
    /// </summary>
    public ChartSeries AddSeries(string name)
    {
        var series = new ChartSeries(name);
        _series.Add(series);
        Invalidate();
        return series;
    }

    /// <summary>
    /// Removes all series.
    /// </summary>
    public void ClearSeries()
    {
        _series.Clear();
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
        if (bounds.Width <= 0 || bounds.Height <= 0) return;

        // Draw title
        int titleHeight = 0;
        if (!string.IsNullOrEmpty(_title))
        {
            using var titleFont = new Font(Font, FontStyle.Bold);
            Size titleSize = TextRenderer.MeasureText(_title, titleFont);
            titleHeight = titleSize.Height + DpiHelper.Scale(this, 8);
            Rectangle titleBounds = new Rectangle(
                bounds.Left,
                bounds.Top,
                bounds.Width,
                titleHeight);
            TextRenderer.DrawText(
                graphics,
                _title,
                titleFont,
                titleBounds,
                Enabled ? tokens.TextPrimary : tokens.TextDisabled,
                TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPrefix);
        }

        // Chart area
        Rectangle chartArea = new Rectangle(
            bounds.Left + DpiHelper.Scale(this, 40),
            bounds.Top + titleHeight + DpiHelper.Scale(this, 10),
            bounds.Width - DpiHelper.Scale(this, 60),
            bounds.Height - titleHeight - DpiHelper.Scale(this, 40));

        if (chartArea.Width <= 0 || chartArea.Height <= 0) return;

        // Draw grid
        if (_showGrid)
        {
            DrawGrid(graphics, tokens, chartArea);
        }

        // Draw series
        if (_series.Count > 0)
        {
            if (_chartType == ChartType.Line)
            {
                DrawLineSeries(graphics, tokens, chartArea);
            }
            else if (_chartType == ChartType.Bar)
            {
                DrawBarSeries(graphics, tokens, chartArea);
            }
        }

        // Draw legend
        if (_showLegend && _series.Count > 0)
        {
            DrawLegend(graphics, tokens, bounds, titleHeight);
        }
    }

    private void DrawGrid(Graphics graphics, DesignTokens tokens, Rectangle chartArea)
    {
        using var gridPen = new Pen(ColorUtilities.WithAlpha(tokens.Border, 80), 1f);
        // Horizontal lines
        int horizontalLines = 5;
        for (int i = 0; i <= horizontalLines; i++)
        {
            int y = chartArea.Top + (chartArea.Height * i / horizontalLines);
            graphics.DrawLine(gridPen, chartArea.Left, y, chartArea.Right, y);
        }

        // Vertical lines
        int verticalLines = Math.Max(1, _series.Max(s => s.Points.Count) - 1);
        if (verticalLines > 0)
        {
            for (int i = 0; i <= verticalLines; i++)
            {
                int x = chartArea.Left + (chartArea.Width * i / verticalLines);
                graphics.DrawLine(gridPen, x, chartArea.Top, x, chartArea.Bottom);
            }
        }
    }

    private void DrawLineSeries(Graphics graphics, DesignTokens tokens, Rectangle chartArea)
    {
        if (_series.Count == 0) return;

        double allMin = _series.SelectMany(s => s.Points.Select(p => p.Value)).Min();
        double allMax = _series.SelectMany(s => s.Points.Select(p => p.Value)).Max();
        double range = allMax - allMin;
        if (range <= 0) range = 1;

        for (int seriesIndex = 0; seriesIndex < _series.Count; seriesIndex++)
        {
            ChartSeries series = _series[seriesIndex];
            if (series.Points.Count < 2) continue;

            Color seriesColor = series.Color ?? GetSeriesColor(tokens, seriesIndex);
            var points = new PointF[series.Points.Count];

            float pointSpacing = (float)chartArea.Width / (series.Points.Count - 1);
            for (int i = 0; i < series.Points.Count; i++)
            {
                float x = chartArea.Left + i * pointSpacing;
                float normalized = (float)((series.Points[i].Value - allMin) / range);
                float y = chartArea.Bottom - normalized * chartArea.Height;
                points[i] = new PointF(x, y);
            }

            using var linePen = new Pen(seriesColor, DpiHelper.Scale(this, 2f))
            {
                StartCap = LineCap.Round,
                EndCap = LineCap.Round,
                LineJoin = LineJoin.Round
            };
            graphics.DrawLines(linePen, points);
        }
    }

    private void DrawBarSeries(Graphics graphics, DesignTokens tokens, Rectangle chartArea)
    {
        if (_series.Count == 0) return;

        double allMin = _series.SelectMany(s => s.Points.Select(p => p.Value)).Min();
        double allMax = _series.SelectMany(s => s.Points.Select(p => p.Value)).Max();
        double range = allMax - allMin;
        if (range <= 0) range = 1;

        int maxPoints = _series.Max(s => s.Points.Count);
        float groupWidth = (float)chartArea.Width / maxPoints;
        float barWidth = groupWidth * 0.7f / _series.Count;

        for (int seriesIndex = 0; seriesIndex < _series.Count; seriesIndex++)
        {
            ChartSeries series = _series[seriesIndex];
            Color seriesColor = series.Color ?? GetSeriesColor(tokens, seriesIndex);
            using var barBrush = new SolidBrush(seriesColor);

            for (int i = 0; i < series.Points.Count; i++)
            {
                float normalized = (float)((series.Points[i].Value - allMin) / range);
                float barHeight = normalized * chartArea.Height;
                float groupLeft = chartArea.Left + i * groupWidth + (groupWidth - barWidth * _series.Count) / 2;
                float barLeft = groupLeft + seriesIndex * barWidth;

                Rectangle barBounds = new Rectangle(
                    (int)barLeft,
                    (int)(chartArea.Bottom - barHeight),
                    (int)barWidth,
                    (int)barHeight);
                graphics.FillRectangle(barBrush, barBounds);
            }
        }
    }

    private void DrawLegend(Graphics graphics, DesignTokens tokens, Rectangle bounds, int titleHeight)
    {
        int legendHeight = DpiHelper.Scale(this, 20);
        int legendTop = bounds.Bottom - legendHeight - DpiHelper.Scale(this, 5);
        int itemWidth = DpiHelper.Scale(this, 80);
        int startX = bounds.Left + (bounds.Width - itemWidth * _series.Count) / 2;

        using var legendFont = new Font(Font, FontStyle.Regular);
        using var boxPen = new Pen(tokens.Border, 1f);

        for (int i = 0; i < _series.Count; i++)
        {
            ChartSeries series = _series[i];
            Color seriesColor = series.Color ?? GetSeriesColor(tokens, i);
            int itemLeft = startX + i * itemWidth;

            // Color box
            Rectangle boxBounds = new Rectangle(
                itemLeft,
                legendTop + (legendHeight - DpiHelper.Scale(this, 12)) / 2,
                DpiHelper.Scale(this, 12),
                DpiHelper.Scale(this, 12));
            using var boxBrush = new SolidBrush(seriesColor);
            graphics.FillRectangle(boxBrush, boxBounds);
            graphics.DrawRectangle(boxPen, boxBounds);

            // Label
            Rectangle labelBounds = new Rectangle(
                itemLeft + DpiHelper.Scale(this, 16),
                legendTop,
                itemWidth - DpiHelper.Scale(this, 16),
                legendHeight);
            TextRenderer.DrawText(
                graphics,
                series.Name,
                legendFont,
                labelBounds,
                Enabled ? tokens.TextPrimary : tokens.TextDisabled,
                TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis | TextFormatFlags.NoPrefix);
        }
    }

    private Color GetSeriesColor(DesignTokens tokens, int index)
    {
        Color[] palette = new[]
        {
            tokens.Primary,
            tokens.Success,
            tokens.Warning,
            tokens.Error,
            tokens.Info,
            tokens.Secondary
        };
        return palette[index % palette.Length];
    }

    private Color GetParentBackColor()
    {
        Color color = Parent?.BackColor ?? SystemColors.Control;
        return color.A == 0 ? SystemColors.Control : color;
    }
}

/// <summary>
/// Represents a data series in a chart.
/// </summary>
public class ChartSeries
{
    private readonly List<ChartPoint> _points = new List<ChartPoint>();

    /// <summary>
    /// Initializes a new series.
    /// </summary>
    public ChartSeries(string name)
    {
        Name = name ?? string.Empty;
    }

    /// <summary>
    /// Gets the series name.
    /// </summary>
    public string Name { get; }

    /// <summary>
    /// Gets the data points collection.
    /// </summary>
    public IList<ChartPoint> Points => _points;

    /// <summary>
    /// Gets or sets the series color, or null to use automatic coloring.
    /// </summary>
    public Color? Color { get; set; }

    /// <summary>
    /// Adds a data point.
    /// </summary>
    public void AddPoint(double value)
    {
        _points.Add(new ChartPoint(value));
    }

    /// <summary>
    /// Adds a data point with a label.
    /// </summary>
    public void AddPoint(double value, string label)
    {
        _points.Add(new ChartPoint(value, label));
    }

    /// <summary>
    /// Removes all data points.
    /// </summary>
    public void Clear()
    {
        _points.Clear();
    }
}

/// <summary>
/// Represents a single data point in a chart series.
/// </summary>
public class ChartPoint
{
    /// <summary>
    /// Initializes a new data point.
    /// </summary>
    public ChartPoint(double value, string? label = null)
    {
        Value = value;
        Label = label;
    }

    /// <summary>
    /// Gets the point value.
    /// </summary>
    public double Value { get; }

    /// <summary>
    /// Gets the optional point label.
    /// </summary>
    public string? Label { get; }
}

/// <summary>
/// Specifies the type of chart to display.
/// </summary>
public enum ChartType
{
    /// <summary>Line chart.</summary>
    Line,

    /// <summary>Bar chart.</summary>
    Bar
}
