# Matriz de paridad de controles

> **Estado actual:** M1-M4 entregados en preview: 17 controles en web (Blazor/Razor), WPF, WinForms y .NET MAUI. La matriz se mantiene sincronizada con el manifiesto de controles y las pruebas, y será verificada en CI por `Basalto.ParityTool` cuando esté disponible. Las limitaciones de MAUI (accesibilidad de canvas, teclado/virtualización/TSV en DataGrid) se detallan en `docs/maui.md`.

Estados utilizados: `Estable`, `Preview`, `Estático` (solo Razor SSR, sin interactividad), `No disponible en vX`.

| # | Control | Blazor Server / WASM / Hybrid | Razor SSR | WPF | WinForms | .NET MAUI |
|---|---|---|---|---|---|---|
| 1 | Button | **Preview** (M1 Slice 1) | **Preview** (M1 Slice 1) | **Preview** (M2, WPF) | **Preview** (M3, WinForms) | **Preview** (M4, MAUI) |
| 2 | IconButton | **Preview** (M1 Slice 1) | **Preview** (M1 Slice 1) | **Preview** (M2, WPF) | **Preview** (M3, WinForms) | **Preview** (M4, MAUI) |
| 3 | ToggleButton | **Preview** (M1 Slice 1) | **Preview** (M1 Slice 1) | **Preview** (M2, WPF) | **Preview** (M3, WinForms) | **Preview** (M4, MAUI) |
| 4 | TextBox | **Preview** (M1 Slice 2) | **Preview** (M1 Slice 2, estático) | **Preview** (M2, WPF) | **Preview** (M3, WinForms) | **Preview** (M4, MAUI) |
| 5 | CheckBox | **Preview** (M1 Slice 2) | **Preview** (M1 Slice 2, estático) | **Preview** (M2, WPF) | **Preview** (M3, WinForms) | **Preview** (M4, MAUI) |
| 6 | RadioButton | **Preview** (M1 Slice 2) | **Preview** (M1 Slice 2, estático) | **Preview** (M2, WPF) | **Preview** (M3, WinForms) | **Preview** (M4, MAUI) |
| 7 | ToggleSwitch | **Preview** (M1 Slice 2) | **Preview** (M1 Slice 2, estático) | **Preview** (M2, WPF) | **Preview** (M3, WinForms) | **Preview** (M4, MAUI) |
| 8 | ComboBox | **Preview** (M1 Slice 4; `<select>` nativo) | **Preview** (M1 Slice 4, estático con `<select>` nativo) | **Preview** (M2, WPF) | **Preview** (M3, WinForms) | **Preview** (M4, MAUI) |
| 9 | Card | **Preview** (M1 Slice 3) | **Preview** (M1 Slice 3, estático) | **Preview** (M2, WPF) | **Preview** (M3, WinForms) | **Preview** (M4, MAUI) |
| 10 | Badge | **Preview** (M1 Slice 3) | **Preview** (M1 Slice 3, estático) | **Preview** (M2, WPF) | **Preview** (M3, WinForms) | **Preview** (M4, MAUI) |
| 11 | ProgressBar | **Preview** (M1 Slice 3) | **Preview** (M1 Slice 3, estático) | **Preview** (M2, WPF) | **Preview** (M3, WinForms) | **Preview** (M4, MAUI) |
| 12 | ProgressRing | **Preview** (M1 Slice 3) | **Preview** (M1 Slice 3, estático) | **Preview** (M2, WPF) | **Preview** (M3, WinForms) | **Preview** (M4, MAUI) |
| 13 | InfoBar | **Preview** (M1 Slice 3) | **Preview** (M1 Slice 3, estático) | **Preview** (M2, WPF) | **Preview** (M3, WinForms) | **Preview** (M4, MAUI) |
| 14 | DataGrid (binding, paginación, ordenación) | **Preview** (M1 Slice 5; virtualización en hosts interactivos) | **Preview** (M1 Slice 5, estático con enlaces GET y `GridQueryString`) | **Preview** (M2, WPF) | **Preview** (M3, WinForms) | **Preview** (M4, MAUI; ver limitaciones en `docs/maui.md`) |
| 15 | Chart (líneas, áreas, columnas, barras) | **Preview** (M1 Slice 6) | **Preview** (M1 Slice 6, SVG estático) | **Preview** (M2, WPF) | **Preview** (M3, WinForms) | **Preview** (M4, MAUI) |
| 16 | DonutChart (anillo con leyenda) | **Preview** (M1 Slice 6) | **Preview** (M1 Slice 6, SVG estático) | **Preview** (M2, WPF) | **Preview** (M3, WinForms) | **Preview** (M4, MAUI) |
| 17 | Sparkline (mini gráfico) | **Preview** (M1 Slice 6) | **Preview** (M1 Slice 6, SVG estático) | **Preview** (M2, WPF) | **Preview** (M3, WinForms) | **Preview** (M4, MAUI) |
| - | BasaltoPagination (pública, incluida con DataGrid) | **Preview** (M1 Slice 5) | **Preview** (M1 Slice 5, enlaces GET) | **Preview** (M2, WPF) | **Preview** (M3, WinForms) | Incluida en el pie de DataGrid (M4, MAUI) |

## Definición de "soportado"

Un control solo pasa a `Estable`, `Preview` o `Estático` en una tecnología cuando su página de documentación, su página de galería y sus pruebas (núcleo, componente/plataforma y accesibilidad) existen y pasan en CI. Ver `docs/PROPUESTA-TECNICA.md` §11 y §13.4.
