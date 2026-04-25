import { useState } from 'react';
import { useParams, useNavigate } from 'react-router-dom';
import { useTask } from '../hooks/useTask';
import { TaskForm } from '../components/TaskForm';
import { DeleteTaskDialog } from '../components/DeleteTaskDialog';
import { Button } from '@/components/ui/button';
import { Dialog, DialogContent, DialogHeader, DialogTitle } from '@/components/ui/dialog';
import { ArrowLeft, Pencil, Trash2, AlertCircle, Calendar } from 'lucide-react';
import { TaskStatusBadge } from '../components/TaskStatusBadge';
import { ApiError } from '@/lib/api/client';

export function TaskDetailPage() {
    const { id } = useParams<{ id: string }>();
    const navigate = useNavigate();
    const { data: task, isLoading, error } = useTask(id || '');
    const [isDeleteDialogOpen, setIsDeleteDialogOpen] = useState(false);
    const [isEditDialogOpen, setIsEditDialogOpen] = useState(false);

    if (!id) {
        return (
            <div className="text-center py-8">
                <p className="text-muted-foreground">Task not found</p>
            </div>
        );
    }

    if (isLoading) {
        return (
            <div className="text-center py-8">
                <p className="text-muted-foreground">Loading task...</p>
            </div>
        );
    }

    const is404 = error instanceof ApiError && error.status === 404;

    if (error || !task) {
        return (
            <div className="space-y-6">
                <Button
                    variant="ghost"
                    onClick={() => navigate('/tasks')}
                    className="gap-2"
                >
                    <ArrowLeft className="h-4 w-4" />
                    Back to Tasks
                </Button>

                <div className="flex flex-col items-center justify-center py-12">
                    <AlertCircle className="h-12 w-12 text-muted-foreground mb-4" />
                    <div className="text-center space-y-2">
                        {is404 ? (
                            <>
                                <h2 className="text-lg font-semibold">Task Not Found</h2>
                                <p className="text-muted-foreground">
                                    This task doesn't exist or has been deleted.
                                </p>
                            </>
                        ) : (
                            <>
                                <h2 className="text-lg font-semibold">Failed to Load Task</h2>
                                <p className="text-muted-foreground">
                                    {error instanceof ApiError ? error.message : 'An error occurred while loading the task'}
                                </p>
                            </>
                        )}
                    </div>
                </div>
            </div>
        );
    }

    return (
        <div className="space-y-6">
            <div className="flex items-center justify-between">
                <Button
                    variant="ghost"
                    onClick={() => navigate('/tasks')}
                    className="gap-2"
                >
                    <ArrowLeft className="h-4 w-4" />
                    Back to Tasks
                </Button>
                <div className="flex items-center gap-2">
                    <Button
                        onClick={() => setIsEditDialogOpen(true)}
                        className="gap-2"
                    >
                        <Pencil className="h-4 w-4" />
                        Edit
                    </Button>
                    <Button
                        variant="destructive"
                        className="gap-2"
                        onClick={() => setIsDeleteDialogOpen(true)}
                    >
                        <Trash2 className="h-4 w-4" />
                        Delete
                    </Button>
                </div>
            </div>

            <div className="bg-card rounded-lg border p-6 space-y-6">
                <div>
                    <div className="flex items-center gap-3 mb-2">
                        <h1 className="text-3xl font-bold tracking-tight">{task.title}</h1>
                        <TaskStatusBadge status={task.status} />
                    </div>
                    {task.description && (
                        <p className="text-muted-foreground mt-4">{task.description}</p>
                    )}
                </div>

                <div className="border-t pt-6 space-y-4">
                    <div>
                        <p className="text-sm font-medium text-muted-foreground">Status</p>
                        <p className="mt-1 text-base">{task.status}</p>
                    </div>

                    {task.dueDate && (
                        <div>
                            <p className="text-sm font-medium text-muted-foreground flex items-center gap-2">
                                <Calendar className="h-4 w-4" />
                                Due Date
                            </p>
                            <p className="mt-1 text-base">
                                {new Date(task.dueDate).toLocaleDateString('en-US', {
                                    weekday: 'long',
                                    year: 'numeric',
                                    month: 'long',
                                    day: 'numeric',
                                })}
                            </p>
                        </div>
                    )}
                </div>
            </div>

            <Dialog open={isEditDialogOpen} onOpenChange={setIsEditDialogOpen}>
                <DialogContent className="sm:max-w-[500px]">
                    <DialogHeader>
                        <DialogTitle>Edit Task</DialogTitle>
                    </DialogHeader>
                    <TaskForm
                        task={task}
                        onSuccess={() => {
                            setIsEditDialogOpen(false);
                        }}
                        onCancel={() => setIsEditDialogOpen(false)}
                    />
                </DialogContent>
            </Dialog>

            <DeleteTaskDialog
                taskId={id}
                open={isDeleteDialogOpen}
                onOpenChange={setIsDeleteDialogOpen}
                onSuccess={() => navigate('/tasks')}
            />
        </div>
    );
}
