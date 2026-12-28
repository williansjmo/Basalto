using Basalto.Core.Controls;
using Microsoft.Maui.Controls;
using Microsoft.Maui.Controls.Shapes;
using Microsoft.Maui.Graphics;

namespace Basalto.Maui.Controls;

/// <summary>
/// A styled checkbox with checked, unchecked and indeterminate states and an optional label.
/// </summary>
public class CheckBox : ContentView
{
    /// <summary>Identifies the <see cref="IsChecked"/> bindable property.</summary>
    public static readonly BindableProperty IsCheckedProperty = BindableProperty.Create(
        nameof(IsChecked),
        typeof(bool?),
        typeof(CheckBox),
        false,
        BindingMode.TwoWay,
        propertyChanged: OnIsCheckedChanged);

    /// <summary>Identifies the <see cref="Label"/> bindable property.</summary>
    public static readonly BindableProperty LabelProperty = BindableProperty.Create(
        nameof(Label),
        typeof(string),
        typeof(CheckBox),
        null,
        propertyChanged: OnVisualPropertyChanged);

    /// <summary>Identifies the <see cref="Size"/> bindable property.</summary>
    public static readonly BindableProperty SizeProperty = BindableProperty.Create(
        nameof(Size),
        typeof(CheckBoxSize),
        typeof(CheckBox),
        CheckBoxSize.Medium,
        propertyChanged: OnVisualPropertyChanged);

    private readonly Border _box = new()
    {
        StrokeThickness = 2,
        StrokeShape = new RoundRectangle { CornerRadius = 4 },
        BackgroundColor = Colors.Transparent,
        HorizontalOptions = LayoutOptions.Start,
        VerticalOptions = LayoutOptions.Center,
    };
    private readonly Polyline _checkmark = new()
    {
        StrokeLineCap = PenLineCap.Round,
        StrokeLineJoin = PenLineJoin.Round,
        HorizontalOptions = LayoutOptions.Center,
        VerticalOptions = LayoutOptions.Center,
        IsVisible = false,
    };
    private readonly BoxView _indeterminateMark = new()
    {
        CornerRadius = 1,
        HorizontalOptions = LayoutOptions.Center,
        VerticalOptions = LayoutOptions.Center,
        IsVisible = false,
    };
    private readonly Label _label = new()
    {
        VerticalTextAlignment = TextAlignment.Center,
        LineBreakMode = LineBreakMode.WordWrap,
    };
    private readonly HorizontalStackLayout _layout;
    private bool _pointerOver;

    /// <summary>Initializes a new instance of the <see cref="CheckBox"/> class.</summary>
    public CheckBox()
    {
        var markHost = new Grid();
        markHost.Children.Add(_checkmark);
        markHost.Children.Add(_indeterminateMark);
        _box.Content = markHost;

        _layout = new HorizontalStackLayout
        {
            Spacing = 8,
            VerticalOptions = LayoutOptions.Center,
        };
        _layout.Children.Add(_box);
        _layout.Children.Add(_label);
        Content = _layout;

        var tap = new TapGestureRecognizer();
        tap.Tapped += (_, _) => Toggle();
        _layout.GestureRecognizers.Add(tap);

        var pointer = new PointerGestureRecognizer();
        pointer.PointerEntered += (_, _) =>
        {
            _pointerOver = true;
            ApplyTheme();
        };
        pointer.PointerExited += (_, _) =>
        {
            _pointerOver = false;
            ApplyTheme();
        };
        _layout.GestureRecognizers.Add(pointer);

        ThemeHelper.Attach(this, ApplyTheme);
        PropertyChanged += OnCheckBoxPropertyChanged;
        ApplyTheme();
    }

    /// <summary>Gets or sets the checked state (null represents the indeterminate state).</summary>
    public bool? IsChecked
    {
        get => (bool?)GetValue(IsCheckedProperty);
        set => SetValue(IsCheckedProperty, value);
    }

    /// <summary>Gets or sets the label text.</summary>
    public string? Label
    {
        get => (string?)GetValue(LabelProperty);
        set => SetValue(LabelProperty, value);
    }

    /// <summary>Gets or sets the size variant.</summary>
    public CheckBoxSize Size
    {
        get => (CheckBoxSize)GetValue(SizeProperty);
        set => SetValue(SizeProperty, value);
    }

    /// <summary>Gets or sets whether the checkbox is in the indeterminate state.</summary>
    public bool IsIndeterminate
    {
        get => IsChecked is null;
        set
        {
            if (value)
            {
                IsChecked = null;
            }
            else if (IsChecked is null)
            {
                IsChecked = false;
            }
        }
    }

    /// <summary>Occurs when <see cref="IsChecked"/> changes.</summary>
    public event EventHandler? IsCheckedChanged;

    private void Toggle()
    {
        if (!IsEnabled)
        {
            return;
        }

        IsChecked = IsChecked == true ? false : true;
    }

    private void ApplyTheme()
    {
        (double boxSize, double iconSize, double fontSize, double gap) = Size switch
        {
            CheckBoxSize.Small => (16d, 10d, 12d, 4d),
            CheckBoxSize.Large => (24d, 16d, 16d, 12d),
            _ => (20d, 14d, 14d, 8d),
        };

        bool enabled = IsEnabled;
        bool isChecked = IsChecked == true;
        bool isIndeterminate = IsChecked is null;

        _layout.Spacing = gap;
        _box.WidthRequest = boxSize;
        _box.HeightRequest = boxSize;
        _box.StrokeShape = new RoundRectangle { CornerRadius = Size == CheckBoxSize.Large ? 6 : 4 };

        MauiColor accent = ThemeColors.AccentDefault;
        MauiColor checkmarkColor = (isChecked || isIndeterminate) && !enabled
            ? ThemeColors.OnSurfaceDisabled
            : ThemeColors.OnAccent;
        MauiColor borderColor = enabled
            ? (_pointerOver ? ThemeColors.AccentHover : ThemeColors.BorderControl)
            : ThemeColors.BorderHairline;

        if (enabled && (isChecked || isIndeterminate))
        {
            borderColor = accent;
        }

        _box.Stroke = new SolidColorBrush(borderColor);
        _box.BackgroundColor = isChecked || isIndeterminate ? accent : Colors.Transparent;

        _checkmark.Stroke = new SolidColorBrush(checkmarkColor);
        _checkmark.StrokeThickness = Size == CheckBoxSize.Small ? 2 : Size == CheckBoxSize.Large ? 3 : 2.5;
        _checkmark.WidthRequest = iconSize;
        _checkmark.HeightRequest = iconSize;
        double pad = iconSize * 0.12;
        double inner = iconSize - pad * 2;
        _checkmark.Points.Clear();
        _checkmark.Points.Add(new Point(pad, pad + inner * 0.52));
        _checkmark.Points.Add(new Point(pad + inner * 0.36, pad + inner * 0.88));
        _checkmark.Points.Add(new Point(pad + inner, pad + inner * 0.14));
        _checkmark.IsVisible = isChecked && !isIndeterminate;

        _indeterminateMark.WidthRequest = iconSize;
        _indeterminateMark.HeightRequest = Math.Max(2, Size == CheckBoxSize.Large ? 3 : 2.5);
        _indeterminateMark.Color = checkmarkColor;
        _indeterminateMark.IsVisible = isIndeterminate;

        _label.Text = Label;
        _label.IsVisible = !string.IsNullOrEmpty(Label);
        _label.FontSize = fontSize;
        _label.TextColor = enabled ? ThemeColors.OnSurfacePrimary : ThemeColors.OnSurfaceDisabled;

        SemanticProperties.SetDescription(this, string.IsNullOrEmpty(Label) ? "Checkbox" : Label);
        SemanticProperties.SetHint(
            this,
            isIndeterminate ? "Indeterminate" : isChecked ? "Checked" : "Unchecked");
    }

    private void OnCheckBoxPropertyChanged(object? sender, System.ComponentModel.PropertyChangedEventArgs e)
    {
        if (e.PropertyName == IsEnabledProperty.PropertyName)
        {
            ApplyTheme();
        }
    }

    private static void OnIsCheckedChanged(BindableObject bindable, object oldValue, object newValue)
    {
        var checkBox = (CheckBox)bindable;
        checkBox.ApplyTheme();
        checkBox.IsCheckedChanged?.Invoke(checkBox, EventArgs.Empty);
    }

    private static void OnVisualPropertyChanged(BindableObject bindable, object oldValue, object newValue)
    {
        ((CheckBox)bindable).ApplyTheme();
    }
}
