import { Navigate, Outlet, useLocation } from 'react-router-dom';
import { getToken, isTokenExpired } from '@/lib/auth/token';

export function RequireAuth() {
    const token = getToken();
    const location = useLocation();

    if (!token || isTokenExpired(token)) {
        return <Navigate to="/login" state={{ from: location }} replace />;
    }

    return <Outlet />;
}
