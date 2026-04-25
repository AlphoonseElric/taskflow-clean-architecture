import { describe, it, expect } from 'vitest';
import { screen } from '@testing-library/react';
import userEvent from '@testing-library/user-event';
import { RegisterForm } from './RegisterForm';
import { renderWithProviders } from '../../../test/utils';

describe('RegisterForm', () => {
    it('renders correctly', () => {
        renderWithProviders(<RegisterForm />);
        expect(screen.getByLabelText(/email/i)).toBeInTheDocument();
        expect(screen.getByLabelText(/password/i)).toBeInTheDocument();
        expect(screen.getByRole('button', { name: /create account/i })).toBeInTheDocument();
    });

    it('shows validation errors for invalid input', async () => {
        renderWithProviders(<RegisterForm />);
        const user = userEvent.setup();

        await user.click(screen.getByRole('button', { name: /create account/i }));

        expect(await screen.findByText(/invalid email/i)).toBeInTheDocument();
        expect(await screen.findByText(/password must be at least 8 characters/i)).toBeInTheDocument();
    });

    it('submits successfully with valid data', async () => {
        renderWithProviders(<RegisterForm />);
        const user = userEvent.setup();

        await user.type(screen.getByLabelText(/email/i), 'new@example.com');
        await user.type(screen.getByLabelText(/password/i), 'Password123');
        await user.click(screen.getByRole('button', { name: /create account/i }));

        expect(screen.queryByRole('alert')).not.toBeInTheDocument();
    });
});
