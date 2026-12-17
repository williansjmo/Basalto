# ADR 0001 — Registrar las decisiones de arquitectura con ADR

- **Estado:** Aceptado
- **Fecha:** 2026-12-17
- **Decisores:** Mantenedores de Basalto

## Contexto

Basalto abarca siete tecnologías con un núcleo compartido y un equipo abierto a contribuciones externas. Las decisiones estructurales (formato de tokens, estrategia de render, separación de paquetes, política de virtualización) condicionan a todas las implementaciones y se pierden con facilidad en discusiones de issues o pull requests. Necesitamos un registro público, breve y estable que explique *por qué* el código es como es, y que permita a nuevas personas colaborar sin arqueología.

## Decisión

1. Toda decisión de arquitectura relevante se documenta como **Architecture Decision Record (ADR)** en `docs/adr/`.
2. El nombre de archivo es `NNNN-titulo-en-kebab-case.md`, con numeración secuencial de cuatro dígitos.
3. Cada ADR incluye: estado (`Propuesto`, `Aceptado`, `Rechazado`, `Superseded por ADR NNNN`), fecha, contexto, decisión, consecuencias y alternativas consideradas.
4. Las ADR aceptadas son **inmutables**: los cambios posteriores se hacen con una nueva ADR que supersede a la anterior; no se edita el texto histórico salvo correcciones tipográficas.
5. Las ADR no sustituyen a los RFC (`docs/rfcs/`): los RFC definen propuestas de producto/API y su debate comunitario; las ADR registran decisiones de arquitectura ya maduradas o derivadas de un RFC.
6. Una ADR se propone mediante pull request, requiere revisión de al menos un mantenedor y se aprueba por consenso.

## Consecuencias

- Existe un historial legible de decisiones para contribuyentes, revisiones de seguridad y auditorías de adopción.
- Las plantillas de PR pueden exigir una ADR cuando un cambio altera decisiones estructurales.
- El coste de documentar es bajo y se compensa con menos debates repetidos.

## Alternativas consideradas

- **Solo issues/discusiones:** se pierden y se mezclan con conversaciones operativas.
- **Documento único de arquitectura:** se desactualiza y no deja rastro de la motivación.
- **Wiki:** fuera del control de versiones y de la revisión por PR.
