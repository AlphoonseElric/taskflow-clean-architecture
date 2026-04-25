# TaskFlow Backend

.NET 8 solution following Clean Architecture. Clean Architecture layers are expressed
as **folders inside a single Web API project** — no per-layer assemblies, no MediatR.
Data access uses raw ADO.NET (Npgsql) — no ORM.

See [architecture doc](../../docs/architecture/backend.md) for layer details.

---

## Solution structure

```
src/
  TaskFlow/                        ← single Web API project (TaskFlow.csproj)
    Api/
      Controllers/                 ← AuthController, TasksController, PingController
      Filters/                     ← ValidationFilter (FluentValidation endpoint filter)
      Mapping/                     ← ErrorResultMapping (Error → IActionResult)
      Middleware/                  ← GlobalExceptionHandler
    Application/
      Common/                      ← Result<T>, Error, ErrorCodes
      Configuration/               ← ApplicationDependencyInjection
      DTOs/                        ← TaskResponse, PagedResponse, AuthTokenResponse, ApiResponses
      Interfaces/                  ← ICurrentUser, IDateTimeProvider, IJwtTokenGenerator,
      │                               IPasswordHasher, ITaskRepository, IUserRepository
      UseCases/                    ← Commands/Queries + Handlers (one file each)
      Validators/                  ← FluentValidation validators
    Domain/
      Entities/                    ← Entity<TId>, TaskItem, User
      Exceptions/                  ← DomainErrors + DomainException hierarchy
      ValueObjects/                ← Email (RFC-validated), TaskItemStatus enum
    Infrastructure/
      Configuration/               ← InfrastructureDependencyInjection, PersistenceDependencyInjection, JwtSettings
      Persistence/
        Database/                  ← INpgsqlConnectionFactory, NpgsqlConnectionFactory
        Database/Migrations/       ← DbUp versioned SQL scripts (embedded resources)
        Mappers/                   ← TaskMapper, UserMapper (NpgsqlDataReader → entity)
        Repositories/              ← TaskRepository, UserRepository
      Security/                    ← JwtTokenGenerator, BcryptPasswordHasher
      Services/                    ← DateTimeProvider, HttpContextCurrentUser
    GlobalUsings.cs
    Program.cs                     ← composition root
tests/
  TaskFlow.Tests/                  ← single test project (TaskFlow.Tests.csproj)
    Unit/
      Domain/                      ← EmailTests, TaskItemTests, UserTests
      Application/                 ← handler tests (all use cases covered)
      Infrastructure/              ← JwtTokenGeneratorTests, BcryptPasswordHasherTests
    Integration/
      Api/                         ← AuthControllerTests, TasksControllerTests
      TestWebApplicationFactory.cs ← WebApplicationFactory with in-memory overrides
```

---

## Prerequisites

- .NET 8 SDK
- PostgreSQL 16 (existing container or local install)

---

## Configuration

Copy `.env.example` to `.env` and fill in the values:

```bash
cp .env.example .env
```

| Variable | Description |
|---|---|
| `ConnectionStrings__Postgres` | Npgsql connection string to your Postgres instance |
| `Jwt__SecretKey` | Random 32+ char secret for signing JWTs |
| `Jwt__Issuer` | JWT issuer claim (default: `TaskFlow`) |
| `Jwt__Audience` | JWT audience claim (default: `TaskFlow.Clients`) |
| `Jwt__ExpirationMinutes` | Token lifetime (default: `60`) |

Secrets set in `.env` are loaded via `DotNetEnv` in Development, or via OS env vars
in production / Docker.

---

## Running locally

```bash
dotnet run --project src/TaskFlow
```

Swagger UI → http://localhost:8080/swagger

---

## Running tests

```bash
# All tests (unit + integration)
dotnet test

# Unit tests only
dotnet test --filter "FullyQualifiedName~Unit"

# Integration tests only (requires network access to spin up test doubles)
dotnet test --filter "FullyQualifiedName~Integration"
```

---

## Database migrations

DbUp runs automatically on startup. Migration scripts live in:

```
src/TaskFlow/Infrastructure/Persistence/Database/Migrations/*.sql
```

Scripts are embedded resources and run in filename order (`001_...`, `002_...`).
Once applied, a migration is never re-run (DbUp tracks applied scripts in a `schemaversions` table).

---

## Seed data

In `Development` environment the demo user and sample tasks are created by migration
`003_seed_demo.sql` (pending implementation).

| Field | Value |
|---|---|
| Email | demo@taskflow.dev |
| Password | Demo123! |

---

## API endpoints

All endpoints are served by a single API (port 8080).

### Auth

| Method | Path | Auth | Description |
|---|---|---|---|
| POST | `/api/auth/register` | — | Register new user (returns 201 / 409) |
| POST | `/api/auth/login` | — | Login → JWT (returns 200 / 401) |

### Tasks

| Method | Path | Auth | Description |
|---|---|---|---|
| GET | `/api/tasks` | Bearer | List tasks (filter by status, pagination) |
| GET | `/api/tasks/{id}` | Bearer | Get single task (403 if not owner) |
| POST | `/api/tasks` | Bearer | Create task (returns 201) |
| PUT | `/api/tasks/{id}` | Bearer | Update task (ownership-restricted) |
| DELETE | `/api/tasks/{id}` | Bearer | Delete task (ownership-restricted) |

### Misc

| Method | Path | Auth | Description |
|---|---|---|---|
| GET | `/api/ping/public` | — | Health/demo (no auth) |
| GET | `/api/ping/secure` | Bearer | Health/demo (requires JWT) |
| GET | `/health` | — | Health check endpoint |
