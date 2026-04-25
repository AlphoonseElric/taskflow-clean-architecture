# Frontend Architecture

## Stack

| Concern | Library | Why |
|---|---|---|
| Framework | React 18 + TypeScript | Industry standard, strict typing |
| Build | Vite 5 | Fast HMR, native ESM, excellent TS support |
| Routing | React Router v6 | Declarative nested routes, loader API |
| Server state | TanStack Query v5 | Cache, background refresh, optimistic updates |
| UI state | Zustand (if needed) | Minimal API, no boilerplate; avoids Redux for simple state |
| Forms | React Hook Form + Zod | Uncontrolled forms, schema-first validation, tiny bundle |
| Styling | Tailwind CSS + shadcn/ui | Utility-first, accessible Radix primitives, no runtime CSS |
| HTTP client | Fetch wrapper (custom) | No external dep, JWT injection, 401 redirect built-in |
| Icons | Lucide React | Consistent, tree-shakeable |
| Notifications | Sonner | Minimal toast library |
| Testing | Vitest + RTL + MSW | Fast, Jest-compatible, browser-layer mocking |

---

## Folder structure (feature-sliced)

```
src/
├── app/
│   ├── router.tsx          ← React Router config (public + protected routes)
│   ├── providers.tsx        ← QueryClient, Toaster, Zustand providers
│   └── layout/
│       ├── AppShell.tsx     ← authenticated shell (sidebar + header)
│       └── AuthLayout.tsx   ← unauthenticated wrapper (centered card)
├── features/
│   ├── auth/
│   │   ├── components/
│   │   │   ├── LoginForm.tsx
│   │   │   └── RegisterForm.tsx
│   │   ├── hooks/
│   │   │   └── useAuth.ts   ← login/register/logout mutations + token storage
│   │   ├── schemas/
│   │   │   └── auth.schemas.ts  ← Zod schemas for login + register forms
│   │   └── pages/
│   │       ├── LoginPage.tsx
│   │       └── RegisterPage.tsx
│   └── tasks/
│       ├── components/
│       │   ├── TaskList.tsx
│       │   ├── TaskCard.tsx
│       │   ├── TaskForm.tsx     ← create + edit (same form, different mode)
│       │   ├── TaskStatusBadge.tsx
│       │   └── DeleteTaskDialog.tsx
│       ├── hooks/
│       │   ├── useTasks.ts      ← useQuery: paginated task list
│       │   ├── useCreateTask.ts ← useMutation: optimistic add
│       │   ├── useUpdateTask.ts ← useMutation: optimistic update
│       │   └── useDeleteTask.ts ← useMutation: optimistic remove
│       ├── schemas/
│       │   └── task.schemas.ts  ← Zod schemas for task form
│       └── pages/
│           ├── TasksPage.tsx    ← list + create
│           └── TaskDetailPage.tsx ← edit + delete
├── components/
│   └── ui/                 ← shadcn/ui generated components (Button, Input, etc.)
├── lib/
│   ├── api/
│   │   ├── client.ts        ← fetch wrapper: base URL, auth header, error handling
│   │   ├── tasks.api.ts     ← typed API calls for tasks
│   │   └── identity.api.ts  ← typed API calls for register/login
│   ├── auth/
│   │   └── token.ts         ← localStorage JWT read/write/clear
│   └── utils.ts             ← cn() (clsx + tailwind-merge) and misc helpers
├── types/
│   ├── task.ts              ← Task, CreateTaskDto, UpdateTaskDto, TaskStatus
│   └── user.ts              ← User, LoginDto, RegisterDto, AuthResponse
└── test/
    ├── setup.ts             ← Vitest + RTL setup
    └── mocks/
        ├── handlers.ts      ← MSW request handlers (tasks + identity)
        └── server.ts        ← MSW Node server for Vitest
```

---

## Routing

```
/                   → redirect to /tasks (if authenticated) or /login
/login              → LoginPage        (public)
/register           → RegisterPage     (public)
/tasks              → TasksPage        (protected)
/tasks/:id          → TaskDetailPage   (protected)
```

**Protected routes** are wrapped in a `<RequireAuth>` component that reads the JWT from
`localStorage` and redirects to `/login` if absent or expired.

---

## State management

```
Server state (TanStack Query)
  ├── tasks list         → ['tasks']       key
  ├── single task        → ['tasks', id]   key
  └── current user       → ['me']          key (resolved from JWT, not a server call)

UI state (local React state)
  ├── dialog open/closed
  └── filter/sort values

Auth state (localStorage + Zustand)
  └── JWT access token   → read on app init, cleared on logout
```

TanStack Query handles **all** caching, background refetch, loading/error states, and
optimistic updates. Zustand is only added if global UI state becomes complex enough to
warrant it.

---

## API client

`src/lib/api/client.ts` is a thin wrapper around the native `fetch` API:

```typescript
// Pseudocode (written in impl phase)
async function apiFetch<T>(url: string, options?: RequestInit): Promise<T> {
  const token = getToken();
  const response = await fetch(url, {
    ...options,
    headers: {
      "Content-Type": "application/json",
      ...(token ? { Authorization: `Bearer ${token}` } : {}),
      ...options?.headers,
    },
  });

  if (response.status === 401) {
    clearToken();
    window.location.href = "/login";
  }

  if (!response.ok) {
    const problem = await response.json(); // ProblemDetails
    throw new ApiError(response.status, problem);
  }

  return response.json() as Promise<T>;
}
```

No Axios dependency — keeps the bundle lean and the behavior explicit.

---

## Form validation

Zod schemas are defined in `features/<feature>/schemas/`. React Hook Form's `zodResolver`
wires them to the form. Errors surface inline per field.

Example (task form):
```typescript
const taskSchema = z.object({
  title:       z.string().min(1).max(200),
  description: z.string().optional(),
  status:      z.enum(["Pending", "InProgress", "Done"]),
  dueDate:     z.string().datetime().optional(),
});
```

---

## Testing approach

| Test type | Tool | What is tested |
|---|---|---|
| Unit | Vitest + RTL | Individual components in isolation (form renders, button interactions) |
| Integration | Vitest + RTL + MSW | Feature flows (login, task CRUD) with mocked HTTP |
| E2E | (optional phase 2) | Playwright against running app |

MSW intercepts HTTP at the `fetch` level — no mocking of modules.
Tests in `src/test/mocks/handlers.ts` mirror the real API contracts.

---

## Environment variables

Vite exposes env vars prefixed with `VITE_` at build time:

| Variable | Purpose |
|---|---|
| `VITE_API_TASKS_URL` | Base URL for the Tasks API |
| `VITE_API_IDENTITY_URL` | Base URL for the Identity API |

Accessed via `import.meta.env.VITE_API_TASKS_URL`.
In production (Docker), these are baked in during `vite build`.
