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

    /// <summary>
    /// Línea del estado indeterminado. Igual que el Path del WPF
    /// (<c>M 5 12 L 19 12</c>, caps redondos): un Polyline de dos puntos, no un BoxView,
    /// para que los extremos queden redondeados.
    /// </summary>
    private readonly Polyline _indeterminateMark = new()
    {
        StrokeLineCap = PenLineCap.Round,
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
            // icono = area de contenido del box (box - 4), igual que el svg del CSS
            // (position:absolute + inset:0 dentro de un box border-box).
            CheckBoxSize.Small => (16d, 12d, 12d, 4d),
            CheckBoxSize.Large => (24d, 20d, 16d, 12d),
            _ => (20d, 16d, 14d, 8d),
        };

        bool enabled = IsEnabled;
        bool isChecked = IsChecked == true;
        bool isIndeterminate = IsChecked is null;

        _layout.Spacing = gap;
        _box.WidthRequest = boxSize;
        _box.HeightRequest = boxSize;
        // checkbox.radius = radius.sm = 6 en todos los tamaños (CSS, WPF y WinForms).
        _box.StrokeShape = new RoundRectangle { CornerRadius = 6 };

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
        // Puntos del polyline del CSS (20 6, 9 17, 4 12) sobre un viewBox de 24,
        // escalados al tamano del icono.
        double k = iconSize / 24d;
        _checkmark.Points.Clear();
        _checkmark.Points.Add(new Point(20 * k, 6 * k));
        _checkmark.Points.Add(new Point(9 * k, 17 * k));
        _checkmark.Points.Add(new Point(4 * k, 12 * k));
        _checkmark.IsVisible = isChecked && !isIndeterminate;

        _indeterminateMark.Stroke = new SolidColorBrush(checkmarkColor);
        _indeterminateMark.StrokeThickness = Size == CheckBoxSize.Large ? 3 : 2.5;
        _indeterminateMark.WidthRequest = iconSize;
        _indeterminateMark.HeightRequest = iconSize;
        _indeterminateMark.Points.Clear();
        _indeterminateMark.Points.Add(new Point(iconSize * 5 / 24, iconSize / 2));
        _indeterminateMark.Points.Add(new Point(iconSize * 19 / 24, iconSize / 2));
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
