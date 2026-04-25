import type { Task } from '@/types/task';
import { useNavigate } from 'react-router-dom';
import { Card, CardContent } from '@/components/ui/card';
import { Button } from '@/components/ui/button';
import { Eye, Pencil, Trash2, CalendarIcon } from 'lucide-react';
import { TaskStatusBadge } from './TaskStatusBadge';
import { useState } from 'react';
import { DeleteTaskDialog } from './DeleteTaskDialog';
import { Dialog, DialogContent, DialogHeader, DialogTitle } from '@/components/ui/dialog';
import { TaskForm } from './TaskForm';

interface TaskCardProps {
    task: Task;
}

export function TaskCard({ task }: TaskCardProps) {
    const navigate = useNavigate();
    const [showDeleteDialog, setShowDeleteDialog] = useState(false);
    const [showEditDialog, setShowEditDialog] = useState(false);

    return (
        <>
            <Card className="hover:shadow-md transition-shadow">
                <CardContent className="p-4">
                    <div className="flex items-start justify-between gap-4">
                        <div className="flex-1 space-y-2 min-w-0">
                            <div className="flex items-center gap-2 flex-wrap">
                                <h3 className="font-medium text-lg truncate leading-tight" title={task.title}>
                                    {task.title}
                                </h3>
                                <TaskStatusBadge status={task.status} />
                            </div>

                            {task.description && (
                                <p className="text-muted-foreground text-sm line-clamp-2">
                                    {task.description}
                                </p>
                            )}

                            {task.dueDate && (
                                <div className="flex items-center text-xs text-muted-foreground mt-2">
                                    <CalendarIcon className="mr-1 h-3 w-3" />
                                    {new Date(task.dueDate).toLocaleDateString()}
                                </div>
                            )}
                        </div>

                        <div className="flex items-center gap-1 shrink-0">
                            <Button
                                variant="ghost"
                                size="icon"
                                onClick={() => navigate(`/tasks/${task.id}`)}
                                aria-label="View task details"
                                className="h-8 w-8 text-muted-foreground hover:text-blue-600"
                                title="View details"
                            >
                                <Eye className="h-4 w-4" />
                            </Button>
                            <Button
                                variant="ghost"
                                size="icon"
                                onClick={() => setShowEditDialog(true)}
                                aria-label="Edit task"
                                className="h-8 w-8 text-muted-foreground hover:text-primary"
                                title="Edit"
                            >
                                <Pencil className="h-4 w-4" />
                            </Button>
                            <Button
                                variant="ghost"
                                size="icon"
                                onClick={() => setShowDeleteDialog(true)}
                                aria-label="Delete task"
                                className="h-8 w-8 text-muted-foreground hover:text-red-600 hover:bg-red-50"
                                title="Delete"
                            >
                                <Trash2 className="h-4 w-4" />
                            </Button>
                        </div>
                    </div>
                </CardContent>
            </Card>

            <Dialog open={showEditDialog} onOpenChange={setShowEditDialog}>
                <DialogContent className="sm:max-w-[500px]">
                    <DialogHeader>
                        <DialogTitle>Edit Task</DialogTitle>
                    </DialogHeader>
                    <TaskForm
                        task={task}
                        onSuccess={() => setShowEditDialog(false)}
                        onCancel={() => setShowEditDialog(false)}
                    />
                </DialogContent>
            </Dialog>

            <DeleteTaskDialog
                taskId={task.id}
                open={showDeleteDialog}
                onOpenChange={setShowDeleteDialog}
            />
        </>
    );
}
