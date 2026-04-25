import { describe, it, expect, vi, beforeEach } from 'vitest';
import { screen } from '@testing-library/react';
import { TaskList } from './TaskList';
import { renderWithProviders } from '../../../test/utils';
import * as useTasksHook from '../hooks/useTasks';

vi.mock('../hooks/useTasks');

describe('TaskList', () => {
    beforeEach(() => {
        vi.resetAllMocks();
    });

    it('renders loading skeletons', () => {
        vi.mocked(useTasksHook.useTasks).mockReturnValue({
            data: undefined,
            isLoading: true,
            error: null,
        } as any);

        renderWithProviders(<TaskList />);
        expect(screen.getByTestId('task-list-loading')).toBeInTheDocument();
    });

    it('renders empty state when no tasks exist', () => {
        vi.mocked(useTasksHook.useTasks).mockReturnValue({
            data: { items: [], totalCount: 0, pageNumber: 1, totalPages: 1, hasNextPage: false, hasPreviousPage: false },
            isLoading: false,
            error: null,
        } as any);

        renderWithProviders(<TaskList />);
        expect(screen.getByTestId('task-list-empty')).toBeInTheDocument();
        expect(screen.getByText(/no tasks found/i)).toBeInTheDocument();
    });

    it('renders task cards when tasks exist', () => {
        vi.mocked(useTasksHook.useTasks).mockReturnValue({
            data: {
                items: [{ id: '1', userId: '1', title: 'Task 1', description: null, status: 'Pending', dueDate: null, createdAt: new Date().toISOString(), updatedAt: null }],
                totalCount: 1, pageNumber: 1, totalPages: 1, hasNextPage: false, hasPreviousPage: false
            },
            isLoading: false,
            error: null,
        } as any);

        renderWithProviders(<TaskList />);
        expect(screen.getByTestId('task-list')).toBeInTheDocument();
        expect(screen.getByText('Task 1')).toBeInTheDocument();
    });
});
