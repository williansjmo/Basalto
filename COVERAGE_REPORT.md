# Reporte de cobertura de pruebas — Basalto.Core

Fecha: 2026-12-24
Comando: `dotnet test tests/Basalto.Core.Tests -c Release --collect:"XPlat Code Coverage"`

## Resultado general

| Métrica | Valor | Umbral 1.0.0 | Estado |
|---------|-------|--------------|--------|
| Cobertura de líneas | **94.09%** | ≥ 90% | ✅ Cumplido |
| Cobertura de ramas | **91.29%** | — | — |
| Líneas cubiertas | 4,860 / 5,165 | — | — |
| Ramas cubiertas | 2,328 / 2,550 | — | — |
| Tests ejecutados | 904 | — | ✅ Todas pasan |

## Clases con cobertura de líneas menor (candidatos a mejorar)

| Clase | Archivo | Cobertura | Complejidad |
|-------|---------|-----------|-------------|
| `EditableCollectionDataProvider<T>` | `Data\EditableCollectionDataProvider.cs` | 61.72% | 126 |
| `ContrastAudit/Rule` | `Theming\ContrastAudit.cs` | 66.66% | 6 |
| `GridDataEngine<T>` | `Data\GridDataEngine.cs` | 73.75% | 73 |

Estas clases son críticas para DataGrid (edición/filtro) y auditoría de contraste. Mejorar su cobertura daría más margen por encima del umbral del 90%.

## Cómo verificar la cobertura

```powershell
dotnet test tests/Basalto.Core.Tests/Basalto.Core.Tests.csproj -c Release --collect:"XPlat Code Coverage" --results-directory ./coverage-results
```

El reporte se genera en `coverage-results/<guid>/coverage.cobertura.xml`.
