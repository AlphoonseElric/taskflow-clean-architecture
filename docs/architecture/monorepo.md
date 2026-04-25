# Monorepo Architecture

## Why a monorepo?

TaskFlow uses a **single repository** for both backend and frontend. The stacks are different
enough (.NET vs Node) that there is no need for Turborepo or Nx. Simple physical separation
under `apps/` is enough to keep concerns isolated while sharing root tooling:
`.gitignore`, `.editorconfig`, `docker-compose.yml`, and environment documentation.

---

## Layout

```
taskflow-clean-architecture/
├── apps/
│   ├── backend/    ← .NET 8 solution (Clean Architecture, folder-based single project)
│   └── frontend/   ← React 18 + Vite (feature-sliced)
├── docs/           ← Architecture, planning, user story
├── .env.example    ← Single source of truth for all environment variables
├── docker-compose.yml
├── .editorconfig
├── .gitignore
└── .gitattributes
```

### `apps/backend/`

Single .NET solution with two projects:
- `src/TaskFlow/` — Web API project with Clean Architecture expressed as folders
- `tests/TaskFlow.Tests/` — single test project for unit and integration tests

See [backend.md](backend.md) for layer details.

### `apps/frontend/`

React SPA scaffolded with Vite. Organized by feature slice instead of component type.
See [frontend.md](frontend.md) for details.

### `docs/`

All project documentation lives here, not scattered in multiple READMEs. The per-app
READMEs link here for the deeper content.

---

## Communication between services

```
Browser
  │
  └── GET /api/* ──► TaskFlow API  :8080
                            │
                     PostgreSQL :5432
```

- The frontend communicates with a single backend API on port 8080.
- Auth (`/api/auth/*`) and Tasks (`/api/tasks/*`) are served by the same process.
- `nginx.conf` (production Docker image) acts as a reverse proxy and serves
  the Vite `dist/` bundle.
- JWT tokens issued by the Auth controller are validated by the same API using
  `JwtBearerMiddleware`.

---

## Environment configuration

All runtime secrets and connection strings are passed via environment variables using
ASP.NET Core's `__` separator convention:

| Variable | Used by |
|---|---|
| `ConnectionStrings__Postgres` | Backend API |
| `Jwt__SecretKey` | Backend API |
| `Jwt__Issuer` | Backend API |
| `Jwt__Audience` | Backend API |
| `Jwt__ExpirationMinutes` | Backend API |
| `VITE_API_URL` | Frontend build |

Copy `.env.example` to `.env` at the root for local + Docker runs. **Never commit `.env`.**

---

## Docker

`docker-compose.yml` runs two containers:

| Container | Port | Notes |
|---|---|---|
| `taskflow-backend` | 8080 | ASP.NET Core API |
| `taskflow-frontend` | 5173 | nginx serves Vite build + proxies `/api/*` |

PostgreSQL is **external** (your own container or cloud instance). Pass its connection
string via `ConnectionStrings__Postgres`. On Mac/Windows use `Host=host.docker.internal`.
