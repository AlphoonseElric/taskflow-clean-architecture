# TaskFlow

A personal task management application for busy professionals juggling multiple projects.
Built with **Clean Architecture** and **TDD** principles.

## User Story

**As** a busy professional juggling multiple projects,  
**I want** to register, log in, and manage a personal task list (create, update, delete, filter by status),  
**so that** I can keep my commitments organized in one place and never miss a deadline.

📖 **[View full User Story](docs/user-story.md)** — personas, acceptance criteria, domain glossary

---

## Tech Stack

| Layer | Tech |
|---|---|
| Backend | ASP.NET Core 8 + ADO.NET (no ORM) + PostgreSQL 16 |
| Frontend | React 18 + Vite + TypeScript |
| State | TanStack Query (server) + React Hook Form + Zod |
| UI | Tailwind CSS + shadcn/ui |
| Auth | JWT + BCrypt |
| Tests | xUnit / Vitest + MSW |

---

## Quick Start

### Prerequisites
- .NET 8+, Node.js 20+, PostgreSQL 16

### Local

```bash
git clone <repo-url> && cd taskflow-clean-architecture

# Backend
cp apps/backend/.env.example apps/backend/.env
# Edit .env: set ConnectionStrings__Postgres and Jwt__SecretKey
cd apps/backend && dotnet run --project src/TaskFlow

# Frontend (new terminal)
cd apps/frontend && npm install && npm run dev
```

Frontend: http://localhost:5173 | Backend API: http://localhost:5000

### Docker

```bash
cp .env.example .env && docker compose up --build
```

---

## Demo Account

- Email: `demo@taskflow.dev`
- Password: `Demo123!`

---

## Documentation

- [Backend architecture](docs/architecture/backend.md)
- [Frontend architecture](docs/architecture/frontend.md)
- [User story](docs/user-story.md)
- [Test coverage](docs/testing/coverage.md)
- [GenAI exercise](docs/genai-exercise.md) — prompts, planning workflow, and AI validation process used to scaffold this project
