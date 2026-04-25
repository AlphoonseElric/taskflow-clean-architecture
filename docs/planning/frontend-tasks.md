# Frontend Implementation Tasks

Tasks are ordered from project setup through feature delivery.
Each component task should be accompanied by at least one RTL test.

---

## Phase 0 — Project bootstrap

- [x] `npm create vite@latest frontend -- --template react-ts`
- [x] Install and configure Tailwind CSS + PostCSS
- [x] Initialize shadcn/ui (`npx shadcn@latest init`)
- [x] Install TanStack Query v5
- [x] Install React Router v7
- [x] Install React Hook Form + `@hookform/resolvers` + Zod
- [x] Install Lucide React + Sonner
- [x] Install Vitest + `@vitest/ui` + `@testing-library/react` + `@testing-library/jest-dom` + `@testing-library/user-event`
- [x] Install MSW v2
- [x] Configure `vite.config.ts` — path aliases (`@/` → `src/`), test environment (`jsdom`)
- [x] Configure `tsconfig.json` — strict mode, path aliases
- [x] Verify `npm run dev`, `npm test`, `npm run build` all pass

---

## Phase 1 — Types and API client

- [x] Define `types/task.ts` (Task, TaskStatus, CreateTaskDto, UpdateTaskDto)
- [x] Define `types/user.ts` (AuthResponse, LoginDto, RegisterDto)
- [x] `lib/auth/token.ts` — `getToken`, `setToken`, `clearToken`, `isTokenExpired`
- [x] `lib/api/client.ts` — fetch wrapper (JWT header, 401 redirect, ProblemDetails error)
- [x] `lib/api/identity.api.ts` — `login(dto)`, `register(dto)`
- [x] `lib/api/tasks.api.ts` — `getTasks(filter)`, `getTaskById(id)`, `createTask(dto)`, `updateTask(id, dto)`, `deleteTask(id)`
- [x] `lib/utils.ts` — `cn()` helper
- [x] MSW handlers: `test/mocks/handlers.ts` covering all API endpoints
- [x] MSW server setup: `test/mocks/server.ts`
- [x] **Tests**: `client.test.ts` — verify auth header injection and 401 handling

---

## Phase 2 — Auth feature

- [x] `features/auth/schemas/auth.schemas.ts` — Zod schemas (email required, password rules)
- [x] `features/auth/hooks/useAuth.ts` — `useLogin`, `useRegister`, `useLogout` mutations
- [x] `features/auth/components/LoginForm.tsx` — RHF form, Zod validation, inline errors
- [x] `features/auth/components/RegisterForm.tsx`
- [x] `features/auth/pages/LoginPage.tsx` — card layout, link to register
- [x] `features/auth/pages/RegisterPage.tsx` — card layout, link to login
- [x] `app/layout/AuthLayout.tsx` — centered, responsive wrapper
- [x] **Tests**:
  - `LoginForm.test.tsx` — renders, validates, submits, shows API error
  - `RegisterForm.test.tsx` — same pattern
  - `useAuth.test.ts` — stores token on login, clears on logout

---

## Phase 3 — Routing + protected routes

- [x] `app/router.tsx` — React Router config with public + protected routes
- [x] `RequireAuth` component — redirects to `/login` if no valid token
- [x] `app/layout/AppShell.tsx` — header with user email + logout button, nav link to tasks
- [x] `app/providers.tsx` — `QueryClientProvider`, `Toaster`, `BrowserRouter`
- [x] `main.tsx` — mount providers + router
- [x] **Tests**: `RequireAuth.test.tsx` — renders children when authenticated, redirects when not

---

## Phase 4 — Tasks feature

### Hooks

- [x] `features/tasks/hooks/useTasks.ts` — `useQuery` with `['tasks']` key, status filter
- [x] `features/tasks/hooks/useCreateTask.ts` — `useMutation`, invalidate on settle
- [x] `features/tasks/hooks/useUpdateTask.ts` — `useMutation`, invalidate on settle
- [x] `features/tasks/hooks/useDeleteTask.ts` — `useMutation`, invalidate on settle

### Schemas

- [x] `features/tasks/schemas/task.schemas.ts` — Zod schema for task form

### Components

- [x] `TaskStatusBadge.tsx` — color-coded badge per status
- [x] `TaskCard.tsx` — title, description truncated, status badge, due date, edit/delete actions
- [x] `TaskList.tsx` — renders list of `TaskCard`, empty state, loading skeleton
- [x] `TaskForm.tsx` — create + edit mode; fields: title, description, status, dueDate
- [x] `DeleteTaskDialog.tsx` — shadcn AlertDialog, confirm before delete

### Pages

- [x] `TasksPage.tsx` — task list + filter by status dropdown + "New task" button (opens TaskForm in dialog)

### Tests

- [x] `TaskList.test.tsx` — renders tasks, shows empty state
- [x] `TaskForm.test.tsx` — validates, submits create, submits edit
- [x] `DeleteTaskDialog.test.tsx` — cancel keeps task, confirm calls delete
- [x] `TasksPage.test.tsx` — renders list from MSW, create flow, delete flow

---

## Phase 5 — Polish and QA

- [x] Responsive layout check (mobile 375px, tablet 768px, desktop 1280px)
- [x] Loading states — skeleton loaders for task list, disabled submit on mutation pending
- [x] Error states — toast notification on API error, inline form field errors
- [x] Empty state — friendly message + CTA when task list is empty
- [x] 401 auto-redirect works when token expires mid-session
- [x] Accessibility — all interactive elements reachable via keyboard, aria labels on icon buttons

---

## Phase 6 — Final checks

- [x] `npm test` — all 28 tests pass
- [x] `npm run build` — no TypeScript errors, no Vite warnings
- [ ] `npm run preview` — verify production build works
- [ ] Smoke test against live backend (local + Docker)
- [ ] Verify demo credentials pre-fill or are documented on the login page
