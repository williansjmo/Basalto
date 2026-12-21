using System.Text;
using Basalto.Core.Charts;
using Basalto.Maui.Rendering;
using Microsoft.Maui.Graphics;

namespace Basalto.Maui.Controls;

/// <summary>
/// A cartesian chart (line, area, column or bar) with axes, legend and title rendered from Basalto.Core layouts.
/// </summary>
public class Chart : GraphicsView, IDrawable
{
    /// <summary>Identifies the <see cref="Series"/> bindable property.</summary>
    public static readonly BindableProperty SeriesProperty = BindableProperty.Create(
        nameof(Series),
        typeof(IEnumerable<ChartSeries>),
        typeof(Chart),
        null,
        propertyChanged: OnVisualPropertyChanged);

    /// <summary>Identifies the <see cref="Kind"/> bindable property.</summary>
    public static readonly BindableProperty KindProperty = BindableProperty.Create(
        nameof(Kind),
        typeof(ChartKind),
        typeof(Chart),
        ChartKind.Line,
        propertyChanged: OnVisualPropertyChanged);

    /// <summary>Identifies the <see cref="IsStacked"/> bindable property.</summary>
    public static readonly BindableProperty IsStackedProperty = BindableProperty.Create(
        nameof(IsStacked),
        typeof(bool),
        typeof(Chart),
        false,
        propertyChanged: OnVisualPropertyChanged);

    /// <summary>Identifies the <see cref="Title"/> bindable property.</summary>
    public static readonly BindableProperty TitleProperty = BindableProperty.Create(
        nameof(Title),
        typeof(string),
        typeof(Chart),
        null,
        propertyChanged: OnVisualPropertyChanged);

    /// <summary>Initializes a new instance of the <see cref="Chart"/> class.</summary>
    public Chart()
    {
        Drawable = this;
        WidthRequest = 400;
        HeightRequest = 260;
        SizeChanged += (_, _) => RefreshGeometry();
        ThemeHelper.Attach(this, ApplyTheme);
    }

    /// <summary>Gets or sets the chart series data.</summary>
    public IEnumerable<ChartSeries>? Series
    {
        get => (IEnumerable<ChartSeries>?)GetValue(SeriesProperty);
        set => SetValue(SeriesProperty, value);
    }

    /// <summary>Gets or sets the chart kind (Line, Area, Column or Bar).</summary>
    public ChartKind Kind
    {
        get => (ChartKind)GetValue(KindProperty);
        set => SetValue(KindProperty, value);
    }

    /// <summary>Gets or sets whether series are stacked.</summary>
    public bool IsStacked
    {
        get => (bool)GetValue(IsStackedProperty);
        set => SetValue(IsStackedProperty, value);
    }

    /// <summary>Gets or sets the chart title.</summary>
    public string? Title
    {
        get => (string?)GetValue(TitleProperty);
        set => SetValue(TitleProperty, value);
    }

    /// <inheritdoc />
    public void Draw(ICanvas canvas, RectF dirtyRect)
    {
        ChartLayout? layout = CreateLayout(dirtyRect.Width, dirtyRect.Height);
        if (layout is null)
        {
            return;
        }

        try
        {
            MauiSceneRenderer.Draw(canvas, ChartSceneBuilder.Build(layout));
        }
        catch (ArgumentException)
        {
            // Invalid or degenerate dimensions are ignored until the next valid layout.
        }
    }

    private void ApplyTheme()
    {
        BackgroundColor = ThemeColors.SurfaceBase;
        UpdateSemantics();
        Invalidate();
    }

    private void RefreshGeometry()
    {
        UpdateSemantics();
        Invalidate();
    }

    private void UpdateSemantics()
    {
        double width = Width > 0 ? Width : 400;
        double height = Height > 0 ? Height : 260;
        ChartLayout? layout = CreateLayout(width, height);
        if (layout is null)
        {
            SemanticProperties.SetDescription(this, Title ?? "Chart");
            return;
        }

        try
        {
            ChartAccessibilitySummary summary = ChartAccessibilitySummary.Create(layout);
            SemanticProperties.SetDescription(this, BuildDescription(summary));
        }
        catch (ArgumentException)
        {
            SemanticProperties.SetDescription(this, Title ?? "Chart");
        }
    }

    private ChartLayout? CreateLayout(double width, double height)
    {
        if (Series is null || !double.IsFinite(width) || width <= 0 || !double.IsFinite(height) || height <= 0)
        {
            return null;
        }

        try
        {
            bool stacked = IsStacked && Kind != ChartKind.Line;
            string? title = string.IsNullOrWhiteSpace(Title) ? null : Title;
            var model = new ChartModel(Series, Kind, stacked, title);
            return ChartLayout.Create(model, width, height);
        }
        catch (ArgumentException)
        {
            return null;
        }
    }

    private static string BuildDescription(ChartAccessibilitySummary summary)
    {
        var builder = new StringBuilder();
        builder.Append(summary.Title).Append(". ").Append(summary.Description);
        if (summary.HasRows)
        {
            builder.Append(' ').Append(summary.TableCaption).Append(": ");
            builder.Append(string.Join(", ", summary.ColumnHeaders)).Append(". ");
            foreach (ChartTableRow row in summary.Rows)
            {
                builder.Append(row.Header).Append(": ").Append(string.Join(", ", row.Values)).Append(". ");
            }
        }

        return builder.ToString().Trim();
    }

    private static void OnVisualPropertyChanged(BindableObject bindable, object oldValue, object newValue)
    {
        ((Chart)bindable).ApplyTheme();
    }
}
