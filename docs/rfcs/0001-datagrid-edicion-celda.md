# RFC 0001 — DataGrid editable en celda (edición en grid, v2)

- **Estado:** Borrador
- **Autor(es):** Mantenedores de Basalto
- **Fecha:** 2026-12-21
- **Áreas afectadas:** core | web | razor | wpf | winforms | maui | themes | docs | a11y
- **Etiquetas:** needs-rfc, needs-api-review, breaking-change, a11y, perf

## 1. Problema

El `DataGrid` de Basalto v1 es de solo lectura: soporta binding en memoria y remoto, paginación, ordenación, selección de fila o celda, copia TSV y virtualización opcional, pero **no permite editar valores de las celdas**. Las aplicaciones de negocio que usan tablas (pedidos, inventarios, nómina, dashboards operativos) necesitan editar in-place sin navegar a un formulario aparte. Añadir edición en celda es el primer servicio de negocio del v2 y convierte al DataGrid en un control completo de captura y mantenimiento de datos.

## 2. Alcance

### Incluido

- Edición in-place de una celda con `Enter`, doble clic o foco + tecla de edición, y confirmación con `Enter` / cancelación con `Esc`.
- Celda de edición por tipo de datos: texto, número, fecha, booleano (checkbox) y texto multilínea opcional.
- `DataGridCellEditContext` expuesto públicamente: valor actual, valor propuesto, validación, comando de confirmación y estado (`Editing`/`Committed`/`Cancelled`/`Error`).
- Evento `CellEditEnding` (cancelable) y `CellEditEnded` para integrar con el repositorio del consumidor.
- Validación integrada con `ValidationEngine`/`ValidationRule<T>` de `Basalto.Core` (requerido, rango, longitud, patrón, email) y estado de error visual en la celda.
- Commit automático al perder foco o cambiar de fila/celda (configurable).
- Ediciones pendientes sobreviven a paginación y ordenación si el consumidor las confirma explícitamente; se descartan al cambiar de página sin confirmar (documentado).
- Soporte en las 5 implementaciones de UI: Blazor (Server/WASM/Hybrid), Razor SSR, WPF, WinForms y MAUI.

### Fuera de alcance (este RFC)

- Edición en masa / multi-celda (portapapeles, relleno, arrastre).
- Filtro, agrupación, agregados, pies de agrupación.
- Exportación CSV/XLSX/PDF.
- Detalle maestro, árbol, columnas congeladas/reordenables/ocultables.
- Persistencia de estado de edición entre sesiones (estado en URL solo mediante `GridQueryString`, existente).
- Celdas de plantilla personalizada completa (`CellEditingTemplate` se deja para v2.1).

## 3. API propuesta

```csharp
namespace Basalto.Core.Data;

/// <summary>Estado de una edición de celda.</summary>
public enum CellEditState
{
    /// <summary>La celda no está en edición.</summary>
    Idle,
    /// <summary>El usuario está editando; el valor propuesto aún no se ha confirmado.</summary>
    Editing,
    /// <summary>La edición se confirmó y se aplicó al origen de datos.</summary>
    Committed,
    /// <summary>El usuario canceló la edición.</summary>
    Cancelled,
    /// <summary>El valor propuesto no pasó la validación.</summary>
    Error,
}

/// <summary>Contexto de edición de una celda expuesto al consumidor.</summary>
/// <typeparam name="TItem">Tipo del elemento de fila.</typeparam>
/// <typeparam name="TValue">Tipo del valor de la celda.</typeparam>
public sealed class DataGridCellEditContext<TItem, TValue>
{
    /// <summary>Índice de fila en la página actual.</summary>
    public int RowIndex { get; init; }
    /// <summary>Índice de columna en la página actual.</summary>
    public int ColumnIndex { get; init; }
    /// <summary>Clave de la columna.</summary>
    public string ColumnKey { get; init; } = string.Empty;
    /// <summary>Valor actual del origen de datos.</summary>
    public TValue? CurrentValue { get; init; }
    /// <summary>Valor propuesto por el usuario durante la edición.</summary>
    public TValue? ProposedValue { get; set; }
    /// <summary>Estado actual de la edición.</summary>
    public CellEditState State { get; init; }
    /// <summary>Errores de validación, si los hay.</summary>
    public IReadOnlyList<ValidationError> Errors { get; init; } = [];
}

/// <summary>Argumentos de <see cref="DataGrid{TItem}.CellEditEnding"/>.</summary>
public sealed class DataGridCellEditEndingEventArgs<TItem, TValue> : EventArgs
{
    /// <summary>Contexto de edición.</summary>
    public DataGridCellEditContext<TItem, TValue> Context { get; init; }
    /// <summary>Cuando true, cancela la confirmación y deja la celda en edición.</summary>
    public bool Cancel { get; set; }
}

/// <summary>Argumentos de <see cref="DataGrid{TItem}.CellEditEnded"/>.</summary>
public sealed class DataGridCellEditEndedEventArgs<TItem, TValue> : EventArgs
{
    /// <summary>Contexto de edición.</summary>
    public DataGridCellEditContext<TItem, TValue> Context { get; init; }
    /// <summary>True si la edición se confirmó; false si se canceló o falló la validación.</summary>
    public bool Committed { get; init; }
}

/// <summary>Habilita o deshabilita la edición de celdas.</summary>
public enum GridEditMode
{
    /// <summary>Solo lectura (comportamiento v1).</summary>
    None,
    /// <summary>Edición de una celda a la vez.</summary>
    Cell,
}

/// <summary>Argumentos de <see cref="DataGrid{TItem>.CellEditRequested"/>.</summary>
public sealed class DataGridCellEditRequestedEventArgs<TItem> : EventArgs
{
    /// <summary>Índice de fila en la página actual.</summary>
    public int RowIndex { get; init; }
    /// <summary>Índice de columna en la página actual.</summary>
    public int ColumnIndex { get; init; }
    /// <summary>Clave de la columna.</summary>
    public string ColumnKey { get; init; } = string.Empty;
    /// <summary>Valor actual del origen de datos.</summary>
    public object? CurrentValue { get; init; }
}

/// <summary>Extensiones de edición para <see cref="DataGrid{TItem}"/>.</summary>
public static class DataGridEditExtensions
{
    /// <summary>Establece el modo de edición del grid.</summary>
    public static DataGrid<TItem> EditMode<TItem>(this DataGrid<TItem> grid, GridEditMode mode);
    /// <summary>Inicia la edición de una celda por programación.</summary>
    public static Task BeginEditAsync<TItem>(this DataGrid<TItem> grid, int rowIndex, int columnIndex);
    /// <summary>Confirma la edición actual, si hay una.</summary>
    public static Task CommitEditAsync<TItem>(this DataGrid<TItem> grid);
    /// <summary>Cancela la edición actual, si hay una.</summary>
    public static Task CancelEditAsync<TItem>(this DataGrid<TItem> grid);
}
```

El `DataGrid<TItem>` web expone adicionalmente:

```csharp
public partial class DataGrid<TItem>
{
    /// <summary>Modo de edición. None = solo lectura (v1); Cell = edición de una celda.</summary>
    public GridEditMode EditMode { get; set; }

    /// <summary>Si true, confirma automáticamente al perder foco o cambiar de fila/celda.</summary>
    public bool AutoCommitOnFocusLost { get; set; } = true;

    /// <summary>Celdas actualmente en edición (por página).</summary>
    public IReadOnlyDictionary<(int Row, int Column), DataGridCellEditContext<TItem, object?>> EditingCells { get; }

    /// <summary>Se dispara antes de confirmar una edición; setting Cancel = true detiene el commit.</summary>
    public event EventHandler<DataGridCellEditEndingEventArgs<TItem, object?>>? CellEditEnding;

    /// <summary>Se dispara tras terminar una edición (confirmada, cancelada o error).</summary>
    public event EventHandler<DataGridCellEditEndedEventArgs<TItem, object?>>? CellEditEnded;
}
```

## 4. Comportamiento por tecnología

| Tecnología / host | Comportamiento | Fallback estático (si aplica) |
|---|---|---|
| Blazor Server / WASM / Hybrid | `<input>` / `<select>` / `<textarea>` nativo dentro de la celda en edición; validación con `aria-invalid` y `role="alert"`; foco gestionado por Blazor. | — |
| Razor Pages / MVC / SSR | Edición mediante POST al helper `GridEditUrl` (clave = fila + columna); devuelve la fila renderizada con la celda en edición; JS opcional para mejora progresiva. | Formulario HTML con `<input name="...">` y botón Confirmar/Cancelar. |
| WPF | `TextBox`/`CheckBox`/`DatePicker` dentro de la celda; `AutomationPeer` para lectura de pantalla; `Enter` confirma, `Esc` cancela. | — |
| WinForms | `TextBox`/`CheckBox`/`DateTimePicker` dentro de la celda; `AccessibleObject`; DPI PerMonitorV2. | — |
| MAUI | `Entry`/`CheckBox`/`DatePicker` dentro de la celda; `SemanticProperties` + `SemanticScreenReader.Announce`; sin teclado de rejilla (limitación documentada de MAUI). | — |

## 5. Accesibilidad

- **Rol/nombre/valor/estado:** celda en edición expone `aria-label` con el encabezado de la columna y el valor actual; el input de edición usa `aria-invalid="true"` cuando hay errores de validación y `role="textbox"`/`role="checkbox"`/`role="spinbutton"` según el tipo.
- **Navegación por teclado:** `Enter` o `F2` inicia edición; `Enter` confirma, `Esc` cancela; `Tab`/`Shift+Tab` mueve el foco entre celdas editables; el foco se restaura a la celda tras el commit.
- **Lectores de pantalla:** anuncios con `SemanticScreenReader.Announce` (MAUI) / regiones `aria-live` (web) / `AutomationPeer` (WPF) / `AccessibleObject` (WinForms) para "modo edición activado", "valor confirmado" y "error de validación".
- **Contraste:** nuevos pares semánticos auditados para celda de edición, borde de error y texto de ayuda de validación en `themes/audit.json`.
- **Alto contraste / movimiento reducido:** bordes de error y estados de edición usan tokens que respetan `forced-colors` y `prefers-reduced-motion` sin animaciones que bloqueen la edición.

## 6. Rendimiento y virtualización

- Solo la celda en edición se monta como control interactivo; el resto de filas sigue renderizado de solo lectura (sin coste adicional por fila).
- Con virtualización activa (`Virtualize`), la celda en edición se ancla dentro de la ventana visible; si el usuario desplaza mientras edita, la edición se conserva hasta el commit o cancelación.
- Presupuesto de tamaño: sin incremento de CSS/JS significativo (los estilos de celda de edición se añaden a la capa `basalto.components` existente).

## 7. Temas y tokens nuevos

- `basalto-grid-cell-editing` (borde, fondo, sombra de estado de edición).
- `basalto-grid-cell-error` (borde de error, icono de validación, texto de ayuda).
- Tokens semánticos: `color.gridCellEditingBorder`, `color.gridCellEditingBackground`, `color.gridCellErrorBorder`, `color.gridCellErrorText`.
- Actualización de `themes/components.json` y regeneración de `basalto.css` (Blazor y Razor), diccionarios XAML (WPF) y diccionarios MAUI generados mediante `ThemeCompiler` con `--verify`.

## 8. Pruebas

- Núcleo: pruebas unitarias de `DataGridCellEditContext`, `ValidationEngine` integrado y transiciones de `CellEditState`.
- Componente/plataforma: bUnit (Blazor), snapshots de Razor, pruebas STA (WPF/WinForms) y pruebas de compilación multi-TFM (MAUI).
- Accesibilidad y E2E: axe-core en la galería web, Playwright para flujo de edición (iniciar → escribir → confirmar / cancelar), Narrator/NVDA en WPF y TalkBack/VoiceOver en MAUI (cuando haya dispositivo).
- Casos límite: edición en última fila, edición con paginación activa, cancelación al cambiar de página, valor propuesto inválido, edición conjunta con ordenación y selección de celdas.

## 9. Alternativas consideradas

- **Formulario aparte por fila:** descartado porque rompe el flujo de captura masiva y aumenta el número de clics.
- **Edición de fila completa:** descartado por complejidad de validación cruzada y coste de implementación inicial; se deja para v2.1.
- **Celda siempre en modo input:** descartado por ruido visual y problemas de accesibilidad (lector de pantalla recorre controles en lugar de datos).

## 10. Esfuerzo estimado y riesgos

- **Esfuerzo indicativo:** 14-20 persona-semanas (diseño de API, núcleo, 5 implementaciones UI, temas, pruebas y documentación).
- **Riesgos:** sincronización del valor propuesto con el origen de datos bajo paginación/ordenación remota; gestión del foco en MAUI (limitación documentada); validación asíncrona en proveedores remotos.
- **Mitigación:** implementar primero en el núcleo + web (Blazor/Razor), validar con el RFC, y extender a WPF/WinForms/MAUI en slices posteriores.

## 11. Decisión

Se completa al cerrar el periodo mínimo de comentarios (7 días): fecha, consenso de mantenedores y condiciones.
