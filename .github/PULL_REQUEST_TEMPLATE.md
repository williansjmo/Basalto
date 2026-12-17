## Resumen

<!-- Describe qué cambia y por qué. Un PR, una intención. -->

## Tipo de cambio

- [ ] Corrección de error (`fix:`)
- [ ] Nueva funcionalidad o control (`feat:`)
- [ ] Cambio de tema/tokens (`themes/*.json` + assets regenerados)
- [ ] Documentación / gobernanza (`docs:`)
- [ ] Pruebas / CI (`test:` / `chore:`)
- [ ] Cambio incompatible (requiere RFC/ADR y etiqueta `breaking-change`)

## Issue / RFC / ADR relacionado

<!-- Closes #... · RFC docs/rfcs/NNNN-... · ADR docs/adr/NNNN-... -->

## Checklist

- [ ] `dotnet build Basalto.slnx` compila sin warnings y `dotnet test Basalto.slnx` pasa.
- [ ] Si toqué `themes/*.json`, ejecuté `dotnet run --project tools/Basalto.ThemeCompiler` y commiteé los assets generados; `--verify` pasa.
- [ ] Añadí o actualicé pruebas del comportamiento nuevo.
- [ ] Accesibilidad revisada cuando aplica (teclado, foco visible, nombres/roles/estados, contraste, alto contraste).
- [ ] Documentación actualizada (README, docs del control, matriz de paridad) cuando aplica.
- [ ] Entrada en `CHANGELOG.md` bajo `[Unreleased]` cuando aplica.
- [ ] API pública revisada y documentada con XML docs (si aplica).
- [ ] **Procedencia:** el código es propio o declaro aquí cualquier código/asset de terceros con su origen y licencia compatible.
- [ ] **DCO:** todos los commits tienen `Signed-off-by` (`git commit -s`).

## Capturas / notas para la revisión

<!-- Antes/después, GIF o vídeo para cambios visuales. Cualquier detalle de rendimiento o compatibilidad. -->
