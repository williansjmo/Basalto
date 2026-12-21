using Basalto.Core.Controls;
using Microsoft.Maui.Controls;

namespace Basalto.Maui.Controls;

/// <summary>
/// A styled action button with variants, sizes, optional icon and loading state.
/// </summary>
public class Button : Microsoft.Maui.Controls.Button
{
    /// <summary>Identifies the <see cref="Variant"/> bindable property.</summary>
    public static readonly BindableProperty VariantProperty = BindableProperty.Create(
        nameof(Variant),
        typeof(ButtonVariant),
        typeof(Button),
        ButtonVariant.Primary,
        propertyChanged: OnVisualPropertyChanged);

    /// <summary>Identifies the <see cref="Size"/> bindable property.</summary>
    public static readonly BindableProperty SizeProperty = BindableProperty.Create(
        nameof(Size),
        typeof(ButtonSize),
        typeof(Button),
        ButtonSize.Medium,
        propertyChanged: OnVisualPropertyChanged);

    /// <summary>Identifies the <see cref="IconPlacement"/> bindable property.</summary>
    public static readonly BindableProperty IconPlacementProperty = BindableProperty.Create(
        nameof(IconPlacement),
        typeof(ButtonIconPlacement),
        typeof(Button),
        ButtonIconPlacement.Start,
        propertyChanged: OnVisualPropertyChanged);

    /// <summary>Identifies the <see cref="Icon"/> bindable property.</summary>
    public static readonly BindableProperty IconProperty = BindableProperty.Create(
        nameof(Icon),
        typeof(ImageSource),
        typeof(Button),
        null,
        propertyChanged: OnVisualPropertyChanged);

    /// <summary>Identifies the <see cref="IsLoading"/> bindable property.</summary>
    public static readonly BindableProperty IsLoadingProperty = BindableProperty.Create(
        nameof(IsLoading),
        typeof(bool),
        typeof(Button),
        false,
        propertyChanged: OnLoadingChanged);

    /// <summary>Initializes a new instance of the <see cref="Button"/> class.</summary>
    public Button()
    {
        ThemeHelper.Attach(this, ApplyTheme);
    }

    /// <summary>Gets or sets the visual variant of the button.</summary>
    public ButtonVariant Variant
    {
        get => (ButtonVariant)GetValue(VariantProperty);
        set => SetValue(VariantProperty, value);
    }

    /// <summary>Gets or sets the size of the button.</summary>
    public ButtonSize Size
    {
        get => (ButtonSize)GetValue(SizeProperty);
        set => SetValue(SizeProperty, value);
    }

    /// <summary>Gets or sets the icon placement relative to the text.</summary>
    public ButtonIconPlacement IconPlacement
    {
        get => (ButtonIconPlacement)GetValue(IconPlacementProperty);
        set => SetValue(IconPlacementProperty, value);
    }

    /// <summary>Gets or sets the optional icon image displayed in the button.</summary>
    public ImageSource? Icon
    {
        get => (ImageSource?)GetValue(IconProperty);
        set => SetValue(IconProperty, value);
    }

    /// <summary>Gets or sets whether the button shows a loading state and ignores input.</summary>
    public bool IsLoading
    {
        get => (bool)GetValue(IsLoadingProperty);
        set => SetValue(IsLoadingProperty, value);
    }

    /// <summary>Applies the active Basalto theme to the button.</summary>
    protected virtual void ApplyTheme()
    {
        (int height, double fontSize, Thickness padding) = Size switch
        {
            ButtonSize.Small => (32, 12, new Thickness(8, 4)),
            ButtonSize.Large => (48, 16, new Thickness(16, 8)),
            _ => (40, 14, new Thickness(12, 6)),
        };

        HeightRequest = height;
        FontSize = fontSize;
        Padding = padding;
        FontAttributes = FontAttributes.Bold;
        CornerRadius = Size switch
        {
            ButtonSize.Small => 6,
            ButtonSize.Large => 10,
            _ => 8,
        };

        (MauiColor background, MauiColor text, MauiColor border, double borderWidth) = Variant switch
        {
            ButtonVariant.Secondary => (ThemeColors.SurfaceSunken, ThemeColors.OnSurfacePrimary, ThemeColors.Transparent, 0),
            ButtonVariant.Outline => (ThemeColors.Transparent, ThemeColors.OnSurfacePrimary, ThemeColors.BorderStrong, 1),
            ButtonVariant.Ghost => (ThemeColors.Transparent, ThemeColors.OnSurfacePrimary, ThemeColors.Transparent, 0),
            ButtonVariant.Danger => (ThemeColors.DangerDefault, ThemeColors.DangerOnDefault, ThemeColors.Transparent, 0),
            _ => (ThemeColors.AccentDefault, ThemeColors.OnAccent, ThemeColors.Transparent, 0),
        };

        BackgroundColor = background;
        TextColor = IsEnabled ? text : ThemeColors.OnSurfaceDisabled;
        BorderColor = border;
        BorderWidth = borderWidth;
        ApplyIcon();
    }

    /// <summary>Updates the icon image and content layout from <see cref="Icon"/> and <see cref="IconPlacement"/>.</summary>
    protected void ApplyIcon()
    {
        ImageSource = Icon;
        if (Icon is null)
        {
            return;
        }

        ButtonContentLayout.ImagePosition position = IconPlacement == ButtonIconPlacement.End
            ? ButtonContentLayout.ImagePosition.Right
            : ButtonContentLayout.ImagePosition.Left;
        ContentLayout = new ButtonContentLayout(position, 8);
    }

    private static void OnVisualPropertyChanged(BindableObject bindable, object oldValue, object newValue)
    {
        ((Button)bindable).ApplyTheme();
    }

    private static void OnLoadingChanged(BindableObject bindable, object oldValue, object newValue)
    {
        var button = (Button)bindable;
        button.IsEnabled = !(bool)newValue;
        button.ApplyTheme();
    }
}
