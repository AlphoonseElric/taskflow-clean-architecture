# Test Coverage — Backend

## Herramienta

Se usa **Coverlet** (paquete `coverlet.collector`) integrado con el SDK de .NET. No requiere instalación adicional; el paquete ya está declarado en el proyecto de tests.

## Cómo medir el coverage

Desde la carpeta `apps/backend/`:

```bash
dotnet test --collect:"XPlat Code Coverage"
```

El reporte se genera en formato Cobertura XML dentro de `tests/TaskFlow.Tests/TestResults/`.

### Opciones útiles

```bash
# Guardar los resultados en una carpeta específica
dotnet test --collect:"XPlat Code Coverage" --results-directory ./coverage-results

# Ver resumen en consola (requiere ReportGenerator)
dotnet tool install -g dotnet-reportgenerator-globaltool
reportgenerator -reports:"./coverage-results/**/coverage.cobertura.xml" \
                -targetdir:"./coverage-results/html" \
                -reporttypes:Html

# Abrir el informe HTML
open ./coverage-results/html/index.html
```

## Resultados actuales

Medidos el **25 de abril de 2026** con 88 tests, todos en verde.

| Métrica | Valor |
|---|---|
| **Line coverage** | **92.20%** (840 / 911 líneas) |
| **Branch coverage** | **82.74%** (187 / 226 ramas) |
| Tests totales | 88 |
| Fallos | 0 |

### Desglose por capa

| Capa | Lines | Coverage |
|---|---|---|
| Infrastructure | 540 / 542 | ✅ 99.63% |
| Domain | 160 / 172 | ✅ 93.02% |
| Application | 454 / 496 | ✅ 91.53% |
| Api | 216 / 274 | ⚠️ 78.83% |

El bajo porcentaje de la capa Api se debe íntegramente al `GlobalExceptionHandler` (ver gaps abajo); controllers, filtros y mapeo de errores están todos al 95–100%.

### Estado por archivo

| Archivo | Coverage |
|---|---|
| `Infrastructure/**` (todos) | ✅ 96–100% |
| `Domain/Entities/**` | ✅ 100% |
| `Domain/ValueObjects/Email.cs` | ✅ 85% |
| `Domain/Exceptions/DomainErrors.cs` | ✅ 86% — ⚠️ 67% (subclase) |
| `Application/UseCases/**` (handlers) | ✅ 81–100% |
| `Application/Validators/**` | ✅ 100% |
| `Application/DTOs/**` | ✅ 100% |
| `Application/Common/Result<T>` | ✅ 100% |
| `Application/Common/Error.cs` | ⚠️ 69% |
| `Application/Common/Result.cs` (no-genérico) | ❌ 0% |
| `Api/Controllers/AuthController.cs` | ✅ 100% |
| `Api/Controllers/TasksController.cs` | ✅ 100% |
| `Api/Filters/ValidationFilter.cs` | ✅ 97% |
| `Api/Mapping/ErrorResultMapping.cs` | ✅ 95% |
| `Api/Middleware/GlobalExceptionHandler.cs` | ❌ 21–43% |

### Gaps conocidos

| Archivo | Coverage | Motivo |
|---|---|---|
| `Api/Middleware/GlobalExceptionHandler.cs` | ~30% | Los paths de excepción de dominio y de error inesperado no están cubiertos en tests de integración |
| `Application/Common/Result.cs` (no-genérico) | 0% | Tipo auxiliar actualmente no invocado por ningún handler |
| `Application/Common/Error.cs` | 69% | Algunas factory-methods de error (`Forbidden`, `NotFound`, etc.) no se ejercitan por código path |

## Evolución del coverage

| Fecha | Tests | Line coverage | Branch coverage | Notas |
|---|---|---|---|---|
| pre-mejoras | 59 | 64.28% | 43.42% | Solo tests unitarios de Domain, Application e Infrastructure básicos |
| 2026-04-25 v1 | 88 | 91.00% | 82.01% | +29 tests: `HttpContextCurrentUser`, CRUD integración Tasks, validaciones Auth; fix `ValidationFilter` |
| 2026-04-25 v2 | 88 | **92.20%** | **82.74%** | Eliminados `PingController` y `UserRepository.GetByIdAsync` (código sin uso); métricas mejoran al reducirse el denominador |

## Suites de tests

```
tests/TaskFlow.Tests/
├── Unit/
│   ├── Domain/
│   │   ├── EmailTests.cs               (7 tests)
│   │   ├── TaskItemTests.cs            (11 tests)
│   │   └── UserTests.cs                (4 tests)
│   ├── Application/
│   │   ├── CreateTaskHandlerTests.cs   (4 tests)
│   │   ├── DeleteTaskHandlerTests.cs   (3 tests)
│   │   ├── GetTaskByIdHandlerTests.cs  (3 tests)
│   │   ├── GetTasksHandlerTests.cs     (1 test)
│   │   ├── LoginUserHandlerTests.cs    (3 tests)
│   │   ├── RegisterUserHandlerTests.cs (2 tests)
│   │   └── UpdateTaskHandlerTests.cs   (3 tests)
│   └── Infrastructure/
│       ├── BcryptPasswordHasherTests.cs    (4 tests)
│       ├── HttpContextCurrentUserTests.cs  (8 tests)
│       └── JwtTokenGeneratorTests.cs       (4 tests)
└── Integration/
    └── Api/
        ├── AuthControllerTests.cs    (10 tests)
        └── TasksControllerTests.cs   (17 tests)
```

> Los tests de integración arrancan la app completa vía `WebApplicationFactory<Program>` y hacen llamadas HTTP reales contra la base de datos configurada en `appsettings.json`.
