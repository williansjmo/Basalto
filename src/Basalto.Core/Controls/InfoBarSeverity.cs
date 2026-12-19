namespace Basalto.Core.Controls;

/// <summary>
/// Severity of an info bar message, mapped to the <c>infobar.*</c> component tokens.
/// </summary>
public enum InfoBarSeverity
{
    /// <summary>Informational message using the info container.</summary>
    Informational,

    /// <summary>Positive confirmation using the success container.</summary>
    Success,

    /// <summary>Warning message using the warning container.</summary>
    Warning,

    /// <summary>Error message using the danger container and alert semantics.</summary>
    Error,
}
