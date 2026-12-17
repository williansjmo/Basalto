# ADR 0003 — Compilador de temas: una fuente, múltiples destinos y auditoría de contraste bloqueante

- **Estado:** Aceptado
- **Fecha:** 2026-12-17
- **Decisores:** Mantenedores de Basalto

## Contexto

Siete tecnologías consumen temas con mecanismos distintos: C# en el núcleo y en código de gráficos, recursos XAML en WPF/MAUI, paletas C# en WinForms y variables CSS en Blazor/Razor. Mantener los valores duplicados a mano garantiza divergencias (un color que cambia en web pero no en WPF), errores de contraste difíciles de detectar y tokens sin tipos ni validación.

## Decisión

1. Los temas se definen en **`themes/*.json`** con tres niveles:
   - `primitives.json`: rampas de color y escalas (espaciado, radios, tipografía, movimiento, elevación, estados, foco).
   - `semantic.{light,dark,highcontrast}.json`: colores semánticos por variante.
   - `components.json`: tokens por componente que referencian primitivas o semánticos mediante `{ruta.del.token}`.
   - `audit.json`: pares foreground/background con su umbral WCAG (`text` 4.5:1, `largeText`/`nonText` 3:1).
2. **`tools/Basalto.ThemeCompiler`** (`net10.0`, ejecutable del repositorio) compila los JSON a:
   - **C#:** `src/Basalto.Core/Theming/Generated/BasaltoThemes.g.cs` y `DesignTokens.g.cs`.
   - **CSS + manifiesto JSON:** `src/Basalto.Blazor/wwwroot/basalto.css` y `basalto.manifest.json`, con copia idéntica en `src/Basalto.Razor/wwwroot/`.
   - **XAML (WPF):** `src/Basalto.Wpf/Themes/Generated/{Light,Dark,HighContrast}.xaml`.
   - Los destinos para MAUI y WinForms se añadirán cuando existan sus proyectos.
3. El compilador **valida y resuelve** todas las referencias (detecta ciclos y tokens desconocidos) y ejecuta la auditoría de contraste de `audit.json` contra los tres temas; si un par incumple, **aborta la generación** con código de salida distinto de cero.
4. Las salidas generadas **se versionan** en el repositorio para que los paquetes compilen sin ejecutar la herramienta. El CI ejecuta `dotnet run --project tools/Basalto.ThemeCompiler -- --verify` y falla si algún archivo generado no coincide exactamente con lo que producirían los JSON.
5. Los archivos generados no se editan a mano. Cualquier cambio de tema o token se hace en `themes/*.json`, se regenera y se commitea junto con la salida.
6. Convenciones de salida web:
   - Variables `--bsl-*` derivadas de la ruta del token (`color.onSurface.primary` → `--bsl-color-on-surface-primary`).
   - CSS organizado en `@layer basalto.reset, basalto.tokens, basalto.components`; clases con prefijo `bsl-`; sin `!important`.
   - Tema por atributo `data-bsl-theme="light|dark|high-contrast"` en `<html>` o en cualquier subárbol. Ausencia del atributo o `"system"` sigue `prefers-color-scheme`; `prefers-contrast: more` aplica el tema de alto contraste; `prefers-reduced-motion: reduce` pone a cero las duraciones; `forced-colors: active` ajusta el foco a colores del sistema.
   - Tamaños tipográficos y espaciados en `rem` (referencia 16px) para respetar zoom y tamaño de fuente del usuario; radios y foco en px; duraciones en ms.
7. El código compartido de color/contraste (`BasaltoColor`, `Contrast`) se enlaza por código fuente en el proyecto del compilador para que la herramienta no dependa de los archivos generados de `Basalto.Core` y ambas implementaciones coincidan exactamente.

## Consecuencias

- Un solo cambio en `themes/*.json` actualiza C#, CSS y XAML de forma coherente.
- Las regresiones de contraste rompen la compilación en lugar de llegar a producción.
- El repositorio contiene archivos generados; las revisiones deben revisar el JSON fuente y el diff generado.
- Los tokens de componente referenciados en CSS usan `var(--bsl-...)`, por lo que las sobrescrituras de variables en la app se propagan.

## Alternativas consideradas

- **Parsear JSON en runtime:** añade coste y dependencias, y no detecta errores en compilación.
- **Generar solo en build (no versionar):** complica el empaquetado y el consumo desde IDE; `--verify` en CI da la misma garantía con mejor experiencia.
- **SCSS/LESS o generador npm:** introduce una cadena de herramientas adicional innecesaria para un proyecto .NET.
