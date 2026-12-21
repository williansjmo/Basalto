# ADR 0005 — DataGrid de MAUI: virtualización, observación de colecciones y columnas explícitas

- **Estado:** Aceptado
- **Fecha:** 2026-12-21
- **Decisores:** Mantenedores de Basalto

## Contexto

`Basalto.Maui.Controls.DataGrid` es una tabla de solo lectura con etiquetas nativas de MAUI, no un lienzo (`GraphicsView`). Admite dos modos mutuamente excluyentes: `ItemsSource` (en memoria) y `SetDataProvider<TItem>(IGridDataProvider<TItem>)` (remoto, respaldado por `GridDataEngine<TItem>`).

Durante el endurecimiento de M4 se añadieron tres capacidades que afectan la arquitectura del control:

1. **Virtualización de filas** opt-in: `Virtualize`, `RowHeight`, `RowHeightSelector`, `MaxVisibleRows` y `Overscan`.
2. **Observación de `INotifyCollectionChanged`** en `ItemsSource` (por ejemplo `ObservableCollection<T>`).
3. **Columnas explícitas** (`DataGridColumn`/`Columns`) como alternativa a la inferencia por reflexión de las propiedades públicas del primer elemento o del tipo `TItem`.

También se documentaron limitaciones intencionales: sin navegación por teclado de rejilla (`GridKeyboardNavigator`), sin reciclaje de celdas y sin medidas de altura automáticas.

## Decisión

1. **Virtualización por ventanas (`VirtualWindow`/`HeightIndex`).**
   Cuando `Virtualize = true`, el grid renderiza solo las filas de la página dentro de la ventana visible más el sobremuestreo (`Overscan`), dentro de un `ScrollView` acotado de `MaxVisibleRows` filas. La ventana se calcula con `VirtualWindow.ForFixedRowHeight` (altura fija) o `VirtualWindow.ForVariableRowHeight` sobre un `HeightIndex` cuando se establece `RowHeightSelector`. Las vistas de la ventana se recrean en cada desplazamiento; no hay reciclaje de `View`. Cambiar de página, ordenar, recargar datos o cambiar columnas vuelve al desplazamiento inicial y conserva la selección relativa a la página.

2. **Observación de colecciones en `ItemsSource`.**
   Si `ItemsSource` implementa `INotifyCollectionChanged`, el grid se suscribe a `CollectionChanged` y resincroniza su instantánea interna al añadir, quitar, mover o restablecer elementos, sin requerir reasignar la propiedad. La suscripción se desuscribe en `OnHandlerChanged(null)` y se reanuda al reconstruirse el `Handler`. Otros `IEnumerable` se toman como instantánea una sola vez. Cada cambio limpia la selección (es relativa a la página) y, si cambia el número de columnas, reinicia la ordenación.

3. **Columnas explícitas (`DataGridColumn`/`Columns`).**
   Cada columna expone `Key` (única, no vacía; usada como clave del `SortDescriptor` en modo proveedor), `Header` (no vacío), `TextSelector` (obligatorio), `SortKeySelector` (opcional; si falta, se ordena por el texto) y `Sortable` (por defecto `true`). Cuando `Columns` es `null` o vacío se conserva la inferencia por reflexión. Cambiar `Columns` reinicia la ordenación y limpia la selección. Esta API evita la dependencia de reflexión bajo trimming agresivo (`PublishTrimmed=true`).

4. **Limitaciones documentadas y fuera de M4.**
   - Sin `GridKeyboardNavigator` ni foco móvil: la interacción es táctil.
   - Sin reciclaje de celdas: las vistas de la ventana se recrean en cada desplazamiento.
   - Sin medidas de altura automáticas: `RowHeightSelector` recibe alturas declaradas, no mediciones de layout.

## Consecuencias

- El `DataGrid` MAUI cumple el contrato v1 de lectura (binding, paginación, ordenación, selección de fila o celda, copia TSV, estados Loading/Empty/Error con reintento y anuncios semánticos) sin depender de canvas ni de infraestructura de teclado de rejilla.
- La virtualización es usable en publicaciones con muchas filas por página sin degradar el tiempo de render inicial, porque solo se materializan las filas de la ventana.
- La observación de `INotifyCollectionChanged` permite interfaces reactivas sin reasignar `ItemsSource`, pero el coste es una reconstrucción completa de la página por cambio; no es un diferencial de inserción/remoción.
- Las columnas explícitas son la forma recomendada bajo trimming agresivo; la inferencia por reflexión queda para escenarios de desarrollo y prototipado.

## Alternativas consideradas

- **Canvas (`GraphicsView` + `ICanvas`) para todo el grid:** descartado porque las filas y celdas son etiquetas nativas con pistas semánticas (`SemanticProperties`), anuncios con `SemanticScreenReader` y copia TSV sencilla. El canvas seguiría sin exponer nodos accesibles por celda.
- **ListView / CollectionView nativos de MAUI:** descartado porque implicaría adaptar su modelo de datos, temas y accesibilidad al contrato de Basalto, y perdería el control total sobre paginación, ordenación y estados de carga/vacío/error.
- **Reciclaje de `View` en la ventana:** descartado por complejidad de ciclo de vida de handlers de plataforma y por no estar disponible como primitiva portable en `Basalto.Core`.
- **Alturas medidas automáticamente:** descartado porque requiere medir cada fila tras el layout, lo cual es costoso y no portable entre plataformas; se prefiere `RowHeightSelector` con alturas declaradas.
