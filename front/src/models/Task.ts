export type TaskStatus = 'AFaire' | 'EnCours' | 'AttenteClient' | 'Termine' | 'Archive';

export interface Task {
  id: string;
  title: string;
  description?: string;
  clientId: string;
  clientName?: string;
  services: string[];
  serviceIds: number[];
  responsibleUserIds: string[];
  responsibleUserNames: string[];
  deadline: string; // ISO date
  status: TaskStatus;
  priority: string;
  internalComment?: string;
  createdAt: string;
  updatedAt: string;
  completedAt?: string;
  isOverdue?: boolean;
  daysUntilDeadline?: number;
}

export interface TaskFilterDto {
  service?: string;
  status?: string;
  responsibleUserId?: string;
  clientId?: string;
  deadlineFrom?: string;
  deadlineTo?: string;
  searchText?: string;
}

export interface CreateTaskRequest {
  title: string;
  description?: string;
  clientId: string;
  serviceIds: number[];
  responsibleUserIds: string[];
  deadline: string;
  priority?: string;
  internalComment?: string;
}

export interface UpdateTacheRequest {
  title: string;
  description?: string;
  clientId: string;
  serviceIds: number[];
  responsibleUserIds: string[];
  deadline: string;
  priority?: string;
  status?: string;
  internalComment?: string;
}

export interface PaginatedResult<T> {
  items: T[];
  totalCount: number;
  pageNumber: number;
  pageSize: number;
  totalPages: number;
  hasNextPage: boolean;
  hasPreviousPage: boolean;
}
