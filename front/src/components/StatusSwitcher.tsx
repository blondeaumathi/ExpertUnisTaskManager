import React from 'react';
import { Task, TaskStatus } from '../models/Task';

// Note: query key shape changed to include filters/page but invalidation will use prefix

import { updateTaskStatus } from '../api/tasks';
import { useMutation, useQueryClient } from '@tanstack/react-query';

interface StatusSwitcherProps {
  task: Task;
}

const statuses: TaskStatus[] = ['AFaire', 'EnCours', 'AttenteClient', 'Termine', 'Archive'];

const statusLabels: Record<TaskStatus, string> = {
  AFaire: 'À faire',
  EnCours: 'En cours',
  AttenteClient: 'En attente',
  Termine: 'Terminé',
  Archive: 'Archivé'
};

export const StatusSwitcher: React.FC<StatusSwitcherProps> = ({ task }) => {
  const queryClient = useQueryClient();
  const mutation = useMutation({
    mutationFn: (newStatus: TaskStatus) => updateTaskStatus(task.id, newStatus),
    onMutate: async (newStatus) => {
      // Cancel any outgoing refetches (so they don't overwrite our optimistic update)
      await queryClient.cancelQueries({ queryKey: ['tasks'] });

      // Snapshot the previous value
      const previousQueries = queryClient.getQueriesData<any>({ queryKey: ['tasks'] });

      // Optimistically update all queries that might contain this task
      queryClient.setQueriesData({ queryKey: ['tasks'] }, (old: any) => {
        if (!old || !old.items) return old;
        return {
          ...old,
          items: old.items.map((t: Task) => t.id === task.id ? { ...t, status: newStatus } : t)
        };
      });

      return { previousQueries };
    },
    onError: (_err: any, _variables: any, context: any) => {
      if (context?.previousQueries) {
        context.previousQueries.forEach(([queryKey, queryData]: [any, any]) => {
          queryClient.setQueryData(queryKey, queryData);
        });
      }
    },
    onSettled: () => {
      queryClient.invalidateQueries({ queryKey: ['tasks'] });
    },
  });

  return (
    <select
      value={task.status}
      onChange={e => mutation.mutate(e.target.value as TaskStatus)}
      style={{ border: '1px solid #d1d5db', padding: '0.25rem', borderRadius: '0.25rem' }}
    >
      {statuses.map(s => (
        <option key={s} value={s}>{statusLabels[s]}</option>
      ))}
    </select>
  );
};
