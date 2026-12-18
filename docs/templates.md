# Plantillas de proyecto (`Basalto.Templates`)

El paquete `Basalto.Templates` incluye plantillas de `dotnet new` para empezar con Basalto sin configurar a mano los assets, el tema o el proyecto.

## Instalación

```bash
dotnet new install Basalto.Templates
```

Mientras el paquete no esté publicado, puedes empaquetarlo desde el repositorio:

```bash
dotnet pack src/Basalto.Templates/Basalto.Templates.csproj -c Release -o artifacts/packages
dotnet new install artifacts/packages/Basalto.Templates.0.1.0-preview.1.nupkg
```

## Plantillas disponibles

| Nombre corto | Proyecto generado | Paquete referenciado | Contenido inicial |
|---|---|---|---|
| `basalto-blazor` | Blazor Web App (`net10.0`) con interactividad Server | `Basalto.Blazor` | CSS generado, `ThemeProvider` y selector de tema en el layout. |
| `basalto-razor` | Razor Pages (`net10.0`) | `Basalto.Razor` | CSS y manifiesto estáticos, sin JavaScript. |
| `basalto-wpf` | Aplicación WPF (`net10.0-windows`) | `Basalto.Wpf` | Diccionario `Light` combinado en `App.xaml` y recursos de tema disponibles. |

```bash
dotnet new basalto-blazor -n MiApp
dotnet new basalto-razor -n MiSitio
dotnet new basalto-wpf -n MiEscritorio
```

Todas las plantillas aceptan el parámetro `--basaltoVersion` para fijar la versión de los paquetes Basalto referenciados (por defecto, la versión de trabajo del repositorio):

```bash
dotnet new basalto-blazor -n MiApp --basaltoVersion 0.1.0-preview.1
```

## Qué incluye cada plantilla

- **Blazor:** `Program.cs` mínimo con `AddInteractiveServerComponents`, layout accesible con `ThemeProvider ThemeVariant` y enlace al CSS `_content/Basalto.Blazor/basalto.css`.
- **Razor Pages:** `Program.cs` mínimo con `AddRazorPages`, `_Layout.cshtml` con `data-bsl-theme="system"` y enlace a `_content/Basalto.Razor/basalto.css`, más páginas de inicio y error.
- **WPF:** `App.xaml` con `/Basalto.Wpf;component/Themes/Generated/Light.xaml` combinado y `MainWindow.xaml` usando recursos dinámicos (`BasaltoBrush*`).

## Alcance actual

Las plantillas de **WinForms** y **.NET MAUI** se añadirán cuando existan `Basalto.WinForms` y `Basalto.Maui` (M3 y M4). Las plantillas no incluyen telemetría ni dependencias de terceros.
