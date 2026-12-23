# ADR 0006 — Sistema visual «Obsidiana + Cobalto» para las siete tecnologías

- **Estado:** Propuesto
- **Fecha:** 2026-12-23
- **Decisores:** Mantenedores de Basalto

## Contexto

La primera versión de los tokens de Basalto resolvía la consistencia entre tecnologías, pero la interfaz conservaba un aspecto genérico: superficies planas sin jerarquía clara entre contenedores y controles, un único borde de baja prominencia reutilizado para todo, radios pequeños, tipografía uniforme y un estado de selección de `DataGrid` que dependía de un relleno sólido de acento.

El resultado dificultaba distinguir a simple vista qué elementos son decorativos, cuáles son contenedores y cuáles son interactivos; además, la selección de filas competía visualmente con el acento de acción y la edición/validación de celdas no tenía una jerarquía propia. La suite debe verse moderna y coherente en las siete tecnologías sin duplicar valores ni comprometer el contraste, el alto contraste, el movimiento reducido ni la accesibilidad.

## Decisión

1. **Dirección visual «Obsidiana + Cobalto»**, con enfoque *dark-first* y tres variantes generadas (claro, oscuro y alto contraste). Las superficies se estratifican en `surface.base`, `surface.raised`, `surface.sunken` y `surface.overlay`; el acento cobalto se reserva para acciones, foco y selección.
2. **Jerarquía de bordes explícita:**
   - `border.hairline`: separadores decorativos y contornos de contenedores (tarjetas, tablas, gráficos, paginación).
   - `border.subtle`: se conserva como borde heredado con contraste ≥ 3:1 para compatibilidad.
   - `border.control`: contorno de controles interactivos (campos, botones secundarios/outline, casillas, radios), con contraste ≥ 3:1.
   - `border.strong`: énfasis puntual.
3. **Tokens semánticos nuevos:** `surface.overlay`, `border.hairline`, `border.control`, `accent.container`, `accent.onContainer`, `focus.halo`, `selection.container`, `selection.onContainer`, `selection.indicator`, `gridCellEditing*` y `gridCellError*`.
4. **Escalas renovadas:** radios `sm` 6 / `md` 10 / `lg` 14 / `xl` 16 / `full` 999; tipografía `display` 32 / `title` 24 / `subtitle` 18 / `body` 14 / `label` 12 / `caption` 11; movimiento `fast` 120 / `normal` 180 / `slow` 260 / `emphasized` 360 ms; elevación re-entonada sobre azul profundo (`rgba(8, 15, 30, …)`) y rampas neutra y de acento actualizadas.
5. **DataGrid renovado:** altura de fila 42, altura de cabecera 44, radio `lg`, borde `border.hairline`, cabecera sobre `surface.sunken` con texto secundario, y selección de fila como tinte `selection.container` con texto `selection.onContainer` e indicador lateral de 3 px con `selection.indicator` (en lugar de relleno sólido de acento). Edición y error de celda usan sus propios pares de tokens auditados.
6. **Aplicación en todas las tecnologías:** los tokens se definen únicamente en `themes/*.json`, se compilan con `tools/Basalto.ThemeCompiler` a C#/CSS/XAML y se consumen en Blazor Server, Blazor WebAssembly, Blazor Hybrid, Razor SSR, WPF, Windows Forms y .NET MAUI. Los componentes, plantillas y galerías deben usar los tokens nuevos (bordes, radios, selección, foco y estados) sin editar archivos generados a mano.
7. **Compromisos de accesibilidad:** la auditoría de contraste se amplía a 55 pares (incluye texto sobre `accent.container`, selección y bordes de control); el tema de alto contraste conserva colores literales de sistema y define los tokens nuevos; los estilos web mantienen `forced-colors: active` y `prefers-reduced-motion: reduce` para las transiciones añadidas.

## Consecuencias

- Las siete tecnologías comparten una estética reconocible y una jerarquía visual consistente sin valores duplicados.
- `border.subtle` permanece por compatibilidad, pero el código nuevo debe preferir `border.hairline` para contenedores y `border.control` para controles interactivos.
- La selección del DataGrid deja de confundirse con el acento de acción principal y gana legibilidad en los estados normal, hover, edición y error.
- La auditoría bloqueante de contraste y `--verify` del compilador de temas siguen siendo la garantía de que el rediseño no degrade la accesibilidad ni desincronice los destinos.
- Las pruebas de assets de WPF, MAUI y tokens deben actualizarse cuando cambien las escalas o los pares auditados.

## Alternativas consideradas

- **Aplicar estilos por host sin tocar tokens:** habría duplicado valores en Blazor, WPF, WinForms y MAUI y roto la fuente única de verdad de ADR 0003.
- **Reutilizar `border.subtle` para todo:** mantenía el problema de jerarquía y contraste entre contenedores y controles.
- **Selección sólida con el acento primario:** competía con el botón principal y reducía el contraste del texto de fila en tema oscuro.
- **Añadir un CSS o tema paralelo solo para las galerías:** no habría modernizado los controles consumidos por las aplicaciones.
