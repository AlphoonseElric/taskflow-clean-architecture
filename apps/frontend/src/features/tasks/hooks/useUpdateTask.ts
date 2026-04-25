import { useMutation, useQueryClient } from '@tanstack/react-query';
import { tasksApi } from '@/lib/api/tasks.api';
import type { UpdateTaskDto } from '@/types/task';
import { toast } from 'sonner';

export function useUpdateTask(taskId: string) {
    const queryClient = useQueryClient();

    return useMutation({
        mutationFn: (dto: UpdateTaskDto) => tasksApi.updateTask(taskId, dto),
        onSuccess: () => {
            queryClient.invalidateQueries({ queryKey: ['tasks'] });
            toast.success('Task updated successfully');
        },
        onError: () => {
            toast.error('Failed to update task');
        },
    });
}
