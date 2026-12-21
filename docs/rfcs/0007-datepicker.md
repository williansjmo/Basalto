# RFC 0007 — DatePicker (v2)

- **Estado:** Borrador
- **Autor(es):** Mantenedores de Basalto
- **Fecha:** 2026-12-21
- **Áreas afectadas:** core | web | razor | wpf | winforms | maui | themes | docs | a11y
- **Etiquetas:** needs-rfc, needs-api-review

## 1. Problema

Basalto v1 no tiene un selector de fecha. Las aplicaciones de negocio necesitan seleccionar fechas (fechas de entrega, nacimientos, citas) con calendario, navegación por mes/año y validación de rango.

## 2. Alcance

### Incluido

- `DatePicker`: selector de fecha con entrada de texto y calendario emergente.
- `Date` (`DateTime?` o `DateOnly?`): valor seleccionado.
- `MinDate`/`MaxDate`: rango de fechas válidas.
- `Format`: formato de visualización de la fecha.
- Calendario emergente con navegación por mes/año, selección con clic o teclado.
- Hoy resaltado, fechas fuera de rango deshabilitadas.
- Soporte en las 5 implementaciones de UI.

### Fuera de alcance

- Selector de rango de fechas (fecha inicial + fecha final).
- Selector de hora combinado (DateTimePicker).
- Múltiples fechas seleccionadas.
- Calendarios no gregorianos.

## 3. API propuesta

```csharp
namespace Basalto.Core.Controls;

/// <summary>Modo de selección de fecha.</summary>
public enum DatePickerFormat
{
    Short,   // dd/MM/yyyy
    Long,    // dddd, dd MMMM yyyy
    ISO,     // yyyy-MM-dd
    Custom,  // formato personalizado
}

/// <summary>Evento de cambio de fecha.</summary>
public sealed class DatePickerDateChangedEventArgs : EventArgs
{
    public required DateOnly? PreviousDate { get; init; }
    public required DateOnly? CurrentDate { get; init; }
}
```

```csharp
public partial class DatePicker
{
    /// <summary>Fecha seleccionada.</summary>
    public DateOnly? Date { get; set; }

    /// <summary>Fecha mínima permitida.</summary>
    public DateOnly? MinDate { get; set; }

    /// <summary>Fecha máxima permitida.</summary>
    public DateOnly? MaxDate { get; set; }

    /// <summary>Formato de visualización.</summary>
    public DatePickerFormat Format { get; set; } = DatePickerFormat.Short;

    /// <summary>Formato personalizado (solo si Format = Custom).</summary>
    public string? CustomFormat { get; set; }

    /// <summary>Se dispara cuando la fecha cambia.</summary>
    public event EventHandler<DatePickerDateChangedEventArgs>? DateChanged;
}
```

## 4. Comportamiento por tecnología

| Tecnología | Comportamiento | Fallback estático |
|---|---|---|
| Blazor Server / WASM / Hybrid | `<input type="date">` nativo con fallback a calendario custom para navegadores que no lo soportan. | `<input type="text">` con máscara de fecha. |
| Razor SSR | `<input type="date">` con valor del servidor. | `<input type="text">`. |
| WPF | `DatePicker` nativo con theming Basalto. | — |
| WinForms | `DateTimePicker` nativo con `Format = Custom`. | — |
| MAUI | `DatePicker` nativo con theming Basalto. | — |

## 5. Accesibilidad

- `<input type="date">` nativo con `aria-label` y `aria-required`.
- Calendario custom con `role="dialog"` o `role="grid"`, navegación por teclado.
- Anuncios de lectores de pantalla para fecha seleccionada y errores de rango.

## 6. Temas y tokens nuevos

- `basalto-datepicker`, `basalto-datepicker__input`, `basalto-datepicker__calendar`, `basalto-datepicker__day--selected`, `basalto-datepicker__day--today`, `basalto-datepicker__day--disabled`.
- Tokens: `color.datepickerSurface`, `color.datepickerSelectedSurface`, `color.datepickerTodaySurface`, `color.datepickerBorder`, `color.datepickerBorderFocus`.

## 8. Pruebas

- Núcleo: `DateOnly` validación, rango `MinDate`/`MaxDate`, formato de visualización.
- Componente: apertura/cerrado de calendario, selección de fecha, validación de rango.
- Accesibilidad: `aria-label`, navegación por teclado en calendario, anuncios de lectores de pantalla.

## 9. Alternativas consideradas

- **Usar `<input type="date">` nativo sin fallback:** descartado porque no todos los navegadores lo soportan igual y no permite theming consistente.
- **Selector de rango de fechas:** se deja para v2.1.

## 10. Esfuerzo estimado y riesgos

- **Esfuerzo:** 6-10 persona-semanas.
- **Riesgos:** consistencia de formato de fecha entre culturas; calendario custom en Blazor SSR sin JS.

## 11. Decisión

Pendiente de consenso de mantenedores tras periodo mínimo de 7 días de comentarios.