# Test Coverage — Backend

## Tool

**Coverlet** (`coverlet.collector` package) integrated with the .NET SDK. No extra installation needed — the package is already declared in the test project.

## How to measure coverage

From the `apps/backend/` folder:

```bash
dotnet test --collect:"XPlat Code Coverage"
```

The report is generated as a Cobertura XML file inside `tests/TaskFlow.Tests/TestResults/`.

### Useful options

```bash
# Save results to a specific folder
dotnet test --collect:"XPlat Code Coverage" --results-directory ./coverage-results

# Generate an HTML report (requires ReportGenerator)
dotnet tool install -g dotnet-reportgenerator-globaltool
reportgenerator -reports:"./coverage-results/**/coverage.cobertura.xml" \
                -targetdir:"./coverage-results/html" \
                -reporttypes:Html

# Open the HTML report
open ./coverage-results/html/index.html
```

## Current results

Measured on **April 25, 2026** with 88 tests, all passing.

| Metric | Value |
|---|---|
| **Line coverage** | **92.20%** (840 / 911 lines) |
| **Branch coverage** | **82.74%** (187 / 226 branches) |
| Total tests | 88 |
| Failures | 0 |

### Breakdown by layer

| Layer | Lines | Coverage |
|---|---|---|
| Infrastructure | 540 / 542 | ✅ 99.63% |
| Domain | 160 / 172 | ✅ 93.02% |
| Application | 454 / 496 | ✅ 91.53% |
| Api | 216 / 274 | ⚠️ 78.83% |

The lower Api percentage is entirely due to `GlobalExceptionHandler` (see gaps below); all controllers, filters, and error mapping are at 95–100%.

### Per-file status

| File | Coverage |
|---|---|
| `Infrastructure/**` (all files) | ✅ 96–100% |
| `Domain/Entities/**` | ✅ 100% |
| `Domain/ValueObjects/Email.cs` | ✅ 85% |
| `Domain/Exceptions/DomainErrors.cs` | ✅ 86% — ⚠️ 67% (subclass) |
| `Application/UseCases/**` (handlers) | ✅ 81–100% |
| `Application/Validators/**` | ✅ 100% |
| `Application/DTOs/**` | ✅ 100% |
| `Application/Common/Result<T>` | ✅ 100% |
| `Application/Common/Error.cs` | ⚠️ 69% |
| `Application/Common/Result.cs` (non-generic) | ❌ 0% |
| `Api/Controllers/AuthController.cs` | ✅ 100% |
| `Api/Controllers/TasksController.cs` | ✅ 100% |
| `Api/Filters/ValidationFilter.cs` | ✅ 97% |
| `Api/Mapping/ErrorResultMapping.cs` | ✅ 95% |
| `Api/Middleware/GlobalExceptionHandler.cs` | ❌ 21–43% |

### Known gaps

| File | Coverage | Reason |
|---|---|---|
| `Api/Middleware/GlobalExceptionHandler.cs` | ~30% | Domain-exception and unexpected-error paths not exercised in integration tests |
| `Application/Common/Result.cs` (non-generic) | 0% | Helper type not currently invoked by any handler |
| `Application/Common/Error.cs` | 69% | Some error factory methods (`Forbidden`, `NotFound`, etc.) not reached through code paths |

## Coverage history

| Date | Tests | Line coverage | Branch coverage | Notes |
|---|---|---|---|---|
| pre-improvements | 59 | 64.28% | 43.42% | Unit tests only: Domain, Application, basic Infrastructure |
| 2026-04-25 v1 | 88 | 91.00% | 82.01% | +29 tests: `HttpContextCurrentUser`, Tasks CRUD integration, Auth validations; fixed `ValidationFilter` wiring |
| 2026-04-25 v2 | 88 | **92.20%** | **82.74%** | Removed `PingController` and `UserRepository.GetByIdAsync` (dead code); denominator shrinks, percentage rises |

## Test suites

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

> Integration tests spin up the full application via `WebApplicationFactory<Program>` and make real HTTP calls against the database configured in `appsettings.json`.
