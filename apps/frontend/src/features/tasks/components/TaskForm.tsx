import { useForm } from 'react-hook-form';
import { zodResolver } from '@hookform/resolvers/zod';
import { taskSchema, type TaskFormData } from '../schemas/task.schemas';
import type { Task } from '@/types/task';
import { useCreateTask } from '../hooks/useCreateTask';
import { useUpdateTask } from '../hooks/useUpdateTask';
import { Button } from '@/components/ui/button';
import { Input } from '@/components/ui/input';
import { Textarea } from '@/components/ui/textarea';
import { Label } from '@/components/ui/label';
import { Select, SelectContent, SelectItem, SelectTrigger, SelectValue } from '@/components/ui/select';
import { ApiError } from '@/lib/api/client';

interface TaskFormProps {
    task?: Task;
    onSuccess?: () => void;
    onCancel?: () => void;
}

export function TaskForm({ task, onSuccess, onCancel }: TaskFormProps) {
    const isEditing = !!task;
    const { mutate: createTask, isPending: isCreating, error: createError } = useCreateTask();
    const { mutate: updateTask, isPending: isUpdating, error: updateError } = useUpdateTask(task?.id || '');

    const isPending = isCreating || isUpdating;
    const error = isEditing ? updateError : createError;

    const {
        register,
        handleSubmit,
        setValue,
        watch,
        formState: { errors },
    } = useForm<TaskFormData>({
        resolver: zodResolver(taskSchema),
        defaultValues: {
            title: task?.title || '',
            description: task?.description || '',
            status: task?.status || 'Pending',
            dueDate: task?.dueDate ? task.dueDate.split('T')[0] : '',
        },
    });

    const statusValue = watch('status');

    const onSubmit = (data: TaskFormData) => {
        let formattedDate: string | undefined = undefined;
        if (data.dueDate) {
            formattedDate = new Date(data.dueDate).toISOString();
        }

        if (isEditing) {
            updateTask({
                title: data.title,
                description: data.description || undefined,
                status: data.status,
                dueDate: formattedDate,
            }, {
                onSuccess: () => onSuccess?.(),
            });
        } else {
            createTask({
                title: data.title,
                description: data.description || undefined,
                status: data.status,
                dueDate: formattedDate,
            }, {
                onSuccess: () => onSuccess?.(),
            });
        }
    };

    return (
        <form aria-label="task-form" onSubmit={handleSubmit(onSubmit)} className="space-y-4">
            {error && (
                <div role="alert" className="p-3 text-sm text-red-500 bg-red-100 rounded-md">
                    {error instanceof ApiError ? error.message : 'An error occurred'}
                </div>
            )}

            <div className="space-y-2">
                <Label htmlFor="title">Title *</Label>
                <Input
                    id="title"
                    placeholder="What needs to be done?"
                    {...register('title')}
                />
                {errors.title && (
                    <p className="text-sm text-red-500">{errors.title.message}</p>
                )}
            </div>

            <div className="space-y-2">
                <Label htmlFor="description">Description (Optional)</Label>
                <Textarea
                    id="description"
                    placeholder="Add more details..."
                    rows={3}
                    {...register('description')}
                />
                {errors.description && (
                    <p className="text-sm text-red-500">{errors.description.message}</p>
                )}
            </div>

            <div className="grid grid-cols-1 md:grid-cols-2 gap-4">
                <div className="space-y-2">
                    <Label htmlFor="status">Status</Label>
                    <Select
                        value={statusValue}
                        onValueChange={(val: any) => setValue('status', val, { shouldValidate: true })}
                    >
                        <SelectTrigger id="status" aria-label="Status">
                            <SelectValue placeholder="Select status" />
                        </SelectTrigger>
                        <SelectContent>
                            <SelectItem value="Pending">Pending</SelectItem>
                            <SelectItem value="InProgress">In Progress</SelectItem>
                            <SelectItem value="Done">Done</SelectItem>
                        </SelectContent>
                    </Select>
                    {errors.status && (
                        <p className="text-sm text-red-500">{errors.status.message}</p>
                    )}
                </div>

                <div className="space-y-2">
                    <Label htmlFor="dueDate">Due Date (Optional)</Label>
                    <Input
                        id="dueDate"
                        type="date"
                        {...register('dueDate')}
                    />
                    {errors.dueDate && (
                        <p className="text-sm text-red-500">{errors.dueDate.message}</p>
                    )}
                </div>
            </div>

            <div className="flex justify-end gap-2 pt-4">
                {onCancel && (
                    <Button type="button" variant="outline" onClick={onCancel} disabled={isPending}>
                        Cancel
                    </Button>
                )}
                <Button type="submit" disabled={isPending}>
                    {isPending ? 'Saving...' : isEditing ? 'Save Changes' : 'Create Task'}
                </Button>
            </div>
        </form>
    );
}
