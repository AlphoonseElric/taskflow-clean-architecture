import { fetchClient } from './client';
import type { Task, CreateTaskDto, UpdateTaskDto, TaskStatus } from '../../types/task';

export interface GetTasksResponse {
    items: Task[];
    totalCount: number;
    pageNumber: number;
    totalPages: number;
    hasNextPage: boolean;
    hasPreviousPage: boolean;
}

const API_BASE = import.meta.env.VITE_API_TASKS_URL || '/api';

export const tasksApi = {
    getTasks: (status?: TaskStatus) => {
        let url = `${API_BASE}/tasks`;
        if (status) {
            url += `?status=${status}`;
        }
        return fetchClient<GetTasksResponse>(url);
    },

    getTaskById: (id: string) =>
        fetchClient<Task>(`${API_BASE}/tasks/${id}`),

    createTask: (dto: CreateTaskDto) =>
        fetchClient<Task>(`${API_BASE}/tasks`, {
            method: 'POST',
            body: JSON.stringify(dto),
        }),

    updateTask: (id: string, dto: UpdateTaskDto) =>
        fetchClient<void>(`${API_BASE}/tasks/${id}`, {
            method: 'PUT',
            body: JSON.stringify(dto),
        }),

    deleteTask: (id: string) =>
        fetchClient<void>(`${API_BASE}/tasks/${id}`, {
            method: 'DELETE',
        }),
};
