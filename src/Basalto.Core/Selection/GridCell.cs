namespace Basalto.Core.Selection;

/// <summary>
/// Zero-based coordinates of a cell in a data grid.
/// </summary>
/// <param name="Row">Zero-based row index.</param>
/// <param name="Column">Zero-based column index.</param>
public readonly record struct GridCell(int Row, int Column);
