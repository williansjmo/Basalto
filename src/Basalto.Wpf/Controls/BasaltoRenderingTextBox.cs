using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using Basalto.Core.Rendering;
using Basalto.Rendering;
using Basalto.Rendering.VisualBuilders;
using Basalto.Wpf.Rendering;

namespace Basalto.Wpf.Controls;

/// <summary>
/// Control piloto de cuadro de texto que renderiza su croma (fondo, borde, etiqueta, helper, error,
/// anillo de foco) mediante la <em>display list</em> compartida de <see cref="Basalto.Rendering"/>, y
/// delega la edición de texto a un <see cref="System.Windows.Controls.TextBox"/> nativo de WPF
/// (ADR 0002). Sirve de prueba de concepto para la migración de controles nativos al display list
/// compartido (Fase 2 de ADR 0007).
/// </summary>
[TemplatePart(Name = "PART_InnerTextBox", Type = typeof(System.Windows.Controls.TextBox))]
public class BasaltoRenderingTextBox : Control
{
    static BasaltoRenderingTextBox()
    {
        DefaultStyleKeyProperty.OverrideMetadata(typeof(BasaltoRenderingTextBox), new FrameworkPropertyMetadata(typeof(BasaltoRenderingTextBox)));
    }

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

    private static void OnTextChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
    {
        if (d is BasaltoRenderingTextBox tb)
        {
            tb.InvalidateVisual();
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
        DependencyProperty.Register(nameof(Label), typeof(string), typeof(BasaltoRenderingTextBox),
            new FrameworkPropertyMetadata(null, FrameworkPropertyMetadataOptions.AffectsRender));

    /// <summary>Gets or sets the helper text shown below the input.</summary>
    public string? HelperText
    {
        get => (string?)GetValue(HelperTextProperty);
        set => SetValue(HelperTextProperty, value);
    }

    /// <summary>Identifies the <see cref="HelperText"/> dependency property.</summary>
    public static readonly DependencyProperty HelperTextProperty =
        DependencyProperty.Register(nameof(HelperText), typeof(string), typeof(BasaltoRenderingTextBox),
            new FrameworkPropertyMetadata(null, FrameworkPropertyMetadataOptions.AffectsRender));

    /// <summary>Gets or sets the error text shown below the input.</summary>
    public string? ErrorText
    {
        get => (string?)GetValue(ErrorTextProperty);
        set => SetValue(ErrorTextProperty, value);
    }

    /// <summary>Identifies the <see cref="ErrorText"/> dependency property.</summary>
    public static readonly DependencyProperty ErrorTextProperty =
        DependencyProperty.Register(nameof(ErrorText), typeof(string), typeof(BasaltoRenderingTextBox),
            new FrameworkPropertyMetadata(null, FrameworkPropertyMetadataOptions.AffectsRender));

    /// <summary>Gets or sets the size key (<c>sm</c>, <c>md</c>, <c>lg</c>).</summary>
    public string Size
    {
        get => (string)GetValue(SizeProperty);
        set => SetValue(SizeProperty, value);
    }

    /// <summary>Identifies the <see cref="Size"/> dependency property.</summary>
    public static readonly DependencyProperty SizeProperty =
        DependencyProperty.Register(nameof(Size), typeof(string), typeof(BasaltoRenderingTextBox),
            new PropertyMetadata("md", (d, _) => ((BasaltoRenderingTextBox)d).InvalidateVisual()));

    /// <summary>Gets or sets whether the input is read-only.</summary>
    public bool IsReadOnly
    {
        get => (bool)GetValue(IsReadOnlyProperty);
        set => SetValue(IsReadOnlyProperty, value);
    }

    /// <summary>Identifies the <see cref="IsReadOnly"/> dependency property.</summary>
    public static readonly DependencyProperty IsReadOnlyProperty =
        DependencyProperty.Register(nameof(IsReadOnly), typeof(bool), typeof(BasaltoRenderingTextBox),
            new FrameworkPropertyMetadata(false, FrameworkPropertyMetadataOptions.AffectsRender));

    /// <summary>Gets or sets whether the input is required.</summary>
    public bool Required
    {
        get => (bool)GetValue(RequiredProperty);
        set => SetValue(RequiredProperty, value);
    }

    /// <summary>Identifies the <see cref="Required"/> dependency property.</summary>
    public static readonly DependencyProperty RequiredProperty =
        DependencyProperty.Register(nameof(Required), typeof(bool), typeof(BasaltoRenderingTextBox),
            new FrameworkPropertyMetadata(false, FrameworkPropertyMetadataOptions.AffectsRender));

    private System.Windows.Controls.TextBox? _innerTextBox;
    private RenderingSurface? _surface;

    /// <inheritdoc />
    public override void OnApplyTemplate()
    {
        base.OnApplyTemplate();
        _innerTextBox = GetTemplateChild("PART_InnerTextBox") as System.Windows.Controls.TextBox;
        _surface = GetTemplateChild("PART_Surface") as RenderingSurface;

        if (_innerTextBox is not null)
        {
            _innerTextBox.Text = Text;
            _innerTextBox.TextChanged += (_, _) =>
            {
                Text = _innerTextBox.Text;
                InvalidateVisual();
            };
            _innerTextBox.GotFocus += (_, _) => InvalidateVisual();
            _innerTextBox.LostFocus += (_, _) => InvalidateVisual();
            _innerTextBox.IsEnabled = IsEnabled;
            _innerTextBox.IsReadOnly = IsReadOnly;
        }

        UpdateScene();
    }

    /// <inheritdoc />
    protected override void OnRenderSizeChanged(SizeChangedInfo sizeInfo)
    {
        base.OnRenderSizeChanged(sizeInfo);
        UpdateScene();
    }

    private static void OnTextChangedStatic(DependencyObject d, DependencyPropertyChangedEventArgs e)
    {
        if (d is BasaltoRenderingTextBox tb)
        {
            tb.InvalidateVisual();
        }
    }

    private void UpdateScene()
    {
        if (_surface is null || _innerTextBox is null)
        {
            return;
        }

        var theme = Basalto.Core.Theming.ThemeCatalog.Light;
        var resolver = new StyleResolver(theme);
        var state = VisualStateFromFlags();
        var style = resolver.Resolve(VisualSpecs.Textbox, state, null, Size);

        var scene = TextboxVisualBuilder.Build(
            VisualSpecs.Textbox,
            style,
            RenderSize.Width,
            RenderSize.Height,
            Label,
            Text,
            HelperText,
            ErrorText);

        _surface.Scene = scene;
        _surface.Theme = theme;

        // Position the native text box inside the painted field area.
        var paddingInline = style.PaddingInline;
        var fieldTop = Label is { Length: > 0 }
            ? (style.FontSize.GetValueOrDefault(Basalto.Core.Theming.DesignTokens.FontSizeLabel) * 0.8) + Basalto.Core.Theming.DesignTokens.Spacing4
            : 0.0;

        _innerTextBox.Margin = new Thickness(paddingInline, fieldTop, paddingInline, 0);
        _innerTextBox.VerticalAlignment = VerticalAlignment.Top;
        _innerTextBox.HorizontalAlignment = HorizontalAlignment.Stretch;
        _innerTextBox.BorderThickness = new Thickness(0);
        _innerTextBox.Background = Brushes.Transparent;
        _innerTextBox.Focusable = !IsReadOnly && IsEnabled;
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

        if (_innerTextBox is { IsKeyboardFocused: true })
        {
            return Basalto.Rendering.VisualState.FocusVisible;
        }

        if (!string.IsNullOrEmpty(ErrorText) || (Required && string.IsNullOrWhiteSpace(Text)))
        {
            return Basalto.Rendering.VisualState.Error;
        }

        if (IsMouseOver)
        {
            return Basalto.Rendering.VisualState.Hover;
        }

        return Basalto.Rendering.VisualState.Default;
    }
}
