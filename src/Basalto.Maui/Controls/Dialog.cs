using System;
using Basalto.Core.Controls;
using Microsoft.Maui.Controls;
using Microsoft.Maui.Controls.Shapes;

namespace Basalto.Maui.Controls;

/// <summary>
/// A modal dialog with title, content, confirm/cancel actions and Basalto theming.
/// </summary>
public class Dialog : ContentView
{
    /// <summary>Identifies the <see cref="Title"/> bindable property.</summary>
    public static readonly BindableProperty TitleProperty = BindableProperty.Create(
        nameof(Title),
        typeof(string),
        typeof(Dialog),
        null,
        propertyChanged: OnVisualPropertyChanged);

    /// <summary>Gets or sets the dialog title.</summary>
    public string? Title
    {
        get => (string?)GetValue(TitleProperty);
        set => SetValue(TitleProperty, value);
    }

    /// <summary>Identifies the <see cref="DialogContent"/> bindable property.</summary>
    public static readonly BindableProperty DialogContentProperty = BindableProperty.Create(
        nameof(DialogContent),
        typeof(View),
        typeof(Dialog),
        null,
        propertyChanged: OnVisualPropertyChanged);

    /// <summary>Gets or sets the dialog content.</summary>
    public View? DialogContent
    {
        get => (View?)GetValue(DialogContentProperty);
        set => SetValue(DialogContentProperty, value);
    }

    /// <summary>Identifies the <see cref="ConfirmText"/> bindable property.</summary>
    public static readonly BindableProperty ConfirmTextProperty = BindableProperty.Create(
        nameof(ConfirmText),
        typeof(string),
        typeof(Dialog),
        "Aceptar",
        propertyChanged: OnVisualPropertyChanged);

    /// <summary>Gets or sets the confirm button label.</summary>
    public string? ConfirmText
    {
        get => (string?)GetValue(ConfirmTextProperty);
        set => SetValue(ConfirmTextProperty, value);
    }

    /// <summary>Identifies the <see cref="CancelText"/> bindable property.</summary>
    public static readonly BindableProperty CancelTextProperty = BindableProperty.Create(
        nameof(CancelText),
        typeof(string),
        typeof(Dialog),
        "Cancelar",
        propertyChanged: OnVisualPropertyChanged);

    /// <summary>Gets or sets the cancel button label.</summary>
    public string? CancelText
    {
        get => (string?)GetValue(CancelTextProperty);
        set => SetValue(CancelTextProperty, value);
    }

    /// <summary>Identifies the <see cref="Closable"/> bindable property.</summary>
    public static readonly BindableProperty ClosableProperty = BindableProperty.Create(
        nameof(Closable),
        typeof(bool),
        typeof(Dialog),
        true,
        propertyChanged: OnVisualPropertyChanged);

    /// <summary>Gets or sets whether the dialog can be dismissed by tapping outside.</summary>
    public bool Closable
    {
        get => (bool)GetValue(ClosableProperty);
        set => SetValue(ClosableProperty, value);
    }

    /// <summary>Gets or sets the dialog result (true = confirmed, false = cancelled).</summary>
    public bool? DialogResult
    {
        get => (bool?)GetValue(DialogResultProperty);
        set => SetValue(DialogResultProperty, value);
    }

    /// <summary>Identifies the <see cref="DialogResult"/> bindable property.</summary>
    public static readonly BindableProperty DialogResultProperty = BindableProperty.Create(
        nameof(DialogResult),
        typeof(bool?),
        typeof(Dialog),
        null,
        propertyChanged: OnVisualPropertyChanged);

    private readonly Border _backdrop = new()
    {
        BackgroundColor = new Color(0, 0, 0, 0.5f),
        InputTransparent = true,
        IsVisible = false,
    };

    private readonly Border _dialogBorder = new()
    {
        StrokeShape = new RoundRectangle { CornerRadius = 14 },
        StrokeThickness = 1,
        Padding = new Thickness(20),
        BackgroundColor = Colors.Transparent,
        IsVisible = false,
    };

    private readonly StackLayout _dialogStack = new()
    {
        Spacing = 16,
        HorizontalOptions = LayoutOptions.Center,
        VerticalOptions = LayoutOptions.Center,
    };

    private readonly Label _titleLabelControl = new()
    {
        FontSize = 20,
        FontAttributes = FontAttributes.Bold,
        HorizontalOptions = LayoutOptions.Start,
    };

    private readonly ContentView _contentView = new()
    {
        HorizontalOptions = LayoutOptions.Start,
    };

    private readonly Button _confirmButton = new()
    {
        Text = "Aceptar",
        WidthRequest = 100,
        HorizontalOptions = LayoutOptions.End,
    };

    private readonly Button _cancelButton = new()
    {
        Text = "Cancelar",
        WidthRequest = 100,
        HorizontalOptions = LayoutOptions.End,
    };

    /// <summary>Gets or sets the callback invoked when the dialog result changes.</summary>
    public event EventHandler<bool?>? ValueChanged;

    /// <summary>Initializes a new instance of the <see cref="Dialog"/> class.</summary>
    public Dialog()
    {
        _cancelButton.Clicked += OnCancelClicked;
        _confirmButton.Clicked += OnConfirmClicked;

        var actionsStack = new StackLayout
        {
            Orientation = StackOrientation.Horizontal,
            Spacing = 8,
            HorizontalOptions = LayoutOptions.End,
            Children = { _cancelButton, _confirmButton },
        };

        _dialogStack.Children.Add(_titleLabelControl);
        _dialogStack.Children.Add(_contentView);
        _dialogStack.Children.Add(actionsStack);

        _dialogBorder.Content = _dialogStack;

        var mainGrid = new Grid
        {
            VerticalOptions = LayoutOptions.Center,
            HorizontalOptions = LayoutOptions.Center,
        };
        mainGrid.Add(_backdrop, 0, 0);
        mainGrid.Add(_dialogBorder, 0, 0);

        Content = mainGrid;

        ThemeHelper.Attach(this, ApplyTheme);
        ApplyTheme();
    }

    private void ApplyTheme()
    {
        _backdrop.BackgroundColor = new Color(0, 0, 0, 0.5f);
        _dialogBorder.BackgroundColor = ThemeColors.SurfaceRaised;
        _dialogBorder.Stroke = new SolidColorBrush(ThemeColors.BorderControl);
        _dialogBorder.StrokeThickness = 1;

        _titleLabelControl.Text = Title;
        _titleLabelControl.IsVisible = !string.IsNullOrEmpty(Title);
        _titleLabelControl.TextColor = ThemeColors.OnSurfacePrimary;

        _contentView.Content = DialogContent;

        _confirmButton.Text = ConfirmText ?? "Aceptar";
        _confirmButton.BackgroundColor = ThemeColors.AccentContainer;
        _confirmButton.TextColor = ThemeColors.AccentOnContainer;

        _cancelButton.Text = CancelText ?? "Cancelar";
        _cancelButton.BackgroundColor = Colors.Transparent;
        _cancelButton.TextColor = ThemeColors.OnSurfacePrimary;
        _cancelButton.BorderColor = ThemeColors.BorderControl;
        _cancelButton.BorderWidth = 1;

        _backdrop.IsVisible = IsOpen;
        _dialogBorder.IsVisible = IsOpen;
    }

    private bool _isOpen;
    /// <summary>Gets or sets whether the dialog is open.</summary>
    public bool IsOpen
    {
        get => _isOpen;
        set
        {
            if (_isOpen != value)
            {
                _isOpen = value;
                ApplyTheme();
            }
        }
    }

    private void OnConfirmClicked(object? sender, EventArgs e)
    {
        DialogResult = true;
        ValueChanged?.Invoke(this, DialogResult);
        IsOpen = false;
    }

    private void OnCancelClicked(object? sender, EventArgs e)
    {
        DialogResult = false;
        ValueChanged?.Invoke(this, DialogResult);
        IsOpen = false;
    }

    private static void OnVisualPropertyChanged(BindableObject bindable, object oldValue, object newValue)
    {
        var dialog = (Dialog)bindable;
        dialog.ApplyTheme();
    }
}
