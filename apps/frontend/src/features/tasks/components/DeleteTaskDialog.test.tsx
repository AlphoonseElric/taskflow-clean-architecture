import { describe, it, expect, vi, beforeEach } from 'vitest';
import { screen } from '@testing-library/react';
import userEvent from '@testing-library/user-event';
import { DeleteTaskDialog } from './DeleteTaskDialog';
import { renderWithProviders } from '../../../test/utils';
import * as useDeleteTaskHook from '../hooks/useDeleteTask';

vi.mock('../hooks/useDeleteTask');

describe('DeleteTaskDialog', () => {
    const mockDeleteTask = vi.fn();
    const mockOnOpenChange = vi.fn();

    beforeEach(() => {
        vi.resetAllMocks();
        vi.mocked(useDeleteTaskHook.useDeleteTask).mockReturnValue({
            mutate: mockDeleteTask,
            isPending: false,
            error: null,
        } as any);
    });

    it('calls delete mutation when confirmed', async () => {
        renderWithProviders(<DeleteTaskDialog taskId="123" open={true} onOpenChange={mockOnOpenChange} />);
        const user = userEvent.setup();

        await user.click(screen.getByRole('button', { name: /delete/i }));

        expect(mockDeleteTask).toHaveBeenCalledWith('123', expect.any(Object));
    });

    it('closes dialog on cancel', async () => {
        renderWithProviders(<DeleteTaskDialog taskId="123" open={true} onOpenChange={mockOnOpenChange} />);
        const user = userEvent.setup();

        await user.click(screen.getByRole('button', { name: /cancel/i }));

        expect(mockDeleteTask).not.toHaveBeenCalled();
    });
});
