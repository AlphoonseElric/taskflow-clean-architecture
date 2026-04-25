# User Story — TaskFlow

## Persona

**Alex**, a project manager who juggles multiple client engagements simultaneously.
Alex needs a simple, reliable tool to keep personal task lists organized across different
projects without relying on heavy enterprise software.

---

## Informal User Story

> **As** a busy professional juggling multiple projects,
> **I want** to register an account, log in securely, and manage a personal list of tasks
> (create, view, update status, set due dates, delete),
> **so that** I can keep my commitments organized in one place and never miss a deadline.

---

## Acceptance Criteria

| # | Criterion |
|---|---|
| AC-01 | I can register with a unique email address and a password (min 8 chars, at least one uppercase, one digit). |
| AC-02 | Passwords are stored hashed — never in plain text. |
| AC-03 | I can log in with my email and password and receive a JWT access token. |
| AC-04 | The JWT is valid for a configurable period (default 60 min). |
| AC-05 | While authenticated, I can create a task with: `title` (required), `description` (optional), `status` (`Pending` / `InProgress` / `Done`), and `dueDate`. |
| AC-06 | I can retrieve a paginated list of my own tasks, with optional filters by `status`. |
| AC-07 | I can retrieve a single task by its ID (my tasks only). |
| AC-08 | I can update any field of a task (my tasks only). |
| AC-09 | I can delete a task (my tasks only). |
| AC-10 | Requests to task endpoints without a valid JWT return **401 Unauthorized**. |
| AC-11 | Attempting to access another user's tasks returns **403 Forbidden**. |
| AC-12 | Validation errors return **400 Bad Request** with a machine-readable `ProblemDetails` body. |
| AC-13 | A demo user (`demo@taskflow.dev` / `Demo123!`) with 3 sample tasks exists on a fresh database. |
| AC-14 | The frontend displays task list, allows creating/editing/deleting tasks, and shows auth errors inline. |

---

## Out of Scope (v1)

- Task sharing / collaboration between users
- Email verification
- OAuth / social login
- File attachments
- Real-time updates (WebSockets)
- Mobile native apps

---

## Domain Glossary

| Term | Definition |
|---|---|
| **Task** | A unit of work with a title, optional description, status, and optional due date. Belongs to exactly one user. |
| **User** | A registered account identified by email. Owns zero or more tasks. |
| **Status** | Lifecycle state of a task: `Pending` → `InProgress` → `Done`. |
| **JWT** | JSON Web Token used as a bearer token for authenticated requests. |
