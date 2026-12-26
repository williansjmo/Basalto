# ADR 0007 — Núcleo visual compartido (`Basalto.Rendering`) y especificación visual única

- **Estado:** Aceptado
- **Fecha:** 2026-12-26
- **Decisores:** Mantenedores de Basalto

## Contexto

Basalto comparte tokens y temas entre las siete tecnologías gracias a `themes/*.json` y `tools/Basalto.ThemeCompiler` (ADR 0003), y cada host nativo ya pinta controles con sus propios primitivos (XAML en WPF, GDI+ en WinForms, `GraphicsView` en MAUI). Sin embargo, la regla de pintura de cada control sigue escrita a mano por host: los bordes, radios, rellenos, capas de estado, foco, sombras e iconos se definen por separado en CSS (web), XAML (WPF) y C# propietario (WinForms/MAUI). Eso ha provocado que los controles nativos no coincidan exactamente con la referencia visual web (Blazor/Razor), que es el canon por compromiso de ADR 0002 y ADR 0006.

Además, `Basalto.Core` debe permanecer *headless* (ADR 0002): no conoce ninguna UI, solo estado, interacción, theming, datos, gráficos de charts y la escena de render actual (`RenderScene`, `IBasaltoCanvas`, nodos de rectángulo/línea/polilínea/círculo/texto, `SvgSceneRenderer`). Esa escena sirve para charts y SVG, pero no cubre la pintura de controles (bordes redondeados, capas de estado, foco, recortes, transiciones) que necesitan los adaptadores nativos.

## Decisión

1. **Crear `Basalto.Rendering`**, un nuevo proyecto `net10.0` que depende solo de `Basalto.Core` (sin dependencias de terceros, sin UI). Es el núcleo visual compartido de los hosts nativos (WPF, WinForms, MAUI). Su API pública es interna (`InternalsVisibleTo` hacia `Basalto.Wpf`, `Basalto.WinForms`, `Basalto.Maui` y sus pruebas), por lo que no es un paquete consumido directamente por aplicaciones; los hosts adaptan su display list a su plataforma.

2. **La especificación visual (`themes/visual/`) es la fuente de verdad del aspecto de cada control.** Define, por componente y tamaño: geometría/espaciado, radios, bordes, rellenos, capas de estado (hover/pressed/focus/disabled/readOnly/error/checked/indeterminate/selected/loading), tipografía, tokens de color semánticos, partes (label, field, icon, helper, error, counter), iconos vectoriales y trazos, y movimiento. Los valores son números, referencias `{ruta.del.token}` o literales, en la misma convención que `components.json`.

3. **La web sigue siendo la referencia visual canónica.** El CSS generado por `Basalto.ThemeCompiler` a partir de la misma especificación visual (y de `components.json`) sigue siendo el contrato que WPF, WinForms y MAUI deben igualar, salvo excepciones documentadas por plataforma (rasterizado de fuentes, popups nativos, animaciones del sistema).

4. **Los hosts nativos pintan una display list neutral de plataforma** (estado → estilo → rectángulos con radio, relleno, trazo, sombras, caminos vectoriales/iconos, texto con alineación y elipsís, recorte, opacidad, anillo de foco, transiciones) y delegan a primitivas nativas la edición de texto, IME, portapapeles, foco de ventana y accesibilidad (ADR 0002 se mantiene).

5. **Migración por fases:**
   - Fase 0: línea base de capturas, contrato y harness de pruebas visuales (WPF ya tiene harness; WinForms y MAUI con límites documentados).
   - Fase 1: esquema JSON de `themes/visual/`, specs piloto, carga/validación/generación en `ThemeCompiler`, `Basalto.Rendering` con resolutor de estado/estilo y primeros constructores visuales + pruebas.
   - Fase 2: `Basalto.Rendering` + adaptador WPF y controles piloto.
   - Fase 3: adaptadores WinForms y MAUI y controles restantes.
   - Fase 4: DataGrid, accesibilidad, DPI, gate visual en CI.

6. **Verificación:** capturas de línea base (17 controles × 3 temas × tamaños × estados), instantáneas de display list, pruebas de contrato que validan que la especificación y el CSS web coinciden, tolerancia que permite solo aliasado de fuentes, y CI que falla ante cambios visuales no igualados.

## Consecuencias

- Un solo cambio en `themes/visual/` y `themes/components.json` actualiza la especificación web y la display list de los hosts nativos de forma coherente.
- `Basalto.Core` sigue sin conocer UI; la lógica de pintura vive en `Basalto.Rendering` y los adaptadores solo traducen a su plataforma.
- Los archivos generados no se editan a mano; se regeneran con `Basalto.ThemeCompiler` y se verifican con `--verify`.
- Los hosts nativos pueden seguir usando sus primitivas de entrada/accesibilidad; solo la pintura se unifica.

## Alternativas consideradas

- **Arreglos manuales por host:** drift garantizado; se rompe la fuente única de verdad de ADR 0003.
- **Un renderer único (WebView/Skia) para todos:** problemas de accesibilidad, entrada, dependencias e integración (rechazado en la propuesta aprobada).
- **Mantener `Basalto.Core` con la escena de controles:** viola que el núcleo sea headless y mezcla pintura con theming/estado.

## Riesgos y excepciones

- El rasterizado de fuentes difiere entre plataformas; la tolerancia de pruebas permite solo diferencias de aliasado de fuentes.
- Los popups y animaciones del sistema son nativos y no se igualan píxel a píxel; se documentan como excepciones por plataforma.
- `Basalto.Rendering` empieza con API interna; se hará pública solo cuando los hosts la consuman de forma estable.
