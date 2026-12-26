using System;
using System.Collections.Generic;
using System.Globalization;
using Basalto.Core.Controls;
using Microsoft.Maui.Controls;
using Microsoft.Maui.Controls.Shapes;
using Microsoft.Maui.Graphics;

namespace Basalto.Maui.Controls;

/// <summary>
/// A rating control with star-based input, styled with Basalto theming.
/// </summary>
public class Rating : ContentView
{
    /// <summary>Identifies the <see cref="Value"/> bindable property.</summary>
    public static readonly BindableProperty ValueProperty = BindableProperty.Create(
        nameof(Value),
        typeof(double),
        typeof(Rating),
        0.0,
        BindingMode.TwoWay,
        propertyChanged: OnValueChanged);

    /// <summary>Identifies the <see cref="Max"/> bindable property.</summary>
    public static readonly BindableProperty MaxProperty = BindableProperty.Create(
        nameof(Max),
        typeof(int),
        typeof(Rating),
        5,
        propertyChanged: OnMaxChanged);

    /// <summary>Identifies the <see cref="Size"/> bindable property.</summary>
    public static readonly BindableProperty SizeProperty = BindableProperty.Create(
        nameof(Size),
        typeof(RatingSize),
        typeof(Rating),
        RatingSize.Medium,
        propertyChanged: OnVisualPropertyChanged);

    /// <summary>Identifies the <see cref="Label"/> bindable property.</summary>
    public static readonly BindableProperty LabelProperty = BindableProperty.Create(
        nameof(Label),
        typeof(string),
        typeof(Rating),
        null,
        propertyChanged: OnVisualPropertyChanged);

    /// <summary>Identifies the <see cref="IsReadOnly"/> bindable property.</summary>
    public static readonly BindableProperty IsReadOnlyProperty = BindableProperty.Create(
        nameof(IsReadOnly),
        typeof(bool),
        typeof(Rating),
        false,
        propertyChanged: OnVisualPropertyChanged);

    private readonly HorizontalStackLayout _starsGrid = new() { HorizontalOptions = LayoutOptions.Start };
    private readonly Label _valueLabel = new() { FontSize = 12 };
    private readonly Label _label = new() { IsVisible = false, FontAttributes = FontAttributes.Bold };
    private readonly List<StarVisual> _stars = [];
    private int _hoveredIndex;

    /// <summary>Gets or sets the current rating value (0 to Max).</summary>
    public double Value
    {
        get => (double)GetValue(ValueProperty);
        set => SetValue(ValueProperty, value);
    }

    /// <summary>Gets or sets the maximum number of stars.</summary>
    public int Max
    {
        get => (int)GetValue(MaxProperty);
        set => SetValue(MaxProperty, value);
    }

    /// <summary>Gets or sets the visual density.</summary>
    public RatingSize Size
    {
        get => (RatingSize)GetValue(SizeProperty);
        set => SetValue(SizeProperty, value);
    }

    /// <summary>Gets or sets the associated label text.</summary>
    public string? Label
    {
        get => (string?)GetValue(LabelProperty);
        set => SetValue(LabelProperty, value);
    }

    /// <summary>Gets or sets whether the rating is read-only.</summary>
    public bool IsReadOnly
    {
        get => (bool)GetValue(IsReadOnlyProperty);
        set => SetValue(IsReadOnlyProperty, value);
    }

    /// <summary>Gets or sets the callback invoked when the selected value changes.</summary>
    public event EventHandler<double>? ValueChanged;

    /// <summary>Initializes a new instance of the <see cref="Rating"/> class.</summary>
    public Rating()
    {
        var layout = new VerticalStackLayout { Spacing = 6 };
        layout.Children.Add(_label);
        layout.Children.Add(_starsGrid);
        layout.Children.Add(_valueLabel);
        Content = layout;

        ThemeHelper.Attach(this, ApplyTheme);
        PropertyChanged += OnRatingPropertyChanged;
        ApplyTheme();
    }

    private void ApplyTheme()
    {
        bool enabled = IsEnabled;
        double starSize = GetStarSize();

        _label.Text = Label;
        _label.IsVisible = !string.IsNullOrEmpty(Label);
        _label.FontSize = 12;
        _label.TextColor = enabled ? ThemeColors.OnSurfacePrimary : ThemeColors.OnSurfaceDisabled;

        EnsureStars(starSize);
        _starsGrid.Spacing = 4;

        foreach (StarVisual star in _stars)
        {
            star.Host.WidthRequest = starSize;
            star.Host.HeightRequest = starSize;
            star.Empty.WidthRequest = starSize;
            star.Empty.HeightRequest = starSize;
            star.Fill.WidthRequest = starSize;
            star.Fill.HeightRequest = starSize;
        }

        UpdateStarColors();

        _valueLabel.Text = Value.ToString("F1", CultureInfo.InvariantCulture);
        _valueLabel.TextColor = enabled ? ThemeColors.OnSurfacePrimary : ThemeColors.OnSurfaceDisabled;

        SemanticProperties.SetDescription(_starsGrid, string.IsNullOrEmpty(Label) ? "Rating" : Label);
        SemanticProperties.SetHint(_starsGrid, Value.ToString("F1", CultureInfo.InvariantCulture));
    }

    private void EnsureStars(double starSize)
    {
        int count = Math.Max(0, Max);
        if (_stars.Count == count)
        {
            return;
        }

        _starsGrid.Children.Clear();
        _stars.Clear();

        for (int i = 1; i <= count; i++)
        {
            int index = i;
            var host = new Grid
            {
                WidthRequest = starSize,
                HeightRequest = starSize,
                HorizontalOptions = LayoutOptions.Center,
                VerticalOptions = LayoutOptions.Center,
            };

            PointCollection points = BuildStarPoints();
            var empty = new Polygon
            {
                Points = points,
                StrokeThickness = 0,
                Aspect = Stretch.Uniform,
                WidthRequest = starSize,
                HeightRequest = starSize,
                HorizontalOptions = LayoutOptions.Center,
                VerticalOptions = LayoutOptions.Center,
            };
            var fill = new Polygon
            {
                Points = points,
                StrokeThickness = 0,
                Aspect = Stretch.Uniform,
                WidthRequest = starSize,
                HeightRequest = starSize,
                HorizontalOptions = LayoutOptions.Center,
                VerticalOptions = LayoutOptions.Center,
            };

            host.Children.Add(empty);
            host.Children.Add(fill);

            var tap = new TapGestureRecognizer();
            tap.Tapped += (_, _) =>
            {
                if (!IsEnabled || IsReadOnly)
                {
                    return;
                }

                Value = index;
            };
            host.GestureRecognizers.Add(tap);

            var pointer = new PointerGestureRecognizer();
            pointer.PointerEntered += (_, _) =>
            {
                if (!IsEnabled || IsReadOnly)
                {
                    return;
                }

                _hoveredIndex = index;
                UpdateStarColors();
            };
            pointer.PointerExited += (_, _) =>
            {
                if (_hoveredIndex == index)
                {
                    _hoveredIndex = 0;
                    UpdateStarColors();
                }
            };
            host.GestureRecognizers.Add(pointer);

            _stars.Add(new StarVisual(index, host, empty, fill));
            _starsGrid.Children.Add(host);
        }
    }

    private void UpdateStarColors()
    {
        bool enabled = IsEnabled;
        bool readOnly = IsReadOnly;
        double starSize = GetStarSize();

        foreach (StarVisual star in _stars)
        {
            bool filled = Value >= star.Index;
            bool half = Value > star.Index - 1 && Value < star.Index;
            bool hovered = enabled && !readOnly && _hoveredIndex == star.Index;

            Color valueColor = enabled ? ThemeColors.SelectionIndicator : ThemeColors.OnSurfaceDisabled;
            Color emptyColor = !enabled
                ? ThemeColors.OnSurfaceDisabled
                : hovered && !filled
                    ? ThemeColors.AccentHover
                    : ThemeColors.BorderHairline;

            star.Empty.Fill = new SolidColorBrush(emptyColor);
            star.Fill.Fill = new SolidColorBrush(valueColor);
            star.Fill.IsVisible = filled || half;
            star.Fill.Clip = half
                ? new RectangleGeometry(new Rect(0, 0, starSize / 2, starSize))
                : null;
        }
    }

    private static PointCollection BuildStarPoints()
    {
        var points = new PointCollection();
        const double center = 12;
        const double outerRadius = 10;
        const double innerRadius = 4.4;
        for (int i = 0; i < 10; i++)
        {
            double angle = (-90 + (i * 36)) * Math.PI / 180;
            double radius = i % 2 == 0 ? outerRadius : innerRadius;
            points.Add(new Point(center + (radius * Math.Cos(angle)), center + (radius * Math.Sin(angle))));
        }

        return points;
    }

    private double GetStarSize() => Size switch
    {
        RatingSize.Small => 16,
        RatingSize.Large => 32,
        _ => 24,
    };

    private void OnRatingPropertyChanged(object? sender, System.ComponentModel.PropertyChangedEventArgs e)
    {
        if (e.PropertyName == IsEnabledProperty.PropertyName)
        {
            ApplyTheme();
        }
    }

    private static void OnValueChanged(BindableObject bindable, object oldValue, object newValue)
    {
        var rating = (Rating)bindable;
        double value = (double)newValue;
        double clamped = Math.Clamp(value, 0, Math.Max(0, rating.Max));
        if (Math.Abs(clamped - value) > 0.0001)
        {
            rating.Value = clamped;
            return;
        }

        rating.ApplyTheme();
        rating.ValueChanged?.Invoke(rating, value);
    }

    private static void OnMaxChanged(BindableObject bindable, object oldValue, object newValue)
    {
        var rating = (Rating)bindable;
        double clamped = Math.Clamp(rating.Value, 0, Math.Max(0, rating.Max));
        if (Math.Abs(clamped - rating.Value) > 0.0001)
        {
            rating.Value = clamped;
            return;
        }

        rating.ApplyTheme();
    }

    private static void OnVisualPropertyChanged(BindableObject bindable, object oldValue, object newValue)
    {
        var rating = (Rating)bindable;
        rating.ApplyTheme();
    }

    private sealed record StarVisual(int Index, Grid Host, Polygon Empty, Polygon Fill);
}
