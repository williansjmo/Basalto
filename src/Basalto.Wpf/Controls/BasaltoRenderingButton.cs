using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using Basalto.Core.Rendering;
using Basalto.Rendering;
using Basalto.Rendering.VisualBuilders;
using Basalto.Wpf.Rendering;

namespace Basalto.Wpf.Controls;

/// <summary>
/// Control piloto de botón que renderiza mediante la <em>display list</em> compartida de
/// <see cref="Basalto.Rendering"/>. Sirve de prueba de concepto para la migración de los
/// controles nativos a <see cref="Basalto.Rendering"/> (Fase 2 de ADR 0007).
/// </summary>
public class BasaltoRenderingButton : Control
{
    static BasaltoRenderingButton()
    {
        DefaultStyleKeyProperty.OverrideMetadata(typeof(BasaltoRenderingButton), new FrameworkPropertyMetadata(typeof(BasaltoRenderingButton)));
    }

    /// <summary>Gets or sets the button label.</summary>
    public string Content
    {
        get => (string)GetValue(ContentProperty);
        set => SetValue(ContentProperty, value);
    }

    /// <summary>Identifies the <see cref="Content"/> dependency property.</summary>
    public static readonly DependencyProperty ContentProperty =
        DependencyProperty.Register(nameof(Content), typeof(string), typeof(BasaltoRenderingButton),
            new PropertyMetadata(string.Empty, (d, _) => ((BasaltoRenderingButton)d).InvalidateVisual()));

    /// <summary>Gets or sets whether the button is pressed.</summary>
    public bool IsPressed
    {
        get => (bool)GetValue(IsPressedProperty);
        set => SetValue(IsPressedProperty, value);
    }

    /// <summary>Identifies the <see cref="IsPressed"/> dependency property.</summary>
    public static readonly DependencyProperty IsPressedProperty =
        DependencyProperty.Register(nameof(IsPressed), typeof(bool), typeof(BasaltoRenderingButton),
            new PropertyMetadata(false, (d, _) => ((BasaltoRenderingButton)d).InvalidateVisual()));

    /// <summary>Gets or sets whether the button has focus.</summary>
    public new bool IsFocused
    {
        get => (bool)GetValue(IsFocusedProperty);
        set => SetValue(IsFocusedProperty, value);
    }

    /// <summary>Identifies the <see cref="IsFocused"/> dependency property.</summary>
    public static new readonly DependencyProperty IsFocusedProperty =
        DependencyProperty.Register(nameof(IsFocused), typeof(bool), typeof(BasaltoRenderingButton),
            new PropertyMetadata(false, (d, _) => ((BasaltoRenderingButton)d).InvalidateVisual()));

    /// <summary>Gets or sets the variant name (for example <c>primary</c>, <c>danger</c>).</summary>
    public string Variant
    {
        get => (string)GetValue(VariantProperty);
        set => SetValue(VariantProperty, value);
    }

    /// <summary>Identifies the <see cref="Variant"/> dependency property.</summary>
    public static readonly DependencyProperty VariantProperty =
        DependencyProperty.Register(nameof(Variant), typeof(string), typeof(BasaltoRenderingButton),
            new PropertyMetadata(null, (d, _) => ((BasaltoRenderingButton)d).InvalidateVisual()));

    /// <summary>Gets or sets the size key (<c>sm</c>, <c>md</c>, <c>lg</c>).</summary>
    public string Size
    {
        get => (string)GetValue(SizeProperty);
        set => SetValue(SizeProperty, value);
    }

    /// <summary>Identifies the <see cref="Size"/> dependency property.</summary>
    public static readonly DependencyProperty SizeProperty =
        DependencyProperty.Register(nameof(Size), typeof(string), typeof(BasaltoRenderingButton),
            new PropertyMetadata("md", (d, _) => ((BasaltoRenderingButton)d).InvalidateVisual()));

    /// <summary>
    /// Renders the button using the shared display list.
    /// </summary>
    protected override void OnRender(DrawingContext drawingContext)
    {
        base.OnRender(drawingContext);

        var theme = Basalto.Core.Theming.ThemeCatalog.Light;
        var resolver = new StyleResolver(theme);

        Basalto.Rendering.VisualState state = VisualStateFromFlags();
        var style = resolver.Resolve(VisualSpecs.Button, state, Variant, Size);

        var scene = ButtonVisualBuilder.Build(
            VisualSpecs.Button,
            style,
            RenderSize.Width,
            RenderSize.Height,
            Content,
            iconStart: true);

        var canvas = new WpfCanvas(drawingContext, theme);
        SceneRenderer.Draw(scene, canvas);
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

        if (IsFocused)
        {
            return Basalto.Rendering.VisualState.FocusVisible;
        }

        return Basalto.Rendering.VisualState.Default;
    }
}
