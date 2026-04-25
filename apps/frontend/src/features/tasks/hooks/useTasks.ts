import { useQuery } from '@tanstack/react-query';
import { tasksApi } from '@/lib/api/tasks.api';
import type { TaskStatus } from '@/types/task';

export function useTasks(status?: TaskStatus) {
    return useQuery({
        queryKey: ['tasks', status],
        queryFn: () => tasksApi.getTasks(status),
    });
}
