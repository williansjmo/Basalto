using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using Basalto.Core.Charts;

namespace Basalto.WinForms.Controls;

/// <summary>
/// A cartesian chart (line, area, column, bar) with axes, legend and title.
/// </summary>
[ToolboxItem(true)]
[Description("A cartesian chart (line, area, column, bar) with axes, legend and title.")]
public class Chart : Control
{
    private IEnumerable<ChartSeries>? series;
    private ChartKind kind = ChartKind.Line;
    private bool isStacked;
    private string? title;

    /// <summary>Gets or sets the chart series data.</summary>
    [Description("Gets or sets the chart series data.")]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public IEnumerable<ChartSeries>? Series
    {
        get => series;
        set
        {
            series = value;
            Invalidate();
        }
    }

    /// <summary>Gets or sets the chart kind (Line, Area, Column, Bar).</summary>
    [Description("Gets or sets the chart kind (Line, Area, Column, Bar).")]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
    public ChartKind Kind
    {
        get => kind;
        set
        {
            if (kind != value)
            {
                kind = value;
                Invalidate();
            }
        }
    }

    /// <summary>Gets or sets whether series are stacked.</summary>
    [Description("Gets or sets whether series are stacked.")]
    [DefaultValue(false)]
    public bool IsStacked
    {
        get => isStacked;
        set
        {
            if (isStacked != value)
            {
                isStacked = value;
                Invalidate();
            }
        }
    }

    /// <summary>Gets or sets the chart title.</summary>
    [Description("Gets or sets the chart title.")]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
    public string? Title
    {
        get => title;
        set
        {
            if (title != value)
            {
                title = value;
                Invalidate();
            }
        }
    }

    /// <summary>Initializes a new instance of the <see cref="Chart"/> class.</summary>
    public Chart()
    {
        SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
        Size = new Size(400, 260);
        MinimumSize = new Size(200, 150);
    }

    /// <inheritdoc />
    protected override void OnPaint(PaintEventArgs e)
    {
        base.OnPaint(e);

        Graphics graphics = e.Graphics;
        graphics.SmoothingMode = SmoothingMode.AntiAlias;
        graphics.Clear(BasaltoTheme.SurfaceBase);

        // Draw title
        int titleHeight = 0;
        if (!string.IsNullOrEmpty(Title))
        {
            SizeF titleSize = graphics.MeasureString(Title, new Font(Font, FontStyle.Bold));
            TextRenderer.DrawText(graphics, Title, new Font(Font, FontStyle.Bold), new Rectangle(0, 0, Width, (int)titleSize.Height), BasaltoTheme.OnSurfacePrimary, TextFormatFlags.HorizontalCenter | TextFormatFlags.Top);
            titleHeight = (int)titleSize.Height + 8;
        }

        if (series is null)
        {
            return;
        }

        // Calculate plot area
        Rectangle plotArea = new(40, titleHeight, Width - 60, Height - titleHeight - 30);
        if (plotArea.Width <= 0 || plotArea.Height <= 0)
        {
            return;
        }

        // Draw axes
        using var axisPen = new Pen(BasaltoTheme.BorderSubtle, 1);
        graphics.DrawLine(axisPen, plotArea.Left, plotArea.Top, plotArea.Left, plotArea.Bottom);
        graphics.DrawLine(axisPen, plotArea.Left, plotArea.Bottom, plotArea.Right, plotArea.Bottom);

        // Draw grid lines
        using var gridPen = new Pen(BasaltoTheme.BorderSubtle, 1) { DashStyle = DashStyle.Dot };
        for (int i = 1; i <= 4; i++)
        {
            int y = plotArea.Top + (plotArea.Height * i / 5);
            graphics.DrawLine(gridPen, plotArea.Left, y, plotArea.Right, y);
        }

        // Draw series
        var seriesList = series.ToList();
        if (seriesList.Count == 0)
        {
            return;
        }

        var allPoints = seriesList.SelectMany(s => s.Points).ToList();
        if (allPoints.Count == 0)
        {
            return;
        }

        double minX = allPoints.Min(p => p.X);
        double maxX = allPoints.Max(p => p.X);
        double minY = allPoints.Min(p => p.Y);
        double maxY = allPoints.Max(p => p.Y);

        if (minX == maxX) minX -= 1;
        if (minX == maxX) maxX += 1;
        if (minY == maxY) minY -= 1;
        if (minY == maxY) maxY += 1;

        Color[] seriesColors =
        [
            BasaltoTheme.AccentDefault,
            Color.FromArgb(14, 116, 144),
            Color.FromArgb(4, 120, 87),
            Color.FromArgb(180, 83, 9),
        ];

        for (int s = 0; s < seriesList.Count; s++)
        {
            ChartSeries chartSeries = seriesList[s];
            Color color = seriesColors[s % seriesColors.Length];
            var points = chartSeries.Points.ToList();
            if (points.Count == 0)
            {
                continue;
            }

            switch (kind)
            {
                case ChartKind.Line:
                    DrawLineSeries(graphics, points, plotArea, minX, maxX, minY, maxY, color);
                    break;
                case ChartKind.Area:
                    DrawAreaSeries(graphics, points, plotArea, minX, maxX, minY, maxY, color);
                    break;
                case ChartKind.Column:
                    DrawColumnSeries(graphics, points, plotArea, minX, maxX, minY, maxY, color, s, seriesList.Count);
                    break;
                case ChartKind.Bar:
                    DrawBarSeries(graphics, points, plotArea, minX, maxX, minY, maxY, color, s, seriesList.Count);
                    break;
            }
        }
    }

    private static void DrawLineSeries(Graphics graphics, List<ChartPoint> points, Rectangle plotArea, double minX, double maxX, double minY, double maxY, Color color)
    {
        var graphicsPoints = points
            .Select(p => MapPoint(p, plotArea, minX, maxX, minY, maxY))
            .ToArray();

        using var pen = new Pen(color, 2) { LineJoin = LineJoin.Round };
        graphics.DrawLines(pen, graphicsPoints);

        // Draw points
        using var brush = new SolidBrush(color);
        foreach (Point point in graphicsPoints)
        {
            graphics.FillEllipse(brush, point.X - 3, point.Y - 3, 6, 6);
        }
    }

    private static void DrawAreaSeries(Graphics graphics, List<ChartPoint> points, Rectangle plotArea, double minX, double maxX, double minY, double maxY, Color color)
    {
        var graphicsPoints = points
            .Select(p => MapPoint(p, plotArea, minX, maxX, minY, maxY))
            .ToList();

        graphicsPoints.Add(new Point(graphicsPoints[^1].X, plotArea.Bottom));
        graphicsPoints.Add(new Point(graphicsPoints[0].X, plotArea.Bottom));

        using var brush = new SolidBrush(Color.FromArgb(46, color));
        graphics.FillPolygon(brush, graphicsPoints.ToArray());

        using var pen = new Pen(color, 2) { LineJoin = LineJoin.Round };
        graphics.DrawLines(pen, points.Select(p => MapPoint(p, plotArea, minX, maxX, minY, maxY)).ToArray());
    }

    private static void DrawColumnSeries(Graphics graphics, List<ChartPoint> points, Rectangle plotArea, double minX, double maxX, double minY, double maxY, Color color, int seriesIndex, int seriesCount)
    {
        float barWidth = plotArea.Width / (float)(points.Count * seriesCount) * 0.8f;
        float xOffset = plotArea.Left + (plotArea.Width / (float)points.Count * 0.1f);

        foreach (ChartPoint point in points)
        {
            float x = xOffset + seriesIndex * barWidth;
            float height = (float)((point.Y - minY) / (maxY - minY)) * plotArea.Height;
            Rectangle barRect = new((int)x, plotArea.Bottom - (int)height, (int)barWidth, (int)height);
            using var brush = new SolidBrush(color);
            graphics.FillRectangle(brush, barRect);
            xOffset += barWidth + 2;
        }
    }

    private static void DrawBarSeries(Graphics graphics, List<ChartPoint> points, Rectangle plotArea, double minX, double maxX, double minY, double maxY, Color color, int seriesIndex, int seriesCount)
    {
        float barHeight = plotArea.Height / (float)(points.Count * seriesCount) * 0.8f;
        float yOffset = plotArea.Top + (plotArea.Height / (float)points.Count * 0.1f);

        foreach (ChartPoint point in points)
        {
            float y = yOffset + seriesIndex * barHeight;
            float width = (float)((point.X - minX) / (maxX - minX)) * plotArea.Width;
            Rectangle barRect = new(plotArea.Left, (int)y, (int)width, (int)barHeight);
            using var brush = new SolidBrush(color);
            graphics.FillRectangle(brush, barRect);
            yOffset += barHeight + 2;
        }
    }

    private static Point MapPoint(ChartPoint point, Rectangle plotArea, double minX, double maxX, double minY, double maxY)
    {
        float x = plotArea.Left + (float)((point.X - minX) / (maxX - minX)) * plotArea.Width;
        float y = plotArea.Bottom - (float)((point.Y - minY) / (maxY - minY)) * plotArea.Height;
        return new Point((int)x, (int)y);
    }
}

/// <summary>
/// Represents a chart series with name and data points.
/// </summary>
[Description("Represents a chart series with name and data points.")]
public class ChartSeries
{
    /// <summary>Gets or sets the series name.</summary>
    [Description("Gets or sets the series name.")]
    public string Name { get; set; } = string.Empty;

    /// <summary>Gets or sets the data points.</summary>
    [Description("Gets or sets the data points.")]
    public IEnumerable<ChartPoint> Points { get; set; } = Array.Empty<ChartPoint>();
}

/// <summary>
/// Represents a chart data point.
/// </summary>
[Description("Represents a chart data point.")]
public class ChartPoint
{
    /// <summary>Gets or sets the X value.</summary>
    [Description("Gets or sets the X value.")]
    public double X { get; set; }

    /// <summary>Gets or sets the Y value.</summary>
    [Description("Gets or sets the Y value.")]
    public double Y { get; set; }
}
