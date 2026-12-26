using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using Basalto.Core.Rendering;
using Basalto.Rendering;
using Basalto.Rendering.VisualBuilders;
using Basalto.Wpf.Rendering;

namespace Basalto.Wpf.Controls;

/// <summary>
/// Control piloto de tarjeta que renderiza su croma (superficie, borde, radio, elevación)
/// mediante la <em>display list</em> compartida de <see cref="Basalto.Rendering"/>, y usa
/// un <see cref="ContentControl"/> nativo de WPF para el contenido (título, cuerpo, pie)
/// (ADR 0002). Sirve de prueba de concepto para la migración de controles nativos al display
/// list compartido (Fase 2 de ADR 0007).
/// </summary>
[TemplatePart(Name = "PART_Surface", Type = typeof(RenderingSurface))]
[TemplatePart(Name = "PART_Content", Type = typeof(ContentControl))]
public class BasaltoRenderingCard : ContentControl
{
    static BasaltoRenderingCard()
    {
        DefaultStyleKeyProperty.OverrideMetadata(typeof(BasaltoRenderingCard), new FrameworkPropertyMetadata(typeof(BasaltoRenderingCard)));
    }

    /// <summary>Gets or sets the card title.</summary>
    public string? Title
    {
        get => (string?)GetValue(TitleProperty);
        set => SetValue(TitleProperty, value);
    }

    /// <summary>Identifies the <see cref="Title"/> dependency property.</summary>
    public static readonly DependencyProperty TitleProperty =
        DependencyProperty.Register(nameof(Title), typeof(string), typeof(BasaltoRenderingCard),
            new FrameworkPropertyMetadata(null, FrameworkPropertyMetadataOptions.AffectsRender));

    /// <summary>Gets or sets whether the card has elevated shadow.</summary>
    public bool IsElevated
    {
        get => (bool)GetValue(IsElevatedProperty);
        set => SetValue(IsElevatedProperty, value);
    }

    /// <summary>Identifies the <see cref="IsElevated"/> dependency property.</summary>
    public static readonly DependencyProperty IsElevatedProperty =
        DependencyProperty.Register(nameof(IsElevated), typeof(bool), typeof(BasaltoRenderingCard),
            new FrameworkPropertyMetadata(false, FrameworkPropertyMetadataOptions.AffectsRender));

    private RenderingSurface? _surface;

    /// <inheritdoc />
    public override void OnApplyTemplate()
    {
        base.OnApplyTemplate();
        _surface = GetTemplateChild("PART_Surface") as RenderingSurface;
        UpdateScene();
    }

    /// <inheritdoc />
    protected override void OnRenderSizeChanged(SizeChangedInfo sizeInfo)
    {
        base.OnRenderSizeChanged(sizeInfo);
        UpdateScene();
    }

    private void UpdateScene()
    {
        if (_surface is null)
        {
            return;
        }

        var theme = Basalto.Core.Theming.ThemeCatalog.Light;
        var resolver = new StyleResolver(theme);
        var state = IsElevated
            ? Basalto.Rendering.VisualState.Hover
            : Basalto.Rendering.VisualState.Default;
        var style = resolver.Resolve(VisualSpecs.Card, state, null, "md");

        var scene = CardVisualBuilder.Build(
            VisualSpecs.Card,
            style,
            RenderSize.Width,
            RenderSize.Height,
            Title,
            Content as string);

        _surface.Scene = scene;
        _surface.Theme = theme;
    }
}
