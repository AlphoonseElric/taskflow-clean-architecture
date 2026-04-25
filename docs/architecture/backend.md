# Backend Architecture

## Clean Architecture Overview

Clean Architecture is expressed via **folders inside a single project**, not as separate
assemblies. This eliminates boilerplate `ProjectReference` chains while keeping the
dependency rule strict through namespacing and code review.

```
┌─────────────────────────────────────────────────┐
│                   Api/                           │
│  Controllers/  Filters/  Mapping/  Middleware/   │
├─────────────────────────────────────────────────┤
│              Infrastructure/                     │
│  Security/  Services/  Configuration/            │
│          Persistence/ (repos + mappers)          │
├─────────────────────────────────────────────────┤
│               Application/                      │
│  UseCases/  Validators/  Interfaces/  DTOs/      │
├─────────────────────────────────────────────────┤
│                  Domain/                         │
│     Entities/  ValueObjects/  Exceptions/        │
└─────────────────────────────────────────────────┘
```

**Dependency Rule (strict, inward-only):**

```
Domain  ◄──  Application  ◄──  Infrastructure
                          ◄──  Api
```

Outer folders know about inner ones. Inner folders never import outer ones.

---

## Layer Responsibilities

### `Domain/` — no external dependencies

The heart of the system. Contains only business concepts, never infrastructure.

```
Domain/
├── Entities/
│   ├── Entity.cs          ← base class with strongly-typed Id (Guid)
│   ├── TaskItem.cs        ← entity (Id, Title, Description, Status, DueDate, UserId)
│   └── User.cs            ← entity (Id, Email, PasswordHash, CreatedAt)
├── ValueObjects/
│   ├── Email.cs           ← RFC-validated, immutable (GeneratedRegex, IEquatable<T>)
│   └── TaskItemStatus.cs  ← enum: Pending | InProgress | Done
└── Exceptions/
    └── DomainErrors.cs    ← DomainError base + typed errors + DomainException
```

**Rules enforced here:**
- An email must be a valid RFC 5321 address — validated inside the value object.
- A task title must be 1–200 characters.
- `TaskItemStatus` transitions are validated — `Done` cannot move back to `Pending`.
- The enum is named `TaskItemStatus` (not `TaskStatus`) to avoid conflict with `System.Threading.Tasks.TaskStatus`.

---

### `Application/` — depends on Domain only

Orchestrates use cases. Defines *what* needs to happen without caring *how* it is stored
or *how* the caller communicates.

```
Application/
├── Common/
│   ├── Result.cs            ← Result<T> / Result — Success / Failure(Error), implicit conversions
│   ├── Error.cs             ← error value type (Code + Message)
│   └── ErrorCodes.cs        ← string constants for error codes
├── Configuration/
│   └── ApplicationDependencyInjection.cs  ← AddApplication() extension
├── DTOs/
│   ├── TaskResponse.cs      ← read model for task data
│   ├── PagedResponse.cs     ← pagination envelope
│   ├── AuthTokenResponse.cs ← JWT token + expiry
│   └── ApiResponses.cs      ← OperationResponse<T>, ConfirmationResponse
├── Interfaces/
│   ├── ICurrentUser.cs      ← port: who is calling? (UserId, IsAuthenticated)
│   ├── IDateTimeProvider.cs ← port: testable clock
│   ├── IJwtTokenGenerator.cs← port: Generate(user) → (Token, ExpiresAt)
│   ├── IPasswordHasher.cs   ← port: Hash(plain) / Verify(plain, hash)
│   ├── ITaskRepository.cs   ← CRUD contract for tasks + pagination
│   └── IUserRepository.cs   ← CRUD contract for users
├── UseCases/
│   ├── CreateTaskCommand.cs + CreateTaskHandler.cs
│   ├── UpdateTaskCommand.cs + UpdateTaskHandler.cs
│   ├── DeleteTaskCommand.cs + DeleteTaskHandler.cs
│   ├── GetTasksQuery.cs     + GetTasksHandler.cs
│   ├── GetTaskByIdQuery.cs  + GetTaskByIdHandler.cs
│   ├── RegisterUserCommand.cs + RegisterUserHandler.cs
│   └── LoginUserCommand.cs    + LoginUserHandler.cs
└── Validators/
    ├── CreateTaskValidator.cs
    ├── UpdateTaskValidator.cs
    ├── RegisterUserValidator.cs
    └── LoginUserValidator.cs
```

**Key decisions:**
- **No MediatR.** Handlers are plain classes registered in DI. Controllers receive them
  via `[FromServices]` on action parameters. The dependency graph stays explicit and
  testable without an additional library.
- **`Result<T>`** pattern instead of throwing exceptions for expected failures (not found,
  validation, unauthorized). Exceptions are reserved for truly unexpected faults.
- **FluentValidation** validators live in `Application/` (not `Api/`), so they can be
  tested independently of HTTP.

---

### `Infrastructure/` — cross-cutting, depends on Application + Domain

Implements Application ports. Split into security/services (cross-cutting) and
persistence (data access).

```
Infrastructure/
├── Security/
│   ├── JwtTokenGenerator.cs    ← implements IJwtTokenGenerator (Microsoft.IdentityModel.Tokens)
│   └── BcryptPasswordHasher.cs ← implements IPasswordHasher (BCrypt.Net-Next)
├── Services/
│   ├── DateTimeProvider.cs     ← implements IDateTimeProvider (wraps DateTime.UtcNow)
│   └── HttpContextCurrentUser.cs ← implements ICurrentUser (reads UserId claim)
├── Persistence/
│   ├── Database/
│   │   ├── INpgsqlConnectionFactory.cs  ← port (defined here, consumed by repos)
│   │   ├── NpgsqlConnectionFactory.cs   ← creates NpgsqlConnection from config
│   │   └── Migrations/
│   │       ├── 001_create_users.sql
│   │       └── 002_create_tasks.sql     ← DbUp versioned scripts (embedded resources)
│   ├── Mappers/
│   │   ├── TaskMapper.cs    ← NpgsqlDataReader → TaskItem (no reflection)
│   │   └── UserMapper.cs    ← NpgsqlDataReader → User
│   └── Repositories/
│       ├── TaskRepository.cs  ← implements ITaskRepository (6 methods + pagination)
│       └── UserRepository.cs  ← implements IUserRepository (3 methods)
└── Configuration/
    ├── JwtSettings.cs                      ← POCO bound to appsettings Jwt section
    ├── InfrastructureDependencyInjection.cs ← AddInfrastructure(IConfiguration)
    └── PersistenceDependencyInjection.cs    ← AddPersistence(IConfiguration) + DbUp runner
```

**Why no Entity Framework / Dapper?**

| Concern | Our approach |
|---|---|
| Query building | Hand-written parameterized SQL in repository methods |
| Object mapping | Manual mappers from `NpgsqlDataReader` (explicit, no reflection) |
| Migrations | DbUp executes `Migrations/*.sql` as embedded resources on startup |
| Transactions | `NpgsqlTransaction` via the connection factory when needed |

---

### `Api/` — composition root and HTTP surface

Thin HTTP layer. Controllers contain no business logic — they delegate directly to handlers.

```
Api/
├── Controllers/
│   ├── AuthController.cs    ← POST /api/auth/register, POST /api/auth/login
│   ├── TasksController.cs   ← CRUD /api/tasks (all [Authorize])
│   └── PingController.cs    ← GET /api/ping/public, GET /api/ping/secure (demo auth)
├── Filters/
│   └── ValidationFilter.cs  ← endpoint filter: runs FluentValidation, returns 400 automatically
├── Mapping/
│   └── ErrorResultMapping.cs ← Error.ToActionResult() → ProblemDetails with correct HTTP status
└── Middleware/
    └── GlobalExceptionHandler.cs ← DomainException + unexpected exception → ProblemDetails
```

`Program.cs` is the single composition root:

```csharp
builder.Services
    .AddApplication()
    .AddInfrastructure(builder.Configuration)
    .AddPersistence(builder.Configuration);
```

---

## Error handling

```
Request
  │
  ├─[Validation error]───────► ValidationFilter → 400 ProblemDetails
  │
  ├─[Handler returns Failure]─► Error.ToActionResult() → 401 / 403 / 404 / 409 ProblemDetails
  │
  └─[Unhandled exception]────► GlobalExceptionHandler → 500 ProblemDetails (no stack trace in prod)
```

**Error code → HTTP status mapping** (in `ErrorResultMapping`):

| Error code | HTTP status |
|---|---|
| `ResourceNotFound` | 404 |
| `ResourceForbidden` | 403 |
| `AuthInvalidCredentials` | 401 |
| `AuthEmailAlreadyExists` | 409 |
| _(anything else)_ | 400 |

---

## Authentication flow

```
1. POST /api/auth/register → RegisterUserHandler → BCrypt hash → persists user
2. POST /api/auth/login    → LoginUserHandler → BCrypt verify → JwtTokenGenerator → returns JWT
3. Client sends            → Authorization: Bearer <token>
4. JwtBearerMiddleware     → validates signature, issuer, audience, expiry
5. ICurrentUser            → reads UserId claim from HttpContext.User
```

---

## Database schema (v1)

```sql
-- users table
CREATE TABLE users (
    id            UUID PRIMARY KEY DEFAULT gen_random_uuid(),
    email         VARCHAR(320) NOT NULL UNIQUE,
    password_hash TEXT NOT NULL,
    created_at    TIMESTAMPTZ NOT NULL DEFAULT NOW()
);

-- tasks table
CREATE TABLE tasks (
    id          UUID PRIMARY KEY DEFAULT gen_random_uuid(),
    user_id     UUID NOT NULL REFERENCES users(id) ON DELETE CASCADE,
    title       VARCHAR(200) NOT NULL,
    description TEXT,
    status      VARCHAR(20) NOT NULL DEFAULT 'Pending',
    due_date    TIMESTAMPTZ,
    created_at  TIMESTAMPTZ NOT NULL DEFAULT NOW(),
    updated_at  TIMESTAMPTZ NOT NULL DEFAULT NOW()
);
```

---

## Testing strategy (TDD order)

All tests live in a single project `tests/TaskFlow.Tests/`, organized by type and layer:

| Folder | What is tested | Tools |
|---|---|---|
| `Unit/Domain/` | Entities, value objects, domain errors | xUnit + FluentAssertions |
| `Unit/Application/` | Use-case handlers (ports mocked) | xUnit + NSubstitute |
| `Unit/Infrastructure/` | JwtTokenGenerator, BcryptPasswordHasher | xUnit + NSubstitute |
| `Integration/Api/` | HTTP endpoints end-to-end | WebApplicationFactory |

Integration tests use `TestWebApplicationFactory` to override infrastructure services
with test doubles so no real database is required for the API tests.
