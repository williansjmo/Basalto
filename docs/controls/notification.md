# Notification

Toast de notificación con severidad, título, mensaje, acciones opcionales (confirmar/cancelar), cierre automático y theming Basalto.

- **Estado:** Preview en Blazor (Server / WASM / Hybrid), Razor SSR, WPF, WinForms y .NET MAUI.
- **Galería Blazor:** `/controls/notification` (número 27 del catálogo)
- **Componente Blazor:** `Basalto.Blazor.Components.Notification` (host de toasts: `NotificationHost` + `NotificationService`)
- **Componente MAUI:** `Basalto.Maui.Controls.Notification` (servicio: `Basalto.Maui.Controls.NotificationService`)
- **Componente WPF:** `Basalto.Wpf.Controls.Notification` (servicio: `Basalto.Wpf.Controls.NotificationService`)
- **Componente WinForms:** `Basalto.WinForms.Controls.Notification` (servicio: `Basalto.WinForms.Controls.NotificationService`)

## Parámetros (Blazor)

| Parámetro | Tipo | Predeterminado | Descripción |
|---|---|---|---|
| `IsOpen` | `bool` | `false` | Si la notificación es visible. |
| `IsOpenChanged` | `EventCallback<bool>` | — | Callback invocado cuando cambia el estado abierto/cerrado. |
| `Severity` | `InfoBarSeverity` | `Informational` | Severidad (`Informational`, `Success`, `Warning`, `Error`); controla el acento, el icono y el rol ARIA (`alert`/`assertive` para `Error`). |
| `Title` | `string?` | `null` | Título de la notificación. |
| `Message` | `string?` | `null` | Mensaje de la notificación. |
| `ConfirmText` | `string?` | `"Aceptar"` | Etiqueta del botón de confirmar. Si es nula o vacía el botón se oculta (coherente con WinForms, WPF y MAUI). |
| `OnConfirm` | `EventCallback<bool>` | — | Callback invocado al hacer clic en confirmar (con `true`). |
| `CancelText` | `string?` | `"Cancelar"` | Etiqueta del botón de cancelar. Si es nula o vacía el botón se oculta (coherente con WinForms, WPF y MAUI). |
| `OnCancel` | `EventCallback<bool>` | — | Callback invocado al hacer clic en cancelar (con `false`). |
| `Closable` | `bool` | `true` | Si la notificación muestra el botón de cierre manual. |
| `Timeout` | `int` | `5000` | Tiempo de auto-cierre en milisegundos. Un valor `<= 0` mantiene la notificación abierta. El temporizador se pausa mientras el puntero está sobre el toast. |

## Métodos públicos (Blazor)

| Método | Descripción |
|---|---|
| `OpenAsync()` | Abre la notificación y reinicia el temporizador de auto-cierre. |
| `CloseDialogAsync()` | Cierra la notificación. |
| `Dispose()` | Libera recursos y detiene el temporizador. |

## Eventos y callbacks (MAUI / WPF / WinForms)

| Miembro | Tecnologías | Descripción |
|---|---|---|
| `IsOpenChanged` | Evento `EventHandler` en MAUI, WPF y WinForms. | Lanzado cuando el estado abierto cambia. |
| `OnConfirm` | Evento `EventHandler<bool>` en MAUI y WPF; propiedad `EventHandler<bool>?` asignable en WinForms. | Invocado con `true` al hacer clic en el botón de confirmar. |
| `OnCancel` | Evento `EventHandler<bool>` en MAUI y WPF; propiedad `EventHandler<bool>?` asignable en WinForms. | Invocado con `false` al hacer clic en el botón de cancelar. |

En `NotificationMessage`, `OnConfirm` y `OnCancel` son siempre propiedades `EventHandler<bool>?` en WinForms, WPF y MAUI (`EventCallback<bool>` en Blazor).

## Propiedades (MAUI / WPF / WinForms)

| Propiedad | Tipo | Predeterminado | Descripción |
|---|---|---|---|
| `IsOpen` | `bool` | `false` | Si la notificación es visible. |
| `Title` | `string?` | `null` | Título de la notificación. |
| `Message` | `string?` | `null` | Mensaje de la notificación. |
| `Severity` | `InfoBarSeverity` | `Informational` | Severidad (`Informational`, `Success`, `Warning`, `Error`); controla el acento y el icono (WinForms / WPF / MAUI / `NotificationMessage`). En WPF es una `DependencyProperty`. |
| `ConfirmText` | `string?` | `"Aceptar"` | Etiqueta del botón de confirmar. Si es nula o vacía el botón se oculta. En `NotificationMessage` el valor predeterminado es `null` (botón oculto). |
| `CancelText` | `string?` | `"Cancelar"` | Etiqueta del botón de cancelar. Si es nula o vacía el botón se oculta. En `NotificationMessage` el valor predeterminado es `null` (botón oculto). |
| `Closable` | `bool` | `true` | Si la notificación muestra el botón de cierre manual. No afecta al auto-cierre por `Timeout`. |
| `Timeout` | `int` | `5000` | Tiempo de auto-cierre en milisegundos. Un valor `<= 0` mantiene la notificación abierta. El temporizador se pausa mientras el puntero está sobre el toast (Blazor, WPF, WinForms y MAUI). |

## Toasts flotantes (`NotificationService`)

Todas las tecnologías ofrecen un servicio que muestra toasts apilados en una esquina, con ancho común, separación de 12 px y reordenación al cerrarse. El host se coloca arriba a la derecha por defecto (`NotificationPosition.TopRight`), con `ToastWidth` por defecto de 380 px (mínimo 240 px) y `Position` configurable entre `TopLeft`, `TopRight`, `BottomLeft` y `BottomRight`.

- **Blazor:** `NotificationService` (registrado en DI, normalmente `Scoped`) expone `Messages`, `HasNotifications`, `Position`, `ToastWidth`, evento `Changed`, `Notify(NotificationMessage)` y `CloseAll()`. El componente `<NotificationHost />` se coloca una vez en el layout y renderiza la pila de toasts aplicando `ToastWidth` como `--bsl-notification-max-width`.
- **WPF:** `new NotificationService(window)` usa un `Adorner` sobre la ventana propietaria. Escucha `Loaded`, `SizeChanged` y `Closed` y se libera con `Dispose()`.
- **WinForms:** `new NotificationService(form)` usa un formulario de toast superpuesto al propietario. Se libera con `Dispose()`.
- **MAUI:** `new NotificationService(page)` envuelve el `Content` de la `ContentPage` en un `Grid` con el host superpuesto. Al liberarse restaura el contenido original.

```csharp
var service = new NotificationService(form); // WPF: new NotificationService(window); MAUI: new NotificationService(page); Blazor: inyectar NotificationService

service.Notify(new NotificationMessage
{
    Title = "Operación completada",
    Message = "Los cambios se han guardado correctamente.",
    Severity = InfoBarSeverity.Success,
    Timeout = 5000,
});

service.Notify(new NotificationMessage
{
    Title = "Cambios sin guardar",
    Message = "¿Quieres guardar los cambios antes de salir?",
    Severity = InfoBarSeverity.Warning,
    Timeout = 0,
    ConfirmText = "Guardar",
    CancelText = "Descartar",
    OnConfirm = (_, value) => Guardar(value),
    OnCancel = (_, _) => Descartar(),
});

service.CloseAll();
```

En Blazor, `NotificationMessage.OnConfirm` y `OnCancel` son `EventCallback<bool>` y el mensaje incluye un identificador interno para la clave de render (`@key`). El `Notification` individual sigue disponible como control incrustado; cuando `IsOpen` es `false` no ocupa espacio (igual que `Visible = false` en WinForms) y en WinForms y WPF auto-ajusta su altura al contenido. Los valores predeterminados de `ConfirmText`/`CancelText` son `"Aceptar"`/`"Cancelar"` en los controles individuales de todas las tecnologías, mientras que `NotificationMessage` deja ambos en `null` para que los toasts del servicio no muestren acciones salvo que se indiquen explícitamente.

## Accesibilidad

- Toasts con `role="status"` (`aria-live="polite"`) salvo severidad `Error`, que usa `role="alert"` (`aria-live="assertive"`).
- Botón de cierre con `aria-label="Cerrar"` (`.bsl-notification__close`).
- Icono de severidad decorativo (`aria-hidden="true"` en el marcado) y descripción semántica en MAUI.
- El botón de confirmar usa el tono `accent.container` / `accent.onContainer` (contraste ≥ 3:1).
- El botón de cancelar usa borde `border.control` y texto `onSurface.primary`.
- Alto contraste: se preservan los colores semánticos definidos en `themes/semantic.highcontrast.json` y la regla `forced-colors` para el icono.

## Ejemplo (Blazor)

```razor
<Notification @bind-IsOpen="@isOpen"
              Severity="InfoBarSeverity.Success"
              Title="Cambios guardados"
              Message="La configuración se ha guardado correctamente."
              ConfirmText="Aceptar"
              OnConfirm="OnConfirm" />
```

## CSS y tokens

Clases: `.bsl-notification-wrapper`, `.bsl-notification-wrapper--open`, `.bsl-notification-host` (y modificadores `--top-left`, `--top-right`, `--bottom-left`, `--bottom-right`), `.bsl-notification__body` (y modificadores `--informational`, `--success`, `--warning`, `--error`), `.bsl-notification__header`, `.bsl-notification__icon`, `.bsl-notification__heading`, `.bsl-notification__title`, `.bsl-notification__content`, `.bsl-notification__close`, `.bsl-notification__actions`, `.bsl-notification__button`, `.bsl-notification__button--cancel`, `.bsl-notification__button--action`.

Tokens en `themes/components.json`: `notification.*`, incluidos `maxWidth` (`380px`), `iconSize` y los pares de severidad `{info,success,warning,error}Container`, `{info,success,warning,error}OnContainer` y `{info,success,warning,error}Accent`. Variables CSS: `--bsl-notification-*` (por ejemplo `--bsl-notification-info-accent`, `--bsl-notification-success-container`). WPF expone `BasaltoBrushNotification{Info,Success,Warning,Error}{Container,OnContainer,Accent}` y MAUI los recursos `BasaltoNotification*` generados por `ThemeCompiler`.
