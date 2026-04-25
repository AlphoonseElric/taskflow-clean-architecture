# TaskFlow — Gaps & Pending Tasks

Analysis date: 2026-04-25  
Last updated:  2026-04-25 (all P0–P2 gaps resolved)  
Based on: .NET Technical Interview Exercise requirements

---

## Requirement Coverage Summary

| # | Requirement | Status |
|---|---|---|
| 1 | Database with ≥ 2 tables, UUID PKs | ✅ Done |
| 2 | No EF / Dapper / MediatR | ✅ Done |
| 3 | CRUD API endpoints (correct HTTP verbs) | ✅ Done |
| 4 | Auth API (register, login, JWT) | ✅ Done |
| 5 | Authorized + non-authorized endpoints | ✅ Done |
| 6 | Data access layer (raw ADO.NET) | ✅ Done |
| 7 | Business logic layer (independent of data/API) | ✅ Done |
| 8 | Unit tests — Domain layer | ✅ Done (22 tests) |
| 9 | Unit tests — Application layer | ✅ Done (19 tests) |
| 10 | Unit tests — Infrastructure layer | ✅ Done (16 tests) |
| 11 | Integration tests — API layer | ✅ Done (30 tests) |
| 12 | Integration tests — Data access layer | ✅ Done (10 tests, Testcontainers) |
| 13 | Clean Architecture with strict dependency rule | ✅ Done |
| 14 | Frontend framework (React) with CRUD | ✅ Done |
| 15 | Responsive and user-friendly UI | ✅ Done |
| 16 | Structured frontend code | ✅ Done |
| 17 | README with setup instructions | ✅ Done |
| 18 | Seeded demo credentials | ✅ Done (`003_seed_demo.sql`) |
| 19 | GenAI exercise document | ✅ Done |

---

## Resolved Issues

### ✅ P0 — `003_seed_demo.sql` created

File: `apps/backend/src/TaskFlow/Infrastructure/Persistence/Database/Migrations/003_seed_demo.sql`

Creates `demo@taskflow.dev` (BCrypt hash of `Demo123!`) with 3 sample tasks
(Pending, InProgress, Done). Idempotent via `ON CONFLICT DO NOTHING`.

Also added `.WithVariablesDisabled()` to the DbUp runner in `PersistenceDependencyInjection.cs`
to prevent the `$` signs in the BCrypt hash from being misinterpreted as variable placeholders.

---

### ✅ P1 — Persistence integration tests added

Files:
- `tests/TaskFlow.Tests/Integration/Persistence/DatabaseFixture.cs` — shared Testcontainers PostgreSQL fixture
- `tests/TaskFlow.Tests/Integration/Persistence/UserRepositoryTests.cs` — 3 tests
- `tests/TaskFlow.Tests/Integration/Persistence/TaskRepositoryTests.cs` — 7 tests

Run with Docker available: `dotnet test --filter "Integration.Persistence"`

---

### ✅ P2 — MSW handlers completed

File: `apps/frontend/src/test/mocks/handlers.ts`

Added handlers for:
- `POST /api/tasks` → 201 with `{ id, message }`
- `PUT /api/tasks/:id` → 200 with `{ success, message }`
- `DELETE /api/tasks/:id` → 200 with `{ success, message }`
- `GET /api/tasks/:id` → 200 with task object

---

### ✅ P2 — TasksPage tests expanded

File: `apps/frontend/src/features/tasks/pages/TasksPage.test.tsx`

Added 5 tests: renders list, shows New Task button, opens create dialog, create task closes
dialog on success, delete icon opens confirm dialog, cancel closes confirm dialog.

Also added `test` script to `package.json`.

---

### ✅ P2 — GlobalExceptionHandler bug fixed + tests added

**Bug fixed**: The middleware had `catch (DomainException) { throw; }` before the general
`catch (Exception)`, making the `DomainException` case in `HandleExceptionAsync` unreachable
dead code. Removed the re-throw so `DomainException` is now properly converted to a 400
response.

File: `tests/TaskFlow.Tests/Integration/Api/GlobalExceptionHandlerTests.cs` — 3 tests:
unhandled exception → 500, normal request passes through, DomainException → 400.

---

### ✅ P3 — frontend-tasks.md updated

All completed items marked with `[x]`.

---

## Remaining (Optional / Operational)

| Item | Notes |
|---|---|
| Docker smoke test | Run `docker compose up --build` and verify end-to-end with demo credentials |
| `npm run preview` | Verify production build against live backend |
| Demo credentials hint on login page | Optional UX improvement: pre-fill email input |

---

## Test Suite Summary (2026-04-25)

### Backend

| Suite | Tests | Result |
|---|---|---|
| Unit / Domain | 22 | ✅ Pass |
| Unit / Application | 19 | ✅ Pass |
| Unit / Infrastructure | 16 | ✅ Pass |
| Integration / API | 30 | ✅ Pass |
| Integration / Persistence | 10 | ✅ Pass (requires Docker) |
| **Total** | **97** | **0 failures** |

### Frontend

| Suite | Tests | Result |
|---|---|---|
| lib/api/client | 2 | ✅ Pass |
| auth/hooks | 3 | ✅ Pass |
| auth/components | 6 | ✅ Pass |
| tasks/components | 7 | ✅ Pass |
| tasks/pages | 6 | ✅ Pass |
| app/routes | 2 | ✅ Pass |
| misc | 2 | ✅ Pass |
| **Total** | **28** | **0 failures** |
