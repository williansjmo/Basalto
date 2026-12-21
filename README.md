# Basalto

Suite de controles de interfaz **gratuita, abierta (0BSD) y mantenida por la comunidad** para .NET, con un núcleo compartido y una identidad visual coherente en:

**Blazor Server · Blazor WebAssembly · Blazor Hybrid · Razor Pages/MVC/SSR · WPF · Windows Forms · .NET MAUI**

> **Estado:** fundaciones (M0) en construcción. Versión de trabajo `0.1.0-preview.1`.
> La propuesta técnica completa está en [`docs/PROPUESTA-TECNICA.md`](docs/PROPUESTA-TECNICA.md).

## Principios

- **Gratis y sin condiciones:** licencia [0BSD](LICENSE). Sin claves, sin registro, sin ediciones de pago, sin telemetría. Uso comercial y en productos propietarios permitido sin atribución obligatoria.
- **Un solo conjunto de tokens y un solo motor de comportamiento** para las siete tecnologías: el mismo control, el mismo nombre, la misma semántica de teclado y accesibilidad.
- **Cero dependencias de terceros en runtime.** `Basalto.Core` no depende de nada; la web usa CSS generado y un módulo ES propio y mínimo.
- **Accesibilidad verificada en CI:** contraste WCAG auditado en la compilación de temas, foco visible, alto contraste y movimiento reducido.
- **Gobernanza abierta:** RFC, ADR, DCO 1.1, CODEOWNERS y gates automáticos. Ver [`GOVERNANCE.md`](GOVERNANCE.md) y [`CONTRIBUTING.md`](CONTRIBUTING.md).

## Arquitectura en una vista

```
themes/*.json  ──►  Basalto.ThemeCompiler  ──►  C# (Core) · XAML (WPF/MAUI) · CSS + JSON (Blazor/Razor)
                                                        │
                     ┌──────────────────────────────────┴─────────────────────────────┐
                     ▼                                                                ▼
            Basalto.Core (net10.0, sin dependencias)          Basalto.Blazor · Basalto.Razor · Basalto.Wpf · WinForms · Maui
            Theming · Datos · Virtualización · Gráficos · Escena · SVG     (implementaciones de UI)
```

| Proyecto | TFM | Estado en este repositorio |
|---|---|---|
| [`src/Basalto.Core`](src/Basalto.Core) | `net10.0` | Temas, tokens, color WCAG, auditoría de contraste, datos/paginación/ordenación, virtualización, selección/teclado, comandos, animación y gráficos. |
| [`src/Basalto.Blazor`](src/Basalto.Blazor) | `net10.0` (RCL) | `basalto.css` generado, `basalto.js` mínimo, `ThemeProvider` y los 17 controles. |
| [`src/Basalto.Blazor.Hybrid`](src/Basalto.Blazor.Hybrid) | `net10.0` (RCL) | Puente opcional de host: `IHybridHost`, `JsInteropHybridHost`, `HybridProvider` y `basalto.hybrid.js`. |
| [`src/Basalto.Razor`](src/Basalto.Razor) | `net10.0` (RCL) | Assets CSS/manifiesto para Razor Pages/MVC/SSR con los 17 controles estáticos. |
| [`src/Basalto.Wpf`](src/Basalto.Wpf) | `net10.0-windows` | Diccionarios `Light`, `Dark` y `HighContrast` generados y los 17 controles WPF. |
| [`src/Basalto.WinForms`](src/Basalto.WinForms) | `net10.0-windows` | Los 17 controles WinForms con painting GDI+ y temas Light/Dark/HighContrast. |
| [`src/Basalto.Maui`](src/Basalto.Maui) | `net10.0-android;ios;maccatalyst;windows` | Los 17 controles .NET MAUI, `BasaltoTheme`, `MauiSceneRenderer` y diccionarios XAML generados. Ver [`docs/maui.md`](docs/maui.md). |
| [`tools/Basalto.ThemeCompiler`](tools/Basalto.ThemeCompiler) | `net10.0` | Compilador de temas con auditoría de contraste y modo `--verify` (C#, CSS, XAML WPF y XAML MAUI). |
| [`src/Basalto.Templates`](src/Basalto.Templates) | `net10.0` | Paquete de plantillas `dotnet new basalto-blazor`, `basalto-razor` y `basalto-wpf`. Ver [`docs/templates.md`](docs/templates.md). |
| [`samples/Basalto.Gallery.Shared`](samples/Basalto.Gallery.Shared) | `net10.0` | Catálogo compartido de los 17 controles. |
| [`samples/Basalto.Gallery.Blazor`](samples/Basalto.Gallery.Blazor) | `net10.0` | Galería Blazor Web App (Server) con demos interactivos y `ThemeProvider`. |
| [`samples/Basalto.Gallery.Razor`](samples/Basalto.Gallery.Razor) | `net10.0` | Galería Razor Pages estática con demos y tema por query string. |
| [`samples/Basalto.Gallery.Wpf`](samples/Basalto.Gallery.Wpf) | `net10.0-windows` | Galería WPF con demos interactivos y cambio de diccionarios de tema generados. |
| [`samples/Basalto.Gallery.WinForms`](samples/Basalto.Gallery.WinForms) | `net10.0-windows` | Galería WinForms con demos interactivos y selector de tema. |
| [`samples/Basalto.Gallery.Maui`](samples/Basalto.Gallery.Maui) | `net10.0` MAUI | Galería .NET MAUI con demos en C# y selector de tema. |
| [`tests/Basalto.Core.Tests`](tests/Basalto.Core.Tests) | `net10.0` | Pruebas xUnit del núcleo y assets generados (incluidos los diccionarios MAUI). |
| [`tests/Basalto.Blazor.Tests`](tests/Basalto.Blazor.Tests) | `net10.0` | Pruebas bUnit, snapshots del catálogo y xUnit de `Basalto.Blazor` y `Basalto.Blazor.Hybrid`. |
| [`tests/Basalto.Templates.Tests`](tests/Basalto.Templates.Tests) | `net10.0` | Validación del manifiesto y los archivos de `Basalto.Templates`. |

Las siete tecnologías (Blazor Server/WASM/Hybrid, Razor SSR, WPF, Windows Forms y .NET MAUI) están cubiertas en Preview por los 17 controles. Las limitaciones de MAUI se documentan en [`docs/maui.md`](docs/maui.md).

## Empezar con el repositorio

Requiere la carga de trabajo `maui` para compilar `Basalto.Maui` y la galería .NET MAUI (`dotnet workload install maui`). Requisitos: [.NET SDK 10.0](https://dotnet.microsoft.com/) (LTS). No se necesita Node.js.

```bash
# Compilar toda la solución
dotnet build Basalto.slnx

# Ejecutar las pruebas
dotnet test Basalto.slnx

# Regenerar los assets de temas (C#, CSS, XAML, manifiesto)
dotnet run --project tools/Basalto.ThemeCompiler

# Verificar en CI que los assets generados coinciden con themes/*.json
dotnet run --project tools/Basalto.ThemeCompiler -- --verify
```

Para crear un proyecto nuevo con una plantilla:

```bash
dotnet new install Basalto.Templates
dotnet new basalto-blazor -n MiApp
dotnet new basalto-razor -n MiSitio
dotnet new basalto-wpf -n MiEscritorio
```

Las galerías de ejemplo están en [`samples/`](samples) y se describen en [`docs/gallery.md`](docs/gallery.md). Las plantillas se detallan en [`docs/templates.md`](docs/templates.md). La guía de .NET MAUI está en [`docs/maui.md`](docs/maui.md).

## Temas y tokens

Los temas son la única fuente de verdad y viven en [`themes/`](themes):

- `primitives.json`: rampas de color, espaciado, radios, tipografía, movimiento, elevación, opacidad de estados y foco.
- `semantic.{light,dark,highcontrast}.json`: colores semánticos por variante.
- `components.json`: tokens por componente que referencian primitivas o semánticos.
- `audit.json`: pares foreground/background que deben cumplir WCAG AA (4.5:1 texto, 3:1 componentes/gráficos).

El compilador **aborta** si algún par de contraste no cumple. Las salidas generadas se versionan en el repositorio:

- `src/Basalto.Core/Theming/Generated/*.g.cs`
- `src/Basalto.Blazor/wwwroot/basalto.css` y `src/Basalto.Razor/wwwroot/basalto.css`
- `src/Basalto.Wpf/Themes/Generated/{Light,Dark,HighContrast}.xaml`

### Uso web (Blazor / Razor)

```html
<link rel="stylesheet" href="_content/Basalto.Blazor/basalto.css" />
<!-- Tema claro/oscuro/alto contraste sin JavaScript: -->
<html data-bsl-theme="dark">
```

Sin `data-bsl-theme` (o con `"system"`) el CSS sigue `prefers-color-scheme` y `prefers-contrast: more`. El tema puede aplicarse en cualquier subárbol. En Blazor interactivo, `<ThemeProvider Theme="ThemeVariant.System" />` fija el atributo en `document.documentElement` con el módulo JS mínimo.

En Blazor Hybrid, `Basalto.Blazor.Hybrid` añade `IHybridHost` y `<HybridProvider>` para sincronizar tema, área segura, botón atrás y movimiento reducido con el host nativo. Ver [`docs/hybrid.md`](docs/hybrid.md).

Todas las variables usan el prefijo `--bsl-` (por ejemplo `--bsl-color-surface-base`, `--bsl-space-4`, `--bsl-radius-md`, `--bsl-focus-ring-width`).

### Uso en C#

```csharp
using Basalto.Core.Theming;

Theme theme = ThemeCatalog.Resolve(ThemeVariant.System, systemPrefersDark: true);
BasaltoColor surface = theme.Palette.SurfaceBase;
BasaltoColor hovered = DesignTokens.ApplyHover(surface, theme.Palette.OnSurfacePrimary);
```

## Hoja de ruta

| Fase | Versión | Contenido |
|---|---|---|
| **M0** | `0.1.0-preview` | Fundaciones: núcleo, compilador de temas, repo, CI, gobernanza. |
| **M1** | `0.2`–`0.4` | Ola web (Blazor Server/WASM/Hybrid + Razor) con los 17 controles. |
| **M2** | `1.0.0` | + WPF. |
| **M3** | `1.1.0` | + Windows Forms. |
| **M4** | `1.2.0` | + .NET MAUI (siete tecnologías cubiertas). |

Detalle en [`ROADMAP.md`](ROADMAP.md). Cambios en [`CHANGELOG.md`](CHANGELOG.md).

## Contribuir

Lee [`CONTRIBUTING.md`](CONTRIBUTING.md), firma tus commits con el [DCO 1.1](https://developercertificate.org/) (`git commit -s`) y respeta el [`CODE_OF_CONDUCT.md`](CODE_OF_CONDUCT.md). Las propuestas de controles o cambios de API pasan por RFC en [`docs/rfcs/`](docs/rfcs); las decisiones de arquitectura se registran en [`docs/adr/`](docs/adr).

## Licencia

[0BSD](LICENSE) © 2026 Basalto contributors. Es software libre y gratuito; puedes usarlo, copiarlo, modificarlo y distribuirlo sin atribución obligatoria. Ver también [`NOTICE`](NOTICE) y [`THIRD-PARTY-NOTICES.md`](THIRD-PARTY-NOTICES.md).
