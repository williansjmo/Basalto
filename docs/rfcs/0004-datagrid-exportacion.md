# RFC 0004 — DataGrid exportación (v2)

- **Estado:** Borrador
- **Autor(es):** Mantenedores de Basalto
- **Fecha:** 2026-12-21
- **Áreas afectadas:** core | web | razor | wpf | winforms | maui | docs
- **Etiquetas:** needs-rfc, needs-api-review

## 1. Problema

El `DataGrid` v1 no permite exportar datos. Las aplicaciones de negocio necesitan descargar la vista actual (filtrada, ordenada, paginada o completa) en formatos estándar para informes, análisis o integración con otras herramientas.

## 2. Alcance

### Incluido

- `IGridDataExport`: interfaz de exportación con formatos CSV, TSV, XLSX, PDF.
- `DataGrid<T>.ExportAsync(format, includeColumns, range)`: exporta datos actuales.
- Rangos: `CurrentPage`, `AllPages`, `SelectedRows`, `Filtered`.
- Columnas seleccionables para exportar (ocultar columnas internas, IDs, etc.).
- Cabecera con nombres de columnas, filas con valores formateados.
- Nombre de archivo configurable, sugerido por el grid.
- Soporte en las 5 implementaciones de UI (descarga nativa por plataforma).

### Fuera de alcance

- Exportación con formato personalizado (plantillas, logotipos, gráficos incrustados).
- Exportación programada/automática.
- Integración con servicios de almacenamiento en la nube.

## 3. API propuesta

```csharp
namespace Basalto.Core.Data;

/// <summary>Formato de exportación soportado.</summary>
public enum ExportFormat
{
    Csv,
    Tsv,
    Xlsx,
    Pdf,
}

/// <summary>Rango de datos a exportar.</summary>
public enum ExportRange
{
    CurrentPage,
    AllPages,
    SelectedRows,
    Filtered,
}

/// <summary>Opciones de exportación.</summary>
public sealed class ExportOptions
{
    public required ExportFormat Format { get; init; }
    public required ExportRange Range { get; init; }
    public required IReadOnlyList<string> ColumnKeys { get; init; } // vacía = todas las visibles
    public required string FileName { get; init; }
    public required bool IncludeHeader { get; init; }
    public required bool IncludeTotals { get; init; }
}

/// <summary>Resultado de exportación.</summary>
public sealed class ExportResult
{
    public required byte[] Content { get; init; }
    public required string FileName { get; init; }
    public required string ContentType { get; init; }
    public required int RowCount { get; init; }
}

/// <summary>Interfaz de exportación para proveedores de datos.</summary>
public interface IGridDataExport
{
    ExportResult Export<TItem>(IReadOnlyList<TItem> items, IReadOnlyList<GridColumn<TItem>> columns, ExportOptions options);
}
```

```csharp
public partial class DataGrid<TItem>
{
    /// <summary>Exporta los datos actuales al formato especificado.</summary>
    public Task<ExportResult> ExportAsync(ExportFormat format, ExportRange range = ExportRange.CurrentPage, IReadOnlyList<string>? columnKeys = null, string? fileName = null, bool includeHeader = true, bool includeTotals = false);

    /// <summary>Evento disparado antes de la exportación (permite cancelar o modificar opciones).</summary>
    public event EventHandler<GridDataExportingEventArgs<TItem>>? Exporting;

    /// <summary>Evento disparado tras completar la exportación.</summary>
    public event EventHandler<GridDataExportedEventArgs<TItem>>? Exported;
}
```

## 4. Comportamiento por tecnología

| Tecnología | Comportamiento | Fallback estático |
|---|---|---|
| Blazor Server / WASM / Hybrid | Descarga de archivo mediante `Blob`/`FileSaver` o `DownloadFile` del servidor. | — |
| Razor SSR | Endpoint de descarga (`/controls/data-grid/export?format=csv&...`) que devuelve el archivo. | Enlace GET con parámetros de exportación. |
| WPF | `SaveFileDialog` + escritura de archivo local. | — |
| WinForms | `SaveFileDialog` + escritura de archivo local. | — |
| MAUI | `FilePicker.SaveAsync` + `FileSystem` para escribir el archivo. | — |

## 5. Accesibilidad

- Botón de exportar con `aria-label` descriptivo ("Exportar a CSV", "Exportar a PDF").
- Annuncio al lector de pantalla tras completar: "Exportación completada: X filas exportadas a [archivo]".
- Manejo de errores anunciado si la exportación falla.

## 6. Rendimiento y virtualización

- Exportación de `AllPages` con datos remotos requiere solicitud adicional al proveedor con `PageSize` grande o sin paginación.
- Progreso de exportación para conjuntos grandes (>10,000 filas).

## 7. Temas y tokens nuevos

- `basalto-grid-export-button` (estilo del botón de exportar).
- Tokens reutilizan `button.*` existentes.

## 8. Pruebas

- Núcleo: `ExportOptions`, serialización CSV/TSV, contenido XLSX/PDF (mock o librería ligera).
- Componente: diálogo de guardar archivo, contenido correcto, rango de exportación.
- Accesibilidad: botón con `aria-label`, anuncio de completado.

## 9. Alternativas consideradas

- **Exportación solo CSV/TSV:** suficiente para v2; XLSX/PDF requiere librerías adicionales (evaluar dependencias 0BSD).
- **Exportación en cliente vs servidor:** cliente para Blazor WASM/MAUI/WPF/WinForms; servidor para Blazor Server/Razor.

## 10. Esfuerzo estimado y riesgos

- **Esfuerzo:** 6-10 persona-semanas.
- **Riesgos:** dependencias de terceros para XLSX/PDF (verificar compatibilidad 0BSD); exportación de grandes volúmenes en cliente.

## 11. Decisión

Pendiente de consenso de mantenedores tras periodo mínimo de 7 días de comentarios.