using Basalto.Core.Controls;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Web;

namespace Basalto.Blazor.Components;

/// <summary>
/// Native toggle switch (on/off) with Basalto styling, label and accessible focus/state layers.
/// </summary>
public partial class ToggleSwitch
{
    /// <summary>Gets or sets whether the switch is on. Supports two-way binding.</summary>
    [Parameter]
    public bool Value { get; set; }

    /// <summary>Gets or sets the callback invoked with the new value when the switch is toggled.</summary>
    [Parameter]
    public EventCallback<bool> ValueChanged { get; set; }

    /// <summary>Gets or sets the visual density. Defaults to <see cref="ToggleSwitchSize.Medium"/>.</summary>
    [Parameter]
    public ToggleSwitchSize Size { get; set; } = ToggleSwitchSize.Medium;

    /// <summary>Gets or sets the associated label text. If provided, a <c>&lt;label&gt;</c> wraps the switch and text.</summary>
    [Parameter]
    public string? Label { get; set; }

    /// <summary>Gets or sets a value indicating whether the switch is disabled.</summary>
    [Parameter]
    public bool Disabled { get; set; }

    /// <summary>Gets or sets the native <c>name</c> attribute.</summary>
    [Parameter]
    public string? Name { get; set; }

    /// <summary>Gets or sets the native <c>id</c> attribute. If not provided, a stable auto-generated id is used.</summary>
    [Parameter]
    public string? InputId { get; set; }

    /// <summary>Gets or sets additional attributes rendered on the native input element.</summary>
    [Parameter(CaptureUnmatchedValues = true)]
    public IReadOnlyDictionary<string, object>? AdditionalAttributes { get; set; }

    private string ResolvedInputId => InputId ?? $"bsl-toggle-{_uniqueId}";
    private int _uniqueId = Interlocked.Increment(ref _globalId);
    private static int _globalId;

    private string CssWrapperClass => $"bsl-toggle-wrapper bsl-toggle-wrapper--{SizeModifier(Size)}";
    private string CssInputClass => $"bsl-toggle bsl-toggle--{SizeModifier(Size)}";
    private string CssTrackClass => $"bsl-toggle__track bsl-toggle__track--{SizeModifier(Size)}";
    private string CssThumbClass => "bsl-toggle__thumb";
    private string CssLabelClass => "bsl-toggle__label";

    private static string SizeModifier(ToggleSwitchSize size) => size switch
    {
        ToggleSwitchSize.Small => "sm",
        ToggleSwitchSize.Medium => "md",
        ToggleSwitchSize.Large => "lg",
        _ => throw new ArgumentOutOfRangeException(nameof(size), size, "Unknown toggle switch size."),
    };

    private async Task HandleChangeAsync(ChangeEventArgs args)
    {
        if (Disabled)
        {
            return;
        }

        var newValue = args.Value is bool b && b;
        if (Value != newValue)
        {
            Value = newValue;
            await ValueChanged.InvokeAsync(newValue);
        }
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
