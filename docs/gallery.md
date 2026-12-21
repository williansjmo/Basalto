# Galerías

Las galerías de ejemplo comparten el catálogo de los 17 controles (`samples/Basalto.Gallery.Shared`) y sirven de base para las páginas interactivas y las pruebas de accesibilidad.

| Proyecto | Tecnología | Qué demuestra |
|---|---|---|
| [`samples/Basalto.Gallery.Blazor`](../samples/Basalto.Gallery.Blazor) | Blazor Web App (Interactive Server) | `ThemeProvider`, selector de tema, navegación por control y CSS generado de `Basalto.Blazor`. |
| [`samples/Basalto.Gallery.Razor`](../samples/Basalto.Gallery.Razor) | Razor Pages | Tema estático por query string (`?theme=`), CSS de `Basalto.Razor` y navegación por control sin JavaScript. |
| [`samples/Basalto.Gallery.Wpf`](../samples/Basalto.Gallery.Wpf) | WPF | Demos interactivos de los 17 controles, selector de tema (Claro/Oscuro/Alto contraste) y diccionarios generados de `Basalto.Wpf`. |
| [`samples/Basalto.Gallery.WinForms`](../samples/Basalto.Gallery.WinForms) | Windows Forms | Demos interactivos de los 17 controles, selector de tema (Claro/Oscuro/Alto contraste) y paletas de `Basalto.WinForms`. |
| [`samples/Basalto.Gallery.Maui`](../samples/Basalto.Gallery.Maui) | .NET MAUI | Demos de los 17 controles construidos en C#, selector de tema (Claro/Oscuro/Alto contraste) con `BasaltoTheme` y controles de `Basalto.Maui`. |

## Ejecutar

```bash
# Blazor
dotnet run --project samples/Basalto.Gallery.Blazor

# Razor Pages
dotnet run --project samples/Basalto.Gallery.Razor

# WPF (Windows)
dotnet run --project samples/Basalto.Gallery.Wpf

# Windows Forms (Windows)
dotnet run --project samples/Basalto.Gallery.WinForms

# .NET MAUI (Windows; requiere la carga de trabajo maui)
dotnet build samples/Basalto.Gallery.Maui -t:Run -f net10.0-windows10.0.19041.0
```

## Estado

Tras los Slices 1-6 de M1, las fichas de **Button, IconButton, ToggleButton, TextBox, CheckBox, RadioButton, ToggleSwitch, ComboBox, DataGrid, Chart, DonutChart, Sparkline, Card, Badge, ProgressBar, ProgressRing e InfoBar** tienen demo interactiva en Blazor y página estática equivalente en Razor Pages. Tras M2, la galería WPF tiene demos interactivos para los 17 controles con selector de tema. Tras M3, la galería WinForms tiene demos interactivos para los 17 controles con selector de tema. Tras M4, la galería .NET MAUI incluye los 17 controles, selector de tema y catálogo compartido; las limitaciones de la ola MAUI se documentan en `docs/maui.md`. Cada control entregado documenta su API en `docs/controls/`.
