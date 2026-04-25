-- Demo seed: creates demo@taskflow.dev with 3 sample tasks.
-- Idempotent — safe to run on an already-seeded database.

INSERT INTO users (id, email, password_hash, created_at)
VALUES (
    'a0000000-0000-0000-0000-000000000001',
    'demo@taskflow.dev',
    '$2a$11$1GfFHiT9FJDfSLGK1X2mxuX/kgQ9qgPgXzrL/GZ5R.b0riAR9AyE6',
    NOW()
)
ON CONFLICT (email) DO NOTHING;

INSERT INTO tasks (id, user_id, title, description, status, due_date, created_at, updated_at)
VALUES
(
    'b0000000-0000-0000-0000-000000000001',
    'a0000000-0000-0000-0000-000000000001',
    'Review project proposal',
    'Read through the Q2 proposal deck and leave comments before the Friday meeting.',
    'Pending',
    NOW() + INTERVAL '3 days',
    NOW(),
    NOW()
),
(
    'b0000000-0000-0000-0000-000000000002',
    'a0000000-0000-0000-0000-000000000001',
    'Schedule weekly team standup',
    NULL,
    'InProgress',
    NOW() + INTERVAL '1 day',
    NOW(),
    NOW()
),
(
    'b0000000-0000-0000-0000-000000000003',
    'a0000000-0000-0000-0000-000000000001',
    'Send weekly status report',
    'Include KPIs, blockers, and next-week priorities.',
    'Done',
    NULL,
    NOW(),
    NOW()
)
ON CONFLICT (id) DO NOTHING;
