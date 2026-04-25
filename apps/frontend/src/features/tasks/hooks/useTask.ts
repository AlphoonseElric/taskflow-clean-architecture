import { useQuery } from '@tanstack/react-query';
import { tasksApi } from '@/lib/api/tasks.api';

export function useTask(taskId: string) {
    return useQuery({
        queryKey: ['tasks', taskId],
        queryFn: () => tasksApi.getTaskById(taskId),
        enabled: !!taskId,
    });
}
