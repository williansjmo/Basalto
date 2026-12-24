using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Forms;
using Microsoft.AspNetCore.Components.Web;

namespace Basalto.Blazor.Components;

/// <summary>
/// A file input with drop zone, file name display and Basalto styling.
/// </summary>
public partial class FileInput : IDisposable
{
    private const string DefaultInputId = "bsl-fileinput";

    /// <summary>Gets or sets the selected file name.</summary>
    [Parameter]
    public string? Value { get; set; }

    /// <summary>Gets or sets the callback invoked when the selected file changes.</summary>
    [Parameter]
    public EventCallback<string?> ValueChanged { get; set; }

    /// <summary>Gets or sets the accepted file types (e.g. <c>image/*,.pdf</c>).</summary>
    [Parameter]
    public string? Accept { get; set; }

    /// <summary>Gets or sets whether multiple files can be selected.</summary>
    [Parameter]
    public bool Multiple { get; set; }

    /// <summary>Gets or sets the associated label text.</summary>
    [Parameter]
    public string? Label { get; set; }

    /// <summary>Gets or sets optional helper text rendered below the input.</summary>
    [Parameter]
    public string? HelperText { get; set; }

    /// <summary>Gets or sets optional error text. When set, the input enters the error state.</summary>
    [Parameter]
    public string? ErrorText { get; set; }

    /// <summary>Gets or sets the placeholder text shown when no file is selected.</summary>
    [Parameter]
    public string? Placeholder { get; set; }

    /// <summary>Gets or sets whether the input is disabled.</summary>
    [Parameter]
    public bool Disabled { get; set; }

    /// <summary>Gets or sets whether the input is read-only.</summary>
    [Parameter]
    public bool ReadOnly { get; set; }

    /// <summary>Gets or sets whether a file is required.</summary>
    [Parameter]
    public bool Required { get; set; }

    /// <summary>Gets or sets the native <c>id</c> attribute.</summary>
    [Parameter]
    public string? InputId { get; set; }

    /// <summary>Gets or sets additional attributes rendered on the root element.</summary>
    [Parameter(CaptureUnmatchedValues = true)]
    public IReadOnlyDictionary<string, object>? AdditionalAttributes { get; set; }

    private string ResolvedInputId => InputId ?? DefaultInputId;
    private static int _nextId;
    private int _instanceId;

    private string CssWrapperClass =>
        $"bsl-fileinput-wrapper" + (Disabled ? " bsl-fileinput--disabled" : "") + (ReadOnly ? " bsl-fileinput--readonly" : "");

    private string? AriaInvalid => HasError ? "true" : null;
    private string? AriaRequired => Required ? "true" : null;
    private bool HasError => !string.IsNullOrEmpty(ErrorText);
    private bool IsInteractive => !Disabled && !ReadOnly;

    /// <inheritdoc />
    protected override void OnParametersSet()
    {
        if (_instanceId == 0)
        {
            _instanceId = System.Threading.Interlocked.Increment(ref _nextId);
        }
    }

    private async Task OnFileChange(InputFileChangeEventArgs args)
    {
        if (!IsInteractive)
        {
            return;
        }

        var name = args.File.Name;
        if (Value != name)
        {
            Value = name;
            await ValueChanged.InvokeAsync(Value);
        }
    }

    /// <inheritdoc />
    public void Dispose()
    {
        // No unmanaged resources
    }
}
