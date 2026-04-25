import { getToken, clearToken } from '../auth/token';

export class ApiError extends Error {
    public problemDetails?: any;
    public status: number;

    constructor(status: number, message: string, problemDetails?: any) {
        super(message);
        this.status = status;
        this.problemDetails = problemDetails;
    }
}

export async function fetchClient<T>(
    url: string,
    options: RequestInit = {}
): Promise<T> {
    const token = getToken();

    const headers = new Headers(options.headers || {});
    if (!headers.has('Content-Type')) {
        headers.set('Content-Type', 'application/json');
    }

    if (token) {
        headers.set('Authorization', `Bearer ${token}`);
    }

    const response = await fetch(url, {
        ...options,
        headers,
    });

    if (!response.ok) {
        if (response.status === 401) {
            clearToken();
            window.dispatchEvent(new CustomEvent('unauthorized'));
        }

        let problemDetails;
        try {
            problemDetails = await response.json();
        } catch {
            // Body not JSON
        }

        throw new ApiError(
            response.status,
            problemDetails?.detail || response.statusText,
            problemDetails
        );
    }

    if (response.status === 204) {
        return undefined as T;
    }

    return response.json() as Promise<T>;
}
