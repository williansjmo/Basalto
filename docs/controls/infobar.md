# InfoBar

Mensaje en línea con severidad, título opcional, acción y cierre, con región viva (`role="status"`/`"alert"`, `aria-live`).

- **Estado:** Preview en Blazor (Server / WASM / Hybrid); estático en Razor SSR.
- **Galería Blazor:** `/controls/info-bar`
- **Galería Razor:** `/controls/info-bar`
- **Componente:** `Basalto.Blazor.Components.InfoBar`
- **Severidades:** `Basalto.Core.Controls.InfoBarSeverity` (`Informational`, `Success`, `Warning`, `Error`)

## Parámetros

| Parámetro | Tipo | Predeterminado | Descripción |
|---|---|---|---|
| `Severity` | `InfoBarSeverity` | `Informational` | Severidad: tono, icono y semántica de alerta. |
| `Title` | `string?` | — | Título opcional en negrita sobre el mensaje. |
| `ChildContent` | `RenderFragment?` | — | Cuerpo del mensaje. |
| `ActionText` | `string?` | — | Texto del botón de acción opcional; si está vacío no se renderiza. |
| `OnAction` | `EventCallback<MouseEventArgs>` | — | Callback del botón de acción. |
| `Dismissible` | `bool` | `false` | Muestra el botón de cierre con icono. |
| `DismissLabel` | `string` | `"Cerrar"` | Nombre accesible del botón de cierre (`aria-label`). |
| `OnDismiss` | `EventCallback<MouseEventArgs>` | — | Callback del botón de cierre. |

Los atributos adicionales se renderizan sobre la raíz `.bsl-infobar`.

## Accesibilidad

- `Error` usa `role="alert"` y `aria-live="assertive"`; el resto usa `role="status"` y `aria-live="polite"`.
- El icono de severidad es decorativo (`aria-hidden="true"`); el título y el mensaje aportan el texto.
- Los botones de acción y cierre son `<button type="button">` nativos con anillo `:focus-visible`; el cierre siempre lleva `aria-label`.
- `DismissLabel` permite traducir el nombre accesible del cierre. El componente no oculta el aviso al pulsar: el consumidor decide en `OnDismiss`.
- Alto contraste: `forced-colors` usa `Canvas`/`CanvasText` y `Highlight` para el foco.

## Ejemplo

```razor
<InfoBar Title="Información">Hay una actualización disponible.</InfoBar>
<InfoBar Severity="InfoBarSeverity.Error"
         Title="Error de conexión"
         ActionText="Reintentar"
         OnAction="HandleRetry"
         Dismissible="true"
         OnDismiss="HandleDismiss">
    No se pudo contactar con el servidor.
</InfoBar>
```

## CSS y tokens

Clases: `.bsl-infobar`, `.bsl-infobar--informational|success|warning|error`, `.bsl-infobar__icon`, `.bsl-infobar__content`, `.bsl-infobar__title`, `.bsl-infobar__message`, `.bsl-infobar__action`, `.bsl-infobar__dismiss`.

Tokens en `themes/components.json`: `infobar.radius`, `infobar.padding`, `infobar.gap`, `infobar.{informational,success,warning,error}-{container,content,accent}`.
