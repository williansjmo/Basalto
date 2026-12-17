# Mantenedores

Los mantenedores son responsables de revisar y fusionar cambios, coordinar releases, cuidar la seguridad y hacer cumplir la gobernanza descrita en `GOVERNANCE.md`. La pertenencia al equipo se basa en la confianza y la contribución sostenida, no en la titularidad del repositorio.

## Mantenedores actuales

| Persona / cuenta | Área principal | Notas |
|---|---|---|
| [@williansjmo](https://github.com/williansjmo) | Mantenimiento general | Fundador del repositorio |

> **Nota de transición:** antes de publicar `1.0.0` debe existir al menos un segundo mantenedor con permisos de escritura y un segundo propietario en la organización de NuGet. Los equipos de revisión por área (`@basalto-ui/core`, `@basalto-ui/web`, `@basalto-ui/wpf`, `@basalto-ui/a11y`, etc.) se irán asignando en `CODEOWNERS` a medida que el proyecto crezca.

## Cómo llegar a mantenedor

1. Haber contribuido de forma sostenida y constructiva (código, revisiones, documentación o triage).
2. Ser propuesto por un mantenedor existente y aceptado por consenso de los mantenedores actuales.
3. Tener 2FA activado en GitHub y en NuGet, y aceptar las responsabilidades de gobernanza y seguridad.

## Inactividad y respaldo

La inactividad prolongada (más de 90 días sin actividad y sin aviso) de un mantenedor no bloquea el proyecto: otro mantenedor puede actuar como revisor de respaldo de su área. Los permisos se revisan periódicamente y se retiran cuando una persona deja de participar, salvo que pida permanecer como emérito.

## Obligaciones

- Aplicar `GOVERNANCE.md`, `CODE_OF_CONDUCT.md` y `SECURITY.md`.
- No fusionar cambios de `Basalto.Core` sin revisión de otro mantenedor y pruebas.
- Mantener la licencia 0BSD y la política de gratuidad; ningún mantenedor puede relicenciar Basalto ni vender licencias o ediciones de pago de la versión oficial.
- Proteger los secretos de publicación (Trusted Publishing OIDC) y los entornos de release.
