using System.Windows;
using System.Windows.Controls;
using Basalto.Rendering;
using Basalto.Rendering.VisualBuilders;

namespace Basalto.Wpf.Controls;

/// <summary>
/// Control piloto de tarjeta que renderiza su croma (superficie, borde, radio, elevación)
/// mediante la <em>display list</em> compartida de <see cref="Basalto.Rendering"/>, y usa
/// un <see cref="ContentPresenter"/> nativo de WPF para el contenido (ADR 0002). Sirve de
/// prueba de concepto para la migración de controles nativos al display list compartido
/// (Fase 2 de ADR 0007).
/// </summary>
public class BasaltoRenderingCard : BasaltoVisualControl
{
    private readonly ContentPresenter _innerContent = new();

    /// <summary>Gets or sets the card content.</summary>
    public object? Content
    {
        get => GetValue(ContentProperty);
        set => SetValue(ContentProperty, value);
    }

    /// <summary>Identifies the <see cref="Content"/> dependency property.</summary>
    public static readonly DependencyProperty ContentProperty =
        DependencyProperty.Register(nameof(Content), typeof(object), typeof(BasaltoRenderingCard),
            new FrameworkPropertyMetadata(null, (d, _) => ((BasaltoRenderingCard)d).OnContentChanged()));

    /// <summary>Gets or sets the card title.</summary>
    public string? Title
    {
        get => (string?)GetValue(TitleProperty);
        set => SetValue(TitleProperty, value);
    }

    /// <summary>Identifies the <see cref="Title"/> dependency property.</summary>
    public static readonly DependencyProperty TitleProperty =
        DependencyProperty.Register(nameof(Title), typeof(string), typeof(BasaltoRenderingCard),
            new FrameworkPropertyMetadata(null, FrameworkPropertyMetadataOptions.AffectsMeasure | FrameworkPropertyMetadataOptions.AffectsRender,
                (d, _) => ((BasaltoRenderingCard)d).UpdateScene()));

    /// <summary>Gets or sets whether the card has elevated shadow.</summary>
    public bool IsElevated
    {
        get => (bool)GetValue(IsElevatedProperty);
        set => SetValue(IsElevatedProperty, value);
    }

    /// <summary>Identifies the <see cref="IsElevated"/> dependency property.</summary>
    public static readonly DependencyProperty IsElevatedProperty =
        DependencyProperty.Register(nameof(IsElevated), typeof(bool), typeof(BasaltoRenderingCard),
            new FrameworkPropertyMetadata(false, (d, _) => ((BasaltoRenderingCard)d).UpdateScene()));

    /// <summary>
    /// Initializes a new instance of the <see cref="BasaltoRenderingCard"/> class.
    /// </summary>
    public BasaltoRenderingCard()
    {
        _innerContent.HorizontalAlignment = HorizontalAlignment.Stretch;
        _innerContent.VerticalAlignment = VerticalAlignment.Stretch;
        Children.Add(_innerContent);

        UpdateScene();
    }

    /// <inheritdoc />
    protected override void UpdateScene()
    {
        var state = IsElevated
            ? Basalto.Rendering.VisualState.Hover
            : Basalto.Rendering.VisualState.Default;
        UpdateScene(
            VisualSpecs.Card,
            state,
            (spec, style, width, height) => CardVisualBuilder.Build(spec, style, width, height, Title, Content as string));

        var style = ResolveStyle(VisualSpecs.Card, state, null, "md");
        var paddingInline = style.PaddingInline > 0 ? style.PaddingInline : 16;
        var paddingBlock = style.PaddingBlock > 0 ? style.PaddingBlock : 16;
        _innerContent.Margin = new Thickness(paddingInline, paddingBlock, paddingInline, paddingBlock);
        _innerContent.Content = Content;
    }

    private void OnContentChanged()
    {
        UpdateScene();
    }
}
