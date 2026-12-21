using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using Basalto.Core.Charts;

namespace Basalto.WinForms.Controls;

/// <summary>
/// A compact sparkline chart (line, area or column) without axes.
/// </summary>
[ToolboxItem(true)]
[Description("A compact sparkline chart (line, area or column) without axes.")]
public class Sparkline : Control
{
    private IEnumerable<double>? values;
    private SparklineKind kind = SparklineKind.Line;
    private double strokeWidth = 2;
    private double barGapRatio = 0.2;

    /// <summary>Gets or sets the sparkline values.</summary>
    [Description("Gets or sets the sparkline values.")]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public IEnumerable<double>? Values
    {
        get => values;
        set
        {
            values = value;
            Invalidate();
        }
    }

    /// <summary>Gets or sets the sparkline kind (Line, Area, Column).</summary>
    [Description("Gets or sets the sparkline kind (Line, Area, Column).")]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
    public SparklineKind Kind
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

    /// <summary>Gets or sets the stroke width for line and area sparklines.</summary>
    [Description("Gets or sets the stroke width for line and area sparklines.")]
    [DefaultValue(2.0)]
    public double StrokeWidth
    {
        get => strokeWidth;
        set
        {
            if (strokeWidth != value && value > 0)
            {
                strokeWidth = value;
                Invalidate();
            }
        }
    }

    /// <summary>Gets or sets the gap ratio between columns (0-1).</summary>
    [Description("Gets or sets the gap ratio between columns (0-1).")]
    [DefaultValue(0.2)]
    public double BarGapRatio
    {
        get => barGapRatio;
        set
        {
            if (barGapRatio != value && value is >= 0 and < 1)
            {
                barGapRatio = value;
                Invalidate();
            }
        }
    }

    /// <summary>Initializes a new instance of the <see cref="Sparkline"/> class.</summary>
    public Sparkline()
    {
        SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
        Size = new Size(160, 40);
        MinimumSize = new Size(40, 20);
    }

    /// <inheritdoc />
    protected override void OnPaint(PaintEventArgs e)
    {
        base.OnPaint(e);

        Graphics graphics = e.Graphics;
        graphics.SmoothingMode = SmoothingMode.AntiAlias;
        graphics.Clear(Parent?.BackColor ?? BasaltoTheme.SurfaceBase);

        if (values is null)
        {
            return;
        }

        var valueList = values.ToList();
        if (valueList.Count == 0)
        {
            return;
        }

        double minValue = valueList.Min();
        double maxValue = valueList.Max();
        if (minValue == maxValue)
        {
            minValue -= 1;
            maxValue += 1;
        }

        Color color = BasaltoTheme.AccentDefault;

        switch (kind)
        {
            case SparklineKind.Line:
                DrawLine(graphics, valueList, minValue, maxValue, color);
                break;
            case SparklineKind.Area:
                DrawArea(graphics, valueList, minValue, maxValue, color);
                break;
            case SparklineKind.Column:
                DrawColumns(graphics, valueList, minValue, maxValue, color);
                break;
        }
    }

    private void DrawLine(Graphics graphics, List<double> valueList, double minValue, double maxValue, Color color)
    {
        if (valueList.Count == 1)
        {
            using var brush = new SolidBrush(color);
            graphics.FillEllipse(brush, Width / 2.0f - (float)strokeWidth, Height / 2.0f - (float)strokeWidth, (float)strokeWidth * 2, (float)strokeWidth * 2);
            return;
        }

        var points = valueList
            .Select((v, i) => new Point(
                (int)(i / (double)(valueList.Count - 1) * (Width - 1)),
                (int)((1 - (v - minValue) / (maxValue - minValue)) * (Height - 1))))
            .ToArray();

        using var pen = new Pen(color, (float)strokeWidth) { LineJoin = LineJoin.Round };
        graphics.DrawLines(pen, points);
    }

    private void DrawArea(Graphics graphics, List<double> valueList, double minValue, double maxValue, Color color)
    {
        if (valueList.Count == 1)
        {
            using var brush = new SolidBrush(color);
            graphics.FillEllipse(brush, Width / 2.0f - (float)strokeWidth, Height / 2.0f - (float)strokeWidth, (float)strokeWidth * 2, (float)strokeWidth * 2);
            return;
        }

        var linePoints = valueList
            .Select((v, i) => new Point(
                (int)(i / (double)(valueList.Count - 1) * (Width - 1)),
                (int)((1 - (v - minValue) / (maxValue - minValue)) * (Height - 1))))
            .ToList();

        var areaPoints = new List<Point>(linePoints)
        {
            new(linePoints[^1].X, Height),
            new(linePoints[0].X, Height),
        };

        using var fillBrush = new SolidBrush(Color.FromArgb(51, color));
        graphics.FillPolygon(fillBrush, areaPoints.ToArray());

        using var pen = new Pen(color, (float)strokeWidth) { LineJoin = LineJoin.Round };
        graphics.DrawLines(pen, linePoints.ToArray());
    }

    private void DrawColumns(Graphics graphics, List<double> valueList, double minValue, double maxValue, Color color)
    {
        float slotWidth = Width / (float)valueList.Count;
        float barWidth = slotWidth * (float)(1 - barGapRatio);

        for (int i = 0; i < valueList.Count; i++)
        {
            double v = valueList[i];
            float height = (float)((v - minValue) / (maxValue - minValue)) * Height;
            if (height <= 0)
            {
                continue;
            }

            float x = i * slotWidth + (slotWidth - barWidth) / 2;
            Rectangle barRect = new((int)x, Height - (int)height, (int)barWidth, (int)height);
            using var brush = new SolidBrush(color);
            graphics.FillRectangle(brush, barRect);
        }
    }
}
