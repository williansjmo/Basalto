using Basalto.Core.Controls;
using Microsoft.Maui.Controls;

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
        propertyChanged: OnVisualPropertyChanged);

    /// <summary>Identifies the <see cref="Max"/> bindable property.</summary>
    public static readonly BindableProperty MaxProperty = BindableProperty.Create(
        nameof(Max),
        typeof(int),
        typeof(Rating),
        5,
        propertyChanged: OnVisualPropertyChanged);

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

    private readonly Grid _starsGrid = new();
    private readonly Label _valueLabel = new() { HorizontalOptions = LayoutOptions.End, FontSize = 12 };
    private readonly Label _label = new() { IsVisible = false, FontAttributes = FontAttributes.Bold };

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

    /// <summary>Gets or sets the callback invoked when the selected value changes.</summary>
    public event EventHandler<double>? ValueChanged;

    /// <summary>Initializes a new instance of the <see cref="Rating"/> class.</summary>
    public Rating()
    {
        _starsGrid.ColumnSpacing = 4;
        _starsGrid.HorizontalOptions = LayoutOptions.Start;

        var layout = new VerticalStackLayout { Spacing = 6 };
        layout.Children.Add(_label);
        layout.Children.Add(_starsGrid);
        layout.Children.Add(_valueLabel);
        Content = layout;

        ThemeHelper.Attach(this, ApplyTheme);
        ApplyTheme();
    }

    private void ApplyTheme()
    {
        _label.Text = Label;
        _label.IsVisible = !string.IsNullOrEmpty(Label);
        _label.FontSize = 12;
        _label.TextColor = ThemeColors.OnSurfacePrimary;

        _starsGrid.ColumnDefinitions.Clear();
        _starsGrid.Children.Clear();

        var starSize = GetStarSize();
        var starGap = GetStarGap();

        for (int i = 1; i <= Max; i++)
        {
            _starsGrid.ColumnDefinitions.Add(new ColumnDefinition(GridLength.Auto));
            var star = new Label
            {
                Text = "★",
                FontSize = starSize,
                TextColor = GetStarColor(i),
                HorizontalOptions = LayoutOptions.Center,
                VerticalOptions = LayoutOptions.Center,
                Margin = new Thickness(starGap / 2, 0),
            };
            var tap = new TapGestureRecognizer();
            tap.Tapped += (_, _) =>
            {
                if (!IsEnabled) return;
                Value = i;
                ValueChanged?.Invoke(this, Value);
            };
            star.GestureRecognizers.Add(tap);
            _starsGrid.Add(star, i - 1, 0);
        }

        _valueLabel.Text = Value.ToString("F1", System.Globalization.CultureInfo.InvariantCulture);
        _valueLabel.TextColor = ThemeColors.OnSurfacePrimary;
    }

    private void OnValueChanged()
    {
        foreach (var child in _starsGrid.Children)
        {
            if (child is Label star)
            {
                var index = int.Parse(star.AutomationId ?? "0");
                star.TextColor = GetStarColor(index);
            }
        }
        _valueLabel.Text = Value.ToString("F1", System.Globalization.CultureInfo.InvariantCulture);
    }

    private Color GetStarColor(int index)
    {
        var enabled = IsEnabled;
        if (Value >= index) return ThemeColors.SelectionIndicator;
        if (Value > index - 1 && Value < index) return ThemeColors.SelectionIndicator.WithAlpha(0.5f);
        return enabled ? ThemeColors.BorderControl : ThemeColors.BorderHairline;
    }

    private double GetStarSize() => Size switch
    {
        RatingSize.Small => 24,
        RatingSize.Large => 40,
        _ => 32,
    };

    private double GetStarGap() => Size switch
    {
        RatingSize.Small => 4,
        RatingSize.Large => 8,
        _ => 6,
    };

    private static void OnVisualPropertyChanged(BindableObject bindable, object oldValue, object newValue)
    {
        var rating = (Rating)bindable;
        rating.ApplyTheme();
    }
}
