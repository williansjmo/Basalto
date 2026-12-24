using Basalto.Core.Controls;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Web;

namespace Basalto.Blazor.Components;

/// <summary>
/// A time picker with hour/minute increment controls, value binding, label/helper/error text
/// and accessible focus/state layers.
/// </summary>
public partial class TimePicker : IDisposable
{
    private const string DefaultInputId = "bsl-timepicker";

    /// <summary>Gets or sets the selected time of day.</summary>
    [Parameter]
    public TimeSpan? Value { get; set; }

    /// <summary>Gets or sets the callback invoked when the selected time changes.</summary>
    [Parameter]
    public EventCallback<TimeSpan?> ValueChanged { get; set; }

    /// <summary>Gets or sets the visual density. Defaults to <see cref="TimePickerSize.Medium"/>.</summary>
    [Parameter]
    public TimePickerSize Size { get; set; } = TimePickerSize.Medium;

    /// <summary>Gets or sets the associated label text.</summary>
    [Parameter]
    public string? Label { get; set; }

    /// <summary>Gets or sets the placeholder text shown when no time is selected.</summary>
    [Parameter]
    public string? Placeholder { get; set; }

    /// <summary>Gets or sets optional helper text rendered below the input.</summary>
    [Parameter]
    public string? HelperText { get; set; }

    /// <summary>Gets or sets optional error text. When set, the picker enters the error state.</summary>
    [Parameter]
    public string? ErrorText { get; set; }

    /// <summary>Gets or sets a value indicating whether the picker is disabled.</summary>
    [Parameter]
    public bool Disabled { get; set; }

    /// <summary>Gets or sets a value indicating whether the picker is read-only.</summary>
    [Parameter]
    public bool ReadOnly { get; set; }

    /// <summary>Gets or sets a value indicating whether the picker is required.</summary>
    [Parameter]
    public bool Required { get; set; }

    /// <summary>Gets or sets the native <c>id</c> attribute. If not provided, a stable auto-generated id is used.</summary>
    [Parameter]
    public string? InputId { get; set; }

    /// <summary>Gets or sets additional attributes rendered on the root element.</summary>
    [Parameter(CaptureUnmatchedValues = true)]
    public IReadOnlyDictionary<string, object>? AdditionalAttributes { get; set; }

    private string ResolvedInputId => InputId ?? DefaultInputId;

    private string? DescribedByIds
    {
        get
        {
            var parts = new List<string>();
            if (!string.IsNullOrEmpty(HelperText))
            {
                parts.Add($"{ResolvedInputId}-helper");
            }
            if (!string.IsNullOrEmpty(ErrorText))
            {
                parts.Add($"{ResolvedInputId}-error");
            }
            return parts.Count > 0 ? string.Join(' ', parts) : null;
        }
    }

    private string CssWrapperClass =>
        $"bsl-timepicker-wrapper bsl-timepicker-wrapper--{SizeModifier(Size)}"
        + (Disabled ? " bsl-timepicker--disabled" : "")
        + (ReadOnly ? " bsl-timepicker--readonly" : "");

    private string? AriaInvalid => HasError ? "true" : null;

    private string? AriaRequired => Required ? "true" : null;

    private bool HasError => !string.IsNullOrEmpty(ErrorText);

    private bool IsInteractive => !Disabled && !ReadOnly;

    private int Hours => Value?.Hours ?? 0;
    private int Minutes => Value?.Minutes ?? 0;

    private static string SizeModifier(TimePickerSize size) => size switch
    {
        TimePickerSize.Small => "sm",
        TimePickerSize.Medium => "md",
        TimePickerSize.Large => "lg",
        _ => throw new ArgumentOutOfRangeException(nameof(size), size, "Unknown time picker size."),
    };

    private async Task IncrementHourAsync()
    {
        if (!IsInteractive)
        {
            return;
        }

        var hours = (Hours + 1) % 24;
        var next = new TimeSpan(hours, Minutes, 0);
        if (Value != next)
        {
            Value = next;
            await ValueChanged.InvokeAsync(next);
        }
    }

    private async Task DecrementHourAsync()
    {
        if (!IsInteractive)
        {
            return;
        }

        var hours = (Hours + 23) % 24;
        var next = new TimeSpan(hours, Minutes, 0);
        if (Value != next)
        {
            Value = next;
            await ValueChanged.InvokeAsync(next);
        }
    }

    private async Task IncrementMinuteAsync()
    {
        if (!IsInteractive)
        {
            return;
        }

        var minutes = (Minutes + 1) % 60;
        var hours = Hours;
        var next = new TimeSpan(hours, minutes, 0);
        if (Value != next)
        {
            Value = next;
            await ValueChanged.InvokeAsync(next);
        }
    }

    private async Task DecrementMinuteAsync()
    {
        if (!IsInteractive)
        {
            return;
        }

        var minutes = (Minutes + 59) % 60;
        var hours = Hours;
        var next = new TimeSpan(hours, minutes, 0);
        if (Value != next)
        {
            Value = next;
            await ValueChanged.InvokeAsync(next);
        }
    }

    /// <inheritdoc />
    public void Dispose()
    {
        // No unmanaged resources
    }
}
