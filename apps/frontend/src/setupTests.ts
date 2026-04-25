import '@testing-library/jest-dom';
import { server } from './test/mocks/server';
import { clearToken } from './lib/auth/token';

beforeAll(() => server.listen({ onUnhandledRequest: 'warn' }));
afterEach(() => {
    server.resetHandlers();
    clearToken();
});
afterAll(() => server.close());
