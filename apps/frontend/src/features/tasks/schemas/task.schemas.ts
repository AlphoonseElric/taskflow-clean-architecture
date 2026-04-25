import { z } from 'zod';

export const taskSchema = z.object({
    title: z.string().min(1, 'Title is required').max(100),
    description: z.string().max(500).optional().nullable(),
    status: z.enum(['Pending', 'InProgress', 'Done']).optional(),
    dueDate: z.string().optional().nullable(),
});

export type TaskFormData = z.infer<typeof taskSchema>;
