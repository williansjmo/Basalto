using Basalto.Core.Rendering;
using Basalto.Maui.Rendering;
using Basalto.Rendering;
using Basalto.Rendering.VisualBuilders;
using Microsoft.Maui.Controls;
using Microsoft.Maui.Graphics;

namespace Basalto.Maui.Controls;

/// <summary>
/// Control piloto de botón para .NET MAUI que renderiza su croma (fondo, borde, etiqueta,
/// anillo de foco) mediante la <em>display list</em> compartida de
/// <see cref="Basalto.Rendering"/>, y delega la interacción a un <see cref="Button"/> nativo
/// de MAUI (ADR 0002). Sirve de prueba de concepto para la migración de controles nativos al
/// display list compartido (Fase 2 de ADR 0007).
/// </summary>
public class BasaltoRenderingButton : ContentView
{
    private readonly MauiRenderingSurface _surface = new();
    private readonly Button _innerButton = new();

    /// <summary>Identifies the <see cref="Text"/> bindable property.</summary>
    public static readonly BindableProperty TextProperty = BindableProperty.Create(
        nameof(Text),
        typeof(string),
        typeof(BasaltoRenderingButton),
        string.Empty,
        propertyChanged: OnVisualPropertyChanged);

    /// <summary>Gets or sets the button label.</summary>
    public string Text
    {
        get => (string)GetValue(TextProperty);
        set => SetValue(TextProperty, value);
    }

    /// <summary>Identifies the <see cref="IsPressed"/> bindable property.</summary>
    public static readonly BindableProperty IsPressedProperty = BindableProperty.Create(
        nameof(IsPressed),
        typeof(bool),
        typeof(BasaltoRenderingButton),
        false,
        propertyChanged: OnVisualPropertyChanged);

    /// <summary>Gets or sets whether the button is pressed.</summary>
    public bool IsPressed
    {
        get => (bool)GetValue(IsPressedProperty);
        set => SetValue(IsPressedProperty, value);
    }

    /// <summary>Identifies the <see cref="Variant"/> bindable property.</summary>
    public static readonly BindableProperty VariantProperty = BindableProperty.Create(
        nameof(Variant),
        typeof(string),
        typeof(BasaltoRenderingButton),
        null,
        propertyChanged: OnVisualPropertyChanged);

    /// <summary>Gets or sets the variant name (for example <c>primary</c>, <c>danger</c>).</summary>
    public string? Variant
    {
        get => (string?)GetValue(VariantProperty);
        set => SetValue(VariantProperty, value);
    }

    /// <summary>Identifies the <see cref="Size"/> bindable property.</summary>
    public static readonly BindableProperty SizeProperty = BindableProperty.Create(
        nameof(Size),
        typeof(string),
        typeof(BasaltoRenderingButton),
        "md",
        propertyChanged: OnVisualPropertyChanged);

    /// <summary>Gets or sets the size key (<c>sm</c>, <c>md</c>, <c>lg</c>).</summary>
    public string Size
    {
        get => (string)GetValue(SizeProperty);
        set => SetValue(SizeProperty, value);
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="BasaltoRenderingButton"/> class.
    /// </summary>
    public BasaltoRenderingButton()
    {
        _surface.HorizontalOptions = LayoutOptions.Fill;
        _surface.VerticalOptions = LayoutOptions.Fill;

        _innerButton.Clicked += (_, _) =>
        {
            IsPressed = !IsPressed;
        };

        Content = new Grid
        {
            Children =
            {
                _surface,
                _innerButton
            }
        };

        UpdateScene();
    }

    private static void OnVisualPropertyChanged(BindableObject bindable, object oldValue, object newValue)
    {
        if (bindable is BasaltoRenderingButton button)
        {
            button.UpdateScene();
        }
    }

    private void UpdateScene()
    {
        var theme = BasaltoTheme.Current;
        var resolver = new StyleResolver(theme);
        var state = VisualStateFromFlags();
        var style = resolver.Resolve(VisualSpecs.Button, state, Variant, Size);

        var scene = ButtonVisualBuilder.Build(
            VisualSpecs.Button,
            style,
            Width > 0 ? Width : 120,
            Height > 0 ? Height : 40,
            Text,
            iconStart: true);

        _surface.Scene = scene;
        _surface.Theme = theme;

        // Position the native button over the painted area.
        var padding = style.PaddingInline;
        var height = style.Height > 0 ? style.Height : 40;

        _innerButton.WidthRequest = Width > 0 ? Width - padding * 2 : 120 - padding * 2;
        _innerButton.HeightRequest = height;
        _innerButton.HorizontalOptions = LayoutOptions.Start;
        _innerButton.VerticalOptions = LayoutOptions.Center;
        _innerButton.Margin = new Thickness(padding, 0, 0, 0);
    }

    private Basalto.Rendering.VisualState VisualStateFromFlags()
    {
        if (!IsEnabled)
        {
            return Basalto.Rendering.VisualState.Disabled;
        }

        if (IsPressed)
        {
            return Basalto.Rendering.VisualState.Pressed;
        }

        return Basalto.Rendering.VisualState.Default;
    }
}
