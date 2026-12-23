# Tabs

Barra de pestañas con indicador activo y contenido por pestaña, disponible en las siete tecnologías sobre `Basalto.Core`.

- **Estado:** preview (Core + Blazor + WPF + WinForms + .NET MAUI); Razor SSR renderiza el marcado estático.
- **Tokens:** bloque `tabs.*` en `themes/components.json` (`surface`, `border`, `borderActive`, `radius`, `text`, `mutedText`, `disabledText`, `activeText`, `indicator`, `indicatorHeight`, `focusRing`, `focusRingWidth`, `tabHeight`, `tabPaddingInline`, `tabGap`).

## API

| Miembro | Tipo | Predeterminado | Descripción |
|---------|------|----------------|-------------|
| `Items` | `IReadOnlyList<(string Key, string Label)>` | vacía | Pestañas a mostrar (clave + etiqueta). |
| `Value` | `string?` | `null` | Clave de la pestaña activa (enlace bidireccional). |
| `Content` | `RenderFragment<string>?` | `null` | Contenido renderizado para la pestaña activa (recibe su clave). |
| `Vertical` | `bool` | `false` | Apila las pestañas en vertical cuando es `true`. |
| `Disabled` | `bool` | `false` | Desactiva todas las pestañas. |

En los hosts nativos (WPF, WinForms, MAUI) el equivalente es `Items` (etiquetas), `SelectedValue`/`SelectedItem`, `SelectedIndex`, el evento `SelectionChanged` y la propiedad `Content`/`ActiveContent` para la vista activa.

## Apariencia (Obsidiana + Cobalto)

- Barra sobre `surface.raised` con borde `border.hairline` y radio `md` (10).
- Pestañas activas con indicador inferior de 3 px en `selection.indicator` y texto `activeText`.
- Foco con halo (`focus.halo`) y anillo `focus.ring`.
- Estados deshabilitado en borde `border.hairline` y texto `disabledText`.
- Orientación vertical disponible mediante rotación del layout.
- Respetan `prefers-reduced-motion` y `forced-colors: active`.

## Ejemplo (Blazor)

```razor
<Basalto.Blazor.Components.Tabs
    Items="_tabs"
    Value="@_active"
    ValueChanged="@HandleTabChanged">
    <Content>
        @switch (context)
        {
            case "perfil": <p>Contenido de Perfil.</p>; break;
            case "configuracion": <p>Contenido de Configuración.</p>; break;
        }
    </Content>
</Basalto.Blazor.Components.Tabs>
```

## Accesibilidad

- `role="tablist"` / `role="tab"` con `aria-selected` y `tabindex`.
- Navegación por clic y foco visible con halo.
- Respetan `prefers-reduced-motion` y `forced-colors: active`.

## Hosts

| Tecnología | Implementación |
|------------|----------------|
| Blazor Server / WASM / Hybrid | `Basalto.Blazor.Components.Tabs` + CSS `basalto.css` |
| Razor SSR | Marcado estático con clases `bsl-tabs*` |
| WPF | `Basalto.Wpf.Controls.Tabs` + plantilla en `Themes/Controls.xaml` |
| Windows Forms | `Basalto.WinForms.Controls.Tabs` (owner-draw GDI+) |
| .NET MAUI | `Basalto.Maui.Controls.Tabs` (botones apilados + `ThemeColors`) |
