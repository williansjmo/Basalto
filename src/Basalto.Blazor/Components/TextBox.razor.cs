using Basalto.Core.Controls;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Forms;
using Microsoft.AspNetCore.Components.Web;

namespace Basalto.Blazor.Components;

/// <summary>
/// Native <c>&lt;input&gt;</c> with Basalto styling, optional label, helper text, error text,
/// validation integration and accessible focus/state layers.
/// </summary>
public partial class TextBox : IDisposable
{
    private const string DefaultInputId = "bsl-textbox";

    /// <summary>Gets or sets the current value of the input.</summary>
    [Parameter]
    public string? Value { get; set; }

    /// <summary>Gets or sets the callback invoked when the value changes.</summary>
    [Parameter]
    public EventCallback<string?> ValueChanged { get; set; }

    /// <summary>Gets or sets the <c>type</c> attribute: <c>text</c> (default), <c>password</c>, <c>email</c>, <c>search</c>, <c>tel</c>, <c>url</c>, <c>number</c>.</summary>
    [Parameter]
    public string? Type { get; set; } = "text";

    /// <summary>Gets or sets the visual density. Defaults to <see cref="TextBoxSize.Medium"/>.</summary>
    [Parameter]
    public TextBoxSize Size { get; set; } = TextBoxSize.Medium;

    /// <summary>Gets or sets the placeholder text shown when the input is empty.</summary>
    [Parameter]
    public string? Placeholder { get; set; }

    /// <summary>Gets or sets the associated label text. If provided, a <c>&lt;label&gt;</c> is rendered and linked via <c>for</c>/<c>id</c>.</summary>
    [Parameter]
    public string? Label { get; set; }

    /// <summary>Gets or sets optional helper text rendered below the input.</summary>
    [Parameter]
    public string? HelperText { get; set; }

    /// <summary>Gets or sets optional error text. When set, the input enters the error state (red border, <c>aria-invalid</c>).</summary>
    [Parameter]
    public string? ErrorText { get; set; }

    /// <summary>Gets or sets a value indicating whether the input is disabled.</summary>
    [Parameter]
    public bool Disabled { get; set; }

    /// <summary>Gets or sets a value indicating whether the input is read-only.</summary>
    [Parameter]
    public bool ReadOnly { get; set; }

    /// <summary>Gets or sets a value indicating whether the input is required.</summary>
    [Parameter]
    public bool Required { get; set; }

    /// <summary>Gets or sets the native <c>name</c> attribute.</summary>
    [Parameter]
    public string? Name { get; set; }

    /// <summary>Gets or sets the native <c>id</c> attribute. If not provided, a stable auto-generated id is used.</summary>
    [Parameter]
    public string? InputId { get; set; }

    /// <summary>Gets or sets the native <c>autocomplete</c> attribute.</summary>
    [Parameter]
    public string? AutoComplete { get; set; }

    /// <summary>Gets or sets the native <c>maxlength</c> attribute.</summary>
    [Parameter]
    public int? MaxLength { get; set; }

    /// <summary>Gets or sets the native <c>minlength</c> attribute.</summary>
    [Parameter]
    public int? MinLength { get; set; }

    /// <summary>Gets or sets the native <c>pattern</c> attribute.</summary>
    [Parameter]
    public string? Pattern { get; set; }

    /// <summary>Gets or sets the native <c>inputmode</c> attribute.</summary>
    [Parameter]
    public string? InputMode { get; set; }

    /// <summary>Gets or sets additional attributes rendered on the native input element.</summary>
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

    private string CssWrapperClass => $"bsl-textbox-wrapper bsl-textbox-wrapper--{SizeModifier(Size)}";
    private string CssInputClass => $"bsl-textbox bsl-textbox--{SizeModifier(Size)}" + (HasError ? " bsl-textbox--error" : "");
    private string? AriaInvalid => HasError ? "true" : null;

    private string? AriaRequired => Required ? "true" : null;

    private bool HasError => !string.IsNullOrEmpty(ErrorText);

    private string NormalizeType(string? type) => type switch
    {
        null or "" => "text",
        "text" or "password" or "email" or "search" or "tel" or "url" or "number" => type,
        _ => throw new ArgumentException("Type must be one of: text, password, email, search, tel, url, number.", nameof(type)),
    };

    private static string SizeModifier(TextBoxSize size) => size switch
    {
        TextBoxSize.Small => "sm",
        TextBoxSize.Medium => "md",
        TextBoxSize.Large => "lg",
        _ => throw new ArgumentOutOfRangeException(nameof(size), size, "Unknown text box size."),
    };

    /// <inheritdoc />
    protected override void OnParametersSet()
    {
        if (AdditionalAttributes is not null && AdditionalAttributes.TryGetValue("type", out object? typeVal) && typeVal is string typeStr)
        {
            Type = typeStr;
        }
    }

    private async Task HandleInputAsync(ChangeEventArgs args)
    {
        if (Disabled || ReadOnly)
        {
            return;
        }

        var newValue = args.Value?.ToString();
        if (Value != newValue)
        {
            Value = newValue;
            await ValueChanged.InvokeAsync(newValue);
        }
    }

    private async Task HandleBlurAsync(FocusEventArgs _)
    {
        // Could trigger validation here if needed
        await Task.CompletedTask;
    }

    /// <inheritdoc />
    public void Dispose()
    {
        // No unmanaged resources
    }
}
