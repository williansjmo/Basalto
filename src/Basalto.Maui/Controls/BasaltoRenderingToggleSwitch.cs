using Basalto.Core.Rendering;
using Basalto.Maui.Rendering;
using Basalto.Rendering;
using Basalto.Rendering.VisualBuilders;
using Microsoft.Maui.Controls;
using Microsoft.Maui.Graphics;

namespace Basalto.Maui.Controls;

/// <summary>
/// Control piloto de interruptor de palanca para .NET MAUI que renderiza su croma (pista,
/// pulgar, etiqueta, anillo de foco) mediante la <em>display list</em> compartida de
/// <see cref="Basalto.Rendering"/>, y delega la interacción a un <see cref="CheckBox"/> nativo
/// de MAUI con estilo de botón (ADR 0002). Sirve de prueba de concepto para la migración de
/// controles nativos al display list compartido (Fase 2 de ADR 0007).
/// </summary>
public class BasaltoRenderingToggleSwitch : ContentView
{
    private readonly MauiRenderingSurface _surface = new();
    private readonly CheckBox _innerToggle = new();

    /// <summary>Identifies the <see cref="IsChecked"/> bindable property.</summary>
    public static readonly BindableProperty IsCheckedProperty = BindableProperty.Create(
        nameof(IsChecked),
        typeof(bool),
        typeof(BasaltoRenderingToggleSwitch),
        false,
        propertyChanged: OnVisualPropertyChanged);

    /// <summary>Gets or sets the checked state.</summary>
    public bool IsChecked
    {
        get => (bool)GetValue(IsCheckedProperty);
        set => SetValue(IsCheckedProperty, value);
    }

    /// <summary>Identifies the <see cref="Label"/> bindable property.</summary>
    public static readonly BindableProperty LabelProperty = BindableProperty.Create(
        nameof(Label),
        typeof(string),
        typeof(BasaltoRenderingToggleSwitch),
        null,
        propertyChanged: OnVisualPropertyChanged);

    /// <summary>Gets or sets the label text.</summary>
    public string? Label
    {
        get => (string?)GetValue(LabelProperty);
        set => SetValue(LabelProperty, value);
    }

    /// <summary>Identifies the <see cref="Size"/> bindable property.</summary>
    public static readonly BindableProperty SizeProperty = BindableProperty.Create(
        nameof(Size),
        typeof(string),
        typeof(BasaltoRenderingToggleSwitch),
        "md",
        propertyChanged: OnVisualPropertyChanged);

    /// <summary>Gets or sets the size key (<c>sm</c>, <c>md</c>, <c>lg</c>).</summary>
    public string Size
    {
        get => (string)GetValue(SizeProperty);
        set => SetValue(SizeProperty, value);
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="BasaltoRenderingToggleSwitch"/> class.
    /// </summary>
    public BasaltoRenderingToggleSwitch()
    {
        _surface.HorizontalOptions = LayoutOptions.Fill;
        _surface.VerticalOptions = LayoutOptions.Fill;

        _innerToggle.PropertyChanged += (_, e) =>
        {
            if (e.PropertyName == CheckBox.IsCheckedProperty.PropertyName)
            {
                IsChecked = _innerToggle.IsChecked.GetValueOrDefault();
                UpdateScene();
            }
        };
        _innerToggle.Focused += (_, _) => UpdateScene();
        _innerToggle.Unfocused += (_, _) => UpdateScene();

        Content = new Grid
        {
            Children =
            {
                _surface,
                _innerToggle
            }
        };

        UpdateScene();
    }

    private static void OnVisualPropertyChanged(BindableObject bindable, object oldValue, object newValue)
    {
        if (bindable is BasaltoRenderingToggleSwitch toggleSwitch)
        {
            toggleSwitch.UpdateScene();
        }
    }

    private void UpdateScene()
    {
        var theme = BasaltoTheme.Current;
        var resolver = new StyleResolver(theme);
        var state = VisualStateFromFlags();
        var style = resolver.Resolve(VisualSpecs.Toggleswitch, state, null, Size);

        var scene = ToggleSwitchVisualBuilder.Build(
            VisualSpecs.Toggleswitch,
            style,
            Width > 0 ? Width : 100,
            Height > 0 ? Height : 20,
            IsChecked,
            Label);

        _surface.Scene = scene;
        _surface.Theme = theme;

        // Position the native toggle button over the painted track area.
        var trackHeight = style.Height > 0 ? style.Height : 20.0;
        var trackWidth = trackHeight * 2.0;
        var trackY = (Height > 0 ? Height : trackHeight - trackHeight) / 2.0;

        _innerToggle.WidthRequest = Width > 0 ? Width : 100;
        _innerToggle.HeightRequest = trackHeight;
        _innerToggle.HorizontalOptions = LayoutOptions.Start;
        _innerToggle.VerticalOptions = LayoutOptions.Center;
        _innerToggle.Margin = new Thickness(0, trackY, 0, 0);
    }

    private Basalto.Rendering.VisualState VisualStateFromFlags()
    {
        if (!IsEnabled)
        {
            return Basalto.Rendering.VisualState.Disabled;
        }

        if (_innerToggle.IsFocused)
        {
            return Basalto.Rendering.VisualState.FocusVisible;
        }

        if (IsChecked)
        {
            return Basalto.Rendering.VisualState.Checked;
        }

        return Basalto.Rendering.VisualState.Default;
    }
}
