using Basalto.Core.Controls;
using Basalto.Core.Rendering;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Web;

namespace Basalto.Blazor.Components;

/// <summary>
/// Native <c>&lt;button&gt;</c> with Basalto variants, sizes, optional icon, loading state and
/// accessible focus and state-layer styling.
/// </summary>
public partial class Button
{
    /// <summary>Gets or sets the visual emphasis. Defaults to <see cref="ButtonVariant.Primary"/>.</summary>
    [Parameter]
    public ButtonVariant Variant { get; set; } = ButtonVariant.Primary;

    /// <summary>Gets or sets the button density. Defaults to <see cref="ButtonSize.Medium"/>.</summary>
    [Parameter]
    public ButtonSize Size { get; set; } = ButtonSize.Medium;

    /// <summary>Gets or sets the native <c>type</c> attribute: <c>button</c> (default), <c>submit</c> or <c>reset</c>.</summary>
    [Parameter]
    public string? Type { get; set; } = "button";

    /// <summary>Gets or sets a value indicating whether the button is disabled.</summary>
    [Parameter]
    public bool Disabled { get; set; }

    /// <summary>
    /// Gets or sets a value indicating whether an operation is in progress. Loading buttons are disabled,
    /// expose <c>aria-busy="true"</c> and replace any icon with a spinner.
    /// </summary>
    [Parameter]
    public bool Loading { get; set; }

    /// <summary>Gets or sets an optional decorative icon rendered next to the label.</summary>
    [Parameter]
    public IconData? Icon { get; set; }

    /// <summary>Gets or sets whether the optional icon is rendered before or after the label. Defaults to start.</summary>
    [Parameter]
    public ButtonIconPlacement IconPlacement { get; set; } = ButtonIconPlacement.Start;

    /// <summary>Gets or sets the callback invoked when the button is activated while enabled.</summary>
    [Parameter]
    public EventCallback<MouseEventArgs> OnClick { get; set; }

    /// <summary>Gets or sets the button label or custom content.</summary>
    [Parameter]
    public RenderFragment? ChildContent { get; set; }

    /// <summary>Gets or sets additional attributes rendered on the native button element.</summary>
    [Parameter(CaptureUnmatchedValues = true)]
    public IReadOnlyDictionary<string, object>? AdditionalAttributes { get; set; }

    private bool IsDisabled => Disabled || Loading;

    private string CssClass => ButtonMarkup.BuildClass("bsl-button", Variant, Size, AdditionalAttributes);

    private string ResolvedType => ButtonMarkup.NormalizeType(Type);

    private double IconPixels => ButtonMarkup.IconPixels(Size);

    private string? AriaBusy => Loading ? "true" : null;

    private async Task HandleClickAsync(MouseEventArgs args)
    {
        if (IsDisabled)
        {
            return;
        }

        await OnClick.InvokeAsync(args);
    }
}
