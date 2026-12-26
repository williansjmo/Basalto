using System;
using Basalto.Core.Controls;
using Microsoft.Maui.Controls;
using Microsoft.Maui.Controls.Shapes;
using Microsoft.Maui.Graphics;

namespace Basalto.Maui.Controls;

/// <summary>
/// A file input wrapping the native <see cref="Microsoft.Maui.Storage.FilePicker"/> with Basalto theming,
/// label/helper/error text and file name display.
/// </summary>
public class FileInput : ContentView
{
    /// <summary>Identifies the <see cref="Value"/> bindable property.</summary>
    public static readonly BindableProperty ValueProperty = BindableProperty.Create(
        nameof(Value),
        typeof(string),
        typeof(FileInput),
        null,
        BindingMode.TwoWay,
        propertyChanged: OnValueChanged);

    /// <summary>Identifies the <see cref="Label"/> bindable property.</summary>
    public static readonly BindableProperty LabelProperty = BindableProperty.Create(
        nameof(Label),
        typeof(string),
        typeof(FileInput),
        null,
        propertyChanged: OnVisualPropertyChanged);

    /// <summary>Identifies the <see cref="HelperText"/> bindable property.</summary>
    public static readonly BindableProperty HelperTextProperty = BindableProperty.Create(
        nameof(HelperText),
        typeof(string),
        typeof(FileInput),
        null,
        propertyChanged: OnVisualPropertyChanged);

    /// <summary>Identifies the <see cref="ErrorText"/> bindable property.</summary>
    public static readonly BindableProperty ErrorTextProperty = BindableProperty.Create(
        nameof(ErrorText),
        typeof(string),
        typeof(FileInput),
        null,
        propertyChanged: OnVisualPropertyChanged);

    /// <summary>Identifies the <see cref="Placeholder"/> bindable property.</summary>
    public static readonly BindableProperty PlaceholderProperty = BindableProperty.Create(
        nameof(Placeholder),
        typeof(string),
        typeof(FileInput),
        "Seleccionar archivo",
        propertyChanged: OnVisualPropertyChanged);

    /// <summary>Identifies the <see cref="IsReadOnly"/> bindable property.</summary>
    public static readonly BindableProperty IsReadOnlyProperty = BindableProperty.Create(
        nameof(IsReadOnly),
        typeof(bool),
        typeof(FileInput),
        false,
        propertyChanged: OnVisualPropertyChanged);

    /// <summary>Identifies the <see cref="Required"/> bindable property.</summary>
    public static readonly BindableProperty RequiredProperty = BindableProperty.Create(
        nameof(Required),
        typeof(bool),
        typeof(FileInput),
        false,
        propertyChanged: OnVisualPropertyChanged);

    private readonly Label _label = new() { IsVisible = false, FontAttributes = FontAttributes.Bold };
    private readonly Border _border = new()
    {
        StrokeShape = new RoundRectangle { CornerRadius = 10 },
        StrokeThickness = 1,
        StrokeDashArray = new DoubleCollection { 4, 3 },
        Padding = new Thickness(14, 12),
    };
    private readonly Polyline _arrowHead = new()
    {
        StrokeThickness = 2,
        StrokeLineCap = PenLineCap.Round,
        StrokeLineJoin = PenLineJoin.Round,
        Points = new PointCollection { new Point(7, 9), new Point(12, 4), new Point(17, 9) },
    };
    private readonly Polyline _arrowStem = new()
    {
        StrokeThickness = 2,
        StrokeLineCap = PenLineCap.Round,
        Points = new PointCollection { new Point(12, 4), new Point(12, 16) },
    };
    private readonly Polyline _tray = new()
    {
        StrokeThickness = 2,
        StrokeLineCap = PenLineCap.Round,
        StrokeLineJoin = PenLineJoin.Round,
        Points = new PointCollection { new Point(4, 15), new Point(4, 20), new Point(20, 20), new Point(20, 15) },
    };
    private readonly Label _fileNameLabel = new()
    {
        FontSize = 14,
        LineBreakMode = LineBreakMode.TailTruncation,
        VerticalTextAlignment = TextAlignment.Center,
        HorizontalOptions = LayoutOptions.Fill,
    };
    private readonly Button _browseButton = new()
    {
        Text = "Examinar...",
        Variant = ButtonVariant.Secondary,
        Size = ButtonSize.Small,
        HorizontalOptions = LayoutOptions.End,
        VerticalOptions = LayoutOptions.Center,
    };
    private readonly Label _helperLabel = new() { IsVisible = false, FontSize = 12 };
    private readonly Label _errorLabel = new() { IsVisible = false, FontSize = 12 };
    private bool _hovered;

    /// <summary>Gets or sets the selected file name.</summary>
    public string? Value
    {
        get => (string?)GetValue(ValueProperty);
        set => SetValue(ValueProperty, value);
    }

    /// <summary>Gets or sets the associated label text.</summary>
    public string? Label
    {
        get => (string?)GetValue(LabelProperty);
        set => SetValue(LabelProperty, value);
    }

    /// <summary>Gets or sets optional helper text shown below the input.</summary>
    public string? HelperText
    {
        get => (string?)GetValue(HelperTextProperty);
        set => SetValue(HelperTextProperty, value);
    }

    /// <summary>Gets or sets optional error text. When set, the input enters the error state.</summary>
    public string? ErrorText
    {
        get => (string?)GetValue(ErrorTextProperty);
        set => SetValue(ErrorTextProperty, value);
    }

    /// <summary>Gets or sets the placeholder text.</summary>
    public string Placeholder
    {
        get => (string)GetValue(PlaceholderProperty);
        set => SetValue(PlaceholderProperty, value);
    }

    /// <summary>Gets or sets whether the input is read-only.</summary>
    public bool IsReadOnly
    {
        get => (bool)GetValue(IsReadOnlyProperty);
        set => SetValue(IsReadOnlyProperty, value);
    }

    /// <summary>Gets or sets whether the field is required.</summary>
    public bool Required
    {
        get => (bool)GetValue(RequiredProperty);
        set => SetValue(RequiredProperty, value);
    }

    /// <summary>Gets or sets the callback invoked when the selected value changes.</summary>
    public event EventHandler<string?>? ValueChanged;

    /// <summary>Initializes a new instance of the <see cref="FileInput"/> class.</summary>
    public FileInput()
    {
        _browseButton.Clicked += async (_, _) =>
        {
            if (!IsEnabled || IsReadOnly)
            {
                return;
            }

            try
            {
                var result = await FilePicker.PickAsync(new PickOptions { PickerTitle = "Seleccionar archivo" });
                if (result != null)
                {
                    Value = result.FullPath;
                }
            }
            catch
            {
                // FilePicker not supported or cancelled on this platform
            }
        };

        var iconHost = new Grid
        {
            WidthRequest = 24,
            HeightRequest = 24,
            VerticalOptions = LayoutOptions.Center,
        };
        iconHost.Children.Add(_arrowHead);
        iconHost.Children.Add(_arrowStem);
        iconHost.Children.Add(_tray);

        var inputRow = new Grid
        {
            ColumnDefinitions =
            {
                new ColumnDefinition(GridLength.Auto),
                new ColumnDefinition(GridLength.Star),
                new ColumnDefinition(GridLength.Auto),
            },
            ColumnSpacing = 10,
        };
        inputRow.Add(iconHost, 0, 0);
        inputRow.Add(_fileNameLabel, 1, 0);
        inputRow.Add(_browseButton, 2, 0);

        var pointer = new PointerGestureRecognizer();
        pointer.PointerEntered += (_, _) =>
        {
            _hovered = true;
            ApplyTheme();
        };
        pointer.PointerExited += (_, _) =>
        {
            _hovered = false;
            ApplyTheme();
        };
        _border.GestureRecognizers.Add(pointer);

        var layout = new VerticalStackLayout { Spacing = 6 };
        layout.Children.Add(_label);
        layout.Children.Add(_border);
        layout.Children.Add(_helperLabel);
        layout.Children.Add(_errorLabel);
        Content = layout;

        _border.Content = inputRow;

        ThemeHelper.Attach(this, ApplyTheme);
        PropertyChanged += OnFileInputPropertyChanged;
        ApplyTheme();
    }

    private void ApplyTheme()
    {
        string? labelText = string.IsNullOrEmpty(Label) ? null : Required ? Label + " *" : Label;
        _label.Text = labelText;
        _label.IsVisible = labelText is not null;
        _label.FontSize = 12;

        bool enabled = IsEnabled;
        bool hasError = !string.IsNullOrEmpty(ErrorText);
        bool interactive = enabled && !IsReadOnly;
        _label.TextColor = enabled ? ThemeColors.OnSurfacePrimary : ThemeColors.OnSurfaceDisabled;

        bool hasValue = !string.IsNullOrEmpty(Value);
        _fileNameLabel.Text = hasValue ? Value : Placeholder;
        _fileNameLabel.TextColor = !enabled
            ? ThemeColors.OnSurfaceDisabled
            : hasValue && !IsReadOnly
                ? ThemeColors.OnSurfacePrimary
                : ThemeColors.OnSurfaceSecondary;

        Color iconColor = enabled ? ThemeColors.OnSurfaceSecondary : ThemeColors.OnSurfaceDisabled;
        _arrowHead.Stroke = new SolidColorBrush(iconColor);
        _arrowStem.Stroke = new SolidColorBrush(iconColor);
        _tray.Stroke = new SolidColorBrush(iconColor);

        _browseButton.IsEnabled = interactive;

        _border.BackgroundColor = interactive ? ThemeColors.SurfaceRaised : ThemeColors.SurfaceSunken;
        _border.Stroke = new SolidColorBrush(
            !interactive
                ? ThemeColors.BorderHairline
                : hasError
                    ? ThemeColors.DangerDefault
                    : _hovered
                        ? ThemeColors.BorderStrong
                        : ThemeColors.BorderControl);
        _border.StrokeThickness = hasError ? 2 : 1;

        _helperLabel.Text = HelperText;
        _helperLabel.IsVisible = !hasError && !string.IsNullOrEmpty(HelperText);
        _helperLabel.TextColor = enabled ? ThemeColors.OnSurfaceSecondary : ThemeColors.OnSurfaceDisabled;

        _errorLabel.Text = ErrorText;
        _errorLabel.IsVisible = hasError;
        _errorLabel.TextColor = enabled ? ThemeColors.DangerDefault : ThemeColors.OnSurfaceDisabled;

        SemanticProperties.SetDescription(_border, string.IsNullOrEmpty(labelText) ? string.Empty : labelText);
        SemanticProperties.SetHint(_border, Required ? "Required" : IsReadOnly ? "Read only" : string.Empty);
    }

    private void OnFileInputPropertyChanged(object? sender, System.ComponentModel.PropertyChangedEventArgs e)
    {
        if (e.PropertyName == IsEnabledProperty.PropertyName)
        {
            ApplyTheme();
        }
    }

    private static void OnValueChanged(BindableObject bindable, object oldValue, object newValue)
    {
        var fileInput = (FileInput)bindable;
        fileInput.ApplyTheme();
        fileInput.ValueChanged?.Invoke(fileInput, newValue as string);
    }

    private static void OnVisualPropertyChanged(BindableObject bindable, object oldValue, object newValue)
    {
        ((FileInput)bindable).ApplyTheme();
    }
}
