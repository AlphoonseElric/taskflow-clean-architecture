export type TaskStatus = 'Pending' | 'InProgress' | 'Done';

export interface Task {
    id: string;
    userId: string;
    title: string;
    description: string | null;
    status: TaskStatus;
    dueDate: string | null;
    createdAt: string;
    updatedAt: string | null;
}

export interface CreateTaskDto {
    title: string;
    description?: string;
    status?: TaskStatus;
    dueDate?: string;
}

export interface UpdateTaskDto {
    title?: string;
    description?: string;
    status?: TaskStatus;
    dueDate?: string;
}
