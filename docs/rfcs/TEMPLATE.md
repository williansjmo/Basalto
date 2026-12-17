# RFC NNNN — Título de la propuesta

- **Estado:** Borrador | En discusión | Aceptado | Rechazado | Implementado
- **Autor(es):** Nombre (@usuario)
- **Fecha:** YYYY-MM-DD
- **Áreas afectadas:** core | web | razor | wpf | winforms | maui | themes | docs | a11y
- **Etiquetas:** needs-rfc, needs-api-review, ...

## 1. Problema

¿Qué necesidad o limitación motiva la propuesta? ¿A quién afecta?

## 2. Alcance

### Incluido

- ...

### Fuera de alcance

- ...

## 3. API propuesta

Firma de tipos, propiedades, eventos, comandos y tokens públicos. Debe ser consistente entre las implementaciones afectadas.

```csharp
// Ejemplo de API propuesta
```

## 4. Comportamiento por tecnología

| Tecnología / host | Comportamiento | Fallback estático (si aplica) |
|---|---|---|
| Blazor (Server/WASM/Hybrid) | ... | ... |
| Razor Pages / MVC / SSR | ... | ... |
| WPF | ... | — |
| WinForms (si aplica) | ... | — |
| MAUI (si aplica) | ... | — |

## 5. Accesibilidad

- Rol, nombre, valor y estados ARIA/UIA/MAUI.
- Navegación por teclado y gestión de foco.
- Anuncios para lectores de pantalla.
- Contraste (tokens y pares nuevos para `themes/audit.json`).
- Alto contraste y movimiento reducido.

## 6. Rendimiento y virtualización

Coste esperado, presupuesto de tamaño (CSS/JS/WASM) y estrategia de virtualización si aplica.

## 7. Temas y tokens nuevos

Listado de tokens de primitivas/semánticos/componentes y su justificación.

## 8. Pruebas

- Núcleo (unitarias/propiedades).
- Componente/plataforma (bUnit, Razor snapshots, STA, etc.).
- Accesibilidad y E2E.
- Casos límite.

## 9. Alternativas consideradas

...

## 10. Esfuerzo estimado y riesgos

...

## 11. Decisión

Se completa al cerrar el periodo mínimo de comentarios (7 días): fecha, consenso de mantenedores y condiciones.
