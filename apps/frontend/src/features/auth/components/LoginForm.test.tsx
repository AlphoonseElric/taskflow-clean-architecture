import { describe, it, expect } from 'vitest';
import { screen } from '@testing-library/react';
import userEvent from '@testing-library/user-event';
import { LoginForm } from './LoginForm';
import { renderWithProviders } from '../../../test/utils';

describe('LoginForm', () => {
    it('renders correctly', () => {
        renderWithProviders(<LoginForm />);
        expect(screen.getByLabelText(/email/i)).toBeInTheDocument();
        expect(screen.getByLabelText(/password/i)).toBeInTheDocument();
        expect(screen.getByRole('button', { name: /sign in/i })).toBeInTheDocument();
    });

    it('shows validation errors for invalid input', async () => {
        renderWithProviders(<LoginForm />);
        const user = userEvent.setup();

        await user.click(screen.getByRole('button', { name: /sign in/i }));

        expect(await screen.findByText(/invalid email/i)).toBeInTheDocument();
        expect(await screen.findByText(/password is required/i)).toBeInTheDocument();
    });

    it('shows API error when login fails', async () => {
        renderWithProviders(<LoginForm />);
        const user = userEvent.setup();

        await user.type(screen.getByLabelText(/email/i), 'wrong@example.com');
        await user.type(screen.getByLabelText(/password/i), 'password123');
        await user.click(screen.getByRole('button', { name: /sign in/i }));

        expect(await screen.findByRole('alert')).toHaveTextContent(/invalid credentials/i);
    });
});
