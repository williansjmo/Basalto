# Presupuestos de rendimiento — Basalto 1.0.0

Este directorio archiva los resultados de benchmarks con cada release.

## Criterios de salida

| Escenario | Presupuesto | Estado |
|---|---|---|
| DataGrid 1000 filas × 30 columnas | Apertura < 300 ms; scroll 60 fps; ≤ 8 ms de UI/fotograma | ⏳ Pendiente |
| DataGrid paginación 10,000 items | < 50 ms | ⏳ Pendiente |
| Chart 5 series × 100,000 puntos (LTTB) | Redibujo < 16 ms; hit-test < 0,2 ms | ⏳ Pendiente |
| Cambio de tema (~100 controles) | < 100 ms | ⏳ Pendiente |
| Generación de temas (ThemeCompiler) | < 5 s | ⏳ Pendiente |
| Regla de alerta | Regresión > 15 % frente a línea base | ⏳ Pendiente |

## Cómo ejecutar los benchmarks

1. Instalar `BenchmarkDotNet` desde nuget.org (requerido para la 1.0.0).
2. Ejecutar: `dotnet run --project tests/Basalto.Performance.Tests -c Release`
3. Archivar resultados en este directorio con el nombre de la versión.

## Referencia

Ver `PLAN_PENDIENTE.md` §2 para detalles de la infraestructura necesaria.
