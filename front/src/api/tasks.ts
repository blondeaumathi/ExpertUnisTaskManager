import { axiosClient } from './axiosClient';
import { Task, TaskFilterDto, PaginatedResult, CreateTaskRequest, UpdateTacheRequest } from '../models/Task';
import { Client, CreateClientRequest } from '../models/Client';

// backend returns PaginatedResult<Task>
export const fetchTasks = async (
  pageNumber = 1,
  pageSize = 20,
  filters: TaskFilterDto = {}
): Promise<PaginatedResult<Task>> => {
  const body = { ...filters, pageNumber, pageSize };
  const { data } = await axiosClient.post<{ success: boolean; data?: PaginatedResult<Task> }>('/tasks/filter', body);
  if (!data.success || !data.data) throw new Error('Erreur API');
  return data.data;
};

export const getTaskById = async (taskId: string): Promise<Task> => {
  const { data } = await axiosClient.get<{ success: boolean; data?: Task }>(`/tasks/${taskId}`);
  if (!data.success || !data.data) throw new Error('Tâche non trouvée');
  return data.data;
};

export const updateTaskStatus = async (id: string, status: Task['status']) => {
  const { data } = await axiosClient.patch<Task>(`/tasks/${id}/status`, { status });
  return data;
};

export const createTask = async (
  task: CreateTaskRequest
) => {
  try {
    const { data } = await axiosClient.post<{ success: boolean; data?: Task; message?: string }>('/tasks', task);
    if (!data.success) {
      throw new Error(data.message || 'Erreur lors de la création de la tâche');
    }
    return data;
  } catch (error: any) {
    const message = error?.response?.data?.message || error?.message || 'Erreur lors de la création de la tâche';
    throw new Error(message);
  }
};

export const updateTask = async (taskId: string, request: UpdateTacheRequest) => {
  const { data } = await axiosClient.put<{ success: boolean; data?: Task; message?: string }>(`/tasks/${taskId}`, request);
  return data;
};

export const deleteTask = async (taskId: string) => {
  const { data } = await axiosClient.delete<{ success: boolean; message?: string }>(`/tasks/${taskId}`);
  return data;
};

export const exportTasksToExcel = async (filters: TaskFilterDto = {}) => {
  const { data } = await axiosClient.post('/tasks/export/excel', filters, {
    responseType: 'blob'
  });
  return data;
};

export const createClient = async (client: CreateClientRequest) => {
  const { data } = await axiosClient.post<{ success: boolean; data?: Client; message?: string }>('/clients', {
    CompanyName: client.companyName,
    LastName: client.lastName,
    FirstName: client.firstName,
    ServiceIds: client.serviceIds,
    ResponsibleUserIds: client.responsibleUserIds,
    Notes: client.notes,
    Email: client.email,
  });
  return data;
};

export const updateClient = async (clientId: string | number, request: any) => {
  const { data } = await axiosClient.put<{ success: boolean; data?: any; message?: string }>(`/clients/${clientId}`, request);
  return data;
};

export const getClientById = async (clientId: string): Promise<Client> => {
  const { data } = await axiosClient.get<{ success: boolean; data?: Client }>(`/clients/${clientId}`);
  if (!data.success || !data.data) throw new Error('Client non trouvé');
  return data.data;
};

export const getClientTasks = async (clientId: string | number): Promise<Task[]> => {
  const { data } = await axiosClient.get<{ success: boolean; data?: Task[] }>(`/clients/${clientId}/tasks`);
  return data.data || [];
};

export const deleteClient = async (clientId: string | number) => {
  const { data } = await axiosClient.delete<{ success: boolean; message?: string }>(`/clients/${clientId}`);
  return data;
};


const toArray = (val: unknown): any[] => {
  if (Array.isArray(val)) return val;
  if (val && typeof val === 'object') {
    const v = val as any;
    // { data: { items: [] } } — paginated wrapper
    if (Array.isArray(v?.data?.items)) return v.data.items;
    // { data: [] } — simple wrapper
    if (Array.isArray(v?.data)) return v.data;
    // { items: [] }
    if (Array.isArray(v?.items)) return v.items;
  }
  return [];
};

export const fetchClients = async (): Promise<Client[]> => {
  try {
    const { data } = await axiosClient.get('/clients');
    return toArray(data);
  } catch {
    return [];
  }
};

export const fetchUsers = async (): Promise<any[]> => {
  try {
    const { data } = await axiosClient.get('/users');
    return toArray(data);
  } catch {
    return [];
  }
};

export const fetchServices = async (): Promise<any[]> => {
  try {
    const { data } = await axiosClient.get('/services');
    return toArray(data);
  } catch {
    return [];
  }
};
