using System.Globalization;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Media;
using Basalto.Core.Theming;
using Basalto.Rendering;
using Basalto.Rendering.VisualBuilders;

namespace Basalto.Wpf.Controls;

/// <summary>
/// Control piloto de interruptor de palanca que renderiza su croma (pista, pulgar, etiqueta,
/// anillo de foco) mediante la <em>display list</em> compartida de <see cref="Basalto.Rendering"/>,
/// y delega la interacción a un <see cref="ToggleButton"/> nativo de WPF (ADR 0002). Sirve de
/// prueba de concepto para la migración de controles nativos al display list compartido
/// (Fase 2 de ADR 0007).
/// </summary>
public class BasaltoRenderingToggleSwitch : BasaltoVisualControl
{
    private readonly ToggleButton _innerToggle = new();
    private bool _syncing;

    /// <summary>Gets or sets the checked state.</summary>
    public bool IsChecked
    {
        get => (bool)GetValue(IsCheckedProperty);
        set => SetValue(IsCheckedProperty, value);
    }

    /// <summary>Identifies the <see cref="IsChecked"/> dependency property.</summary>
    public static readonly DependencyProperty IsCheckedProperty =
        DependencyProperty.Register(nameof(IsChecked), typeof(bool), typeof(BasaltoRenderingToggleSwitch),
            new FrameworkPropertyMetadata(false, FrameworkPropertyMetadataOptions.BindsTwoWayByDefault, OnVisualChanged));

    /// <summary>Gets or sets the label text.</summary>
    public string? Label
    {
        get => (string?)GetValue(LabelProperty);
        set => SetValue(LabelProperty, value);
    }

    /// <summary>Identifies the <see cref="Label"/> dependency property.</summary>
    public static readonly DependencyProperty LabelProperty =
        DependencyProperty.Register(nameof(Label), typeof(string), typeof(BasaltoRenderingToggleSwitch),
            new FrameworkPropertyMetadata(null, FrameworkPropertyMetadataOptions.AffectsMeasure, OnVisualChanged));

    /// <summary>Gets or sets the size key (<c>sm</c>, <c>md</c>, <c>lg</c>).</summary>
    public string Size
    {
        get => (string)GetValue(SizeProperty);
        set => SetValue(SizeProperty, value);
    }

    /// <summary>Identifies the <see cref="Size"/> dependency property.</summary>
    public static readonly DependencyProperty SizeProperty =
        DependencyProperty.Register(nameof(Size), typeof(string), typeof(BasaltoRenderingToggleSwitch),
            new FrameworkPropertyMetadata("md", FrameworkPropertyMetadataOptions.AffectsMeasure, OnVisualChanged));

    /// <summary>
    /// Initializes a new instance of the <see cref="BasaltoRenderingToggleSwitch"/> class.
    /// </summary>
    public BasaltoRenderingToggleSwitch()
    {
        _innerToggle.FocusVisualStyle = null;
        _innerToggle.Background = Brushes.Transparent;
        _innerToggle.BorderThickness = new Thickness(0);
        _innerToggle.Cursor = System.Windows.Input.Cursors.Hand;
        _innerToggle.Template = CreateTransparentTemplate();
        _innerToggle.Checked += (_, _) => OnToggleChanged(true);
        _innerToggle.Unchecked += (_, _) => OnToggleChanged(false);
        _innerToggle.GotKeyboardFocus += (_, _) => UpdateScene();
        _innerToggle.LostKeyboardFocus += (_, _) => UpdateScene();
        _innerToggle.MouseEnter += (_, _) => UpdateScene();
        _innerToggle.MouseLeave += (_, _) => UpdateScene();
        IsEnabledChanged += (_, _) => UpdateScene();

        Children.Add(_innerToggle);

        UpdateScene();
    }

    /// <inheritdoc />
    protected override Size MeasureOverride(Size availableSize)
    {
        var style = ResolveStyle(VisualSpecs.Toggleswitch, VisualStateFromFlags(), null, Size);
        var trackHeight = ToggleSwitchVisualBuilder.GetTrackHeight(style);
        var trackWidth = ToggleSwitchVisualBuilder.GetTrackWidth(style, trackHeight);
        var labelWidth = 0.0;
        if (!string.IsNullOrEmpty(Label))
        {
            var formatted = new FormattedText(
                Label,
                CultureInfo.CurrentUICulture,
                FlowDirection.LeftToRight,
                new Typeface(
                    new FontFamily("Segoe UI"),
                    FontStyles.Normal,
                    ToFontWeight(style.FontWeight),
                    FontStretches.Normal),
                style.FontSize ?? DesignTokens.FontSizeBody,
                Brushes.Black,
                1.0);
            labelWidth = formatted.WidthIncludingTrailingWhitespace + ToggleSwitchVisualBuilder.GetLabelGap(style);
        }

        return new Size(trackWidth + labelWidth, Math.Max(trackHeight, style.FontSize ?? DesignTokens.FontSizeBody));
    }

    /// <inheritdoc />
    protected override void UpdateScene()
    {
        var state = VisualStateFromFlags();
        UpdateScene(
            VisualSpecs.Toggleswitch,
            state,
            (spec, style, width, height) => ToggleSwitchVisualBuilder.Build(spec, style, width, height, IsChecked, Label),
            null,
            Size);

        _innerToggle.IsChecked = IsChecked;
        _innerToggle.IsEnabled = IsEnabled;
        _innerToggle.Width = Math.Max(1, RenderSize.Width);
        _innerToggle.Height = Math.Max(1, RenderSize.Height);
        _innerToggle.HorizontalAlignment = HorizontalAlignment.Left;
        _innerToggle.VerticalAlignment = VerticalAlignment.Top;
    }

    private void OnToggleChanged(bool isChecked)
    {
        if (_syncing)
        {
            return;
        }

        _syncing = true;
        try
        {
            IsChecked = isChecked;
        }
        finally
        {
            _syncing = false;
        }

        UpdateScene();
    }

    private static void OnVisualChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
    {
        if (d is BasaltoRenderingToggleSwitch toggle)
        {
            toggle.InvalidateMeasure();
            toggle.UpdateScene();
        }
    }

    private Basalto.Rendering.VisualState VisualStateFromFlags()
    {
        if (!IsEnabled)
        {
            return Basalto.Rendering.VisualState.Disabled;
        }

        if (_innerToggle.IsKeyboardFocused)
        {
            return Basalto.Rendering.VisualState.FocusVisible;
        }

        if (_innerToggle.IsPressed)
        {
            return Basalto.Rendering.VisualState.Pressed;
        }

        if (IsChecked)
        {
            return Basalto.Rendering.VisualState.Checked;
        }

        if (_innerToggle.IsMouseOver)
        {
            return Basalto.Rendering.VisualState.Hover;
        }

        return Basalto.Rendering.VisualState.Default;
    }

    private static System.Windows.Controls.ControlTemplate CreateTransparentTemplate()
    {
        var factory = new FrameworkElementFactory(typeof(Border));
        factory.SetValue(Border.BackgroundProperty, Brushes.Transparent);
        factory.SetValue(Border.BorderThicknessProperty, new Thickness(0));
        return new System.Windows.Controls.ControlTemplate(typeof(ToggleButton)) { VisualTree = factory };
    }

    private static FontWeight ToFontWeight(double weight) =>
        weight switch
        {
            >= DesignTokens.FontWeightBold => FontWeights.Bold,
            >= DesignTokens.FontWeightSemibold => FontWeights.SemiBold,
            >= DesignTokens.FontWeightMedium => FontWeights.Medium,
            _ => FontWeights.Normal,
        };
}
