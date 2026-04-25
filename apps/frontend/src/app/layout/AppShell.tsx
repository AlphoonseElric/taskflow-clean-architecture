import { Outlet, Link } from 'react-router-dom';
import { Button } from '@/components/ui/button';
import { useLogout } from '@/features/auth/hooks/useAuth';

export function AppShell() {
    const logout = useLogout();

    return (
        <div className="min-h-screen flex flex-col bg-background">
            <header className="border-b shadow-sm top-0 bg-background z-10 sticky">
                <div className="container mx-auto px-4 h-16 flex items-center justify-between">
                    <div className="flex items-center gap-6">
                        <Link to="/" className="font-bold text-xl tracking-tight text-primary">
                            TaskFlow
                        </Link>
                        <nav className="hidden md:flex gap-4">
                            <Link to="/tasks" className="text-sm font-medium hover:text-primary transition-colors">
                                Tasks
                            </Link>
                        </nav>
                    </div>
                    <div className="flex items-center gap-4">
                        <Button variant="outline" size="sm" onClick={() => logout()}>
                            Log out
                        </Button>
                    </div>
                </div>
            </header>
            <main className="flex-1 container mx-auto px-4 py-8">
                <Outlet />
            </main>
        </div>
    );
}
