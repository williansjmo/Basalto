using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace Basalto.WinForms.Controls;

/// <summary>
/// A donut (ring) chart with slices, legend and title.
/// </summary>
[ToolboxItem(true)]
[Description("A donut (ring) chart with slices, legend and title.")]
public class DonutChart : Control
{
    private IEnumerable<DonutSlice>? slices;
    private string? title;
    private double innerRadiusRatio = 0.6;
    private double gapDegrees;

    /// <summary>Gets or sets the chart slices data.</summary>
    [Description("Gets or sets the chart slices data.")]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public IEnumerable<DonutSlice>? Slices
    {
        get => slices;
        set
        {
            slices = value;
            Invalidate();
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

    /// <summary>Gets or sets the inner radius ratio (0-1).</summary>
    [Description("Gets or sets the inner radius ratio (0-1).")]
    [DefaultValue(0.6)]
    public double InnerRadiusRatio
    {
        get => innerRadiusRatio;
        set
        {
            if (innerRadiusRatio != value && value is > 0 and < 1)
            {
                innerRadiusRatio = value;
                Invalidate();
            }
        }
    }

    /// <summary>Gets or sets the gap between slices in degrees.</summary>
    [Description("Gets or sets the gap between slices in degrees.")]
    [DefaultValue(0.0)]
    public double GapDegrees
    {
        get => gapDegrees;
        set
        {
            if (gapDegrees != value && value is >= 0 and < 360)
            {
                gapDegrees = value;
                Invalidate();
            }
        }
    }

    /// <summary>Initializes a new instance of the <see cref="DonutChart"/> class.</summary>
    public DonutChart()
    {
        SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
        Size = new Size(300, 300);
        MinimumSize = new Size(150, 150);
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

        if (slices is null)
        {
            return;
        }

        var sliceList = slices.ToList();
        if (sliceList.Count == 0)
        {
            return;
        }

        double total = sliceList.Sum(s => s.Value);
        if (total <= 0)
        {
            return;
        }

        // Calculate ring dimensions
        int ringSize = Math.Min(Width - 20, Height - titleHeight - 20);
        int centerX = Width / 2;
        int centerY = titleHeight + (Height - titleHeight) / 2;
        int outerRadius = ringSize / 2;
        int innerRadius = (int)(outerRadius * innerRadiusRatio);

        Color[] sliceColors =
        [
            BasaltoTheme.AccentDefault,
            Color.FromArgb(14, 116, 144),
            Color.FromArgb(4, 120, 87),
            Color.FromArgb(180, 83, 9),
            Color.FromArgb(190, 18, 60),
            Color.FromArgb(109, 40, 217),
        ];

        float startAngle = -90;
        for (int i = 0; i < sliceList.Count; i++)
        {
            DonutSlice slice = sliceList[i];
            float sweepAngle = (float)(slice.Value / total * 360);
            Color color = sliceColors[i % sliceColors.Length];

            // Draw slice
            using var path = new GraphicsPath();
            path.AddArc(
                centerX - outerRadius,
                centerY - outerRadius,
                outerRadius * 2,
                outerRadius * 2,
                startAngle + (float)gapDegrees / 2,
                sweepAngle - (float)gapDegrees);
            if (innerRadius > 0)
            {
                path.AddArc(
                    centerX - innerRadius,
                    centerY - innerRadius,
                    innerRadius * 2,
                    innerRadius * 2,
                    startAngle + sweepAngle - (float)gapDegrees / 2,
                    -(sweepAngle - (float)gapDegrees));
            }
            path.CloseFigure();

            using var brush = new SolidBrush(color);
            graphics.FillPath(brush, path);

            startAngle += sweepAngle;
        }

        // Draw legend
        DrawLegend(graphics, sliceList, sliceColors, titleHeight);
    }

    private void DrawLegend(Graphics graphics, List<DonutSlice> sliceList, Color[] sliceColors, int titleHeight)
    {
        int legendY = Height - 20 - (sliceList.Count * 16);
        if (legendY < titleHeight)
        {
            return;
        }

        using var legendFont = new Font(Font.FontFamily, Font.Size, Font.Style);
        for (int i = 0; i < sliceList.Count; i++)
        {
            DonutSlice slice = sliceList[i];
            Color color = sliceColors[i % sliceColors.Length];

            // Draw color swatch
            using var brush = new SolidBrush(color);
            graphics.FillRectangle(brush, 10, legendY + (i * 16) + 2, 10, 10);

            // Draw label
            TextRenderer.DrawText(
                graphics,
                $"{slice.Label} ({slice.Value})",
                legendFont,
                new Rectangle(26, legendY + (i * 16), Width - 36, 16),
                BasaltoTheme.OnSurfacePrimary,
                TextFormatFlags.Left | TextFormatFlags.VerticalCenter);
        }
    }
}

/// <summary>
/// Represents a donut chart slice with label and value.
/// </summary>
[Description("Represents a donut chart slice with label and value.")]
public class DonutSlice
{
    /// <summary>Gets or sets the slice label.</summary>
    [Description("Gets or sets the slice label.")]
    public string Label { get; set; } = string.Empty;

    /// <summary>Gets or sets the slice value.</summary>
    [Description("Gets or sets the slice value.")]
    public double Value { get; set; }
}
