using Basalto.Core.Controls;
using Basalto.Core.Rendering;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Web;

namespace Basalto.Blazor.Components;

/// <summary>
/// Native toggle button exposing its selected state through <c>aria-pressed</c> and two-way
/// <see cref="Value"/>/<see cref="ValueChanged"/> binding.
/// </summary>
public partial class ToggleButton
{
    /// <summary>Gets or sets whether the toggle button is selected (pressed).</summary>
    [Parameter]
    public bool Value { get; set; }

    /// <summary>Gets or sets the callback invoked with the negated value when the button is activated.</summary>
    [Parameter]
    public EventCallback<bool> ValueChanged { get; set; }

    /// <summary>Gets or sets the visual emphasis. Defaults to <see cref="ButtonVariant.Secondary"/>.</summary>
    [Parameter]
    public ButtonVariant Variant { get; set; } = ButtonVariant.Secondary;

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

    /// <summary>Gets or sets the toggle button label or custom content.</summary>
    [Parameter]
    public RenderFragment? ChildContent { get; set; }

    /// <summary>Gets or sets additional attributes rendered on the native button element.</summary>
    [Parameter(CaptureUnmatchedValues = true)]
    public IReadOnlyDictionary<string, object>? AdditionalAttributes { get; set; }

    private bool IsDisabled => Disabled || Loading;

    private string CssClass => ButtonMarkup.BuildClass("bsl-button bsl-toggle-button", Variant, Size, AdditionalAttributes);

    private string ResolvedType => ButtonMarkup.NormalizeType(Type);

    private double IconPixels => ButtonMarkup.IconPixels(Size);

    private string AriaPressed => Value ? "true" : "false";

    private string? AriaBusy => Loading ? "true" : null;

    private async Task HandleClickAsync(MouseEventArgs args)
    {
        if (IsDisabled)
        {
            return;
        }

        await ValueChanged.InvokeAsync(!Value);
    }
}
