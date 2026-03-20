import { axiosClient } from './axiosClient';

export interface DashboardStats {
  totalTasksInProgress: number;
  overdueTasks: number;
  tasksDueWithin7Days: number;
  completedTasksThisMonth: number;
  tasksByService: Record<string, number>;
  tasksByResponsible: Record<string, number>;
  tasksByStatus: Record<string, number>;
  urgentTasks: any[];
}

export const fetchDashboardStats = async (userId?: string): Promise<DashboardStats> => {
  const url = userId ? `/dashboard/stats/user/${userId}` : '/dashboard/stats';
  const { data } = await axiosClient.get<{ success: boolean; data?: DashboardStats }>(url);
  if (!data.success || !data.data) throw new Error('Erreur API dashboard');
  return data.data;
};

export const exportDashboardToExcel = async () => {
  const { data } = await axiosClient.get('/dashboard/export/excel', {
    responseType: 'blob'
  });
  return data;
};

export const fetchTasksByService = async (): Promise<Record<string, number>> => {
  const { data } = await axiosClient.get<{ success: boolean; data?: Record<string, number> }>('/dashboard/tasks-by-service');
  return data.data || {};
};

export const fetchTasksByResponsible = async (): Promise<Record<string, number>> => {
  const { data } = await axiosClient.get<{ success: boolean; data?: Record<string, number> }>('/dashboard/tasks-by-responsible');
  return data.data || {};
};

export const fetchTasksByStatus = async (): Promise<Record<string, number>> => {
  const { data } = await axiosClient.get<{ success: boolean; data?: Record<string, number> }>('/dashboard/tasks-by-status');
  return data.data || {};
};
