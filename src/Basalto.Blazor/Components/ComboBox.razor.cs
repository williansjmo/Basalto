using Basalto.Core.Controls;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Web;

namespace Basalto.Blazor.Components;

/// <summary>
/// Native <c>&lt;select&gt;</c> styled as a combo box with optional label, placeholder, helper text,
/// error state, sizes and two-way value binding. Uses the platform dropdown for keyboard navigation,
/// type-ahead and assistive technology support without JavaScript; the custom virtualized popup is deferred.
/// </summary>
public partial class ComboBox
{
    /// <summary>Gets or sets the selected option value. <see langword="null"/> or empty means no selection.</summary>
    [Parameter]
    public string? Value { get; set; }

    /// <summary>Gets or sets the callback invoked with the selected value, or <see langword="null"/> when cleared.</summary>
    [Parameter]
    public EventCallback<string?> ValueChanged { get; set; }

    /// <summary>Gets or sets the options rendered in order. Values must be non-empty and unique; labels must be non-empty.</summary>
    [Parameter]
    public IReadOnlyList<ComboBoxOption> Options { get; set; } = [];

    /// <summary>Gets or sets the placeholder shown as a disabled, selected option while no value is selected.</summary>
    [Parameter]
    public string? Placeholder { get; set; }

    /// <summary>Gets or sets the visual density. Defaults to <see cref="ComboBoxSize.Medium"/>.</summary>
    [Parameter]
    public ComboBoxSize Size { get; set; } = ComboBoxSize.Medium;

    /// <summary>Gets or sets the associated label text. If provided, a <c>&lt;label&gt;</c> is rendered and linked via <c>for</c>/<c>id</c>.</summary>
    [Parameter]
    public string? Label { get; set; }

    /// <summary>Gets or sets optional helper text rendered below the control.</summary>
    [Parameter]
    public string? HelperText { get; set; }

    /// <summary>Gets or sets optional error text. When set, the control enters the error state (red border, <c>aria-invalid</c>).</summary>
    [Parameter]
    public string? ErrorText { get; set; }

    /// <summary>Gets or sets a value indicating whether the control is disabled.</summary>
    [Parameter]
    public bool Disabled { get; set; }

    /// <summary>Gets or sets a value indicating whether the control is required.</summary>
    [Parameter]
    public bool Required { get; set; }

    /// <summary>Gets or sets the native <c>name</c> attribute.</summary>
    [Parameter]
    public string? Name { get; set; }

    /// <summary>Gets or sets the native <c>id</c> attribute. If omitted, a unique id is generated per instance.</summary>
    [Parameter]
    public string? InputId { get; set; }

    /// <summary>Gets or sets additional attributes rendered on the native select element.</summary>
    [Parameter(CaptureUnmatchedValues = true)]
    public IReadOnlyDictionary<string, object>? AdditionalAttributes { get; set; }

    private static int _globalId;
    private readonly int _uniqueId = Interlocked.Increment(ref _globalId);

    private string ResolvedInputId => InputId ?? $"bsl-combobox-{_uniqueId}";

    private bool HasError => !string.IsNullOrEmpty(ErrorText);

    private string? AriaInvalid => HasError ? "true" : null;

    private string? AriaRequired => Required ? "true" : null;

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

    private string CssWrapperClass => $"bsl-combobox-wrapper bsl-combobox-wrapper--{SizeModifier(Size)}";

    private string CssSelectClass => $"bsl-combobox bsl-combobox--{SizeModifier(Size)}" + (HasError ? " bsl-combobox--error" : string.Empty);

    /// <inheritdoc />
    protected override void OnParametersSet()
    {
        Options ??= [];
        var seen = new HashSet<string>(StringComparer.Ordinal);
        foreach (ComboBoxOption? option in Options)
        {
            if (option is null)
            {
                throw new ArgumentException("Options cannot contain null entries.", nameof(Options));
            }

            if (string.IsNullOrEmpty(option.Value))
            {
                throw new ArgumentException("Option values cannot be null or empty.", nameof(Options));
            }

            if (string.IsNullOrEmpty(option.Label))
            {
                throw new ArgumentException($"Option '{option.Value}' must have a non-empty label.", nameof(Options));
            }

            if (!seen.Add(option.Value))
            {
                throw new ArgumentException($"Duplicate option value '{option.Value}'.", nameof(Options));
            }
        }
    }

    private static string SizeModifier(ComboBoxSize size) => size switch
    {
        ComboBoxSize.Small => "sm",
        ComboBoxSize.Medium => "md",
        ComboBoxSize.Large => "lg",
        _ => throw new ArgumentOutOfRangeException(nameof(size), size, "Unknown combo box size."),
    };

    private bool IsSelected(ComboBoxOption option) =>
        !string.IsNullOrEmpty(Value) && string.Equals(Value, option.Value, StringComparison.Ordinal);

    private async Task HandleChangeAsync(ChangeEventArgs args)
    {
        if (Disabled)
        {
            return;
        }

        string? raw = args.Value?.ToString();
        string? newValue = string.IsNullOrEmpty(raw) ? null : raw;
        if (newValue is not null)
        {
            ComboBoxOption? option = Options.FirstOrDefault(candidate =>
                string.Equals(candidate.Value, newValue, StringComparison.Ordinal));
            if (option is null || option.Disabled)
            {
                return;
            }
        }

        if (!string.Equals(Value, newValue, StringComparison.Ordinal))
        {
            Value = newValue;
            await ValueChanged.InvokeAsync(newValue);
        }
    }
}
