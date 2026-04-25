import { http, HttpResponse } from 'msw';

const API_BASE = '/api';

const makeTask = (overrides: Record<string, unknown> = {}) => ({
    id: '1',
    userId: '1',
    title: 'Task 1',
    description: null,
    status: 'Pending',
    dueDate: null,
    createdAt: new Date().toISOString(),
    updatedAt: null,
    ...overrides,
});

export const handlers = [
    // ── Auth ────────────────────────────────────────────────────────────────
    http.post(`${API_BASE}/auth/login`, async ({ request }) => {
        const { email } = (await request.json()) as { email: string };
        if (email === 'demo@taskflow.dev') {
            return HttpResponse.json({
                token: 'fake-jwt-token',
                userId: '1',
                email,
                expiresIn: 3600,
            });
        }
        return HttpResponse.json({ detail: 'Invalid credentials' }, { status: 401 });
    }),

    http.post(`${API_BASE}/auth/register`, async ({ request }) => {
        const { email } = (await request.json()) as { email: string };
        return HttpResponse.json({
            token: 'fake-jwt-token-registered',
            userId: '2',
            email,
            expiresIn: 3600,
        });
    }),

    // ── Tasks ────────────────────────────────────────────────────────────────
    http.get(`${API_BASE}/tasks`, ({ request }) => {
        const url = new URL(request.url);
        const status = url.searchParams.get('status');
        if (!request.headers.get('Authorization')) {
            return new HttpResponse(null, { status: 401 });
        }
        return HttpResponse.json({
            items: [makeTask({ status: status ?? 'Pending' })],
            totalCount: 1,
            pageNumber: 1,
            totalPages: 1,
            hasNextPage: false,
            hasPreviousPage: false,
        });
    }),

    http.get(`${API_BASE}/tasks/:id`, ({ params }) =>
        HttpResponse.json(makeTask({ id: params.id as string })),
    ),

    http.post(`${API_BASE}/tasks`, async () =>
        HttpResponse.json(
            { id: 'new-task-id', message: 'Task created successfully' },
            { status: 201 },
        ),
    ),

    http.put(`${API_BASE}/tasks/:id`, async () =>
        HttpResponse.json({ success: true, message: 'Task updated successfully' }),
    ),

    http.delete(`${API_BASE}/tasks/:id`, async () =>
        HttpResponse.json({ success: true, message: 'Task deleted successfully' }),
    ),
];
