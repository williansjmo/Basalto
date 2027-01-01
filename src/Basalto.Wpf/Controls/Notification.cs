using System.Timers;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Shapes;
using Basalto.Core.Controls;
using WpfButton = System.Windows.Controls.Button;

namespace Basalto.Wpf.Controls;

/// <summary>
/// A notification toast with title, message, severity, optional actions and Basalto styling.
/// </summary>
/// <remarks>
/// The toast is measured and arranged by the control itself with the same geometry and
/// behaviour as <c>Basalto.WinForms.Controls.Notification</c>, so every Basalto technology
/// shows the same toast.
/// </remarks>
[TemplatePart(Name = "PART_CloseButton", Type = typeof(WpfButton))]
[TemplatePart(Name = "PART_ConfirmButton", Type = typeof(WpfButton))]
[TemplatePart(Name = "PART_CancelButton", Type = typeof(WpfButton))]
[TemplatePart(Name = "IconBadge", Type = typeof(FrameworkElement))]
public class Notification : ContentControl
{
    private const double ToastRadius = 10;
    private const double AccentWidth = 4;
    private const double SidePadding = 16;
    private const double TopPadding = 14;
    private const double BottomPadding = 14;
    private const double IconSize = 28;
    private const double IconGap = 10;
    private const double ActionHeight = 34;
    private const double ActionGap = 8;
    private const double ActionMinWidth = 84;
    private const double ActionTextPadding = 28;
    private const double CloseButtonSize = 32;
    private const double CloseButtonOffset = 6;
    private const double TitleGap = 4;
    private const double ActionsGap = 12;
    private const double TextInset = 20;
    private const double CloseGap = 8;
    private const double DefaultToastWidth = 380;
    private const double MinimumToastHeight = 56;
    private const double TitleLineHeight = 1.2;
    private const double MessageLineHeight = 1.2;

    private const string InfoIconData = "M12 3a9 9 0 1 0 0 18a9 9 0 1 0 0-18M12 11L12 16M12 8L12.01 8";
    private const string SuccessIconData = "M5 12.5l4.5 4.5L19 7.5";
    private const string WarningIconData = "M12 4l8.5 15h-17zM12 10L12 14M12 16.5L12.01 16.5";
    private const string ErrorIconData = "M12 3a9 9 0 1 0 0 18a9 9 0 1 0 0-18M9 9l6 6M15 9l-6 6";

    static Notification()
    {
        DefaultStyleKeyProperty.OverrideMetadata(typeof(Notification), new FrameworkPropertyMetadata(typeof(Notification)));
    }

    /// <summary>Identifies the <see cref="IsOpen"/> dependency property.</summary>
    public static readonly DependencyProperty IsOpenProperty =
        DependencyProperty.Register(nameof(IsOpen), typeof(bool), typeof(Notification),
            new FrameworkPropertyMetadata(false, OnIsOpenChanged));

    /// <summary>Identifies the <see cref="Severity"/> dependency property.</summary>
    public static readonly DependencyProperty SeverityProperty =
        DependencyProperty.Register(nameof(Severity), typeof(InfoBarSeverity), typeof(Notification),
            new FrameworkPropertyMetadata(InfoBarSeverity.Informational, OnSeverityChanged));

    /// <summary>Identifies the <see cref="Title"/> dependency property.</summary>
    public static readonly DependencyProperty TitleProperty =
        DependencyProperty.Register(nameof(Title), typeof(string), typeof(Notification),
            new FrameworkPropertyMetadata(null, OnContentChanged));

    /// <summary>Identifies the <see cref="Message"/> dependency property.</summary>
    public static readonly DependencyProperty MessageProperty =
        DependencyProperty.Register(nameof(Message), typeof(string), typeof(Notification),
            new FrameworkPropertyMetadata(null, OnContentChanged));

    /// <summary>Identifies the <see cref="ConfirmText"/> dependency property.</summary>
    public static readonly DependencyProperty ConfirmTextProperty =
        DependencyProperty.Register(nameof(ConfirmText), typeof(string), typeof(Notification),
            new FrameworkPropertyMetadata("Aceptar", OnActionTextChanged));

    /// <summary>Identifies the <see cref="CancelText"/> dependency property.</summary>
    public static readonly DependencyProperty CancelTextProperty =
        DependencyProperty.Register(nameof(CancelText), typeof(string), typeof(Notification),
            new FrameworkPropertyMetadata("Cancelar", OnActionTextChanged));

    private static readonly DependencyPropertyKey HasActionsPropertyKey =
        DependencyProperty.RegisterReadOnly(nameof(HasActions), typeof(bool), typeof(Notification),
            new FrameworkPropertyMetadata(true));

    /// <summary>Identifies the <see cref="HasActions"/> dependency property.</summary>
    public static readonly DependencyProperty HasActionsProperty = HasActionsPropertyKey.DependencyProperty;

    /// <summary>Identifies the <see cref="Closable"/> dependency property.</summary>
    public static readonly DependencyProperty ClosableProperty =
        DependencyProperty.Register(nameof(Closable), typeof(bool), typeof(Notification),
            new FrameworkPropertyMetadata(true, OnContentChanged));

    /// <summary>Identifies the <see cref="Timeout"/> dependency property.</summary>
    public static readonly DependencyProperty TimeoutProperty =
        DependencyProperty.Register(nameof(Timeout), typeof(int), typeof(Notification),
            new FrameworkPropertyMetadata(5000, OnTimeoutChanged));

    private readonly System.Timers.Timer _autoDismissTimer = new() { AutoReset = false };
    private bool _pointerOver;
    private bool _released;

    /// <summary>Gets or sets whether the notification is visible.</summary>
    public bool IsOpen
    {
        get => (bool)GetValue(IsOpenProperty);
        set => SetValue(IsOpenProperty, value);
    }

    /// <summary>Gets or sets the notification severity, which controls the accent and icon.</summary>
    public InfoBarSeverity Severity
    {
        get => (InfoBarSeverity)GetValue(SeverityProperty);
        set => SetValue(SeverityProperty, value);
    }

    /// <summary>Gets a value indicating whether at least one action button is visible.</summary>
    public bool HasActions => (bool)GetValue(HasActionsProperty);

    /// <summary>Gets or sets the notification title.</summary>
    public string? Title
    {
        get => (string?)GetValue(TitleProperty);
        set => SetValue(TitleProperty, value);
    }

    /// <summary>Gets or sets the notification message.</summary>
    public string? Message
    {
        get => (string?)GetValue(MessageProperty);
        set => SetValue(MessageProperty, value);
    }

    /// <summary>Gets or sets the confirm button label. Set to <see langword="null"/> or empty to hide the button.</summary>
    public string? ConfirmText
    {
        get => (string?)GetValue(ConfirmTextProperty);
        set => SetValue(ConfirmTextProperty, value);
    }

    /// <summary>Gets or sets the cancel button label. Set to <see langword="null"/> or empty to hide the button.</summary>
    public string? CancelText
    {
        get => (string?)GetValue(CancelTextProperty);
        set => SetValue(CancelTextProperty, value);
    }

    /// <summary>Gets or sets whether the notification can be dismissed.</summary>
    public bool Closable
    {
        get => (bool)GetValue(ClosableProperty);
        set => SetValue(ClosableProperty, value);
    }

    /// <summary>Gets or sets the auto-dismiss timeout in milliseconds. A value of zero or less keeps the notification open.</summary>
    public int Timeout
    {
        get => (int)GetValue(TimeoutProperty);
        set => SetValue(TimeoutProperty, value);
    }

    /// <summary>Raised when the open state changes.</summary>
    public event EventHandler? IsOpenChanged;

    /// <summary>Raised when the confirm button is clicked.</summary>
    public event EventHandler<bool>? OnConfirm;

    /// <summary>Raised when the cancel button is clicked.</summary>
    public event EventHandler<bool>? OnCancel;

    /// <summary>Initializes a new instance of the <see cref="Notification"/> class.</summary>
    public Notification()
    {
        Visibility = Visibility.Collapsed;
        _autoDismissTimer.Elapsed += OnAutoDismissElapsed;
        UpdateHasActions();
    }

    /// <inheritdoc />
    public override void OnApplyTemplate()
    {
        base.OnApplyTemplate();

        if (GetTemplateChild("PART_CloseButton") is WpfButton closeButton)
        {
            closeButton.Click -= OnCloseClick;
            closeButton.Click += OnCloseClick;
        }

        if (GetTemplateChild("PART_ConfirmButton") is WpfButton confirmButton)
        {
            confirmButton.Click -= OnConfirmClick;
            confirmButton.Click += OnConfirmClick;
        }

        if (GetTemplateChild("PART_CancelButton") is WpfButton cancelButton)
        {
            cancelButton.Click -= OnCancelClick;
            cancelButton.Click += OnCancelClick;
        }

        UpdateIcon();
        UpdateText();
        UpdateVisibility();
        InvalidateMeasure();
    }

    private static void OnIsOpenChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
    {
        var notification = (Notification)d;
        bool isOpen = (bool)e.NewValue;
        notification.Visibility = isOpen ? Visibility.Visible : Visibility.Collapsed;
        notification.RestartAutoDismissTimer();
        notification.InvalidateMeasure();
        notification.IsOpenChanged?.Invoke(notification, EventArgs.Empty);
    }

    private static void OnTimeoutChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
    {
        ((Notification)d).RestartAutoDismissTimer();
    }

    private static void OnSeverityChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
    {
        var notification = (Notification)d;
        notification.UpdateIcon();
        notification.InvalidateMeasure();
    }

    private static void OnContentChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
    {
        var notification = (Notification)d;
        notification.UpdateText();
        notification.UpdateVisibility();
        notification.InvalidateMeasure();
    }

    private static void OnActionTextChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
    {
        var notification = (Notification)d;
        notification.UpdateHasActions();
        notification.UpdateText();
        notification.UpdateVisibility();
        notification.InvalidateMeasure();
    }

    private static string IconData(InfoBarSeverity severity) => severity switch
    {
        InfoBarSeverity.Success => SuccessIconData,
        InfoBarSeverity.Warning => WarningIconData,
        InfoBarSeverity.Error => ErrorIconData,
        _ => InfoIconData,
    };

    private void UpdateHasActions()
    {
        SetValue(HasActionsPropertyKey, !string.IsNullOrEmpty(ConfirmText) || !string.IsNullOrEmpty(CancelText));
    }

    private void UpdateIcon()
    {
        if (GetTemplateChild("PART_Icon") is Path icon)
        {
            icon.Data = Geometry.Parse(IconData(Severity));
        }
    }

    private void UpdateText()
    {
        if (GetTemplateChild("PART_Title") is TextBlock titleBlock)
        {
            titleBlock.Text = Title ?? string.Empty;
        }

        if (GetTemplateChild("PART_Message") is TextBlock messageBlock)
        {
            messageBlock.Text = Message ?? string.Empty;
        }
    }

    private void UpdateVisibility()
    {
        bool hasTitle = !string.IsNullOrEmpty(Title);
        bool hasMessage = !string.IsNullOrEmpty(Message);
        bool hasContent = hasTitle || hasMessage;

        if (GetTemplateChild("PART_Title") is TextBlock titleBlock)
        {
            titleBlock.Visibility = hasTitle ? Visibility.Visible : Visibility.Collapsed;
        }

        if (GetTemplateChild("PART_Message") is TextBlock messageBlock)
        {
            messageBlock.Visibility = hasMessage ? Visibility.Visible : Visibility.Collapsed;
        }

        if (GetTemplateChild("IconBadge") is FrameworkElement iconBadge)
        {
            iconBadge.Visibility = hasContent ? Visibility.Visible : Visibility.Collapsed;
        }

        if (GetTemplateChild("PART_ConfirmButton") is WpfButton confirmButton)
        {
            confirmButton.Content = ConfirmText ?? string.Empty;
            confirmButton.Visibility = string.IsNullOrEmpty(ConfirmText) ? Visibility.Collapsed : Visibility.Visible;
        }

        if (GetTemplateChild("PART_CancelButton") is WpfButton cancelButton)
        {
            cancelButton.Content = CancelText ?? string.Empty;
            cancelButton.Visibility = string.IsNullOrEmpty(CancelText) ? Visibility.Collapsed : Visibility.Visible;
        }

        if (GetTemplateChild("PART_CloseButton") is WpfButton closeButton)
        {
            closeButton.Visibility = Closable ? Visibility.Visible : Visibility.Collapsed;
        }
    }

    private void RestartAutoDismissTimer()
    {
        if (_released)
        {
            return;
        }

        _autoDismissTimer.Stop();
        if (IsOpen && !_pointerOver && Timeout > 0)
        {
            _autoDismissTimer.Interval = Timeout;
            _autoDismissTimer.Start();
        }
    }

    /// <summary>
    /// Stops the auto-dismiss timer and releases its resources. Called by the toast service when a
    /// toast is removed so the control behaves like a disposed WinForms control.
    /// </summary>
    internal void Release()
    {
        if (_released)
        {
            return;
        }

        _released = true;
        _autoDismissTimer.Stop();
        _autoDismissTimer.Elapsed -= OnAutoDismissElapsed;
        _autoDismissTimer.Dispose();
    }

    /// <inheritdoc />
    protected override void OnMouseEnter(MouseEventArgs e)
    {
        base.OnMouseEnter(e);
        _pointerOver = true;
        _autoDismissTimer.Stop();
    }

    /// <inheritdoc />
    protected override void OnMouseLeave(MouseEventArgs e)
    {
        base.OnMouseLeave(e);
        _pointerOver = false;
        RestartAutoDismissTimer();
    }

    private void OnCloseClick(object sender, RoutedEventArgs e)
    {
        if (!IsOpen || !Closable) return;
        IsOpen = false;
    }

    private void OnConfirmClick(object sender, RoutedEventArgs e)
    {
        if (!IsOpen) return;
        OnConfirm?.Invoke(this, true);
        IsOpen = false;
    }

    private void OnCancelClick(object sender, RoutedEventArgs e)
    {
        if (!IsOpen) return;
        OnCancel?.Invoke(this, false);
        IsOpen = false;
    }

    private void OnAutoDismissElapsed(object? sender, ElapsedEventArgs e)
    {
        if (_released)
        {
            return;
        }

        _autoDismissTimer.Stop();
        if (Dispatcher.HasShutdownStarted || Dispatcher.HasShutdownFinished)
        {
            return;
        }

        Dispatcher.BeginInvoke(new Action(() =>
        {
            if (!_pointerOver && IsOpen)
            {
                IsOpen = false;
            }
        }));
    }

    /// <inheritdoc />
    protected override Size MeasureOverride(Size constraint)
    {
        if (!IsOpen)
        {
            return new Size(0, 0);
        }

        double width = ResolveWidth(constraint);
        ToastLayout layout = CalculateLayout(width);
        return new Size(width, layout.TotalHeight);
    }

    /// <inheritdoc />
    protected override Size ArrangeOverride(Size arrangeBounds)
    {
        if (!IsOpen)
        {
            return new Size(0, 0);
        }

        double width = arrangeBounds.Width > 0 ? arrangeBounds.Width : DefaultToastWidth;
        double height = arrangeBounds.Height > 0 ? arrangeBounds.Height : CalculateLayout(width).TotalHeight;
        ArrangeToast(width, height);
        return arrangeBounds;
    }

    private double ResolveWidth(Size constraint)
    {
        if (!double.IsNaN(Width))
        {
            return Width;
        }

        if (!double.IsInfinity(constraint.Width))
        {
            return constraint.Width;
        }

        if (ActualWidth > 0)
        {
            return ActualWidth;
        }

        return DefaultToastWidth;
    }

    private void ArrangeToast(double width, double height)
    {
        ToastLayout layout = CalculateLayout(Math.Max(1, width));

        if (GetTemplateChild("Card") is FrameworkElement card)
        {
            card.Arrange(new Rect(0, 0, width, height));
        }

        if (GetTemplateChild("PART_Title") is FrameworkElement title)
        {
            title.Arrange(layout.TitleRect);
        }

        if (GetTemplateChild("PART_Message") is FrameworkElement message)
        {
            message.Arrange(layout.MessageRect);
        }

        if (GetTemplateChild("IconBadge") is FrameworkElement iconBadge && !layout.IconRect.IsEmpty)
        {
            iconBadge.Arrange(layout.IconRect);
        }

        ArrangePart("PART_ConfirmButton", layout.ConfirmRect);
        ArrangePart("PART_CancelButton", layout.CancelRect);
        ArrangePart("PART_CloseButton", layout.CloseRect);
    }

    private void ArrangePart(string partName, Rect rect)
    {
        if (GetTemplateChild(partName) is FrameworkElement part)
        {
            part.Arrange(rect);
        }
    }

    private ToastLayout CalculateLayout(double width)
    {
        bool hasTitle = !string.IsNullOrEmpty(Title);
        bool hasMessage = !string.IsNullOrEmpty(Message);
        bool hasClose = Closable;
        bool showConfirm = !string.IsNullOrEmpty(ConfirmText);
        bool showCancel = !string.IsNullOrEmpty(CancelText);
        bool hasActions = showConfirm || showCancel;

        double textLeft = SidePadding + IconSize + IconGap;
        double textRight = Math.Max(textLeft + TextInset, width - SidePadding);
        double titleWidth = Math.Max(TextInset, textRight - textLeft - (hasClose ? CloseButtonSize + CloseGap : 0));
        double messageWidth = Math.Max(TextInset, textRight - textLeft);

        double top = TopPadding;
        Rect titleRect = Rect.Empty;
        if (hasTitle)
        {
            double titleHeight = MeasureWrapped(Title, titleWidth, TitleLineHeight, true);
            titleRect = new Rect(textLeft, top, titleWidth, titleHeight);
            top += titleHeight + (hasMessage ? TitleGap : 0);
        }

        Rect messageRect = Rect.Empty;
        double textBottom = top;
        if (hasMessage)
        {
            double messageHeight = MeasureWrapped(Message, messageWidth, MessageLineHeight, false);
            messageRect = new Rect(textLeft, top, messageWidth, messageHeight);
            textBottom = top + messageHeight;
        }

        double contentBottom = hasTitle || hasMessage
            ? Math.Max(textBottom, TopPadding + IconSize)
            : TopPadding;

        Rect confirmRect = Rect.Empty;
        Rect cancelRect = Rect.Empty;
        double bottom = contentBottom + BottomPadding;
        if (hasActions)
        {
            double actionsTop = contentBottom + ActionsGap;
            if (showConfirm)
            {
                double confirmWidth = Math.Max(ActionMinWidth, MeasureSingleLine(ConfirmText) + ActionTextPadding);
                confirmRect = new Rect(width - SidePadding - confirmWidth, actionsTop, confirmWidth, ActionHeight);
            }

            if (showCancel)
            {
                double cancelWidth = Math.Max(ActionMinWidth, MeasureSingleLine(CancelText) + ActionTextPadding);
                double cancelRight = showConfirm ? confirmRect.Left - ActionGap : width - SidePadding;
                cancelRect = new Rect(cancelRight - cancelWidth, actionsTop, cancelWidth, ActionHeight);
            }

            bottom = actionsTop + ActionHeight + BottomPadding;
        }

        Rect closeRect = hasClose
            ? new Rect(width - SidePadding - CloseButtonSize + CloseButtonOffset, TopPadding - 4, CloseButtonSize, CloseButtonSize)
            : Rect.Empty;

        double totalHeight = Math.Max(MinimumToastHeight, bottom);
        Rect iconRect = hasTitle || hasMessage
            ? new Rect(SidePadding, TopPadding, IconSize, IconSize)
            : Rect.Empty;

        return new ToastLayout(iconRect, titleRect, messageRect, confirmRect, cancelRect, closeRect, totalHeight);
    }

    private double MeasureWrapped(string? text, double width, double lineHeight, bool bold)
    {
        if (string.IsNullOrEmpty(text))
        {
            return 0;
        }

        TextBlock probe = CreateProbe(text, bold);
        probe.TextWrapping = TextWrapping.Wrap;
        probe.Width = width;
        probe.Measure(new Size(width, double.PositiveInfinity));
        return Math.Max(probe.FontSize * lineHeight, probe.DesiredSize.Height);
    }

    private double MeasureSingleLine(string? text)
    {
        if (string.IsNullOrEmpty(text))
        {
            return 0;
        }

        TextBlock probe = CreateProbe(text, false);
        probe.TextWrapping = TextWrapping.NoWrap;
        probe.Measure(new Size(double.PositiveInfinity, double.PositiveInfinity));
        return probe.DesiredSize.Width;
    }

    private TextBlock CreateProbe(string text, bool bold)
    {
        double fontSize = GetTemplateChild("PART_Title") is TextBlock title && title.FontSize > 0
            ? title.FontSize
            : 14;
        FontFamily fontFamily = GetTemplateChild("PART_Title") is TextBlock titleBlock
            ? titleBlock.FontFamily
            : SystemFonts.MessageFontFamily;

        return new TextBlock
        {
            Text = text,
            FontFamily = fontFamily,
            FontSize = fontSize,
            FontWeight = bold ? FontWeights.SemiBold : FontWeights.Normal,
        };
    }

    private readonly record struct ToastLayout(
        Rect IconRect,
        Rect TitleRect,
        Rect MessageRect,
        Rect ConfirmRect,
        Rect CancelRect,
        Rect CloseRect,
        double TotalHeight);
}
