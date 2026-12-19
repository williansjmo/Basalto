# Card

Contenedor basado en `<div>` para agrupar contenido relacionado, con encabezado opcional, cuerpo y pie de acciones.

- **Estado:** Preview en Blazor (Server / WASM / Hybrid); estático en Razor SSR.
- **Galería Blazor:** `/controls/card`
- **Galería Razor:** `/controls/card`
- **Componente:** `Basalto.Blazor.Components.Card`

## Parámetros

| Parámetro | Tipo | Predeterminado | Descripción |
|---|---|---|---|
| `Title` | `string?` | — | Título opcional renderizado en `.bsl-card__header`. |
| `ChildContent` | `RenderFragment?` | — | Contenido principal dentro de `.bsl-card__body`. |
| `Footer` | `RenderFragment?` | — | Pie opcional separado por un borde superior. |
| `Elevated` | `bool` | `true` | Con `false` añade `bsl-card--flat` y elimina la elevación. |

Los atributos adicionales se renderizan sobre el `<div>` raíz; si incluye `class`, se fusiona con las clases de Basalto.

## Accesibilidad

- La raíz es un `<div>` sin rol implícito; use atributos adicionales (`aria-labelledby`, `role="region"`, `id`) cuando necesite identificar la tarjeta.
- El título visual (`.bsl-card__title`) es un `<span>`; incluya un encabezado real en el contenido o en `Title`/`aria-labelledby` según la jerarquía de la página.
- Alto contraste: `forced-colors` fuerza borde y texto del sistema y elimina la sombra.
- Sin animaciones ni transiciones propias.

## Ejemplo

```razor
<Card Title="Resumen del proyecto">
    <ChildContent>
        <p>Contenido agrupado con título, cuerpo y acciones relacionadas.</p>
        <Badge Tone="BadgeTone.Success">Activo</Badge>
    </ChildContent>
    <Footer>
        <Button Size="ButtonSize.Small">Abrir</Button>
    </Footer>
</Card>

<Card Title="Tarjeta plana" Elevated="false">
    <p>Sin elevación.</p>
</Card>
```

## CSS y tokens

Clases: `.bsl-card`, `.bsl-card--flat`, `.bsl-card__header`, `.bsl-card__title`, `.bsl-card__body`, `.bsl-card__footer`.

Tokens en `themes/components.json`: `card.radius`, `card.padding`, `card.surface`, `card.border`, `card.elevation`.
