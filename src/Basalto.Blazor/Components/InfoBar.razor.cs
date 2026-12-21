using Basalto.Core.Controls;
using Basalto.Core.Rendering;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Web;

namespace Basalto.Blazor.Components;

/// <summary>
/// Inline message bar with severity styling, optional title, action button, dismiss button and live-region semantics.
/// </summary>
public partial class InfoBar
{
    /// <summary>Gets or sets the message severity. Defaults to <see cref="InfoBarSeverity.Informational"/>.</summary>
    [Parameter]
    public InfoBarSeverity Severity { get; set; } = InfoBarSeverity.Informational;

    /// <summary>Gets or sets an optional bold title shown above the message.</summary>
    [Parameter]
    public string? Title { get; set; }

    /// <summary>Gets or sets the message content.</summary>
    [Parameter]
    public RenderFragment? ChildContent { get; set; }

    /// <summary>Gets or sets the text of an optional inline action button. When empty, no action is rendered.</summary>
    [Parameter]
    public string? ActionText { get; set; }

    /// <summary>Gets or sets the callback invoked when the optional action button is activated.</summary>
    [Parameter]
    public EventCallback<MouseEventArgs> OnAction { get; set; }

    /// <summary>Gets or sets a value indicating whether the dismiss button is rendered.</summary>
    [Parameter]
    public bool Dismissible { get; set; }

    /// <summary>Gets or sets the accessible name of the dismiss button. Defaults to <c>Cerrar</c>.</summary>
    [Parameter]
    public string DismissLabel { get; set; } = "Cerrar";

    /// <summary>Gets or sets the callback invoked when the dismiss button is activated.</summary>
    [Parameter]
    public EventCallback<MouseEventArgs> OnDismiss { get; set; }

    /// <summary>Gets or sets additional attributes rendered on the root element.</summary>
    [Parameter(CaptureUnmatchedValues = true)]
    public IReadOnlyDictionary<string, object>? AdditionalAttributes { get; set; }

    private string CssClass => ClassMerge.Merge(
        $"bsl-infobar bsl-infobar--{SeverityModifier(Severity)}",
        AdditionalAttributes);

    private string Role => Severity == InfoBarSeverity.Error ? "alert" : "status";

    private string AriaLive => Severity == InfoBarSeverity.Error ? "assertive" : "polite";

    private IconData SeverityIcon => Severity switch
    {
        InfoBarSeverity.Informational => IconCatalog.Info,
        InfoBarSeverity.Success => IconCatalog.Check,
        InfoBarSeverity.Warning => IconCatalog.Warning,
        InfoBarSeverity.Error => IconCatalog.Error,
        _ => throw new ArgumentOutOfRangeException(nameof(Severity), Severity, "Unknown info bar severity."),
    };

    private static string SeverityModifier(InfoBarSeverity severity) => severity switch
    {
        InfoBarSeverity.Informational => "informational",
        InfoBarSeverity.Success => "success",
        InfoBarSeverity.Warning => "warning",
        InfoBarSeverity.Error => "error",
        _ => throw new ArgumentOutOfRangeException(nameof(severity), severity, "Unknown info bar severity."),
    };

    private async Task HandleActionAsync(MouseEventArgs args) => await OnAction.InvokeAsync(args);

    private async Task HandleDismissAsync(MouseEventArgs args) => await OnDismiss.InvokeAsync(args);
}
