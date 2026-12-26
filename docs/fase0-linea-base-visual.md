# Fase 0 — Línea base de capturas visuales y contrato de paridad

Este documento define el plan de Fase 0 de la migración a la especificación visual compartida (`Basalto.Rendering` + `themes/visual/`).

## Objetivo

Tener una **línea base repetible** de capturas visuales (screenshots) de cada control en cada tema, tamaño y estado, con un umbral de tolerancia que permita solo el aliasado de fuentes, y un **contract test** que valide que la especificación visual (`themes/visual/`) y el CSS web generado (`CssGenerator.cs`) describen la misma geometría y colores por componente.

## Matriz de línea base

| Dimensión | Valores |
|-----------|---------|
| Controles | 17: button, textbox, combobox, checkbox, radiobutton, toggleswitch, card, badge, progressbar, progressring, infobar, grid, pagination, datepicker, tabs, treeview, notification (más slider, rating, timepicker, colorpicker, fileinput, dialog como secundarios) |
| Temas | 3: light, dark, high-contrast |
| Tamaños | 3: sm, md, lg (cuando el control lo define) |
| Estados | default, hover, pressed, focusVisible, disabled, readOnly, error, checked, indeterminate, selected, loading (solo los aplicables a cada control) |

Total: 17 × 3 × 3 × ~5 estados ≈ **765 capturas por host** (WPF, WinForms, MAUI-windows).

## Harness de capturas por host

| Host | Estado | Herramienta | Salida | Notas |
|------|--------|-------------|--------|-------|
| WPF | Disponible | `C:\opencode-tmp\wpfshot\wpfshot.csproj` (27 slugs) | `%TEMP%\wpfshots\<slug>.png` | Offscreen confiable. `--interact` ejecuta aserciones. |
| WinForms | Parcial | `C:\opencode-tmp\wfshot\wfshot.csproj` | `%TEMP%\wfshots\<slug>.png` | `DrawToBitmap` poco fiable para transparente/owner-draw; usar como pista, no como gate de CI. |
| MAUI Windows | No disponible | Ninguno (sin emulador/dispositivo) | N/A | Solo inspección de código; se habilitará cuando haya dispositivo/emulador. |
| MAUI Android/iOS | No disponible | Ninguno | N/A | Bloqueado sin dispositivos. |

## Tolerancia de comparación visual

- **Permitido:** diferencias por rasterizado de fuentes (antialiasing), subpixel rendering, y variaciones de 1 px en bordes por redondeo de DPI.
- **No permitido:** cambios de color, geometría (radio, grosor de borde, padding), posición de partes, visibilidad de elementos, estados (foco/presionado/deshabilitado) incorrectos.
- Implementación: comparador píxel a píxel con tolerancia configurable por par de colores; falla si un píxel difiere más del umbral salvo que esté en el contorno de un glifo de texto.

## Contract tests de paridad specs ↔ CSS

Se agregan pruebas en `tests/Basalto.Rendering.Tests/` que:
1. Cargan cada spec de `themes/visual/components/*.json` a través de `VisualSpecs.All`.
2. Resuelven el estilo por defecto en los 3 temas.
3. Validan que los tokens de color referenciados existen en `themes/components.json` y `themes/semantic.*.json` (ya validado por `ThemeSource.Load`).
4. Validan que las métricas (height, padding, radius, focus ring width) coincidan con los valores numéricos de `components.json` cuando ambos los definen.

## Gate de CI

- `ThemeCompiler --verify` ya verifica que los 16 archivos generados coincidan con los JSON fuente.
- El gate de capturas píxel a píxel se añadirá cuando el harness de WinForms sea confiable y haya dispositivos MAUI; hasta entonces se documenta como "pendiente de dispositivo".

## Riesgos y excepciones documentados

- Rasterizado de fuentes diferente por plataforma → tolerancia en contornos de glifos.
- Popups y animaciones del sistema (nativos) → no se igualan píxel a píxel; se documentan como excepciones por host.
- WinForms `DrawToBitmap` no captura contenido transparente ni owner-draw correctamente → se usa como pista, no como gate.
