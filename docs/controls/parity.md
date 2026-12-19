# Matriz de paridad de controles

> **Estado actual:** M1 en curso (Slices 1–5 entregados: botones, formulario, presentación/retroalimentación, ComboBox nativo y DataGrid con BasaltoPagination en Blazor y Razor SSR). La matriz se mantiene sincronizada con el manifiesto de controles y las pruebas, y será verificada en CI por `Basalto.ParityTool` cuando esté disponible.

Estados utilizados: `Estable`, `Preview`, `Estático` (solo Razor SSR, sin interactividad), `No disponible en vX`.

| # | Control | Blazor Server / WASM / Hybrid | Razor SSR | WPF | WinForms | .NET MAUI |
|---|---|---|---|---|---|---|
| 1 | Button | **Preview** (M1 Slice 1) | **Preview** (M1 Slice 1) | Planificado 1.0 (M2) | Planificado 1.1 (M3) | Planificado 1.2 (M4) |
| 2 | IconButton | **Preview** (M1 Slice 1) | **Preview** (M1 Slice 1) | Planificado 1.0 (M2) | Planificado 1.1 (M3) | Planificado 1.2 (M4) |
| 3 | ToggleButton | **Preview** (M1 Slice 1) | **Preview** (M1 Slice 1) | Planificado 1.0 (M2) | Planificado 1.1 (M3) | Planificado 1.2 (M4) |
| 4 | TextBox | **Preview** (M1 Slice 2) | **Preview** (M1 Slice 2, estático) | Planificado 1.0 (M2) | Planificado 1.1 (M3) | Planificado 1.2 (M4) |
| 5 | CheckBox | **Preview** (M1 Slice 2) | **Preview** (M1 Slice 2, estático) | Planificado 1.0 (M2) | Planificado 1.1 (M3) | Planificado 1.2 (M4) |
| 6 | RadioButton | **Preview** (M1 Slice 2) | **Preview** (M1 Slice 2, estático) | Planificado 1.0 (M2) | Planificado 1.1 (M3) | Planificado 1.2 (M4) |
| 7 | ToggleSwitch | **Preview** (M1 Slice 2) | **Preview** (M1 Slice 2, estático) | Planificado 1.0 (M2) | Planificado 1.1 (M3) | Planificado 1.2 (M4) |
| 8 | ComboBox | **Preview** (M1 Slice 4; `<select>` nativo) | **Preview** (M1 Slice 4, estático con `<select>` nativo) | Planificado 1.0 (M2) | Planificado 1.1 (M3) | Planificado 1.2 (M4) |
| 9 | Card | **Preview** (M1 Slice 3) | **Preview** (M1 Slice 3, estático) | Planificado 1.0 (M2) | Planificado 1.1 (M3) | Planificado 1.2 (M4) |
| 10 | Badge | **Preview** (M1 Slice 3) | **Preview** (M1 Slice 3, estático) | Planificado 1.0 (M2) | Planificado 1.1 (M3) | Planificado 1.2 (M4) |
| 11 | ProgressBar | **Preview** (M1 Slice 3) | **Preview** (M1 Slice 3, estático) | Planificado 1.0 (M2) | Planificado 1.1 (M3) | Planificado 1.2 (M4) |
| 12 | ProgressRing | **Preview** (M1 Slice 3) | **Preview** (M1 Slice 3, estático) | Planificado 1.0 (M2) | Planificado 1.1 (M3) | Planificado 1.2 (M4) |
| 13 | InfoBar | **Preview** (M1 Slice 3) | **Preview** (M1 Slice 3, estático) | Planificado 1.0 (M2) | Planificado 1.1 (M3) | Planificado 1.2 (M4) |
| 14 | DataGrid (binding, paginación, ordenación) | **Preview** (M1 Slice 5; virtualización en hosts interactivos) | **Preview** (M1 Slice 5, estático con enlaces GET y `GridQueryString`) | Planificado 1.0 (M2) | Planificado 1.1 (M3) | Planificado 1.2 (M4) |
| 15 | Chart (líneas, áreas, columnas, barras) | **Preview** (M1 Slice 6) | **Preview** (M1 Slice 6, SVG estático) | Planificado 1.0 (M2) | Planificado 1.1 (M3) | Planificado 1.2 (M4) |
| 16 | DonutChart (anillo con leyenda) | **Preview** (M1 Slice 6) | **Preview** (M1 Slice 6, SVG estático) | Planificado 1.0 (M2) | Planificado 1.1 (M3) | Planificado 1.2 (M4) |
| 17 | Sparkline (mini gráfico) | **Preview** (M1 Slice 6) | **Preview** (M1 Slice 6, SVG estático) | Planificado 1.0 (M2) | Planificado 1.1 (M3) | Planificado 1.2 (M4) |
| — | BasaltoPagination (pública, incluida con DataGrid) | **Preview** (M1 Slice 5) | **Preview** (M1 Slice 5, enlaces GET) | Planificado 1.0 (M2) | Planificado 1.1 (M3) | Planificado 1.2 (M4) |

## Definición de "soportado"

Un control solo pasa a `Estable`, `Preview` o `Estático` en una tecnología cuando su página de documentación, su página de galería y sus pruebas (núcleo, componente/plataforma y accesibilidad) existen y pasan en CI. Ver `docs/PROPUESTA-TECNICA.md` §11 y §13.4.
