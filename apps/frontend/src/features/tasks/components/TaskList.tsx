import type { TaskStatus } from '@/types/task';
import { useTasks } from '../hooks/useTasks';
import { TaskCard } from './TaskCard';
import { Skeleton } from '@/components/ui/skeleton';
import { ClipboardList } from 'lucide-react';

interface TaskListProps {
    status?: TaskStatus | 'All';
}

export function TaskList({ status }: TaskListProps) {
    const apiStatus = status === 'All' ? undefined : status;
    const { data, isLoading, error } = useTasks(apiStatus);

    if (isLoading) {
        return (
            <div className="space-y-4" data-testid="task-list-loading">
                {[1, 2, 3].map(i => (
                    <div key={i} className="p-4 border rounded-lg shadow-sm">
                        <Skeleton className="h-6 w-1/3 mb-4" />
                        <Skeleton className="h-4 w-full mb-2" />
                        <Skeleton className="h-4 w-2/3" />
                    </div>
                ))}
            </div>
        );
    }

    if (error) {
        return (
            <div role="alert" className="p-8 text-center bg-red-50 rounded-lg border border-red-100">
                <p className="text-red-600">Failed to load tasks. Please try again later.</p>
            </div>
        );
    }

    const tasks = data?.items || [];

    if (tasks.length === 0) {
        return (
            <div data-testid="task-list-empty" className="flex flex-col items-center justify-center p-12 text-center border rounded-lg border-dashed bg-muted/20">
                <ClipboardList className="h-12 w-12 text-muted-foreground mb-4 opacity-50" />
                <h3 className="text-lg font-medium">No tasks found</h3>
                <p className="text-muted-foreground text-sm max-w-sm mt-1">
                    {status === 'All' || !status
                        ? "You don't have any tasks yet. Create one to get started!"
                        : `You don't have any ${status.toLowerCase()} tasks.`}
                </p>
            </div>
        );
    }

    return (
        <div className="space-y-4" data-testid="task-list">
            {tasks.map(task => (
                <TaskCard key={task.id} task={task} />
            ))}
        </div>
    );
}
