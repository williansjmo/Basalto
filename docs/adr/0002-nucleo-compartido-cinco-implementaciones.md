# ADR 0002 — Núcleo compartido y cinco implementaciones de UI sobre .NET 10 LTS

- **Estado:** Aceptado
- **Fecha:** 2026-12-17
- **Decisores:** Mantenedores de Basalto

## Contexto

El objetivo de Basalto es ofrecer el mismo conjunto de controles, tokens y comportamiento en Blazor Server, Blazor WebAssembly, Blazor Hybrid, Razor Pages/MVC/SSR, WPF, Windows Forms y .NET MAUI. Cada tecnología tiene un modelo de render distinto (DOM remoto, DOM en WebView, DOM en navegador, HTML estático, XAML, GDI+ y handlers nativos). Duplicar la lógica de negocio o de theming en cada plataforma multiplicaría el coste y haría divergir el comportamiento.

## Decisión

1. Se crea **`Basalto.Core`** (`net10.0`, **cero dependencias de terceros**): theming y matemática de color, estados de interacción, validación, comandos, animación, datos (`GridDataEngine`, `PaginationState`, `SortDescriptor`, `GridQueryString`), layout/virtualización (`ColumnLayoutEngine`, `HeightIndex`, `VirtualWindow`), selección/teclado, matemática de gráficos, escena de render (`RenderScene`, `IBasaltoCanvas`), renderizador SVG e iconos.
2. Las **siete tecnologías** se cubren con **cinco implementaciones de UI** y paquetes separados:
   - `Basalto.Blazor` (RCL `net10.0`): componentes Razor + CSS generado + módulo ES mínimo. Sirve a **Blazor Server, WebAssembly y Hybrid**.
   - `Basalto.Blazor.Hybrid` (opcional): puente de host (tema nativo, área segura, botón atrás, movimiento reducido).
   - `Basalto.Razor` (`net10.0`, framework ASP.NET Core): Tag Helpers/HtmlHelper para **Razor Pages, MVC y SSR estático**, sin JavaScript obligatorio. Paquete separado para no filtrar dependencias de servidor a WebAssembly.
   - `Basalto.Wpf` (`net10.0-windows`): controles, plantillas `Generic.xaml`, peers y canvas.
   - `Basalto.WinForms` (`net10.0-windows`) y `Basalto.Maui` (`net10.0-android;ios;maccatalyst;windows10.0.19041.0`) en fases posteriores.
3. La línea base es **.NET 10 LTS**. No se multi-targetean versiones anteriores en v1.
4. La lógica de edición de texto, IME, portapapeles, foco de ventana y lector de pantalla **no** se reimplementa en el núcleo: se delega en las primitivas nativas de cada plataforma y se envuelve con el cromo y la semántica de Basalto.
5. Los paquetes se versionan de forma **bloqueada (lockstep)** y referencian `Basalto.Core` con rango `>= x.y.z, < 2.0.0` mientras dure la serie 1.x.
6. No se copian APIs ni implementaciones de toolkits comerciales o de terceros; el diseño se inspira en especificaciones abiertas (WAI-ARIA, WCAG y documentación de plataforma).

## Consecuencias

- Una corrección o regla de negocio se implementa una vez en el núcleo y llega a todas las plataformas.
- La web reutiliza un único CSS y una única implementación de componentes para tres hosts Blazor; Razor comparte los mismos assets.
- Los paquetes tienen TFMs y dependencias adecuados al host, sin arrastrar cargas innecesarias (Android/iOS no se descargan en una app WPF).
- La paridad de comportamiento debe demostrarse con pruebas por implementación y con la matriz `docs/controls/parity.md`.
- Los paquetes nativos requieren CI específica (Windows, dispositivos Android/iOS) y más esfuerzo de mantenimiento.

## Alternativas consideradas

- **Librería por tecnología sin núcleo común:** duplicación masiva y divergencia de tokens/comportamiento; inviable para un proyecto comunitario.
- **Un único paquete multi-TFM:** obliga a descargar TFMs que no se usan y complica la resolución de dependencias.
- **Incluir Razor en `Basalto.Blazor`:** contamina escenarios WebAssembly con el framework de servidor y mezcla modelos de render.
