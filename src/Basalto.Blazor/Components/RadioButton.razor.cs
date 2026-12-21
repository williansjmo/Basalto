using Basalto.Core.Controls;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Web;

namespace Basalto.Blazor.Components;

/// <summary>
/// Native radio button with Basalto styling, label and accessible focus/state layers.
/// Designed to be used in a group where only one radio button can be selected.
/// </summary>
public partial class RadioButton
{
    /// <summary>Gets or sets whether this radio button is selected. Supports two-way binding.</summary>
    [Parameter]
    public bool Value { get; set; }

    /// <summary>Gets or sets the callback invoked with <c>true</c> when this radio button is selected.</summary>
    [Parameter]
    public EventCallback<bool> ValueChanged { get; set; }

    /// <summary>Gets or sets the visual density. Defaults to <see cref="RadioButtonSize.Medium"/>.</summary>
    [Parameter]
    public RadioButtonSize Size { get; set; } = RadioButtonSize.Medium;

    /// <summary>Gets or sets the associated label text. If provided, a <c>&lt;label&gt;</c> wraps the radio button and text.</summary>
    [Parameter]
    public string? Label { get; set; }

    /// <summary>Gets or sets a value indicating whether the radio button is disabled.</summary>
    [Parameter]
    public bool Disabled { get; set; }

    /// <summary>Gets or sets the native <c>name</c> attribute. All radio buttons in the same group must share the same name.</summary>
    [Parameter]
    [EditorRequired]
    public string Name { get; set; } = string.Empty;

    /// <summary>Gets or sets the native <c>id</c> attribute. If not provided, a stable auto-generated id is used.</summary>
    [Parameter]
    public string? InputId { get; set; }

    /// <summary>Gets or sets additional attributes rendered on the native input element.</summary>
    [Parameter(CaptureUnmatchedValues = true)]
    public IReadOnlyDictionary<string, object>? AdditionalAttributes { get; set; }

    private string ResolvedInputId => InputId ?? $"bsl-radio-{_uniqueId}";
    private int _uniqueId = Interlocked.Increment(ref _globalId);
    private static int _globalId;

    private string CssWrapperClass => $"bsl-radio-wrapper bsl-radio-wrapper--{SizeModifier(Size)}";
    private string CssInputClass => $"bsl-radio bsl-radio--{SizeModifier(Size)}";
    private string CssCircleClass => $"bsl-radio__circle bsl-radio__circle--{SizeModifier(Size)}";
    private string CssLabelClass => "bsl-radio__label";

    private static string SizeModifier(RadioButtonSize size) => size switch
    {
        RadioButtonSize.Small => "sm",
        RadioButtonSize.Medium => "md",
        RadioButtonSize.Large => "lg",
        _ => throw new ArgumentOutOfRangeException(nameof(size), size, "Unknown radio button size."),
    };

    private async Task HandleChangeAsync(ChangeEventArgs args)
    {
        if (Disabled || Value)
        {
            return;
        }

        Value = true;
        await ValueChanged.InvokeAsync(true);
    }

    private async Task HandleClickAsync(MouseEventArgs _)
    {
        if (Disabled)
        {
            return;
        }
        await Task.CompletedTask;
    }
}
