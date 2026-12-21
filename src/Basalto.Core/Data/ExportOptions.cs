namespace Basalto.Core.Data;

/// <summary>Formato de exportación soportado por el grid.</summary>
public enum ExportFormat
{
    /// <summary>Valores separados por comas.</summary>
    Csv,

    /// <summary>Valores separados por tabulador.</summary>
    Tsv,

    /// <summary>Hoja de cálculo de Excel.</summary>
    Xlsx,

    /// <summary>Documento PDF.</summary>
    Pdf,
}

/// <summary>Rango de datos a exportar.</summary>
public enum ExportRange
{
    /// <summary>Solo la página actual visible.</summary>
    CurrentPage,

    /// <summary>Todas las páginas (todos los datos).</summary>
    AllPages,

    /// <summary>Solo las filas seleccionadas.</summary>
    SelectedRows,

    /// <summary>Solo los filas que cumplen los filtros activos.</summary>
    Filtered,
}

/// <summary>Opciones de exportación del grid.</summary>
public sealed class ExportOptions
{
    /// <summary>Formato de archivo de exportación.</summary>
    public required ExportFormat Format { get; init; }

    /// <summary>Rango de datos a exportar.</summary>
    public required ExportRange Range { get; init; }

    /// <summary>Claves de columnas a incluir. Vacía incluye todas las visibles.</summary>
    public required IReadOnlyList<string> ColumnKeys { get; init; }

    /// <summary>Nombre del archivo de salida.</summary>
    public required string FileName { get; init; }

    /// <summary>Incluir fila de cabecera con nombres de columnas.</summary>
    public required bool IncludeHeader { get; init; }

    /// <summary>Incluir fila de totales al final.</summary>
    public required bool IncludeTotals { get; init; }
}

/// <summary>Resultado de una operación de exportación.</summary>
public sealed class ExportResult
{
    /// <summary>Contenido del archivo exportado en bytes.</summary>
    public required byte[] Content { get; init; }

    /// <summary>Nombre del archivo generado.</summary>
    public required string FileName { get; init; }

    /// <summary>Tipo MIME del contenido.</summary>
    public required string ContentType { get; init; }

    /// <summary>Número de filas exportadas.</summary>
    public required int RowCount { get; init; }
}

/// <summary>Interfaz para exportar datos del grid a diferentes formatos.</summary>
public interface IGridDataExport
{
    /// <summary>Exporta los ítems dados al formato especificado.</summary>
    /// <typeparam name="TItem">Tipo del elemento de fila.</typeparam>
    /// <param name="items">Ítems a exportar.</param>
    /// <param name="columns">Columnas del grid para determinar qué exportar.</param>
    /// <param name="options">Opciones de exportación (formato, rango, columnas, etc.).</param>
    /// <returns>Resultado con el contenido del archivo y metadatos.</returns>
    ExportResult Export<TItem>(IReadOnlyList<TItem> items, IReadOnlyList<object> columns, ExportOptions options);
}
