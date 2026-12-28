using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using Basalto.Core.Theming;
using Basalto.Rendering;
using Basalto.Rendering.VisualBuilders;

namespace Basalto.Wpf.Controls;

/// <summary>
/// Control piloto de cuadro de texto que renderiza su croma (fondo, borde, etiqueta, helper, error,
/// anillo de foco) mediante la <em>display list</em> compartida de <see cref="Basalto.Rendering"/>, y
/// delega la edición de texto a un <see cref="System.Windows.Controls.TextBox"/> nativo de WPF
/// (ADR 0002). Sirve de prueba de concepto para la migración de controles nativos al display list
/// compartido (Fase 2 de ADR 0007).
/// </summary>
public class BasaltoRenderingTextBox : BasaltoVisualControl
{
    private readonly System.Windows.Controls.TextBox _innerTextBox = new();
    private bool _syncingText;

    /// <summary>Gets or sets the text content.</summary>
    public string Text
    {
        get => (string)GetValue(TextProperty);
        set => SetValue(TextProperty, value);
    }

    /// <summary>Identifies the <see cref="Text"/> dependency property.</summary>
    public static readonly DependencyProperty TextProperty =
        DependencyProperty.Register(nameof(Text), typeof(string), typeof(BasaltoRenderingTextBox),
            new FrameworkPropertyMetadata(string.Empty, FrameworkPropertyMetadataOptions.BindsTwoWayByDefault, OnTextChanged));

    /// <summary>Gets or sets the label text.</summary>
    public string? Label
    {
        get => (string?)GetValue(LabelProperty);
        set => SetValue(LabelProperty, value);
    }

    /// <summary>Identifies the <see cref="Label"/> dependency property.</summary>
    public static readonly DependencyProperty LabelProperty =
        DependencyProperty.Register(nameof(Label), typeof(string), typeof(BasaltoRenderingTextBox),
            new FrameworkPropertyMetadata(null, FrameworkPropertyMetadataOptions.AffectsMeasure,
                (d, _) => ((BasaltoRenderingTextBox)d).UpdateScene()));

    /// <summary>Gets or sets the helper text shown below the input.</summary>
    public string? HelperText
    {
        get => (string?)GetValue(HelperTextProperty);
        set => SetValue(HelperTextProperty, value);
    }

    /// <summary>Identifies the <see cref="HelperText"/> dependency property.</summary>
    public static readonly DependencyProperty HelperTextProperty =
        DependencyProperty.Register(nameof(HelperText), typeof(string), typeof(BasaltoRenderingTextBox),
            new FrameworkPropertyMetadata(null, FrameworkPropertyMetadataOptions.AffectsMeasure,
                (d, _) => ((BasaltoRenderingTextBox)d).UpdateScene()));

    /// <summary>Gets or sets the error text shown below the input.</summary>
    public string? ErrorText
    {
        get => (string?)GetValue(ErrorTextProperty);
        set => SetValue(ErrorTextProperty, value);
    }

    /// <summary>Identifies the <see cref="ErrorText"/> dependency property.</summary>
    public static readonly DependencyProperty ErrorTextProperty =
        DependencyProperty.Register(nameof(ErrorText), typeof(string), typeof(BasaltoRenderingTextBox),
            new FrameworkPropertyMetadata(null, FrameworkPropertyMetadataOptions.AffectsMeasure,
                (d, _) => ((BasaltoRenderingTextBox)d).UpdateScene()));

    /// <summary>Gets or sets the size key (<c>sm</c>, <c>md</c>, <c>lg</c>).</summary>
    public string Size
    {
        get => (string)GetValue(SizeProperty);
        set => SetValue(SizeProperty, value);
    }

    /// <summary>Identifies the <see cref="Size"/> dependency property.</summary>
    public static readonly DependencyProperty SizeProperty =
        DependencyProperty.Register(nameof(Size), typeof(string), typeof(BasaltoRenderingTextBox),
            new FrameworkPropertyMetadata("md", FrameworkPropertyMetadataOptions.AffectsMeasure,
                (d, _) => ((BasaltoRenderingTextBox)d).UpdateScene()));

    /// <summary>Gets or sets whether the input is read-only.</summary>
    public bool IsReadOnly
    {
        get => (bool)GetValue(IsReadOnlyProperty);
        set => SetValue(IsReadOnlyProperty, value);
    }

    /// <summary>Identifies the <see cref="IsReadOnly"/> dependency property.</summary>
    public static readonly DependencyProperty IsReadOnlyProperty =
        DependencyProperty.Register(nameof(IsReadOnly), typeof(bool), typeof(BasaltoRenderingTextBox),
            new FrameworkPropertyMetadata(false, (d, _) => ((BasaltoRenderingTextBox)d).UpdateScene()));

    /// <summary>Gets or sets whether the input is required.</summary>
    public bool Required
    {
        get => (bool)GetValue(RequiredProperty);
        set => SetValue(RequiredProperty, value);
    }

    /// <summary>Identifies the <see cref="Required"/> dependency property.</summary>
    public static readonly DependencyProperty RequiredProperty =
        DependencyProperty.Register(nameof(Required), typeof(bool), typeof(BasaltoRenderingTextBox),
            new FrameworkPropertyMetadata(false, (d, _) => ((BasaltoRenderingTextBox)d).UpdateScene()));

    /// <summary>
    /// Initializes a new instance of the <see cref="BasaltoRenderingTextBox"/> class.
    /// </summary>
    public BasaltoRenderingTextBox()
    {
        _innerTextBox.BorderThickness = new Thickness(0);
        _innerTextBox.Background = Brushes.Transparent;
        _innerTextBox.Padding = new Thickness(0);
        _innerTextBox.FocusVisualStyle = null;
        _innerTextBox.VerticalContentAlignment = VerticalAlignment.Center;
        _innerTextBox.TextChanged += (_, _) =>
        {
            if (_syncingText)
            {
                return;
            }

            _syncingText = true;
            try
            {
                Text = _innerTextBox.Text;
            }
            finally
            {
                _syncingText = false;
            }

            UpdateScene();
        };
        _innerTextBox.GotKeyboardFocus += (_, _) => UpdateScene();
        _innerTextBox.LostKeyboardFocus += (_, _) => UpdateScene();
        _innerTextBox.MouseEnter += (_, _) => UpdateScene();
        _innerTextBox.MouseLeave += (_, _) => UpdateScene();
        IsEnabledChanged += (_, _) => UpdateScene();

        Children.Add(_innerTextBox);

        UpdateScene();
    }

    /// <inheritdoc />
    protected override Size MeasureOverride(Size availableSize)
    {
        var style = ResolveStyle(VisualSpecs.Textbox, VisualStateFromFlags(), null, Size);
        var hasLabel = Label is { Length: > 0 };
        var hasFeedback = !string.IsNullOrEmpty(ErrorText) || !string.IsNullOrEmpty(HelperText);
        var height = TextboxVisualBuilder.GetDesiredHeight(hasLabel, hasFeedback, style);
        var width = double.IsInfinity(availableSize.Width) || availableSize.Width <= 0
            ? 240
            : availableSize.Width;
        return new Size(width, height);
    }

    /// <inheritdoc />
    protected override void UpdateScene()
    {
        var state = VisualStateFromFlags();
        var style = ResolveStyle(VisualSpecs.Textbox, state, null, Size);
        var width = RenderSize.Width > 0 ? RenderSize.Width : Math.Max(1, DesiredSize.Width > 0 ? DesiredSize.Width : 240);
        var height = RenderSize.Height > 0 ? RenderSize.Height : Math.Max(1, DesiredSize.Height);
        var scene = TextboxVisualBuilder.Build(
            VisualSpecs.Textbox,
            style,
            width,
            height,
            Label,
            value: null,
            HelperText,
            ErrorText);
        Surface.Scene = scene;
        Surface.Theme = CurrentTheme;

        var hasLabel = Label is { Length: > 0 };
        var fieldTop = TextboxVisualBuilder.GetFieldTop(hasLabel);
        var fieldHeight = TextboxVisualBuilder.GetFieldHeight(style);
        var paddingInline = style.PaddingInline > 0 ? style.PaddingInline : 12;

        var foreground = CreateBrush(style.Label ?? CurrentTheme.Palette.OnSurfacePrimary);
        _innerTextBox.Margin = new Thickness(paddingInline, fieldTop, paddingInline, 0);
        _innerTextBox.Height = fieldHeight;
        _innerTextBox.HorizontalAlignment = HorizontalAlignment.Stretch;
        _innerTextBox.VerticalAlignment = VerticalAlignment.Top;
        _innerTextBox.FontFamily = new FontFamily("Segoe UI");
        _innerTextBox.FontSize = style.FontSize ?? DesignTokens.FontSizeBody;
        _innerTextBox.FontWeight = ToFontWeight(style.FontWeight);
        _innerTextBox.Foreground = foreground;
        _innerTextBox.CaretBrush = foreground;
        _innerTextBox.IsReadOnly = IsReadOnly;
        _innerTextBox.Focusable = IsEnabled;

        if (!_syncingText && !string.Equals(_innerTextBox.Text, Text, StringComparison.Ordinal))
        {
            _syncingText = true;
            try
            {
                _innerTextBox.Text = Text;
            }
            finally
            {
                _syncingText = false;
            }
        }
    }

    private static void OnTextChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
    {
        if (d is BasaltoRenderingTextBox textbox)
        {
            textbox.UpdateScene();
        }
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

        if (_innerTextBox.IsKeyboardFocused)
        {
            return Basalto.Rendering.VisualState.FocusVisible;
        }

        if (!string.IsNullOrEmpty(ErrorText) || (Required && string.IsNullOrWhiteSpace(Text)))
        {
            return Basalto.Rendering.VisualState.Error;
        }

        if (_innerTextBox.IsMouseOver || IsMouseOver)
        {
            return Basalto.Rendering.VisualState.Hover;
        }

        return Basalto.Rendering.VisualState.Default;
    }

    private static SolidColorBrush CreateBrush(BasaltoColor color)
    {
        var brush = new SolidColorBrush(BasaltoTheme.ToColor(color));
        brush.Freeze();
        return brush;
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
