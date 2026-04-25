import { describe, it, expect } from 'vitest';
import { screen, waitFor } from '@testing-library/react';
import userEvent from '@testing-library/user-event';
import { TasksPage } from './TasksPage';
import { renderWithProviders } from '../../../test/utils';
import { setToken } from '@/lib/auth/token';

describe('TasksPage', () => {
    beforeEach(() => {
        setToken('fake-token');
    });

    it('renders task list from MSW', async () => {
        renderWithProviders(<TasksPage />);
        expect(await screen.findByText('Task 1')).toBeInTheDocument();
    });

    it('shows New Task button', async () => {
        renderWithProviders(<TasksPage />);
        await screen.findByText('Task 1');

        expect(screen.getByRole('button', { name: /new task/i })).toBeInTheDocument();
    });

    it('opens create dialog when New Task is clicked', async () => {
        const user = userEvent.setup();
        renderWithProviders(<TasksPage />);
        await screen.findByText('Task 1');

        await user.click(screen.getByRole('button', { name: /new task/i }));

        expect(await screen.findByText('Create New Task')).toBeInTheDocument();
    });

    it('creates a task and closes the dialog on success', async () => {
        const user = userEvent.setup();
        renderWithProviders(<TasksPage />);
        await screen.findByText('Task 1');

        await user.click(screen.getByRole('button', { name: /new task/i }));
        await screen.findByText('Create New Task');

        await user.type(screen.getByLabelText(/title \*/i), 'My new task');
        await user.click(screen.getByRole('button', { name: /create task/i }));

        await waitFor(() =>
            expect(screen.queryByText('Create New Task')).not.toBeInTheDocument(),
        );
    });

    it('shows delete confirm dialog when trash icon is clicked', async () => {
        const user = userEvent.setup();
        renderWithProviders(<TasksPage />);
        await screen.findByText('Task 1');

        await user.click(screen.getByRole('button', { name: /delete task/i }));

        expect(await screen.findByText(/are you absolutely sure/i)).toBeInTheDocument();
    });

    it('closes delete dialog when Cancel is clicked', async () => {
        const user = userEvent.setup();
        renderWithProviders(<TasksPage />);
        await screen.findByText('Task 1');

        await user.click(screen.getByRole('button', { name: /delete task/i }));
        await screen.findByText(/are you absolutely sure/i);

        await user.click(screen.getByRole('button', { name: /cancel/i }));

        await waitFor(() =>
            expect(screen.queryByText(/are you absolutely sure/i)).not.toBeInTheDocument(),
        );
    });
});
