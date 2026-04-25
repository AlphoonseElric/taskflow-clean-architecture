import { describe, it, expect, vi, beforeEach } from 'vitest';
import { screen } from '@testing-library/react';
import userEvent from '@testing-library/user-event';
import { TaskForm } from './TaskForm';
import { renderWithProviders } from '../../../test/utils';
import * as useCreateTaskHook from '../hooks/useCreateTask';
import * as useUpdateTaskHook from '../hooks/useUpdateTask';

vi.mock('../hooks/useCreateTask');
vi.mock('../hooks/useUpdateTask');

describe('TaskForm', () => {
    const mockCreateTask = vi.fn();
    const mockUpdateTask = vi.fn();

    beforeEach(() => {
        vi.resetAllMocks();
        vi.mocked(useCreateTaskHook.useCreateTask).mockReturnValue({
            mutate: mockCreateTask,
            isPending: false,
            error: null,
        } as any);
        vi.mocked(useUpdateTaskHook.useUpdateTask).mockReturnValue({
            mutate: mockUpdateTask,
            isPending: false,
            error: null,
        } as any);
    });

    it('validates required fields', async () => {
        renderWithProviders(<TaskForm />);
        const user = userEvent.setup();

        await user.click(screen.getByRole('button', { name: /create task/i }));

        expect(await screen.findByText(/title is required/i)).toBeInTheDocument();
        expect(mockCreateTask).not.toHaveBeenCalled();
    });

    it('submits create payload correctly', async () => {
        renderWithProviders(<TaskForm />);
        const user = userEvent.setup();

        await user.type(screen.getByLabelText(/title \*/i), 'New Task Title');
        await user.click(screen.getByRole('button', { name: /create task/i }));

        expect(mockCreateTask).toHaveBeenCalledWith(
            expect.objectContaining({
                title: 'New Task Title',
            }),
            expect.any(Object)
        );
    });

    it('submits edit payload correctly', async () => {
        const task = { id: '1', userId: '1', title: 'Old Title', description: null, status: 'InProgress', dueDate: '2024-12-31T00:00:00Z', createdAt: '', updatedAt: null } as any;
        renderWithProviders(<TaskForm task={task} />);
        const user = userEvent.setup();

        await user.clear(screen.getByLabelText(/title \*/i));
        await user.type(screen.getByLabelText(/title \*/i), 'Updated Title');
        await user.click(screen.getByRole('button', { name: /save changes/i }));

        expect(mockUpdateTask).toHaveBeenCalledWith(
            expect.objectContaining({
                title: 'Updated Title',
                status: 'InProgress',
                dueDate: '2024-12-31T00:00:00.000Z',
            }),
            expect.any(Object)
        );
    });
});
