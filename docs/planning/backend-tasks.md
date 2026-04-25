# Backend Implementation Tasks (TDD)

Tasks are ordered to follow the dependency rule bottom-up: Domain first, Presentation last.
Each task begins with writing tests (Red), then the implementation (Green), then cleanup (Refactor).

---

## Phase 0 — Project scaffolding

- [x] Restructured from 13-project multi-assembly layout to 2-project folder-based layout
  - `src/TaskFlow/TaskFlow.csproj` — single Web API (Clean Architecture via folders)
  - `tests/TaskFlow.Tests/TaskFlow.Tests.csproj` — single test project
- [x] Configure `Directory.Build.props` (nullable, warnings-as-errors)
- [x] Configure `Directory.Packages.props` (central package versions)
- [x] Verify `dotnet build` passes with zero warnings

---

## Phase 1 — Domain layer (`Domain/`)

> Goal: pure business rules, zero external dependencies, fully testable in isolation.

- [x] `Entity<TId>` base class (strongly-typed Id wrapper around Guid)
- [x] `Email` value object — validates RFC format with `GeneratedRegex`, implements `IEquatable<T>`
- [x] `TaskItemStatus` enum (`Pending`, `InProgress`, `Done`) — named to avoid conflict with `System.Threading.Tasks.TaskStatus`
- [x] `TaskItem` entity — enforce title length (1–200), status transition rule (`Done` → `Pending` is invalid)
- [x] `User` entity — email, password hash, created at
- [x] `DomainError` hierarchy (base + `InvalidEmailError`, `InvalidTitleError`, `InvalidStatusTransitionError`) + `DomainException`
- [x] **Tests** (`Unit/Domain/`): `TaskItemTests`, `UserTests`, `EmailTests` — 22 tests, all green

---

## Phase 2 — Application layer (`Application/`)

> Goal: use-case handlers with mocked ports; no infra code.

### Common + Ports

- [x] `Result<T>` + `Result` types — `Success` / `Failure(Error)`, implicit conversions
- [x] `Error` value type + `ErrorCodes` string constants
- [x] `ICurrentUser` port (`UserId`, `IsAuthenticated`)
- [x] `IDateTimeProvider` port (`UtcNow`)
- [x] `ITaskRepository` — `GetByIdAsync`, `GetByUserIdAsync`, `CountByUserIdAsync`, `CreateAsync`, `UpdateAsync`, `DeleteAsync`
- [x] `IUserRepository` — `GetByEmailAsync`, `GetByIdAsync`, `CreateAsync`
- [x] `IPasswordHasher` — `Hash(plain)`, `Verify(plain, hash)`
- [x] `IJwtTokenGenerator` — `Generate(user)` → `(string Token, DateTimeOffset ExpiresAt)`

### DTOs

- [x] `TaskResponse`, `PagedResponse<T>`, `AuthTokenResponse`
- [x] `OperationResponse<T>`, `ConfirmationResponse`

### Use-case handlers + validators + tests

- [x] `RegisterUserHandler` + `RegisterUserValidator` + tests
- [x] `LoginUserHandler` + `LoginUserValidator` + tests
- [x] `CreateTaskHandler` + `CreateTaskValidator` + tests
- [x] `GetTasksHandler` + tests (paginated, filter by status)
- [x] `GetTaskByIdHandler` + tests (ownership check → 403)
- [x] `UpdateTaskHandler` + `UpdateTaskValidator` + tests
- [x] `DeleteTaskHandler` + tests (ownership check → 403)

---

## Phase 3 — Infrastructure layer (`Infrastructure/Security/` + `Infrastructure/Services/`)

> Goal: cross-cutting implementations; mostly unit-testable.

- [x] `JwtSettings` POCO + `JwtTokenGenerator` implementation
- [x] `BcryptPasswordHasher` implementation
- [x] `DateTimeProvider` implementation
- [x] `HttpContextCurrentUser` — reads `UserId` claim from `IHttpContextAccessor`
- [x] `InfrastructureDependencyInjection` — JWT bearer auth + service registrations
- [x] **Tests** (`Unit/Infrastructure/`): `JwtTokenGeneratorTests` (4 tests), `BcryptPasswordHasherTests` (4 tests)

---

## Phase 4 — Persistence layer (`Infrastructure/Persistence/`)

> Goal: real SQL against a real Postgres DB, no mocking.

- [x] `INpgsqlConnectionFactory` + `NpgsqlConnectionFactory` implementation
- [x] `PersistenceDependencyInjection` — DbUp runner + repository registrations
- [x] Migration `001_create_users.sql`
- [x] Migration `002_create_tasks.sql`
- [x] `UserMapper` — `NpgsqlDataReader → User`
- [x] `TaskMapper` — `NpgsqlDataReader → TaskItem` (uses `Reconstitute`)
- [x] `UserRepository` implementation (3 methods)
- [x] `TaskRepository` implementation (6 methods + pagination)
- [ ] Seed script `003_seed_demo.sql` (pending — demo@taskflow.dev, 3 tasks, Development only)
- [ ] **Integration tests** (`Integration/Persistence`): `UserRepositoryTests`, `TaskRepositoryTests`
  — use `PostgreSqlContainer` from Testcontainers (requires Docker)

---

## Phase 5 — API layer (`Api/`)

- [x] `Program.cs` composition root — wire all DI extensions (Application, Infrastructure, Persistence)
- [x] Middleware pipeline — CORS, authentication, authorization, global exception handler
- [x] Swagger configuration with JWT bearer scheme and authentication support
- [x] Health check endpoint (`GET /health`)
- [x] `ApplicationDependencyInjection` — registers handlers and validators
- [x] `GlobalExceptionHandler` middleware — maps `DomainException` and unexpected exceptions to `ProblemDetails`
- [x] `ValidationFilter` — endpoint filter for automatic FluentValidation (returns 400)
- [x] `ErrorResultMapping` — `Error.ToActionResult()` maps error codes to correct HTTP status + `ProblemDetails`
- [x] `AuthController` — 2 endpoints:
  - `POST /api/auth/register` → `RegisterUserHandler` (returns 201 / 409)
  - `POST /api/auth/login`    → `LoginUserHandler` (returns 200 / 401)
- [x] `TasksController` — 5 endpoints (all require `[Authorize]`):
  - `GET    /api/tasks`         → `GetTasksHandler` (paginated, filter by status)
  - `GET    /api/tasks/{id}`    → `GetTaskByIdHandler` (ownership-restricted, 403 if not owner)
  - `POST   /api/tasks`         → `CreateTaskHandler` (returns 201)
  - `PUT    /api/tasks/{id}`    → `UpdateTaskHandler` (ownership-restricted)
  - `DELETE /api/tasks/{id}`    → `DeleteTaskHandler` (ownership-restricted)
- [x] `appsettings.json` — complete config shape
- [x] **Integration tests** (`Integration/Api/`): `AuthControllerTests`, `TasksControllerTests`
  — use `TestWebApplicationFactory` with overridden infrastructure services

---

## Phase 6 — Final checks

- [x] Run full test suite: `dotnet test` (unit tests passing, zero failures)
- [x] Check zero build warnings — 0 warnings
- [ ] Add seed script `003_seed_demo.sql` and verify on fresh DB
- [x] Update `Dockerfile` to match new 2-project structure
- [x] Update `docker-compose.yml` to single backend container
- [x] Update `.env.example` — remove `VITE_API_IDENTITY_URL`, rename to `VITE_API_URL`
- [ ] Smoke test with Docker: `docker compose up --build`
- [ ] Full persistence integration tests against real database (Testcontainers)
