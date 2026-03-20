import { z } from 'zod';

export const taskSchema = z.object({
  title: z.string().min(1, 'Le titre est obligatoire'),
  service: z.string().min(1, 'Le service est obligatoire'),
  responsibleUserId: z.string().min(1, 'Le responsable est obligatoire'),
  clientId: z.string().min(1, 'Le client est obligatoire'),
  deadline: z.string().refine(d => !isNaN(Date.parse(d)), 'Date invalide'),
});
