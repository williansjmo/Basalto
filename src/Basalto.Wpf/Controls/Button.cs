using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using Basalto.Core.Controls;

namespace Basalto.Wpf.Controls;

/// <summary>
/// A styled action button with variants, sizes, icon support and loading state.
/// </summary>
[TemplatePart(Name = "PART_ContentPresenter", Type = typeof(ContentPresenter))]
public class Button : System.Windows.Controls.Button
{
    static Button()
    {
        DefaultStyleKeyProperty.OverrideMetadata(typeof(Button), new FrameworkPropertyMetadata(typeof(Button)));
    }

    /// <summary>Gets or sets the visual variant of the button.</summary>
    public ButtonVariant Variant
    {
        get => (ButtonVariant)GetValue(VariantProperty);
        set => SetValue(VariantProperty, value);
    }

    /// <summary>Identifies the <see cref="Variant"/> dependency property.</summary>
    public static readonly DependencyProperty VariantProperty =
        DependencyProperty.Register(nameof(Variant), typeof(ButtonVariant), typeof(Button),
            new FrameworkPropertyMetadata(ButtonVariant.Primary, FrameworkPropertyMetadataOptions.AffectsRender));

    /// <summary>Gets or sets the size of the button.</summary>
    public ButtonSize Size
    {
        get => (ButtonSize)GetValue(SizeProperty);
        set => SetValue(SizeProperty, value);
    }

    /// <summary>Identifies the <see cref="Size"/> dependency property.</summary>
    public static readonly DependencyProperty SizeProperty =
        DependencyProperty.Register(nameof(Size), typeof(ButtonSize), typeof(Button),
            new FrameworkPropertyMetadata(ButtonSize.Medium, FrameworkPropertyMetadataOptions.AffectsRender));

    /// <summary>Gets or sets the icon placement relative to the content.</summary>
    public ButtonIconPlacement IconPlacement
    {
        get => (ButtonIconPlacement)GetValue(IconPlacementProperty);
        set => SetValue(IconPlacementProperty, value);
    }

    /// <summary>Identifies the <see cref="IconPlacement"/> dependency property.</summary>
    public static readonly DependencyProperty IconPlacementProperty =
        DependencyProperty.Register(nameof(IconPlacement), typeof(ButtonIconPlacement), typeof(Button),
            new FrameworkPropertyMetadata(ButtonIconPlacement.Start, FrameworkPropertyMetadataOptions.AffectsRender));

    /// <summary>Gets or sets the icon geometry to display.</summary>
    public Geometry? Icon
    {
        get => (Geometry?)GetValue(IconProperty);
        set => SetValue(IconProperty, value);
    }

    /// <summary>Identifies the <see cref="Icon"/> dependency property.</summary>
    public static readonly DependencyProperty IconProperty =
        DependencyProperty.Register(nameof(Icon), typeof(Geometry), typeof(Button),
            new FrameworkPropertyMetadata(null, FrameworkPropertyMetadataOptions.AffectsRender));

    /// <summary>Gets or sets whether the button shows a loading spinner.</summary>
    public bool IsLoading
    {
        get => (bool)GetValue(IsLoadingProperty);
        set => SetValue(IsLoadingProperty, value);
    }

    /// <summary>Identifies the <see cref="IsLoading"/> dependency property.</summary>
    public static readonly DependencyProperty IsLoadingProperty =
        DependencyProperty.Register(nameof(IsLoading), typeof(bool), typeof(Button),
            new FrameworkPropertyMetadata(false, FrameworkPropertyMetadataOptions.AffectsRender));
}
