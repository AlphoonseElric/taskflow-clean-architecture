import { useState } from 'react';
import { TaskList } from '../components/TaskList';
import { TaskForm } from '../components/TaskForm';
import { Button } from '@/components/ui/button';
import { Select, SelectContent, SelectItem, SelectTrigger, SelectValue } from '@/components/ui/select';
import { Dialog, DialogContent, DialogHeader, DialogTitle, DialogTrigger } from '@/components/ui/dialog';
import { Plus } from 'lucide-react';
import type { TaskStatus } from '@/types/task';

export function TasksPage() {
    const [statusFilter, setStatusFilter] = useState<TaskStatus | 'All'>('All');
    const [isDialogOpen, setIsDialogOpen] = useState(false);

    return (
        <div className="space-y-6">
            <div className="flex flex-col sm:flex-row justify-between items-start sm:items-center gap-4">
                <div>
                    <h1 className="text-3xl font-bold tracking-tight">Tasks</h1>
                    <p className="text-muted-foreground mt-1">Manage and track your tasks here.</p>
                </div>

                <div className="flex items-center gap-3 w-full sm:w-auto">
                    <Select
                        value={statusFilter}
                        onValueChange={(val: any) => setStatusFilter(val)}
                    >
                        <SelectTrigger aria-label="Filter status" className="w-full sm:w-[150px]">
                            <SelectValue placeholder="Filter by status" />
                        </SelectTrigger>
                        <SelectContent>
                            <SelectItem value="All">All Tasks</SelectItem>
                            <SelectItem value="Pending">Pending</SelectItem>
                            <SelectItem value="InProgress">In Progress</SelectItem>
                            <SelectItem value="Done">Done</SelectItem>
                        </SelectContent>
                    </Select>

                    <Dialog open={isDialogOpen} onOpenChange={setIsDialogOpen}>
                        <DialogTrigger render={<Button />}>
                            <Plus className="mr-2 h-4 w-4" />
                            New Task
                        </DialogTrigger>
                        <DialogContent className="sm:max-w-[500px]">
                            <DialogHeader>
                                <DialogTitle>Create New Task</DialogTitle>
                            </DialogHeader>
                            <TaskForm
                                onSuccess={() => setIsDialogOpen(false)}
                                onCancel={() => setIsDialogOpen(false)}
                            />
                        </DialogContent>
                    </Dialog>
                </div>
            </div>

            <TaskList status={statusFilter} />
        </div>
    );
}
