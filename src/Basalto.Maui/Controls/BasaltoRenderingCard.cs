using Basalto.Core.Rendering;
using Basalto.Maui.Rendering;
using Basalto.Rendering;
using Basalto.Rendering.VisualBuilders;
using Microsoft.Maui.Controls;

namespace Basalto.Maui.Controls;

/// <summary>
/// Control piloto de tarjeta para .NET MAUI que renderiza su croma (superficie, borde,
/// radio, elevación) mediante la <em>display list</em> compartida de
/// <see cref="Basalto.Rendering"/>, y usa un <see cref="ContentView"/> nativo de MAUI para
/// el contenido (título, cuerpo, pie) (ADR 0002). Sirve de prueba de concepto para la migración
/// de controles nativos al display list compartido (Fase 2 de ADR 0007).
/// </summary>
public class BasaltoRenderingCard : ContentView
{
    private readonly MauiRenderingSurface _surface = new();
    private readonly ContentView _innerContent = new();

    /// <summary>Identifies the <see cref="Title"/> bindable property.</summary>
    public static readonly BindableProperty TitleProperty = BindableProperty.Create(
        nameof(Title),
        typeof(string),
        typeof(BasaltoRenderingCard),
        null,
        propertyChanged: OnVisualPropertyChanged);

    /// <summary>Gets or sets the card title.</summary>
    public string? Title
    {
        get => (string?)GetValue(TitleProperty);
        set => SetValue(TitleProperty, value);
    }

    /// <summary>Identifies the <see cref="IsElevated"/> bindable property.</summary>
    public static readonly BindableProperty IsElevatedProperty = BindableProperty.Create(
        nameof(IsElevated),
        typeof(bool),
        typeof(BasaltoRenderingCard),
        false,
        propertyChanged: OnVisualPropertyChanged);

    /// <summary>Gets or sets whether the card has elevated shadow.</summary>
    public bool IsElevated
    {
        get => (bool)GetValue(IsElevatedProperty);
        set => SetValue(IsElevatedProperty, value);
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="BasaltoRenderingCard"/> class.
    /// </summary>
    public BasaltoRenderingCard()
    {
        _surface.HorizontalOptions = LayoutOptions.Fill;
        _surface.VerticalOptions = LayoutOptions.Fill;

        _innerContent.HorizontalOptions = LayoutOptions.Fill;
        _innerContent.VerticalOptions = LayoutOptions.Fill;
        _innerContent.Padding = new Thickness(16);
        _innerContent.Content = new Label { VerticalOptions = LayoutOptions.Center };

        Content = new Grid
        {
            Children =
            {
                _surface,
                _innerContent
            }
        };

        UpdateScene();
    }

    private static void OnVisualPropertyChanged(BindableObject bindable, object oldValue, object newValue)
    {
        if (bindable is BasaltoRenderingCard card)
        {
            card.UpdateScene();
        }
    }

    private void UpdateScene()
    {
        var theme = BasaltoTheme.Current;
        var resolver = new StyleResolver(theme);
        var state = IsElevated
            ? Basalto.Rendering.VisualState.Hover
            : Basalto.Rendering.VisualState.Default;
        var style = resolver.Resolve(VisualSpecs.Card, state, null, "md");

        var scene = CardVisualBuilder.Build(
            VisualSpecs.Card,
            style,
            Width > 0 ? Width : 300,
            Height > 0 ? Height : 160,
            Title,
            null);

        _surface.Scene = scene;
        _surface.Theme = theme;
    }
}
