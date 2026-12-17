# ADR 0004 — Licencia 0BSD y política de contribución con DCO 1.1

- **Estado:** Aceptado
- **Fecha:** 2026-12-17
- **Decisores:** Promotor del proyecto y mantenedores de Basalto

## Contexto

El proyecto debe ser gratuito y utilizable sin fricción, incluidas aplicaciones comerciales y propietarias. Sin un archivo `LICENSE`, un repositorio público tiene todos los derechos reservados y nadie podría usar, copiar ni distribuir el código más allá de verlo o bifurcarlo en GitHub. Se evaluaron 0BSD, MIT, Unlicense/CC0 y "sin licencia". Además, para aceptar contribuciones externas y distribuirlas con seguridad jurídica hace falta un mecanismo que documente la autorización de cada contribuyente.

## Decisión

1. **Licencia: BSD Zero Clause License (0BSD)**, con titularidad "Copyright (c) 2026 Basalto contributors".
   - No impone obligaciones prácticas (ni siquiera atribución); solo incluye el descargo de garantías.
   - Está aprobada por OSI y reconocida por SPDX como `0BSD`.
   - Los paquetes NuGet usan `PackageLicenseExpression=0BSD` y el archivo `LICENSE` se empaqueta con ellos.
2. **Copyright:** "Basalto contributors", sin cabeceras de copyright por archivo (se permite SPDX `0BSD` en archivos nuevos si se desea).
3. **Contribuciones: DCO 1.1** en lugar de CLA. Cada commit debe incluir `Signed-off-by: Nombre <correo>` (`git commit -s`). El texto y las implicaciones se documentan en `CONTRIBUTING.md` y el CI verifica la firma.
   - Un CLA solo sería necesario para relicenciar o dual-licenciar en el futuro, algo que el modelo gratuito descarta.
4. **Gratuidad como política del proyecto:** documentada en `README.md` y `GOVERNANCE.md`. No hay claves, registro, ediciones de pago, licenciamiento dual ni telemetría. Cualquier tercero puede bifurcar y redistribuir bajo 0BSD, incluso comercialmente; eso es inherente al código abierto.
5. **Procedencia:** `CONTRIBUTING.md` prohíbe copiar código, plantillas, estilos, iconos o APIs de toolkits comerciales o con licencias incompatibles, y exige declarar cualquier código de terceros en el PR. Los assets de terceros y las dependencias de desarrollo se listan en `THIRD-PARTY-NOTICES.md`.
6. **Pendiente antes del primer PR externo:** verificar que `LICENSE`, `CONTRIBUTING.md`, `NOTICE`, `GOVERNANCE.md`, `CODE_OF_CONDUCT.md` y `SECURITY.md` están publicados y enlazados desde el README. Quedan fuera de esta ADR las comprobaciones de marca/dominio y la titularidad de las cuentas (organización de GitHub/NuGet), que se registrarán en una ADR específica cuando se completen.

## Consecuencias

- Cualquier persona o empresa puede usar Basalto gratis, sin registro ni atribución obligatoria, también en productos propietarios.
- Al no exigir CLA, el proyecto no puede relicenciar colectivamente las contribuciones existentes sin permiso de sus autores; la 0BSD de las versiones publicadas es irrevocable.
- El DCO no es una garantía absoluta contra infracciones, pero distribuye la responsabilidad y deja constancia de la procedencia declarada; la revisión de procedencia sigue siendo responsabilidad de los mantenedores.
- La marca "Basalto" y el logotipo no quedan licenciados por 0BSD; se requiere una política de marca separada.

## Alternativas consideradas

- **Sin `LICENSE`:** todos los derechos reservados; contradice el objetivo de gratuidad de uso.
- **MIT:** añade la obligación de incluir el aviso de copyright y la licencia; válida, pero menos alineada con "sin condiciones".
- **Unlicense/CC0:** la primera tiene menor aceptación corporativa; la segunda no está recomendada para software.
- **CLA obligatorio:** burocrático para una comunidad voluntaria y solo aporta valor si se busca relicenciar.
