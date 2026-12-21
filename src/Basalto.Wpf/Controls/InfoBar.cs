using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using Basalto.Core.Controls;

namespace Basalto.Wpf.Controls;

/// <summary>
/// A styled info bar for inline messaging with severity levels.
/// </summary>
[TemplatePart(Name = "PART_Icon", Type = typeof(ContentControl))]
[TemplatePart(Name = "PART_Title", Type = typeof(TextBlock))]
[TemplatePart(Name = "PART_Message", Type = typeof(ContentControl))]
[TemplatePart(Name = "PART_Action", Type = typeof(Button))]
[TemplatePart(Name = "PART_Dismiss", Type = typeof(Button))]
public class InfoBar : ContentControl
{
    static InfoBar()
    {
        DefaultStyleKeyProperty.OverrideMetadata(typeof(InfoBar), new FrameworkPropertyMetadata(typeof(InfoBar)));
    }

    /// <summary>Gets or sets the info bar severity.</summary>
    public InfoBarSeverity Severity
    {
        get => (InfoBarSeverity)GetValue(SeverityProperty);
        set => SetValue(SeverityProperty, value);
    }

    /// <summary>Identifies the <see cref="Severity"/> dependency property.</summary>
    public static readonly DependencyProperty SeverityProperty =
        DependencyProperty.Register(nameof(Severity), typeof(InfoBarSeverity), typeof(InfoBar),
            new FrameworkPropertyMetadata(InfoBarSeverity.Informational, FrameworkPropertyMetadataOptions.AffectsRender));

    /// <summary>Gets or sets the title text.</summary>
    public string? Title
    {
        get => (string?)GetValue(TitleProperty);
        set => SetValue(TitleProperty, value);
    }

    /// <summary>Identifies the <see cref="Title"/> dependency property.</summary>
    public static readonly DependencyProperty TitleProperty =
        DependencyProperty.Register(nameof(Title), typeof(string), typeof(InfoBar),
            new FrameworkPropertyMetadata(null, FrameworkPropertyMetadataOptions.AffectsRender));

    /// <summary>Gets or sets the message text.</summary>
    public string? Message
    {
        get => (string?)GetValue(MessageProperty);
        set => SetValue(MessageProperty, value);
    }

    /// <summary>Identifies the <see cref="Message"/> dependency property.</summary>
    public static readonly DependencyProperty MessageProperty =
        DependencyProperty.Register(nameof(Message), typeof(string), typeof(InfoBar),
            new FrameworkPropertyMetadata(null, FrameworkPropertyMetadataOptions.AffectsRender));

    /// <summary>Gets or sets whether the info bar can be dismissed.</summary>
    public bool IsDismissible
    {
        get => (bool)GetValue(IsDismissibleProperty);
        set => SetValue(IsDismissibleProperty, value);
    }

    /// <summary>Identifies the <see cref="IsDismissible"/> dependency property.</summary>
    public static readonly DependencyProperty IsDismissibleProperty =
        DependencyProperty.Register(nameof(IsDismissible), typeof(bool), typeof(InfoBar),
            new FrameworkPropertyMetadata(false, FrameworkPropertyMetadataOptions.AffectsRender));

    /// <summary>Gets or sets whether the info bar is open (visible).</summary>
    public bool IsOpen
    {
        get => (bool)GetValue(IsOpenProperty);
        set => SetValue(IsOpenProperty, value);
    }

    /// <summary>Identifies the <see cref="IsOpen"/> dependency property.</summary>
    public static readonly DependencyProperty IsOpenProperty =
        DependencyProperty.Register(nameof(IsOpen), typeof(bool), typeof(InfoBar),
            new FrameworkPropertyMetadata(true, FrameworkPropertyMetadataOptions.AffectsRender));

    /// <summary>Raised when the info bar is dismissed.</summary>
    public event RoutedEventHandler? Dismissed
    {
        add { AddHandler(DismissedEvent, value); }
        remove { RemoveHandler(DismissedEvent, value); }
    }

    /// <summary>Identifies the <see cref="Dismissed"/> routed event.</summary>
    public static readonly RoutedEvent DismissedEvent =
        EventManager.RegisterRoutedEvent(nameof(Dismissed), RoutingStrategy.Bubble, typeof(RoutedEventHandler), typeof(InfoBar));
}
