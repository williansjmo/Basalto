using System.Windows;
using System.Windows.Controls;
using WpfButton = System.Windows.Controls.Button;

namespace Basalto.Wpf.Controls;

/// <summary>
/// A dialog window with title, content, confirm/cancel actions and Basalto styling.
/// </summary>
[TemplatePart(Name = "PART_CloseButton", Type = typeof(WpfButton))]
[TemplatePart(Name = "PART_ConfirmButton", Type = typeof(WpfButton))]
[TemplatePart(Name = "PART_CancelButton", Type = typeof(WpfButton))]
public class Dialog : Window
{
    static Dialog()
    {
        DefaultStyleKeyProperty.OverrideMetadata(typeof(Dialog), new FrameworkPropertyMetadata(typeof(Dialog)));
    }

    /// <summary>Gets or sets the dialog title.</summary>
    public new static readonly DependencyProperty TitleProperty =
        DependencyProperty.Register(nameof(Title), typeof(string), typeof(Dialog),
            new PropertyMetadata(null));

    /// <summary>Gets or sets the dialog title.</summary>
    public new string? Title
    {
        get => (string?)GetValue(TitleProperty);
        set => SetValue(TitleProperty, value);
    }

    /// <summary>Gets or sets the confirm button label.</summary>
    public static readonly DependencyProperty ConfirmTextProperty =
        DependencyProperty.Register(nameof(ConfirmText), typeof(string), typeof(Dialog),
            new PropertyMetadata("Aceptar"));

    /// <summary>Gets or sets the confirm button label.</summary>
    public string? ConfirmText
    {
        get => (string?)GetValue(ConfirmTextProperty);
        set => SetValue(ConfirmTextProperty, value);
    }

    /// <summary>Gets or sets the cancel button label.</summary>
    public static readonly DependencyProperty CancelTextProperty =
        DependencyProperty.Register(nameof(CancelText), typeof(string), typeof(Dialog),
            new PropertyMetadata("Cancelar"));

    /// <summary>Gets or sets the cancel button label.</summary>
    public string? CancelText
    {
        get => (string?)GetValue(CancelTextProperty);
        set => SetValue(CancelTextProperty, value);
    }

    /// <summary>Gets or sets whether the dialog can be dismissed by pressing Escape.</summary>
    public static readonly DependencyProperty ClosableProperty =
        DependencyProperty.Register(nameof(Closable), typeof(bool), typeof(Dialog),
            new PropertyMetadata(true));

    /// <summary>Gets or sets whether the dialog can be dismissed by pressing Escape.</summary>
    public bool Closable
    {
        get => (bool)GetValue(ClosableProperty);
        set => SetValue(ClosableProperty, value);
    }

    /// <summary>Gets or sets the dialog result (true = confirmed, false = cancelled).</summary>
    public new bool? DialogResult
    {
        get => base.DialogResult;
        set => base.DialogResult = value;
    }

    /// <summary>Initializes a new instance of the <see cref="Dialog"/> class.</summary>
    public Dialog()
    {
        WindowStyle = WindowStyle.None;
        AllowsTransparency = true;
        WindowStartupLocation = WindowStartupLocation.CenterOwner;
        ShowInTaskbar = false;
        SizeToContent = SizeToContent.WidthAndHeight;
        MinWidth = 320;
        MaxWidth = 560;
        ResizeMode = ResizeMode.NoResize;
    }

    /// <inheritdoc />
    public override void OnApplyTemplate()
    {
        base.OnApplyTemplate();

        var closeButton = GetTemplateChild("PART_CloseButton") as WpfButton;
        if (closeButton is not null)
        {
            closeButton.Click -= OnCloseClick;
            closeButton.Click += OnCloseClick;
        }

        var confirmButton = GetTemplateChild("PART_ConfirmButton") as WpfButton;
        if (confirmButton is not null)
        {
            confirmButton.Click -= OnConfirmClick;
            confirmButton.Click += OnConfirmClick;
        }

        var cancelButton = GetTemplateChild("PART_CancelButton") as WpfButton;
        if (cancelButton is not null)
        {
            cancelButton.Click -= OnCancelClick;
            cancelButton.Click += OnCancelClick;
        }
    }

    private void OnCloseClick(object sender, RoutedEventArgs e)
    {
        DialogResult = false;
        Close();
    }

    private void OnConfirmClick(object sender, RoutedEventArgs e)
    {
        DialogResult = true;
        Close();
    }

    private void OnCancelClick(object sender, RoutedEventArgs e)
    {
        DialogResult = false;
        Close();
    }

    /// <inheritdoc />
    protected override void OnKeyDown(System.Windows.Input.KeyEventArgs e)
    {
        base.OnKeyDown(e);

        if (Closable && e.Key == System.Windows.Input.Key.Escape)
        {
            DialogResult = false;
            Close();
        }
    }
}
