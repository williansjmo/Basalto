# Trimming agresivo en .NET MAUI

`PublishTrimmed=true` reduce el tamaño de la aplicación eliminando código y metadatos que el enlazador considera inalcanzables. En `Basalto.Maui` esto puede afectar partes del `DataGrid` que dependen de reflexión.

## Qué se ve afectado

- **Inferencia automática de columnas:** cuando `DataGrid.Columns` es `null` o vacío, el grid reflexiona sobre las propiedades públicas legibles del primer elemento (o del tipo `TItem` en modo proveedor). Con trimming agresivo, esas propiedades pueden eliminarse y el grid renderizará columnas incompletas o vacías.
- **Tipos genéricos construidos en tiempo de ejecución:** `GridDataEngine<TItem>` y `GridBackend<TItem>` funcionan con tipos conocidos en tiempo de compilación; los tipos construidos dinámicamente pueden perder metadatos de reflexión.

## Qué NO se ve afectado

- Las columnas explícitas definidas con `DataGridColumn`/`Columns` no dependen de reflexión.
- Los temas generados (`Light`, `Dark`, `HighContrast`) se empaquetan como recursos XAML estáticos y no dependen de reflexión en tiempo de ejecución.
- Los controles de formulario (`Button`, `CheckBox`, `TextBox`, etc.) usan `BindableProperty` y no dependen de reflexión para su funcionamiento.

## Mitigación recomendada

Define `Columns` explícitamente en lugar de confiar en la inferencia:

```csharp
var grid = new DataGrid
{
    ItemsSource = orders,
    Columns =
    [
        new DataGridColumn
        {
            Key = nameof(OrderRow.Id),
            Header = "Pedido",
            TextSelector = item => ((OrderRow)item!).Id,
        },
        new DataGridColumn
        {
            Key = nameof(OrderRow.Amount),
            Header = "Importe",
            TextSelector = item => ((OrderRow)item!).Amount.ToString("N2"),
            SortKeySelector = item => ((OrderRow)item!).Amount,
        },
    ],
    PageSize = 10,
};
```

Cada `DataGridColumn` requiere `Key` (única, no vacía), `Header` (no vacío) y `TextSelector` (obligatorio). Cambiar `Columns` reinicia la ordenación y limpia la selección.

## Cómo verificar

1. Publica con trimming agresivo:

   ```bash
   dotnet publish samples/Basalto.Gallery.Maui/Basalto.Gallery.Maui.csproj -c Release -f net10.0-windows10.0.19041.0 -p:PublishTrimmed=true
   ```

2. Abre la galería y navega al demo de `DataGrid`. Las columnas explícitas deben renderizarse correctamente.
3. Si usas inferencia automática, comprueba que todas las propiedades esperadas aparecen como columnas.

## Limitaciones documentadas

- Con trimming agresivo y sin `Columns` explícitas, la inferencia puede eliminar propiedades y dejar columnas incompletas.
- No hay introspección dinámica de propiedades bajo trimming; define las columnas de forma estática.

## Véase también

- `docs/maui.md` — uso de `DataGrid` en MAUI y limitaciones documentadas.
- `src/Basalto.Maui/Controls/DataGridColumn.cs` — definición de columnas explícitas.
- `src/Basalto.Maui/Controls/DataGrid.cs` — implementación del grid.
