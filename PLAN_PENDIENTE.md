# Plan de tareas pendientes — Criterios de salida 1.0.0

Este documento detalla qué se necesita para completar los criterios de salida 1.0.0 que aún están pendientes o bloqueados.

## Estado de criterios de salida 1.0.0 (docs/PROPUESTA-TECNICA.md §12.4)

| Criterio | Estado | Valor/Nota |
|----------|--------|------------|
| Licencia y gobernanza resueltas | ✅ | 0BSD, DCO 1.1, `git commit -s`, no CLA |
| API pública estable con ApiCompat | 🔒 **Bloqueado** | Requiere `Roslyn.Diagnostics.PublicApiAnalyzers` de nuget.org |
| Cobertura de núcleo ≥ 90 % | ✅ | 94.09% líneas, 91.29% ramas (COVERAGE_REPORT.md) |
| 0 warnings | ✅ | Build limpio con `-warnaserror` |
| 17 controles terminados (ola web + WPF) | ✅ | Todos implementados y documentados |
| Accesibilidad auditada (axe-core + manual) | 🔒 **Bloqueado** | Requiere dispositivos reales (TalkBack/VoiceOver/Narrator) |
| Presupuestos de rendimiento medidos y archivados | ⏳ Pendiente | Sin infraestructura de benchmarks |
| Paquetes validados | ✅ | 8 proyectos generan `.nupkg` + `.snupkg` |
| Documentación completa | ✅ | Todos los controles documentados en `docs/controls/` |

---

## 1. ApiCompat / PublicAPI — ¿Qué se necesita?

**Bloqueador:** El paquete NuGet `Roslyn.Diagnostics.PublicApiAnalyzers` (versión 4.11.0) no está disponible sin acceso a nuget.org.

### Pasos cuando se tenga acceso a nuget.org:

1. **Descomentar en `Directory.Build.props`:**
   ```xml
   <ItemGroup Condition="'$(IsPackable)' == 'true'">
     <PackageReference Include="Roslyn.Diagnostics.PublicApiAnalyzers" PrivateAssets="all" />
   </ItemGroup>
   ```

2. **Construir cada proyecto packable** para generar `PublicAPI.Unshipped.txt`:
   ```powershell
   dotnet build src/Basalto.Core/Basalto.Core.csproj -c Release
   dotnet build src/Basalto.Razor/Basalto.Razor.csproj -c Release
   dotnet build src/Basalto.Blazor/Basalto.Blazor.csproj -c Release
   dotnet build src/Basalto.Wpf/Basalto.Wpf.csproj -c Release
   dotnet build src/Basalto.WinForms/Basalto.WinForms.csproj -c Release
   dotnet build src/Basalto.Blazor.Hybrid/Basalto.Blazor.Hybrid.csproj -c Release
   dotnet build src/Basalto.Templates/Basalto.Templates.csproj -c Release
   dotnet build src/Basalto.Maui/Basalto.Maui.csproj -c Release -p:TargetFramework=net10.0-windows10.0.19041.0
   ```

3. **Revisar** cada archivo `PublicAPI.Unshipped.txt` generado en `bin/Release/<tfm>/` y verificar que la API pública sea la esperada.

4. **Renombrar** a `PublicAPI.Shipped.txt` y mover a la raíz de cada proyecto:
   ```powershell
   # Ejemplo para Basalto.Core
   Move-Item "src/Basalto.Core/bin/Release/net10.0/PublicAPI.Unshipped.txt" "src/Basalto.Core/PublicAPI.Shipped.txt"
   ```

5. **En CI:** el analizador fallará si hay cambios rotos en la API pública (tipos/miembros públicos eliminados o modificados sin actualizar `PublicAPI.Shipped.txt`).

### Proyectos packable (8):
1. `Basalto.Core`
2. `Basalto.Razor`
3. `Basalto.Blazor`
4. `Basalto.Wpf`
5. `Basalto.WinForms`
6. `Basalto.Blazor.Hybrid`
7. `Basalto.Templates`
8. `Basalto.Maui`

---

## 2. Presupuestos de rendimiento — ¿Qué se necesita?

**Bloqueador:** Sin infraestructura de benchmarks ni acceso a nuget.org para instalar `BenchmarkDotNet`.

### Pasos cuando se tenga acceso a nuget.org:

1. **Agregar BenchmarkDotNet** a un proyecto de pruebas de rendimiento:
   ```powershell
   dotnet add package BenchmarkDotNet
   ```

2. **Crear proyecto de benchmarks:** `tests/Basalto.Performance.Tests/`

3. **Crear benchmarks para:**
   - `GridDataEngine<T>` (paginación, ordenación, filtrado)
   - `VirtualWindow` (cálculo de ventanas de virtualización)
   - `HeightIndex` (cálculo de alturas de filas)
   - Render de gráficos (ChartLayout, DonutChartLayout, SparklineLayout)
   - ThemeCompiler (generación de 15 archivos)

4. **Definir presupuestos** (ejemplo):
   - Render de 1000 filas: < 100 ms
   - Paginación de 10,000 items: < 50 ms
   - Generación de temas: < 5 s

5. **Archivar resultados** en `docs/performance/` con cada release.

---

## 3. Accesibilidad en dispositivos — ¿Qué se necesita?

**Bloqueador:** No hay emuladores ni dispositivos reales disponibles en este entorno.

### Pasos cuando se tengan dispositivos:

1. **Android (TalkBack):** Conectar dispositivo Android, instalar `Basalto.Gallery.Maui`, navegar por controles con TalkBack, verificar:
   - Nombres accesibles correctos
   - Roles (button, checkbox, etc.)
   - Estados (aria-pressed, aria-expanded, etc.)
   - Navegación por teclado (Tab, flechas)

2. **iOS (VoiceOver):** Conectar dispositivo iOS, misma verificación.

3. **Windows (Narrator):** Ejecutar `Basalto.Gallery.Wpf` o `Basalto.Gallery.WinForms`, verificar con Narrator.

4. **Alto contraste:** Verificar en Windows Configuración > Accesibilidad > Contrastes.

5. **Movimiento reducido:** Verificar en Configuración > Accesibilidad > Efectos visuales.

6. **Documentar resultados** en `docs/a11y/` con checklist por dispositivo.

---

## 4. Documentación restante

Los siguientes controles ya tienen documentación completa en `docs/controls/`:
badge, button, card, chart, checkbox, color-picker, combobox, datagrid, date-picker, dialog, donut-chart, file-input, icon-button, infobar, notification, parity, progressbar, progressring, radiobutton, rating, slider, sparkline, tabs, textbox, time-picker, toggleswitch, tree-view.

---

## Cómo verificar el estado actual

```powershell
# Build completo
dotnet build Basalto.slnx -c Release -warnaserror

# Tests
dotnet test Basalto.slnx -c Release

# Formato
dotnet format --verify-no-changes

# ThemeCompiler
dotnet run --project tools/Basalto.ThemeCompiler -c Release --no-launch-profile -- --verify

# Empaquetado (8 proyectos)
dotnet pack src/Basalto.Core/Basalto.Core.csproj -c Release
# ... (repetir para cada proyecto packable)
```
