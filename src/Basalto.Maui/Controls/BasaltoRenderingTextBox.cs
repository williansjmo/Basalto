using Basalto.Core.Rendering;
using Basalto.Maui.Rendering;
using Basalto.Rendering;
using Basalto.Rendering.VisualBuilders;
using Microsoft.Maui.Controls;
using Microsoft.Maui.Graphics;

namespace Basalto.Maui.Controls;

/// <summary>
/// Control piloto de cuadro de texto para .NET MAUI que renderiza su croma (fondo, borde,
/// etiqueta, helper, error, anillo de foco) mediante la <em>display list</em> compartida de
/// <see cref="Basalto.Rendering"/>, y delega la edición a un <see cref="Entry"/> nativo
/// de MAUI (ADR 0002). Sirve de prueba de concepto para la migración de controles nativos al
/// display list compartido (Fase 2 de ADR 0007).
/// </summary>
public class BasaltoRenderingTextBox : ContentView
{
    private readonly MauiRenderingSurface _surface = new();
    private readonly Entry _innerEntry = new();

    /// <summary>Identifies the <see cref="Text"/> bindable property.</summary>
    public static readonly BindableProperty TextProperty = BindableProperty.Create(
        nameof(Text),
        typeof(string),
        typeof(BasaltoRenderingTextBox),
        string.Empty,
        propertyChanged: OnVisualPropertyChanged);

    /// <summary>Gets or sets the text content.</summary>
    public string Text
    {
        get => (string)GetValue(TextProperty);
        set => SetValue(TextProperty, value);
    }

    /// <summary>Identifies the <see cref="Label"/> bindable property.</summary>
    public static readonly BindableProperty LabelProperty = BindableProperty.Create(
        nameof(Label),
        typeof(string),
        typeof(BasaltoRenderingTextBox),
        null,
        propertyChanged: OnVisualPropertyChanged);

    /// <summary>Gets or sets the label text.</summary>
    public string? Label
    {
        get => (string?)GetValue(LabelProperty);
        set => SetValue(LabelProperty, value);
    }

    /// <summary>Identifies the <see cref="HelperText"/> bindable property.</summary>
    public static readonly BindableProperty HelperTextProperty = BindableProperty.Create(
        nameof(HelperText),
        typeof(string),
        typeof(BasaltoRenderingTextBox),
        null,
        propertyChanged: OnVisualPropertyChanged);

    /// <summary>Gets or sets the helper text shown below the input.</summary>
    public string? HelperText
    {
        get => (string?)GetValue(HelperTextProperty);
        set => SetValue(HelperTextProperty, value);
    }

    /// <summary>Identifies the <see cref="ErrorText"/> bindable property.</summary>
    public static readonly BindableProperty ErrorTextProperty = BindableProperty.Create(
        nameof(ErrorText),
        typeof(string),
        typeof(BasaltoRenderingTextBox),
        null,
        propertyChanged: OnVisualPropertyChanged);

    /// <summary>Gets or sets the error text shown below the input.</summary>
    public string? ErrorText
    {
        get => (string?)GetValue(ErrorTextProperty);
        set => SetValue(ErrorTextProperty, value);
    }

    /// <summary>Identifies the <see cref="Size"/> bindable property.</summary>
    public static readonly BindableProperty SizeProperty = BindableProperty.Create(
        nameof(Size),
        typeof(string),
        typeof(BasaltoRenderingTextBox),
        "md",
        propertyChanged: OnVisualPropertyChanged);

    /// <summary>Gets or sets the size key (<c>sm</c>, <c>md</c>, <c>lg</c>).</summary>
    public string Size
    {
        get => (string)GetValue(SizeProperty);
        set => SetValue(SizeProperty, value);
    }

    /// <summary>Identifies the <see cref="IsReadOnly"/> bindable property.</summary>
    public static readonly BindableProperty IsReadOnlyProperty = BindableProperty.Create(
        nameof(IsReadOnly),
        typeof(bool),
        typeof(BasaltoRenderingTextBox),
        false,
        propertyChanged: OnVisualPropertyChanged);

    /// <summary>Gets or sets whether the input is read-only.</summary>
    public bool IsReadOnly
    {
        get => (bool)GetValue(IsReadOnlyProperty);
        set => SetValue(IsReadOnlyProperty, value);
    }

    /// <summary>Identifies the <see cref="Required"/> bindable property.</summary>
    public static readonly BindableProperty RequiredProperty = BindableProperty.Create(
        nameof(Required),
        typeof(bool),
        typeof(BasaltoRenderingTextBox),
        false,
        propertyChanged: OnVisualPropertyChanged);

    /// <summary>Gets or sets whether the input is required.</summary>
    public bool Required
    {
        get => (bool)GetValue(RequiredProperty);
        set => SetValue(RequiredProperty, value);
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="BasaltoRenderingTextBox"/> class.
    /// </summary>
    public BasaltoRenderingTextBox()
    {
        _surface.HorizontalOptions = LayoutOptions.Fill;
        _surface.VerticalOptions = LayoutOptions.Fill;

        _innerEntry.BackgroundColor = Colors.Transparent;
        _innerEntry.TextChanged += (_, _) =>
        {
            Text = _innerEntry.Text;
            UpdateScene();
        };
        _innerEntry.Focused += (_, _) => UpdateScene();
        _innerEntry.Unfocused += (_, _) => UpdateScene();

        Content = new Grid
        {
            Children =
            {
                _surface,
                _innerEntry
            }
        };

        UpdateScene();
    }

    private static void OnVisualPropertyChanged(BindableObject bindable, object oldValue, object newValue)
    {
        if (bindable is BasaltoRenderingTextBox textbox)
        {
            textbox.UpdateScene();
        }
    }

    private void UpdateScene()
    {
        var theme = BasaltoTheme.Current;
        var resolver = new StyleResolver(theme);
        var state = VisualStateFromFlags();
        var style = resolver.Resolve(VisualSpecs.Textbox, state, null, Size);

        var scene = TextboxVisualBuilder.Build(
            VisualSpecs.Textbox,
            style,
            Width > 0 ? Width : 200,
            Height > 0 ? Height : 40,
            Label,
            Text,
            HelperText,
            ErrorText);

        _surface.Scene = scene;
        _surface.Theme = theme;

        // Position the native entry inside the painted field area.
        var paddingInline = (int)(style.PaddingInline > 0 ? style.PaddingInline : 12);
        var fieldTop = Label is { Length: > 0 }
            ? (int)((style.FontSize.GetValueOrDefault(12) * 0.8) + 4)
            : 0;
        var height = style.Height > 0 ? style.Height : 40;

        _innerEntry.WidthRequest = Width > 0 ? Width - paddingInline * 2 : 200 - paddingInline * 2;
        _innerEntry.HeightRequest = height;
        _innerEntry.HorizontalOptions = LayoutOptions.Start;
        _innerEntry.VerticalOptions = LayoutOptions.Center;
        _innerEntry.Margin = new Thickness(paddingInline, fieldTop, 0, 0);
        _innerEntry.IsReadOnly = IsReadOnly;
    }

    private Basalto.Rendering.VisualState VisualStateFromFlags()
    {
        if (!IsEnabled)
        {
            return Basalto.Rendering.VisualState.Disabled;
        }

        if (IsReadOnly)
        {
            return Basalto.Rendering.VisualState.ReadOnly;
        }

        if (_innerEntry.IsFocused)
        {
            return Basalto.Rendering.VisualState.FocusVisible;
        }

        if (!string.IsNullOrEmpty(ErrorText) || (Required && string.IsNullOrWhiteSpace(Text)))
        {
            return Basalto.Rendering.VisualState.Error;
        }

        return Basalto.Rendering.VisualState.Default;
    }
}
