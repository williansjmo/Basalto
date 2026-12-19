# Galerías (esqueleto M0)

Las galerías de ejemplo comparten el catálogo de los 17 controles planificados (`samples/Basalto.Gallery.Shared`) y sirven de base para las páginas interactivas y las pruebas de accesibilidad de la ola web M1.

| Proyecto | Tecnología | Qué demuestra en M0 |
|---|---|---|
| [`samples/Basalto.Gallery.Blazor`](../samples/Basalto.Gallery.Blazor) | Blazor Web App (Interactive Server) | `ThemeProvider`, selector de tema, navegación por control y CSS generado de `Basalto.Blazor`. |
| [`samples/Basalto.Gallery.Razor`](../samples/Basalto.Gallery.Razor) | Razor Pages | Tema estático por query string (`?theme=`), CSS de `Basalto.Razor` y navegación por control sin JavaScript. |
| [`samples/Basalto.Gallery.Wpf`](../samples/Basalto.Gallery.Wpf) | WPF | Catálogo compartido y cambio entre diccionarios generados `Light`, `Dark` y `HighContrast` de `Basalto.Wpf`. |

## Ejecutar

```bash
# Blazor
dotnet run --project samples/Basalto.Gallery.Blazor

# Razor Pages
dotnet run --project samples/Basalto.Gallery.Razor

# WPF (Windows)
dotnet run --project samples/Basalto.Gallery.Wpf
```

## Estado

En M0 cada control muestra una ficha de esqueleto con su número, nombre, resumen y hito (`M1`). En M1 se sustituyen por páginas con ejemplos ejecutables, fragmentos de código compilados y pruebas de accesibilidad. Las páginas del catálogo Blazor están cubiertas por snapshots en `tests/Basalto.Blazor.Tests/Snapshots`.

Tras los Slices 1–6 de M1, las fichas de **Button, IconButton, ToggleButton, TextBox, CheckBox, RadioButton, ToggleSwitch, ComboBox, DataGrid, Chart, DonutChart, Sparkline, Card, Badge, ProgressBar, ProgressRing e InfoBar** tienen demo interactiva en Blazor y página estática equivalente en Razor Pages; el resto continúa como marcador hasta su slice. Cada control entregado documenta su API en `docs/controls/`.
