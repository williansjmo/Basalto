# Guía de contribución

¡Gracias por querer contribuir a Basalto! Este documento explica cómo está organizado el repositorio, qué convenciones seguimos y qué se espera de un pull request (PR). Al participar aceptas el [`CODE_OF_CONDUCT.md`](CODE_OF_CONDUCT.md).

## 1. Licencia y DCO 1.1

Basalto se distribuye bajo la licencia **0BSD** (ver [`LICENSE`](LICENSE)). Para poder distribuir tu contribución bajo 0BSD con seguridad jurídica, **cada commit debe ir firmado con el Developer Certificate of Origin (DCO) 1.1**:

```
Signed-off-by: Tu Nombre <tu-correo@ejemplo.com>
```

- Firma automáticamente con `git commit -s` (o `git commit --signoff`).
- Si ya creaste commits sin firma, añádela con `git commit --amend -s` o `git rebase --signoff`.
- El texto completo del DCO 1.1 está en <https://developercertificate.org/>. Al firmar declaras que:
  1. La contribución es obra tuya o tienes derecho a enviarla bajo la licencia del proyecto.
  2. Si la contribución incluye trabajo de terceros, lo identificas y sabes que es compatible con 0BSD.
  3. Entiendes que la contribución es pública y que el proyecto puede redistribuirla bajo 0BSD.
- El CI comprueba el `Signed-off-by` en cada PR. Los commits sin firmar no se fusionan.

No es necesario firmar un CLA. 0BSD no exige atribución obligatoria para quien usa la librería, pero agradecemos listar tu autoría en las notas de release.

## 2. Entorno de desarrollo

Requisitos: [.NET SDK 10.0](https://dotnet.microsoft.com/) (LTS). No se necesita Node.js ni npm para el runtime web.

```bash
dotnet build Basalto.slnx
dotnet test Basalto.slnx
dotnet run --project tools/Basalto.ThemeCompiler -- --verify
```

Si cambias algún archivo en `themes/*.json`, regenera los assets antes de compilar y de abrir el PR:

```bash
dotnet run --project tools/Basalto.ThemeCompiler
```

Los archivos generados (`src/Basalto.Core/Theming/Generated/*`, `src/Basalto.Blazor/wwwroot/basalto.css`, `src/Basalto.Razor/wwwroot/basalto.css`, `src/Basalto.Wpf/Themes/Generated/*.xaml` y los `*.manifest.json`) **se versionan y no se editan a mano**: los cambios se hacen en `themes/*.json` y se commitean junto con su salida regenerada. El CI ejecuta `--verify` y falla si están desincronizados. El compilador también **aborta** si algún par de contraste de `themes/audit.json` no cumple WCAG AA.

## 3. Estructura del repositorio

```
themes/            JSON de tokens (primitivas, semánticos, componentes) y reglas de auditoría
tools/             herramientas de desarrollo (Basalto.ThemeCompiler, ...)
src/Basalto.Core/  núcleo headless sin dependencias (theming, datos, virtualización, gráficos, escena, SVG)
src/Basalto.*/     implementaciones de UI por tecnología
tests/             pruebas por área (xUnit, bUnit, snapshots, E2E, rendimiento)
docs/              propuesta técnica, ADR, RFC, documentación y matriz de paridad
.github/           workflows, plantillas de issues/PR, CODEOWNERS, Dependabot
```

## 4. Convenciones

- **C#**: `.editorconfig` + analizadores con `TreatWarningsAsErrors`; `Nullable` activado; namespaces con ámbito de archivo; documentación XML en toda API pública de paquetes publicables; nombres de tests `Metodo_Escenario_Resultado`.
- **Razor**: un componente por archivo; la lógica de negocio vive en `Basalto.Core`, no en `.razor`.
- **CSS**: prefijo `bsl-` en clases y `--bsl-` en variables; dentro de `@layer basalto.*`; sin `!important`; los componentes consumen variables, no colores literales.
- **Temas**: nunca escribas colores o medidas "a mano" en un control; usa tokens de `themes/*.json` o variables generadas. Cualquier token nuevo debe pasar `ContrastAudit`.
- **Commits**: [Conventional Commits](https://www.conventionalcommits.org/) (`feat:`, `fix:`, `docs:`, `test:`, `refactor:`, `chore:`), en imperativo y con alcance cuando aplique (`feat(core): ...`). Firmados con DCO.
- **Ramas**: `feat/...`, `fix/...`, `docs/...`.
- **Un PR, una intención**: cambios pequeños y revisables. Los cambios grandes se dividen en PRs encadenados.

## 5. Propuestas: RFC, ADR e issues

- **RFC obligatorio** (`docs/rfcs/`, plantilla en [`docs/rfcs/TEMPLATE.md`](docs/rfcs/TEMPLATE.md)) para controles nuevos, cambios de API pública, nuevas tecnologías o dependencias. Periodo mínimo de comentarios: 7 días; la decisión se documenta en el propio RFC.
- **ADR** (`docs/adr/`) para decisiones internas de arquitectura.
- **PR directo** para errores, documentación, pruebas y mejoras que no cambian la API pública.
- Usa las plantillas de issue (bug, propuesta de control, feature, brecha de plataforma). Para dudas y debates usa GitHub Discussions.
- Etiquetas: `area/*`, `platform/*`, `good first issue`, `help wanted`, `needs-rfc`, `needs-api-review`, `breaking-change`, `a11y`, `perf`, `docs`, `triage`.

## 6. Procedencia del código y assets

- **No copies** código, plantillas, estilos, iconos ni APIs literalmente de toolkits comerciales (Syncfusion MAUI Toolkit, DevExpress MAUI, Xceed MAUI Toolkit, Telerik, etc.) ni de proyectos con licencias incompatibles. Inspirarse en comportamientos estándar y especificaciones públicas (WAI-ARIA, WCAG, documentación de plataforma) es correcto; reproducir implementaciones o el *look and feel* característico de un producto comercial, no.
- Declara en la descripción del PR cualquier código, icono o asset de terceros con su origen y licencia compatible. Si hay dudas, abre primero una discusión o issue antes de invertir trabajo.
- Los iconos y estilos propios se documentan en `THIRD-PARTY-NOTICES.md` si provienen de terceros.
- No envíes código generado por herramientas del propietario de una plataforma que imponga restricciones incompatibles con 0BSD.

## 7. Calidad y qué espera la revisión

Antes de pedir revisión asegúrate de que:

- [ ] `dotnet build Basalto.slnx` compila sin warnings y `dotnet test Basalto.slnx` pasa.
- [ ] `dotnet run --project tools/Basalto.ThemeCompiler -- --verify` pasa si tocaste `themes/`.
- [ ] Hay pruebas nuevas o actualizadas para el comportamiento añadido (el núcleo exige pruebas y revisión de otro mantenedor).
- [ ] Si aplica accesibilidad: teclado completo, foco visible, nombres/roles/estados ARIA o UIA/MAUI correctos, y contraste auditado.
- [ ] Si cambia la API pública: se actualiza la documentación y se revisa la compatibilidad (ApiCompat/PublicAPI cuando esté habilitado).
- [ ] Si aplica: fragmento de documentación (o borrador) y entrada en `CHANGELOG.md` bajo `[Unreleased]`.
- [ ] Procedencia declarada y commits firmados con DCO.
- [ ] Capturas o GIF antes/después para cambios visuales.

La definición de "terminado" por control y tecnología está en `docs/PROPUESTA-TECNICA.md` §11: comportamiento de núcleo equivalente, Light/Dark/HighContrast/System, teclado y foco, accesibilidad probada, contraste auditado, documentación con matriz de paridad, página en la galería, pruebas y fallback estático cuando aplique.

## 8. Buenas primeras contribuciones

- Documentación, ejemplos y traducciones.
- Tests de casos límite y accesibilidad.
- Iconos propios y ajustes de tokens con auditoría de contraste.
- Issues `good first issue` con la etiqueta `mentored`.

## 9. Seguridad

No reportes vulnerabilidades en issues públicos. Sigue [`SECURITY.md`](SECURITY.md).

## 10. Preguntas

Abre una discusión en GitHub Categories → Q&A o contacta con los mantenedores listados en [`MAINTAINERS.md`](MAINTAINERS.md). Objetivo aspiracional de primera respuesta: ≤ 5 días laborables (no es un SLA).
