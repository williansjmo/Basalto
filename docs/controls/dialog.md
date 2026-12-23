# Dialog

Diálogo modal con título, contenido y acciones de confirmar/cancelar, disponible en las siete tecnologías sobre `Basalto.Core`.

- **Estado:** preview (Core + Blazor + WPF + WinForms + .NET MAUI); Razor SSR renderiza el marcado estático.
- **Tokens:** bloque `dialog.*` en `themes/components.json` (`surface`, `border`, `radius`, `text`, `mutedText`, `disabledText`, `focusRing`, `focusRingWidth`, `overlay`, `overlayOpacity`, `title`, `action`, `actionText`, `cancelButton`, `cancelText`, `buttonSize`, `buttonRadius`, `padding`, `maxWidth`, `maxHeight`).

## API

| Miembro | Tipo | Predeterminado | Descripción |
|---------|------|----------------|-------------|
| `IsOpen` | `bool` | `false` | Indica si el diálogo está abierto, enlace bidireccional. |
| `Title` | `string?` | `null` | Título del diálogo. |
| `Content` | `View?` | `null` | Contenido del diálogo. |
| `ConfirmText` | `string` | `"Aceptar"` | Texto del botón de confirmar. |
| `CancelText` | `string` | `"Cancelar"` | Texto del botón de cancelar. |
| `Closable` | `bool` | `true` | Permite cerrar haciendo clic fuera o con Escape. |
| `DialogResult` | `bool?` | `null` | Resultado del diálogo (`true` = confirmado, `false` = cancelado). |

## Ejemplo (Blazor)

```razor
<Basalto.Blazor.Components.Dialog
    @bind-IsOpen="_isOpen"
    Title="Confirmar acción"
    ConfirmText="Aceptar"
    CancelText="Cancelar"
    OnConfirm="OnConfirm"
    OnCancel="OnCancel">
    ¿Está seguro de que desea realizar esta acción?
</Basalto.Blazor.Components.Dialog>
```

## Accesibilidad

- `role="dialog"` con `aria-modal="true"` y `aria-labelledby`.
- Foco atrapado dentro del diálogo mientras está abierto.
- Cierre con tecla Escape si `Closable` es true.
- Respetan `prefers-reduced-motion` y `forced-colors: active`.

## Hosts

| Tecnología | Implementación |
|------------|----------------|
| Blazor Server / WASM / Hybrid | `Basalto.Blazor.Components.Dialog` + CSS `basalto.css` |
| Razor SSR | Marcado estático con clases `bsl-dialog*` |
| WPF | `Basalto.Wpf.Controls.Dialog` (ventana modal) |
| Windows Forms | `Basalto.WinForms.Controls.Dialog` |
| .NET MAUI | `Basalto.Maui.Controls.Dialog` (controles nativos + `ThemeColors`) |
