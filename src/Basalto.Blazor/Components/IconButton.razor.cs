using Basalto.Core.Controls;
using Basalto.Core.Rendering;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Web;

namespace Basalto.Blazor.Components;

/// <summary>
/// Icon-only native button with a mandatory accessible label, Basalto variants, sizes, loading state
/// and decorative inline SVG icon.
/// </summary>
public partial class IconButton
{
    /// <summary>Gets or sets the icon rendered inside the button. Required.</summary>
    [Parameter]
    [EditorRequired]
    public IconData Icon { get; set; } = null!;

    /// <summary>
    /// Gets or sets the accessible name applied as <c>aria-label</c>. Must be non-empty because icon-only
    /// buttons have no visible text. Required.
    /// </summary>
    [Parameter]
    [EditorRequired]
    public string Label { get; set; } = string.Empty;

    /// <summary>Gets or sets the visual emphasis. Defaults to <see cref="ButtonVariant.Ghost"/>.</summary>
    [Parameter]
    public ButtonVariant Variant { get; set; } = ButtonVariant.Ghost;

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
    /// expose <c>aria-busy="true"</c> and replace the icon with a spinner.
    /// </summary>
    [Parameter]
    public bool Loading { get; set; }

    /// <summary>Gets or sets the callback invoked when the button is activated while enabled.</summary>
    [Parameter]
    public EventCallback<MouseEventArgs> OnClick { get; set; }

    /// <summary>Gets or sets additional attributes rendered on the native button element.</summary>
    [Parameter(CaptureUnmatchedValues = true)]
    public IReadOnlyDictionary<string, object>? AdditionalAttributes { get; set; }

    private bool IsDisabled => Disabled || Loading;

    private string CssClass => ButtonMarkup.BuildClass("bsl-button bsl-icon-button", Variant, Size, AdditionalAttributes);

    private string ResolvedType => ButtonMarkup.NormalizeType(Type);

    private double IconPixels => ButtonMarkup.IconPixels(Size);

    private string? AriaBusy => Loading ? "true" : null;

    /// <inheritdoc />
    protected override void OnParametersSet()
    {
        if (Icon is null)
        {
            throw new InvalidOperationException("IconButton requires an Icon.");
        }

        if (string.IsNullOrWhiteSpace(Label))
        {
            throw new InvalidOperationException("IconButton requires a non-empty Label for its accessible name.");
        }
    }

    private async Task HandleClickAsync(MouseEventArgs args)
    {
        if (IsDisabled)
        {
            return;
        }

        await OnClick.InvokeAsync(args);
    }
}
