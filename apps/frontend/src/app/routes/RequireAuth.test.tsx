import { describe, it, expect, vi, beforeEach } from 'vitest';
import { render, screen } from '@testing-library/react';
import { MemoryRouter, Routes, Route } from 'react-router-dom';
import { RequireAuth } from './RequireAuth';
import * as tokenUtils from '@/lib/auth/token';

vi.mock('@/lib/auth/token');

describe('RequireAuth', () => {
    beforeEach(() => {
        vi.resetAllMocks();
    });

    const TestRouter = () => (
        <MemoryRouter initialEntries={['/protected']}>
            <Routes>
                <Route path="/login" element={<div data-testid="login-page">Login Page</div>} />
                <Route element={<RequireAuth />}>
                    <Route path="/protected" element={<div data-testid="protected-page">Protected Content</div>} />
                </Route>
            </Routes>
        </MemoryRouter>
    );

    it('redirects to login when token is missing', () => {
        vi.mocked(tokenUtils.getToken).mockReturnValue(null);
        render(<TestRouter />);
        expect(screen.getByTestId('login-page')).toBeInTheDocument();
    });

    it('redirects to login when token is expired', () => {
        vi.mocked(tokenUtils.getToken).mockReturnValue('expired-token');
        vi.mocked(tokenUtils.isTokenExpired).mockReturnValue(true);
        render(<TestRouter />);
        expect(screen.getByTestId('login-page')).toBeInTheDocument();
    });

    it('renders children when valid token exists', () => {
        vi.mocked(tokenUtils.getToken).mockReturnValue('valid-token');
        vi.mocked(tokenUtils.isTokenExpired).mockReturnValue(false);
        render(<TestRouter />);
        expect(screen.getByTestId('protected-page')).toBeInTheDocument();
    });
});
