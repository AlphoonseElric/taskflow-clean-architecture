import { describe, it, expect } from 'vitest';
import { renderHook, waitFor, act } from '@testing-library/react';
import { useLogin, useRegister, useLogout } from './useAuth';
import { QueryClient, QueryClientProvider } from '@tanstack/react-query';
import { BrowserRouter } from 'react-router-dom';
import { getToken, setToken } from '../../../lib/auth/token';
import type { ReactNode } from 'react';

const createWrapper = () => {
    const queryClient = new QueryClient({
        defaultOptions: { mutations: { retry: false } }
    });
    return ({ children }: { children: ReactNode }) => (
        <QueryClientProvider client={queryClient}>
            <BrowserRouter>{children}</BrowserRouter>
        </QueryClientProvider>
    );
};

describe('useAuth hooks', () => {
    it('useLogin sets token on success', async () => {
        const { result } = renderHook(() => useLogin(), { wrapper: createWrapper() });

        result.current.mutate({ email: 'demo@taskflow.dev', password: 'password' });

        await waitFor(() => {
            expect(result.current.isSuccess).toBe(true);
        });

        expect(getToken()).toBe('fake-jwt-token');
    });

    it('useRegister sets token on success', async () => {
        const { result } = renderHook(() => useRegister(), { wrapper: createWrapper() });

        result.current.mutate({ email: 'new@example.com', password: 'Password123' });

        await waitFor(() => {
            expect(result.current.isSuccess).toBe(true);
        });

        expect(getToken()).toBe('fake-jwt-token-registered');
    });

    it('useLogout clears token', () => {
        setToken('some-token');
        const { result } = renderHook(() => useLogout(), { wrapper: createWrapper() });

        act(() => {
            result.current();
        });

        expect(getToken()).toBeNull();
    });
});
