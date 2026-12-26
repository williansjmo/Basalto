using System;
using System.Windows;
using System.Windows.Controls;
using Microsoft.Win32;
using WpfButton = System.Windows.Controls.Button;

namespace Basalto.Wpf.Controls;

/// <summary>
/// A file input with a browse button and file name display, styled with Basalto tokens.
/// </summary>
[TemplatePart(Name = "PART_Display", Type = typeof(TextBlock))]
[TemplatePart(Name = "PART_Button", Type = typeof(WpfButton))]
public class FileInput : Control
{
    static FileInput()
    {
        DefaultStyleKeyProperty.OverrideMetadata(typeof(FileInput), new FrameworkPropertyMetadata(typeof(FileInput)));
    }

    private TextBlock? _display;
    private WpfButton? _button;

    /// <summary>Gets or sets the selected file name.</summary>
    public static readonly DependencyProperty ValueProperty =
        DependencyProperty.Register(nameof(Value), typeof(string), typeof(FileInput),
            new FrameworkPropertyMetadata(null, FrameworkPropertyMetadataOptions.BindsTwoWayByDefault, OnValueChanged));

    /// <summary>Gets or sets the selected file name.</summary>
    public string? Value
    {
        get => (string?)GetValue(ValueProperty);
        set => SetValue(ValueProperty, value);
    }

    /// <summary>Gets or sets the associated label text.</summary>
    public static readonly DependencyProperty LabelProperty =
        DependencyProperty.Register(nameof(Label), typeof(string), typeof(FileInput), new PropertyMetadata(null));

    /// <summary>Gets or sets the associated label text.</summary>
    public string? Label
    {
        get => (string?)GetValue(LabelProperty);
        set => SetValue(LabelProperty, value);
    }

    /// <summary>Gets or sets optional helper text.</summary>
    public static readonly DependencyProperty HelperTextProperty =
        DependencyProperty.Register(nameof(HelperText), typeof(string), typeof(FileInput), new PropertyMetadata(null));

    /// <summary>Gets or sets optional helper text.</summary>
    public string? HelperText
    {
        get => (string?)GetValue(HelperTextProperty);
        set => SetValue(HelperTextProperty, value);
    }

    /// <summary>Gets or sets optional error text.</summary>
    public static readonly DependencyProperty ErrorTextProperty =
        DependencyProperty.Register(nameof(ErrorText), typeof(string), typeof(FileInput),
            new PropertyMetadata(null, OnErrorTextChanged));

    /// <summary>Gets or sets optional error text.</summary>
    public string? ErrorText
    {
        get => (string?)GetValue(ErrorTextProperty);
        set => SetValue(ErrorTextProperty, value);
    }

    private static readonly DependencyPropertyKey HasErrorPropertyKey =
        DependencyProperty.RegisterReadOnly(nameof(HasError), typeof(bool), typeof(FileInput), new PropertyMetadata(false));

    /// <summary>Gets a value indicating whether the field has an error.</summary>
    public static readonly DependencyProperty HasErrorProperty = HasErrorPropertyKey.DependencyProperty;

    /// <summary>Gets a value indicating whether the field has an error.</summary>
    public bool HasError => (bool)GetValue(HasErrorProperty);

    private static void OnErrorTextChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
    {
        if (d is FileInput input)
        {
            input.SetValue(HasErrorPropertyKey, !string.IsNullOrEmpty(input.ErrorText));
        }
    }

    /// <summary>Gets or sets the placeholder text.</summary>
    public static readonly DependencyProperty PlaceholderProperty =
        DependencyProperty.Register(nameof(Placeholder), typeof(string), typeof(FileInput),
            new PropertyMetadata("Seleccionar archivo"));

    /// <summary>Gets or sets the placeholder text.</summary>
    public string Placeholder
    {
        get => (string)GetValue(PlaceholderProperty);
        set => SetValue(PlaceholderProperty, value);
    }

    /// <summary>Gets or sets whether a file is required.</summary>
    public static readonly DependencyProperty IsRequiredProperty =
        DependencyProperty.Register(nameof(IsRequired), typeof(bool), typeof(FileInput), new PropertyMetadata(false));

    /// <summary>Gets or sets whether a file is required.</summary>
    public bool IsRequired
    {
        get => (bool)GetValue(IsRequiredProperty);
        set => SetValue(IsRequiredProperty, value);
    }

    /// <summary>Gets or sets whether the input is read-only.</summary>
    public static readonly DependencyProperty IsReadOnlyProperty =
        DependencyProperty.Register(nameof(IsReadOnly), typeof(bool), typeof(FileInput), new PropertyMetadata(false));

    /// <summary>Gets or sets whether the input is read-only.</summary>
    public bool IsReadOnly
    {
        get => (bool)GetValue(IsReadOnlyProperty);
        set => SetValue(IsReadOnlyProperty, value);
    }

    /// <inheritdoc />
    public override void OnApplyTemplate()
    {
        base.OnApplyTemplate();

        _display = GetTemplateChild("PART_Display") as TextBlock;
        _button = GetTemplateChild("PART_Button") as WpfButton;

        if (_button is not null)
        {
            _button.Click -= OnButtonClick;
            _button.Click += OnButtonClick;
        }

        UpdateDisplay();
    }

    private static void OnValueChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
    {
        var picker = (FileInput)d;
        picker.UpdateDisplay();
    }

    private void OnButtonClick(object sender, RoutedEventArgs e)
    {
        if (!IsEnabled || IsReadOnly)
        {
            return;
        }

        var dialog = new OpenFileDialog
        {
            Multiselect = false,
            CheckFileExists = true
        };

        if (dialog.ShowDialog() == true)
        {
            Value = dialog.FileName;
        }
    }

    private void UpdateDisplay()
    {
        if (_display is not null)
        {
            _display.Text = Value ?? Placeholder;
        }
    }
}
