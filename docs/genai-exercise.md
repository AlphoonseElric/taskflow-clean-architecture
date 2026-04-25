# GenAI Exercise — TaskFlow API Scaffold

> This document addresses the GenAI tools section of the technical exercise.
> It captures the actual prompts, the planning iteration, and the validation
> process applied throughout the implementation of TaskFlow.

---

## Tool Used

**Claude Code (Anthropic)** — CLI agent running inside VS Code.
Used for planning, scaffolding, code review, and architecture validation.

---

## Workflow Overview

The process followed a deliberate plan-first, code-second loop:

```
┌─────────────────────────────────────────────────────────────────┐
│  1. PROMPT                                                       │
│     Provide full context. Ask for a plan only — no code yet.    │
│     Instruct the LLM to ask clarifying questions first.         │
└───────────────────────────┬─────────────────────────────────────┘
                            │
                            ▼
┌─────────────────────────────────────────────────────────────────┐
│  2. Q&A                                                          │
│     LLM raises ambiguities (layer boundaries, auth strategy,    │
│     test scope). User answers each one before proceeding.       │
└───────────────────────────┬─────────────────────────────────────┘
                            │
                            ▼
┌─────────────────────────────────────────────────────────────────┐
│  3. PLAN APPROVAL                                                │
│     LLM produces a phased plan (Domain → Application →          │
│     Infrastructure → Persistence → API). User reviews and       │◄──┐
│     approves or requests changes.                               │   │
└───────────────────────────┬─────────────────────────────────────┘   │
                            │                                          │
                            ▼                                          │
┌─────────────────────────────────────────────────────────────────┐   │
│  4. TASK FILES GENERATED                                         │   │
│     Approved plan is written to markdown task files:            │   │
│     docs/planning/backend-tasks.md                              │   │
│     docs/planning/frontend-tasks.md                             │   │
│     Each task follows Red → Green → Refactor (TDD).            │   │
└───────────────────────────┬─────────────────────────────────────┘   │
                            │                                          │
                            ▼                                          │
┌─────────────────────────────────────────────────────────────────┐   │
│  5. REFINEMENT                                                   │   │
│     A second LLM pass reviews the task files: catches gaps,     │   │
│     marks open items ([ ]), and aligns acceptance criteria.     │   │
└───────────────────────────┬─────────────────────────────────────┘   │
                            │                                          │
                            ▼                                          │
┌─────────────────────────────────────────────────────────────────┐   │
│  6. IMPLEMENTATION + VALIDATION                                  │   │
│     Code generated task by task. Each task: write failing test  │   │
│     first, implement until green, then review output.           │   │
│                                                                  │   │
│     New scope / requirement change / failed assumption?         ├───┘
│     → loop back to Step 1 or Step 3 with updated context.      │
└─────────────────────────────────────────────────────────────────┘
```

---

## Step 1 — Initial Prompt (Plan Only)

```
Context:
  - .NET 8 ASP.NET Core Web API
  - Clean Architecture: Domain / Application / Infrastructure / Persistence / Presentation
  - No Entity Framework, no Dapper, no MediatR
  - Data access via raw ADO.NET with Npgsql
  - JWT authentication (tokens issued by this same API)
  - Result<T> pattern for error handling (no exceptions for expected failures)
  - FluentValidation in the Application layer
  - xUnit + NSubstitute for unit tests
  - TDD: every implementation task must be preceded by a failing test

Goal:
  Design a RESTful API for a task management system:
    - CRUD for tasks (title, description, status, due_date)
    - Tasks are owned by a user
    - Auth: register + login endpoints returning a JWT

Instructions:
  DO NOT generate any code yet.
  1. If anything in this spec is ambiguous or under-specified, ask me now.
  2. Once I answer, produce a phased implementation plan ordered bottom-up
     (Domain first, API last).
  3. Each phase should list concrete tasks with a TDD note (test first, then impl).
  4. After I approve the plan, generate it as a markdown checklist file.
```

---

## Step 2 — Clarifying Q&A (representative sample)

> The LLM raised the following before generating any plan:

| Question | Answer given |
|---|---|
| Should the Identity (auth) be a separate service or part of this API? | Same API — one backend, `/api/auth/register` and `/api/auth/login` |
| What status values are valid for a task? | `Pending`, `InProgress`, `Done` |
| Should status transitions be enforced (e.g. can't revert Done → Pending)? | Yes, enforce in the Domain layer |
| Ownership checks: 404 or 403 when accessing another user's task? | Always 403 — returning 404 leaks task existence |
| Integration tests against a real DB or mocked repositories? | Real DB via Testcontainers for persistence; mocked ports for application-layer tests |
| Frontend scope? | React + TypeScript SPA; separate task file needed |

---

## Step 3 — Plan Approval

After the Q&A the LLM produced a phased backend plan and a frontend plan.
Both were reviewed, small adjustments were made (e.g., clarifying that
`TaskItemStatus` must avoid the `System.Threading.Tasks.TaskStatus` name clash),
and then approved.

---

## Step 4 — Task Files Generated

The approved plans were written to:

- [`docs/planning/backend-tasks.md`](planning/backend-tasks.md) — 6 phases, ordered Domain → Application → Infrastructure → Persistence → API → Final checks. Every task carries an implicit Red/Green/Refactor cycle.
- [`docs/planning/frontend-tasks.md`](planning/frontend-tasks.md) — 6 phases, ordered bootstrap → types → auth → routing → tasks feature → QA.

Each checkbox represents one unit of work that begins with a failing test.

---

## Step 5 — Refinement Pass

A second prompt asked the LLM to review the task files for gaps:

```
Review docs/planning/backend-tasks.md and docs/planning/frontend-tasks.md.
Identify:
  - Tasks that are missing test coverage notes
  - Open items that should be marked [ ] not [x]
  - Dependencies between tasks that are out of order
  - Any edge cases (auth, ownership, validation) not yet covered
Do not generate code — produce a diff of suggested changes to the task files.
```

Gaps found and corrected in that pass:

- Seed script `003_seed_demo.sql` was unplanned — added as pending item.
- Persistence integration tests (Testcontainers) were listed as done but Docker dependency not yet verified — reverted to `[ ]`.
- Frontend smoke test against live backend was missing — added to Phase 6.
- `npm run preview` step was absent — added.

---

## Step 6 — Implementation Sample

> Full code is in `apps/backend/src/`. Below is a representative excerpt
> generated task-by-task after the plan was in place.

**`TasksController.cs` (generated, then reviewed):**

```csharp
[ApiController]
[Route("api/[controller]")]
[Authorize]
public sealed class TasksController : ControllerBase
{
    private readonly CreateTaskHandler _createTaskHandler;
    private readonly GetTasksHandler   _getTasksHandler;
    // ... other handlers injected

    [HttpPost]
    public async Task<IActionResult> Create(
        [FromBody] CreateTaskCommand command,
        CancellationToken ct)
    {
        var result = await _createTaskHandler.HandleAsync(command, ct);
        return result.IsSuccess
            ? CreatedAtAction(nameof(GetById), new { id = result.Value.Id }, result.Value)
            : result.Error.ToActionResult();
    }
    // ...
}
```

**`CreateTaskHandler.cs` (generated, then reviewed):**

```csharp
public sealed class CreateTaskHandler
{
    private readonly ITaskRepository   _tasks;
    private readonly ICurrentUser      _currentUser;
    private readonly IDateTimeProvider _clock;

    public async Task<Result<TaskDto>> HandleAsync(
        CreateTaskCommand command,
        CancellationToken ct)
    {
        var task = TaskItem.Create(
            title:       command.Title,
            description: command.Description,
            status:      TaskItemStatus.Pending,
            dueDate:     command.DueDate,
            userId:      _currentUser.UserId);

        await _tasks.CreateAsync(task, ct);
        return Result.Success(TaskDto.FromDomain(task));
    }
}
```

---

## Validation

1. **Dependency rule** — verified generated files only import from the same layer or below. Caught one instance where the handler imported a Npgsql type directly; moved to Persistence, replaced with `ITaskRepository` port.

2. **Compilation** — ran `dotnet build` immediately; two nullability warnings in the generated handler (uninitialized properties). Added `required` / `init` modifiers.

3. **TDD verification** — wrote failing tests first (`CreateTaskHandlerTests`), then checked the generated handler made them green. The handler was missing the `DueDate` future-date rule; enforced inside `CreateTaskValidator`.

4. **Error path** — the generated controller had `return BadRequest(...)` inline, bypassing the global exception handler. Replaced with `result.Error.ToActionResult()`.

5. **SQL injection audit** — reviewed every Npgsql repository method to confirm parameterized queries (no string interpolation in SQL).

---

## Corrections Made

| Issue | AI output | My fix |
|---|---|---|
| Handler imported Npgsql type | `using Npgsql;` in Application layer | Replaced with `ITaskRepository` port |
| Null-safety warning | `string Title;` (no init) | `string Title { get; init; }` |
| Inline error response in controller | `return BadRequest(error.Message)` | `return error.ToActionResult()` via extension |
| No domain validation in Create | Task accepted any title length | `TaskItem.Create()` factory enforces 1–200 char rule |
| Missing `[ProducesResponseType]` | No Swagger response metadata | Added 201 / 400 / 401 / 403 / 404 attributes |

---

## Edge Cases, Auth, and Validations

- **Ownership enforcement** — handlers check `task.UserId == _currentUser.UserId`; mismatch returns `Result.Failure(ForbiddenError)` → 403.
- **Not found vs forbidden** — 404 would leak task existence; handlers return 403 for ownership failures.
- **Expired JWT** — validated by JWT bearer middleware before reaching the controller; returns 401 automatically.
- **Duplicate email** — `RegisterUserHandler` calls `IUserRepository.ExistsByEmailAsync` before inserting; returns `Result.Failure(ConflictError)` → 409.
- **Empty title** — FluentValidation rule in `CreateTaskValidator` returns 400 with field-level `ProblemDetails.errors` map.
- **Past due dates** — `CreateTaskValidator` rejects `dueDate` in the past (application-layer rule, not domain, so it can be relaxed per business need).
- **Invalid status transition** — `Done → Pending` blocked in the Domain layer; returns `InvalidStatusTransitionError` → 422.
