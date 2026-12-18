# Blazor Hybrid: puente de host

[`Basalto.Blazor.Hybrid`](../src/Basalto.Blazor.Hybrid) es un paquete opcional que conecta una aplicación **Blazor Hybrid** (WebView dentro de .NET MAUI, WPF o Windows Forms) con el tema, el área segura, el botón atrás y la preferencia de movimiento reducido del host nativo. Los controles y el CSS siguen viviendo en `Basalto.Blazor`; este paquete solo añade el puente.

## Registro y uso

```csharp
// Program.cs o MauiProgram.cs
builder.Services.AddBasaltoHybridHost();
```

`AddBasaltoHybridHost()` registra `JsInteropHybridHost` como singleton `IHybridHost`. Si el host ya está en proceso (por ejemplo, un servicio nativo que conoce el `ThemeService`), registra tu implementación:

```csharp
builder.Services.AddBasaltoHybridHost<MiHostNativo>();
```

Envuelve la aplicación con `HybridProvider` para que reciba el estado del host y lo aplique al documento:

```razor
@using Basalto.Blazor.Hybrid

<HybridProvider Host="@Host">
    <Router AppAssembly="typeof(Program).Assembly" />
</HybridProvider>

@code {
    [Inject]
    private IHybridHost Host { get; set; } = default!;
}
```

`HybridProvider`:

- Renderiza `<ThemeProvider Theme="@State.Theme" />` para que el tema del host controle `data-bsl-theme`.
- Expone `HybridHostState` como valor en cascada a `ChildContent`.
- Sincroniza en `document.documentElement` (mediante `basalto.hybrid.js`):
  - `--bsl-safe-area-top`, `--bsl-safe-area-right`, `--bsl-safe-area-bottom` y `--bsl-safe-area-left` en píxeles.
  - `data-bsl-can-go-back="true"` o `"false"`.
  - `data-bsl-motion="reduced"` y las variables `--bsl-motion-duration-*` a `0ms` cuando el host pide movimiento reducido; en modo normal elimina el atributo y las variables en línea.
- Llama a `IHybridHost.InitializeAsync()` una vez por host y se suscribe a `StateChanged`.

Los consumidores pueden usar `SafeArea.ToCssPadding()` para obtener un relleno CSS en orden `top right bottom left` (por ejemplo `12px 0 8px 0`), o las variables `--bsl-safe-area-*` directamente en CSS.

## Contrato `IHybridHost`

| Miembro | Descripción |
|---|---|
| `State` | Última instantánea inmutable: `Theme`, `SafeArea`, `CanGoBack` y `MotionPreference`. |
| `StateChanged` | Se dispara cuando cambia la instantánea; puede invocarse desde cualquier hilo. |
| `InitializeAsync` | Inicia la sincronización; por defecto no hace nada (los hosts en proceso empujan el estado directamente). |
| `RequestBackAsync` | Pide al host que navegue atrás y devuelve `true` si lo gestionó. |

`JsInteropHybridHost` implementa el puente por defecto a través del módulo ES `wwwroot/basalto.hybrid.js` y acepta un adaptador JavaScript opcional en `window.basaltoHost`:

```js
// El host instala este adaptador antes de que arranque Blazor.
window.basaltoHost = {
  // Estado inicial; puede devolver una promesa.
  getState: () => ({
    theme: "dark", // "light" | "dark" | "high-contrast" | "system"
    safeArea: { top: 24, right: 0, bottom: 12, left: 0 },
    canGoBack: false,
    motion: "full", // "full" | "reduced"
  }),

  // Suscripción a cambios; devuelve una función para desuscribirse.
  subscribe(listener) {
    this._listener = listener;
    return () => { this._listener = null; };
  },

  // Navegación atrás del host; si se omite, se intenta history.back().
  requestBack: async () => false,

  // Utilidad del ejemplo para que el lado nativo publique cambios.
  publish(state) {
    this._listener?.(state);
  },
};
```

Sin adaptador, `JsInteropHybridHost` parte de tema `system`, área segura cero, `canGoBack: false` y movimiento reducido si `prefers-reduced-motion: reduce` está activo. Las longitudes negativas o no finitas enviadas por el host se sanean a `0`.

## Fragmentos de integración nativa

El lado nativo solo necesita publicar el estado en el WebView con `window.basaltoHost.publish(...)` y responder a `requestBack`. Los valores deben serializarse como JSON válido.

### .NET MAUI (`BlazorWebView`)

```csharp
// Servicio o página que posee el BlazorWebView.
void PublishHostState(BlazorWebView webView, HostSnapshot snapshot)
{
    string json = JsonSerializer.Serialize(snapshot);
    MainThread.BeginInvokeOnMainThread(async () =>
        await webView.EvaluateJavaScriptAsync($"window.basaltoHost?.publish({json})"));
}

// En la configuración del WebView:
window.basaltoHost = {
  getState: () => ({ theme: "system", safeArea: { top: 0, right: 0, bottom: 0, left: 0 }, canGoBack: false, motion: "full" }),
  subscribe: listener => { window.__basaltoListener = listener; return () => { window.__basaltoListener = null; }; },
  requestBack: () => { /* llama a Shell.Current.GoToAsync("..") */ return false; },
  publish: state => window.__basaltoListener?.(state),
};
```

### WPF (`WebView2`)

```csharp
async Task PublishHostStateAsync(Microsoft.Web.WebView2.Wpf.WebView2 webView, object snapshot)
{
    string json = JsonSerializer.Serialize(snapshot);
    await webView.ExecuteScriptAsync($"window.basaltoHost?.publish({json})");
}
```

Para el tema, conecta `SystemParameters.StaticPropertyChanged` o tu `ThemeService` a `PublishHostStateAsync`; para el botón atrás, expón un `requestBack` que llame a tu marco de navegación (o devuelve `false` para dejar que el WebView use su historial).

### Windows Forms (`WebView2`)

```csharp
async Task PublishHostStateAsync(Microsoft.Web.WebView2.WinForms.WebView2 webView, object snapshot)
{
    string json = JsonSerializer.Serialize(snapshot);
    await webView.ExecuteScriptAsync($"window.basaltoHost?.publish({json})");
}
```

El mismo patrón aplica a cualquier WebView: el código nativo publica instantáneas y `Basalto.Blazor.Hybrid` se encarga de propagarlas a `IHybridHost`, a `ThemeProvider` y a las variables CSS del documento.
