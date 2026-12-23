using Basalto.Core.Controls;
using Microsoft.Maui.Controls;
using Microsoft.Maui.Controls.Shapes;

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
        propertyChanged: OnVisualPropertyChanged);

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

    private readonly Label _label = new() { IsVisible = false, FontAttributes = FontAttributes.Bold };
    private readonly Border _border = new()
    {
        StrokeShape = new RoundRectangle { CornerRadius = 10 },
        StrokeThickness = 1,
        Padding = new Thickness(10, 0),
    };
    private readonly Entry _fileNameEntry = new() { IsReadOnly = true, HorizontalOptions = LayoutOptions.Fill };
    private readonly Button _browseButton = new()
    {
        Text = "Examinar...",
        WidthRequest = 90,
        HorizontalOptions = LayoutOptions.End,
    };
    private readonly Label _helperLabel = new() { IsVisible = false, FontSize = 12 };
    private readonly Label _errorLabel = new() { IsVisible = false, FontSize = 12 };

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

    /// <summary>Gets or sets the callback invoked when the selected value changes.</summary>
    public event EventHandler<string?>? ValueChanged;

    /// <summary>Initializes a new instance of the <see cref="FileInput"/> class.</summary>
    public FileInput()
    {
        _browseButton.Clicked += async (_, _) =>
        {
            if (!IsEnabled || IsReadOnly) return;
            try
            {
                var result = await FilePicker.PickAsync(new PickOptions { PickerTitle = "Seleccionar archivo" });
                if (result != null)
                {
                    Value = result.FullPath;
                    ValueChanged?.Invoke(this, Value);
                }
            }
            catch
            {
                // FilePicker not supported or cancelled on this platform
            }
        };

        var inputRow = new Grid
        {
            ColumnDefinitions =
            {
                new ColumnDefinition(GridLength.Star),
                new ColumnDefinition(GridLength.Auto),
            },
            ColumnSpacing = 8,
        };
        inputRow.Add(_fileNameEntry, 0, 0);
        inputRow.Add(_browseButton, 1, 0);

        var layout = new VerticalStackLayout { Spacing = 6 };
        layout.Children.Add(_label);
        layout.Children.Add(_border);
        layout.Children.Add(_helperLabel);
        layout.Children.Add(_errorLabel);
        Content = layout;

        _border.Content = inputRow;

        ThemeHelper.Attach(this, ApplyTheme);
        ApplyTheme();
    }

    private void ApplyTheme()
    {
        _label.Text = Label;
        _label.IsVisible = !string.IsNullOrEmpty(Label);
        _label.FontSize = 12;
        _label.TextColor = ThemeColors.OnSurfacePrimary;

        bool enabled = IsEnabled;
        bool hasError = !string.IsNullOrEmpty(ErrorText);

        _fileNameEntry.Text = string.IsNullOrEmpty(Value) ? Placeholder : Value;
        _fileNameEntry.IsReadOnly = true;
        _fileNameEntry.IsEnabled = enabled;
        _fileNameEntry.TextColor = string.IsNullOrEmpty(Value) ? ThemeColors.OnSurfaceSecondary : ThemeColors.OnSurfacePrimary;
        _browseButton.IsEnabled = enabled && !IsReadOnly;

        _border.BackgroundColor = enabled ? ThemeColors.SurfaceRaised : ThemeColors.SurfaceSunken;
        _border.Stroke = new SolidColorBrush(
            !enabled ? ThemeColors.BorderHairline : hasError ? ThemeColors.DangerDefault : ThemeColors.BorderControl);
        _border.StrokeThickness = hasError ? 2 : 1;

        _helperLabel.Text = HelperText;
        _helperLabel.IsVisible = !hasError && !string.IsNullOrEmpty(HelperText);
        _helperLabel.TextColor = ThemeColors.OnSurfaceSecondary;

        _errorLabel.Text = ErrorText;
        _errorLabel.IsVisible = hasError;
        _errorLabel.TextColor = ThemeColors.DangerDefault;

        SemanticProperties.SetDescription(_fileNameEntry, string.IsNullOrEmpty(Label) ? string.Empty : Label);
        SemanticProperties.SetHint(_fileNameEntry, string.Empty);
    }

    private static void OnVisualPropertyChanged(BindableObject bindable, object oldValue, object newValue)
    {
        var fileInput = (FileInput)bindable;
        fileInput.ApplyTheme();
    }
}
