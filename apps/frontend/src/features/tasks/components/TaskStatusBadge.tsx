import { Badge } from '@/components/ui/badge';
import type { TaskStatus } from '@/types/task';
import type { ComponentProps } from 'react';

interface TaskStatusBadgeProps extends ComponentProps<typeof Badge> {
    status: TaskStatus;
}

export function TaskStatusBadge({ status, ...props }: TaskStatusBadgeProps) {
    switch (status) {
        case 'Done':
            return <Badge className="bg-green-600 hover:bg-green-700" {...props}>Done</Badge>;
        case 'InProgress':
            return <Badge variant="secondary" className="bg-blue-100 text-blue-800 hover:bg-blue-200" {...props}>In Progress</Badge>;
        case 'Pending':
        default:
            return <Badge variant="outline" className="text-muted-foreground" {...props}>Pending</Badge>;
    }
}
