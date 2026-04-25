import { describe, it, expect, vi } from 'vitest';
import { fetchClient } from './client';
import { getToken, setToken } from '../auth/token';
import { server } from '../../test/mocks/server';
import { http, HttpResponse } from 'msw';

const API_BASE = '/api';

describe('client', () => {
    it('adds Authorization header when token exists', async () => {
        setToken('test-token');
        let capturedHeaders: Headers | undefined;

        server.use(
            http.get(`${API_BASE}/test`, ({ request }) => {
                capturedHeaders = request.headers;
                return HttpResponse.json({ success: true });
            })
        );

        await fetchClient(`${API_BASE}/test`);
        expect(capturedHeaders?.get('Authorization')).toBe('Bearer test-token');
    });

    it('dispatches unauthorized event and clears token on 401', async () => {
        setToken('test-token');

        server.use(
            http.get(`${API_BASE}/test`, () => {
                return new HttpResponse(null, { status: 401 });
            })
        );

        const eventSpy = vi.fn();
        window.addEventListener('unauthorized', eventSpy);

        await expect(fetchClient(`${API_BASE}/test`)).rejects.toThrow();

        expect(getToken()).toBeNull();
        expect(eventSpy).toHaveBeenCalled();

        window.removeEventListener('unauthorized', eventSpy);
    });
});
