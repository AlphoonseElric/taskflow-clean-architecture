import { fetchClient } from './client';
import type { LoginDto, RegisterDto, AuthResponse } from '../../types/user';

const API_BASE = import.meta.env.VITE_API_IDENTITY_URL || '/api';

export const identityApi = {
    login: (dto: LoginDto) =>
        fetchClient<AuthResponse>(`${API_BASE}/auth/login`, {
            method: 'POST',
            body: JSON.stringify(dto),
        }),

    register: (dto: RegisterDto) =>
        fetchClient<AuthResponse>(`${API_BASE}/auth/register`, {
            method: 'POST',
            body: JSON.stringify(dto),
        }),
};
