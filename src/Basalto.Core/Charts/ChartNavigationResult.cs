namespace Basalto.Core.Charts;

/// <summary>
/// Outcome of a chart keyboard navigation key press.
/// </summary>
/// <param name="Target">The new active point, or <see langword="null"/> when the chart has no points.</param>
/// <param name="Handled"><see langword="true"/> when the key was consumed by chart navigation.</param>
public readonly record struct ChartNavigationResult(ChartPointReference? Target, bool Handled);
