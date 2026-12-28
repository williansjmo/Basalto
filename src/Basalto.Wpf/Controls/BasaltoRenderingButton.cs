using System.ComponentModel;
using System.Globalization;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Input;
using System.Windows.Media;
using Basalto.Core.Theming;
using Basalto.Rendering;
using Basalto.Rendering.VisualBuilders;

namespace Basalto.Wpf.Controls;

/// <summary>
/// Control piloto de botón para WPF que renderiza su croma (fondo, borde, capa de estado, etiqueta
/// y anillo de foco) mediante la <em>display list</em> compartida de
/// <see cref="Basalto.Rendering"/>, y delega la interacción a un <see cref="Button"/> nativo
/// de WPF (ADR 0002). Sirve de prueba de concepto para la migración de controles nativos al
/// display list compartido (Fase 2 de ADR 0007).
/// </summary>
public class BasaltoRenderingButton : BasaltoVisualControl
{
    private static readonly DependencyPropertyDescriptor IsPressedDescriptor =
        DependencyPropertyDescriptor.FromProperty(ButtonBase.IsPressedProperty, typeof(ButtonBase));

    private readonly Button _innerButton = new();
    private bool _trackingPressed;

    /// <summary>Occurs when the button is clicked.</summary>
    public event EventHandler? Click;

    /// <summary>Identifies the <see cref="Text"/> dependency property.</summary>
    public static readonly DependencyProperty TextProperty =
        DependencyProperty.Register(nameof(Text), typeof(string), typeof(BasaltoRenderingButton),
            new FrameworkPropertyMetadata(string.Empty, FrameworkPropertyMetadataOptions.AffectsMeasure | FrameworkPropertyMetadataOptions.AffectsRender,
                (d, _) => ((BasaltoRenderingButton)d).OnVisualPropertyChanged()));

    /// <summary>Gets or sets the button label.</summary>
    public string Text
    {
        get => (string)GetValue(TextProperty);
        set => SetValue(TextProperty, value);
    }

    /// <summary>Identifies the <see cref="IsPressed"/> dependency property.</summary>
    public static readonly DependencyProperty IsPressedProperty =
        DependencyProperty.Register(nameof(IsPressed), typeof(bool), typeof(BasaltoRenderingButton),
            new FrameworkPropertyMetadata(false, FrameworkPropertyMetadataOptions.AffectsRender,
                (d, _) => ((BasaltoRenderingButton)d).UpdateScene()));

    /// <summary>Gets or sets whether the button is pressed.</summary>
    public bool IsPressed
    {
        get => (bool)GetValue(IsPressedProperty);
        set => SetValue(IsPressedProperty, value);
    }

    /// <summary>Identifies the <see cref="IsFocused"/> dependency property.</summary>
    public static readonly new DependencyProperty IsFocusedProperty =
        DependencyProperty.Register(nameof(IsFocused), typeof(bool), typeof(BasaltoRenderingButton),
            new FrameworkPropertyMetadata(false, FrameworkPropertyMetadataOptions.AffectsRender,
                (d, _) => ((BasaltoRenderingButton)d).UpdateScene()));

    /// <summary>Gets or sets whether the button has focus.</summary>
    public new bool IsFocused
    {
        get => (bool)GetValue(IsFocusedProperty);
        set => SetValue(IsFocusedProperty, value);
    }

    /// <summary>Identifies the <see cref="Variant"/> dependency property.</summary>
    public static readonly DependencyProperty VariantProperty =
        DependencyProperty.Register(nameof(Variant), typeof(string), typeof(BasaltoRenderingButton),
            new FrameworkPropertyMetadata(null, FrameworkPropertyMetadataOptions.AffectsRender,
                (d, _) => ((BasaltoRenderingButton)d).UpdateScene()));

    /// <summary>Gets or sets the variant name (for example <c>primary</c>, <c>danger</c>).</summary>
    public string? Variant
    {
        get => (string?)GetValue(VariantProperty);
        set => SetValue(VariantProperty, value);
    }

    /// <summary>Identifies the <see cref="Size"/> dependency property.</summary>
    public static readonly DependencyProperty SizeProperty =
        DependencyProperty.Register(nameof(Size), typeof(string), typeof(BasaltoRenderingButton),
            new FrameworkPropertyMetadata("md", FrameworkPropertyMetadataOptions.AffectsMeasure | FrameworkPropertyMetadataOptions.AffectsRender,
                (d, _) => ((BasaltoRenderingButton)d).OnVisualPropertyChanged()));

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
        // Native, visually transparent button for pointer, keyboard and accessibility interaction.
        _innerButton.Focusable = true;
        _innerButton.FocusVisualStyle = null;
        _innerButton.Background = Brushes.Transparent;
        _innerButton.BorderThickness = new Thickness(0);
        _innerButton.Padding = new Thickness(0);
        _innerButton.Cursor = Cursors.Hand;
        _innerButton.Template = CreateTransparentTemplate();
        _innerButton.Click += (_, _) => Click?.Invoke(this, EventArgs.Empty);
        _innerButton.GotKeyboardFocus += (_, _) =>
        {
            IsFocused = true;
            UpdateScene();
        };
        _innerButton.LostKeyboardFocus += (_, _) =>
        {
            IsFocused = false;
            UpdateScene();
        };
        _innerButton.MouseEnter += (_, _) => UpdateScene();
        _innerButton.MouseLeave += (_, _) => UpdateScene();

        IsEnabledChanged += (_, _) => UpdateScene();
        Loaded += OnLoadedTracking;
        Unloaded += OnUnloadedTracking;

        Children.Add(_innerButton);

        UpdateScene();
    }

    /// <inheritdoc />
    protected override Size MeasureOverride(Size availableSize)
    {
        var style = ResolveStyle(VisualSpecs.Button, Basalto.Rendering.VisualState.Default, Variant, Size);
        var fontSize = style.FontSize.GetValueOrDefault(DesignTokens.FontSizeBody);
        var textWidth = 0.0;
        if (!string.IsNullOrEmpty(Text))
        {
            var formatted = new FormattedText(
                Text,
                CultureInfo.CurrentUICulture,
                FlowDirection.LeftToRight,
                new Typeface(
                    new FontFamily("Segoe UI"),
                    FontStyles.Normal,
                    ToFontWeight(style.FontWeight),
                    FontStretches.Normal),
                fontSize,
                Brushes.Black,
                1.0);
            textWidth = formatted.WidthIncludingTrailingWhitespace;
        }

        var width = Math.Max(fontSize * 2, textWidth + (style.PaddingInline * 2));
        var height = style.Height > 0 ? style.Height : 40;
        return new Size(width, height);
    }

    /// <inheritdoc />
    protected override void UpdateScene()
    {
        var state = VisualStateFromFlags();
        UpdateScene(
            VisualSpecs.Button,
            state,
            (spec, style, width, height) => ButtonVisualBuilder.Build(spec, style, width, height, Text, iconStart: true),
            Variant,
            Size);
    }

    private void OnVisualPropertyChanged()
    {
        InvalidateMeasure();
        UpdateScene();
    }

    private void OnLoadedTracking(object sender, RoutedEventArgs e)
    {
        if (!_trackingPressed)
        {
            IsPressedDescriptor.AddValueChanged(_innerButton, OnInnerPressedChanged);
            _trackingPressed = true;
        }
    }

    private void OnUnloadedTracking(object sender, RoutedEventArgs e)
    {
        if (_trackingPressed)
        {
            IsPressedDescriptor.RemoveValueChanged(_innerButton, OnInnerPressedChanged);
            _trackingPressed = false;
        }
    }

    private void OnInnerPressedChanged(object? sender, EventArgs e)
    {
        IsPressed = _innerButton.IsPressed;
    }

    private Basalto.Rendering.VisualState VisualStateFromFlags()
    {
        if (!IsEnabled)
        {
            return Basalto.Rendering.VisualState.Disabled;
        }

        if (_innerButton.IsPressed || IsPressed)
        {
            return Basalto.Rendering.VisualState.Pressed;
        }

        if (_innerButton.IsKeyboardFocused || IsFocused)
        {
            return Basalto.Rendering.VisualState.FocusVisible;
        }

        if (_innerButton.IsMouseOver)
        {
            return Basalto.Rendering.VisualState.Hover;
        }

        return Basalto.Rendering.VisualState.Default;
    }

    private static ControlTemplate CreateTransparentTemplate()
    {
        var factory = new FrameworkElementFactory(typeof(Border));
        factory.SetValue(Border.BackgroundProperty, Brushes.Transparent);
        factory.SetValue(Border.BorderThicknessProperty, new Thickness(0));
        return new ControlTemplate(typeof(Button)) { VisualTree = factory };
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
