using Basalto.Core.Controls;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Web;

namespace Basalto.Blazor.Components;

/// <summary>
/// Native checkbox with Basalto styling, indeterminate support, label and accessible focus/state layers.
/// </summary>
public partial class CheckBox
{
    /// <summary>Gets or sets whether the checkbox is checked. Supports two-way binding.</summary>
    [Parameter]
    public bool Value { get; set; }

    /// <summary>Gets or sets the callback invoked with the new value when the checkbox is toggled.</summary>
    [Parameter]
    public EventCallback<bool> ValueChanged { get; set; }

    /// <summary>Gets or sets whether the checkbox is in the indeterminate state (visual only, does not affect <see cref="Value"/>).</summary>
    [Parameter]
    public bool Indeterminate { get; set; }

    /// <summary>Gets or sets the visual density. Defaults to <see cref="CheckBoxSize.Medium"/>.</summary>
    [Parameter]
    public CheckBoxSize Size { get; set; } = CheckBoxSize.Medium;

    /// <summary>Gets or sets the associated label text. If provided, a <c>&lt;label&gt;</c> wraps the checkbox and text.</summary>
    [Parameter]
    public string? Label { get; set; }

    /// <summary>Gets or sets a value indicating whether the checkbox is disabled.</summary>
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

    private string ResolvedInputId => InputId ?? $"bsl-checkbox-{_uniqueId}";
    private int _uniqueId = Interlocked.Increment(ref _globalId);
    private static int _globalId;

    private string CssWrapperClass => $"bsl-checkbox-wrapper bsl-checkbox-wrapper--{SizeModifier(Size)}";
    private string CssInputClass => $"bsl-checkbox bsl-checkbox--{SizeModifier(Size)}" + (Indeterminate ? " bsl-checkbox--indeterminate" : "");
    private string CssBoxClass => $"bsl-checkbox__box bsl-checkbox__box--{SizeModifier(Size)}";
    private string CssLabelClass => "bsl-checkbox__label";

    private static string SizeModifier(CheckBoxSize size) => size switch
    {
        CheckBoxSize.Small => "sm",
        CheckBoxSize.Medium => "md",
        CheckBoxSize.Large => "lg",
        _ => throw new ArgumentOutOfRangeException(nameof(size), size, "Unknown check box size."),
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
        // Prevent label click from toggling when disabled
        if (Disabled)
        {
            return;
        }
        await Task.CompletedTask;
    }
}
