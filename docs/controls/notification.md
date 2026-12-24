# Notification

Toast de notificación con título, mensaje, acciones opcionales (confirmar/cancelar), cierre automático y theming Basalto.

- **Estado:** Preview en Blazor (Server / WASM / Hybrid), Razor SSR, WPF, WinForms y .NET MAUI.
- **Galería Blazor:** `/controls/notification` (número 27 del catálogo)
- **Componente Blazor:** `Basalto.Blazor.Components.Notification`
- **Componente MAUI:** `Basalto.Maui.Controls.Notification`
- **Componente WPF:** `Basalto.Wpf.Controls.Notification`
- **Componente WinForms:** `Basalto.WinForms.Controls.Notification`

## Parámetros (Blazor)

| Parámetro | Tipo | Predeterminado | Descripción |
|---|---|---|---|
| `IsOpen` | `bool` | `false` | Si la notificación es visible. |
| `IsOpenChanged` | `EventCallback<bool>` | — | Callback invocado cuando cambia el estado abierto/cerrado. |
| `Title` | `string?` | `null` | Título de la notificación. |
| `Message` | `string?` | `null` | Mensaje de la notificación. |
| `ConfirmText` | `string?` | `"Aceptar"` | Etiqueta del botón de confirmar. |
| `OnConfirm` | `EventCallback<bool>` | — | Callback invocado al hacer clic en confirmar (con `true`). |
| `CancelText` | `string?` | `"Cerrar"` | Etiqueta del botón de cancelar. |
| `OnCancel` | `EventCallback<bool>` | — | Callback invocado al hacer clic en cancelar (con `false`). |
| `Closable` | `bool` | `true` | Si la notificación puede ser descartada. |
| `Timeout` | `int` | `5000` | Tiempo de auto-cierre en milisegundos. |

## Métodos públicos (Blazor)

| Método | Descripción |
|---|---|
| `OpenAsync()` | Abre la notificación y reinicia el temporizador de auto-cierre. |
| `CloseDialogAsync()` | Cierra la notificación. |
| `Dispose()` | Libera recursos y detiene el temporizador. |

## Eventos (MAUI / WPF / WinForms)

| Evento | Descripción |
|---|---|
| `IsOpenChanged` | Lanzado cuando el estado abierto cambia. |
| `OnConfirm` | Lanzado al hacer clic en el botón de confirmar. |
| `OnCancel` | Lanzado al hacer clic en el botón de cancelar. |

## Propiedades (MAUI / WPF / WinForms)

| Propiedad | Tipo | Predeterminado | Descripción |
|---|---|---|---|
| `IsOpen` | `bool` | `false` | Si la notificación es visible. |
| `Title` | `string?` | `null` | Título de la notificación. |
| `Message` | `string?` | `null` | Mensaje de la notificación. |
| `ConfirmText` | `string?` | `"Aceptar"` | Etiqueta del botón de confirmar. |
| `CancelText` | `string?` | `"Cerrar"` | Etiqueta del botón de cancelar. |
| `Closable` | `bool` | `true` | Si la notificación puede ser descartada. |
| `Timeout` | `int` | `5000` | Tiempo de auto-cierre en milisegundos. |

## Accesibilidad

- Botón de cierre con `aria-label="Cerrar"`.
- El botón de confirmar usa el tono `accent.container` / `accent.onContainer` (contraste ≥ 3:1).
- El botón de cancelar usa borde `border.control` y texto `onSurface.primary`.
- Alto contraste: se preservan los colores semánticos definidos en `themes/semantic.highcontrast.json`.

## Ejemplo (Blazor)

```razor
<Notification @bind-IsOpen="@isOpen"
              Title="Cambios guardados"
              Message="La configuración se ha guardado correctamente."
              ConfirmText="Aceptar"
              OnConfirm="OnConfirm" />
```

## CSS y tokens

Clases: `.bsl-notification-wrapper`, `.bsl-notification-wrapper--open`, `.bsl-notification__body`, `.bsl-dialog__header`, `.bsl-dialog__title`, `.bsl-dialog__close`, `.bsl-dialog__content`, `.bsl-dialog__actions`, `.bsl-dialog__button`, `.bsl-dialog__button--cancel`, `.bsl-dialog__button--action`.

Tokens en `themes/components.json`: `notification.*`. Variables CSS: `--bsl-notification-*`.
