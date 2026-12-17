# Gobernanza de Basalto

Basalto es un proyecto open source comunitario. Este documento describe quién decide, cómo se decide y qué compromisos son permanentes. Se complementa con `CONTRIBUTING.md`, `CODE_OF_CONDUCT.md`, `SECURITY.md`, `MAINTAINERS.md` y `docs/PROPUESTA-TECNICA.md` §13.

## 1. Compromisos permanentes

- **Licencia 0BSD:** todo el código del proyecto se publica bajo 0BSD. La licencia no puede cambiarse a una más restrictiva sin el proceso de enmienda del §8 y sin el consentimiento de todos los mantenedores.
- **Gratuidad:** los paquetes oficiales de NuGet, el código y la documentación son gratuitos, sin claves, sin registro, sin ediciones de pago, sin límites por tamaño de empresa o ingresos y sin telemetría. No existe licenciamiento dual ni venta de licencias de la versión oficial.
- **Apertura:** las decisiones técnicas y de gobernanza se documentan públicamente (RFC, ADR, actas de release). Cualquier persona puede bifurcar el código conforme a 0BSD.
- **Sin dependencias de runtime de terceros en el núcleo:** cualquier excepción requiere RFC/ADR aprobado y justificación de cadena de suministro.

## 2. Roles

| Rol | Responsabilidad | Cómo se llega |
|---|---|---|
| **Contributor** | PRs, issues, documentación, ejemplos, pruebas, traducciones, diseño | Firmar DCO 1.1 y abrir contribuciones |
| **Reviewer / Área** | Revisión técnica de un área: `core`, `web`, `wpf`, `winforms`, `maui`, `themes`, `docs`, `a11y` | Invitación tras contribuciones sostenidas y criterio del maintainer del área |
| **Maintainer** | Merge, releases, roadmap, seguridad y gobernanza | Consenso de los mantenedores existentes; 2FA obligatorio |
| **Release captain** | Coordina una release (rotativo por versión) | Voluntario entre mantenedores |
| **Device testers** | Ejecutan la checklist en dispositivos/OS reales antes de releases MAUI/Hybrid | Programa abierto con reconocimiento en las notas de release |

Los mantenedores activos se listan en [`MAINTAINERS.md`](MAINTAINERS.md). La propiedad de áreas se refleja en [`.github/CODEOWNERS`](.github/CODEOWNERS).

**Reglas de revisión:**
- Ningún cambio en `Basalto.Core` se aprueba sin revisión de otro mantenedor (o reviewer del área `core`) y sin pruebas.
- Los cambios web los revisa el área web; los de accesibilidad, un reviewer de `a11y`.
- Los cambios que tocan varias áreas requieren al menos un revisor de cada una.

## 3. Proceso de decisión

### 3.1 RFC (`docs/rfcs/`)

Obligatorio para: controles nuevos, cambios de API pública, tecnologías nuevas, dependencias de runtime, cambios de licencia o de modelo de distribución.

- Copa la plantilla [`docs/rfcs/TEMPLATE.md`](docs/rfcs/TEMPLATE.md): problema, alcance, API propuesta para las implementaciones afectadas, comportamiento por tecnología (incluido fallback estático), accesibilidad, rendimiento, pruebas, alternativas y esfuerzo estimado.
- Se abre como pull request con número `NNNN` y etiqueta `needs-rfc`.
- Periodo mínimo de comentarios: **7 días**.
- La decisión se alcanza por consenso de los mantenedores y se documenta en el propio RFC (estado: borrador, aceptado, rechazado, implementado). Si hay bloqueo persistente, decide la mayoría de los mantenedores (quórum de 2/3 de los mantenedores activos).

### 3.2 ADR (`docs/adr/`)

Decisiones internas de arquitectura (formato de tokens, estrategia de render, virtualización web, política de iconos, etc.). Se propone en un PR, se discute y se aprueba por consenso; las ADR no se borran: se superseden con otra ADR.

### 3.3 Cambios pequeños

Errores, documentación, mejoras sin API nueva y tareas de mantenimiento: PR directo con revisión normal.

### 3.4 Etiquetas y triage

- Etiquetas: `area/*`, `platform/*`, `good first issue`, `help wanted`, `needs-rfc`, `needs-api-review`, `breaking-change`, `a11y`, `perf`, `docs`, `triage`.
- Triage: rotación semanal entre mantenedores. Objetivo aspiracional de primera respuesta en ≤ 5 días laborables (no es un SLA).
- Issues solo para trabajo accionable; dudas, ideas y debates van a GitHub Discussions (categorías Q&A, Ideas, Show and tell, Gobernanza).

## 4. Convenciones y gates de calidad

- `.editorconfig` + analizadores + `TreatWarningsAsErrors`; C# estándar del repo; Razor sin lógica de negocio; CSS con prefijo `bsl-`, variables `--bsl-*`, dentro de `@layer`, sin `!important`.
- Commits Conventional Commits; ramas `feat/…`, `fix/…`; DCO 1.1 obligatorio.
- PR: una intención por PR, plantilla completada, pruebas, docs y changelog cuando aplique.
- Gates automáticos: build/test multi-OS, cobertura (absoluta y delta), ApiCompat, `ThemeCompiler --verify`, snapshots, axe/Playwright, tamaño WASM, benchmarks con etiqueta. Las líneas base de snapshots y ApiCompat requieren aprobación de un mantenedor.
- El listón es más alto para el núcleo y las APIs públicas (dos revisiones + pruebas + benchmarks donde aplique); las contribuciones periféricas (docs, ejemplos, iconos, traducciones, pruebas, casos límite) son bienvenidas con revisión más ligera.

## 5. Matriz de paridad y madurez

`docs/controls/parity.md` muestra, por control y tecnología: `Estable`, `Preview`, `Estático` (solo Razor SSR) o `No disponible en vX`. Ningún control se considera "soportado" en una tecnología si su página de paridad no está completa y sus pruebas no existen. El objetivo es hacer visible la deuda y no prometer de más.

## 6. Releases y publicación

- Cadencia: versión menor cada ~8–10 semanas; parches según necesidad. Calendario público en `ROADMAP.md`; release captain rotativo.
- Una release requiere CI verde en toda la matriz, checklist de release, notas con autoría, tag `vX.Y.Z` y aprobación de otro mantenedor.
- Publicación en NuGet solo mediante Trusted Publishing OIDC desde un entorno protegido con aprobación manual, con al menos dos propietarios en la organización de NuGet y 2FA.
- Activos del proyecto (organización de GitHub, organización de NuGet, dominio, cuentas sociales y claves de firma) deben estar en manos de ≥ 2 personas con plan de transferencia.

## 7. Inactividad y continuidad

La inactividad de un mantenedor (> 90 días sin actividad y sin aviso) no bloquea el proyecto: cualquier mantenedor puede actuar como revisor de respaldo de su área y los permisos se revisan periódicamente. La gobernanza se revisa cada 6 meses o tras cada versión mayor.

## 8. Enmiendas a la gobernanza

- Cambios ordinarios de este documento: RFC o PR con revisión de los mantenedores y consenso.
- Cambios en la licencia, la política de gratuidad o la propiedad del nombre: requieren unanimidad de los mantenedores activos, aviso público con ≥ 14 días de antelación y registro en ADR. La licencia 0BSD de las versiones ya publicadas no puede revocarse (quien ya la recibió conserva sus derechos).

## 9. Reconocimiento y sostenibilidad

- Notas de release con autoría, `AUTHORS.md` y agradecimiento a device testers.
- Donaciones opcionales (GitHub Sponsors / Open Collective) sin promesas de soporte, soporte prioritario ni ventajas de licencia; nunca se venden licencias ni ediciones de pago.
- Entidad legal o *fiscal host* solo si el proyecto crece; los activos permanecen bajo control de los mantenedores con 2FA.
