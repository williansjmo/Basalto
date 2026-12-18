using Basalto.Core.Rendering;

namespace Basalto.Core.Charts;

/// <summary>
/// One axis tick with its domain value, formatted label and rendered position along the axis.
/// </summary>
/// <param name="Value">Value in axis domain units (a category index for category axes, epoch milliseconds for time axes).</param>
/// <param name="Label">Formatted tick label.</param>
/// <param name="Position">Rendered coordinate in DIP: X for horizontal ticks and Y for vertical ticks.</param>
/// <param name="IsCategory"><see langword="true"/> for a category band tick; <see langword="false"/> for a value/time tick.</param>
public readonly record struct ChartTick(double Value, string Label, double Position, bool IsCategory);
