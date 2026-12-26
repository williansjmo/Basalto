using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using Basalto.Core.Rendering;
using Basalto.Rendering;
using Basalto.Rendering.VisualBuilders;
using Basalto.Wpf.Rendering;

namespace Basalto.Wpf.Controls;

/// <summary>
/// Control piloto de interruptor de palanca que renderiza su croma (pista, pulgar, etiqueta,
/// anillo de foco) mediante la <em>display list</em> compartida de <see cref="Basalto.Rendering"/>,
/// y delega la interacción a un <see cref="System.Windows.Controls.Primitives.ToggleButton"/>
/// nativo de WPF (ADR 0002). Sirve de prueba de concepto para la migración de controles nativos
/// al display list compartido (Fase 2 de ADR 0007).
/// </summary>
[TemplatePart(Name = "PART_ToggleButton", Type = typeof(System.Windows.Controls.Primitives.ToggleButton))]
public class BasaltoRenderingToggleSwitch : Control
{
    static BasaltoRenderingToggleSwitch()
    {
        DefaultStyleKeyProperty.OverrideMetadata(typeof(BasaltoRenderingToggleSwitch), new FrameworkPropertyMetadata(typeof(BasaltoRenderingToggleSwitch)));
    }

    /// <summary>Gets or sets the checked state.</summary>
    public bool IsChecked
    {
        get => (bool)GetValue(IsCheckedProperty);
        set => SetValue(IsCheckedProperty, value);
    }

    /// <summary>Identifies the <see cref="IsChecked"/> dependency property.</summary>
    public static readonly DependencyProperty IsCheckedProperty =
        DependencyProperty.Register(nameof(IsChecked), typeof(bool), typeof(BasaltoRenderingToggleSwitch),
            new FrameworkPropertyMetadata(false, FrameworkPropertyMetadataOptions.BindsTwoWayByDefault, OnIsCheckedChanged));

    private static void OnIsCheckedChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
    {
        if (d is BasaltoRenderingToggleSwitch ts)
        {
            ts.InvalidateVisual();
        }
    }

    /// <summary>Gets or sets the label text.</summary>
    public string? Label
    {
        get => (string?)GetValue(LabelProperty);
        set => SetValue(LabelProperty, value);
    }

    /// <summary>Identifies the <see cref="Label"/> dependency property.</summary>
    public static readonly DependencyProperty LabelProperty =
        DependencyProperty.Register(nameof(Label), typeof(string), typeof(BasaltoRenderingToggleSwitch),
            new FrameworkPropertyMetadata(null, FrameworkPropertyMetadataOptions.AffectsRender));

    /// <summary>Gets or sets the size key (<c>sm</c>, <c>md</c>, <c>lg</c>).</summary>
    public string Size
    {
        get => (string)GetValue(SizeProperty);
        set => SetValue(SizeProperty, value);
    }

    /// <summary>Identifies the <see cref="Size"/> dependency property.</summary>
    public static readonly DependencyProperty SizeProperty =
        DependencyProperty.Register(nameof(Size), typeof(string), typeof(BasaltoRenderingToggleSwitch),
            new PropertyMetadata("md", (d, _) => ((BasaltoRenderingToggleSwitch)d).InvalidateVisual()));

    private System.Windows.Controls.Primitives.ToggleButton? _innerToggle;
    private RenderingSurface? _surface;

    /// <inheritdoc />
    public override void OnApplyTemplate()
    {
        base.OnApplyTemplate();
        _innerToggle = GetTemplateChild("PART_ToggleButton") as System.Windows.Controls.Primitives.ToggleButton;
        _surface = GetTemplateChild("PART_Surface") as RenderingSurface;

        if (_innerToggle is not null)
        {
            _innerToggle.IsChecked = IsChecked;
            _innerToggle.Checked += (_, _) =>
            {
                IsChecked = true;
                InvalidateVisual();
            };
            _innerToggle.Unchecked += (_, _) =>
            {
                IsChecked = false;
                InvalidateVisual();
            };
            _innerToggle.IsEnabled = IsEnabled;
            _innerToggle.GotFocus += (_, _) => InvalidateVisual();
            _innerToggle.LostFocus += (_, _) => InvalidateVisual();
        }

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
        if (_surface is null || _innerToggle is null)
        {
            return;
        }

        var theme = Basalto.Core.Theming.ThemeCatalog.Light;
        var resolver = new StyleResolver(theme);
        var state = VisualStateFromFlags();
        var style = resolver.Resolve(VisualSpecs.Toggleswitch, state, null, Size);

        var scene = ToggleSwitchVisualBuilder.Build(
            VisualSpecs.Toggleswitch,
            style,
            RenderSize.Width,
            RenderSize.Height,
            IsChecked,
            Label);

        _surface.Scene = scene;
        _surface.Theme = theme;

        // Position the native toggle button over the painted track area.
        var trackHeight = style.Height > 0 ? style.Height : 20.0;
        var trackWidth = trackHeight * 2.0;
        var thumbSize = trackHeight - 4.0;
        var trackX = 0.0;
        var trackY = (RenderSize.Height - trackHeight) / 2.0;

        _innerToggle.Margin = new Thickness(trackX, trackY, RenderSize.Width - trackX - trackWidth, RenderSize.Height - trackY - trackHeight);
        _innerToggle.HorizontalAlignment = HorizontalAlignment.Left;
        _innerToggle.VerticalAlignment = VerticalAlignment.Top;
        _innerToggle.Width = trackWidth;
        _innerToggle.Height = trackHeight;
        _innerToggle.Background = Brushes.Transparent;
        _innerToggle.BorderThickness = new Thickness(0);
    }

    private Basalto.Rendering.VisualState VisualStateFromFlags()
    {
        if (!IsEnabled)
        {
            return Basalto.Rendering.VisualState.Disabled;
        }

        if (_innerToggle is { IsKeyboardFocused: true })
        {
            return Basalto.Rendering.VisualState.FocusVisible;
        }

        if (IsChecked)
        {
            return Basalto.Rendering.VisualState.Checked;
        }

        if (IsMouseOver)
        {
            return Basalto.Rendering.VisualState.Hover;
        }

        return Basalto.Rendering.VisualState.Default;
    }
}
