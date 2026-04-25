import { Outlet } from 'react-router-dom';

export function AuthLayout() {
    return (
        <div className="flex items-center justify-center min-h-screen bg-muted/40">
            <div className="w-full max-w-md p-4">
                <Outlet />
            </div>
        </div>
    );
}
