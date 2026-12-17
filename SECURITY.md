# Política de seguridad

## Versiones soportadas

Basalto aún no ha publicado una versión estable. Cuando existan releases, se aplicará la política de soporte de `docs/PROPUESTA-TECNICA.md` (§12.2): última versión menor y la anterior durante 6 meses tras una nueva versión menor; parches de seguridad para la última versión mayor.

| Versión | Soportada |
|---|---|
| `0.1.x-preview` (en desarrollo) | Sí, en la rama `main` |
| Sin release pública todavía | — |

## Reportar una vulnerabilidad

**No abras issues públicos para vulnerabilidades de seguridad.**

Utiliza el **reporte privado de vulnerabilidades de GitHub** del repositorio (pestaña *Security* → *Report a vulnerability*). Si esa función no estuviera disponible, contacta en privado con los mantenedores listados en [`MAINTAINERS.md`](MAINTAINERS.md) indicando en el asunto "Security".

Incluye, si es posible:

- Descripción del problema y componente afectado (`Basalto.Core`, `Basalto.Blazor`, `Basalto.Razor`, `Basalto.Wpf`, herramientas, CI, etc.).
- Pasos para reproducirlo o prueba de concepto.
- Impacto potencial (XSS, inyección, fuga de datos, denegación de servicio, escalada de privilegios, etc.).
- Versión/commit afectado y entorno.
- Cualquier mitigación sugerida.

## Qué esperar

- **Acuse de recibo:** objetivo aspiracional en ≤ 3 días laborables.
- **Evaluación inicial:** objetivo en ≤ 10 días laborables.
- **Divulgación coordinada:** trabajaremos contigo en un parche y en una fecha de publicación consensuada (habitualmente tras publicar la corrección; máximo orientativo 90 días).
- No hay programa de recompensas económicas (bug bounty); sí reconocimiento público si lo deseas.

## Alcance

- Código fuente de este repositorio, assets generados y workflows de GitHub Actions.
- **Fuera de alcance:** vulnerabilidades de dependencias de plataforma (.NET, navegador, WebView2, sistema operativo) que deben reportarse a su proveedor; ataques que requieran un dispositivo/entorno comprometido; ingeniería social; pruebas de denegación de servicio contra servicios de terceros.

## Principios de seguridad del proyecto

- Cero telemetría y cero recogida de datos personales por parte de las librerías.
- `Basalto.Core` no tiene dependencias de terceros; cualquier dependencia nueva requiere RFC/ADR y revisión de cadena de suministro.
- Los workflows fijan acciones por SHA, usan permisos mínimos y entornos protegidos con aprobación manual para publicar.
- Secretos y credenciales de publicación nunca se guardan en el repositorio (Trusted Publishing OIDC).
- Dependabot, CodeQL y secret scanning habilitados en GitHub.
- El HTML generado por componentes Razor/Blazor debe codificar por defecto y no usar `MarkupString` con contenido no confiable.
