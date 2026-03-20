import React from 'react';
import { Task } from '../models/Task';
import { StatusSwitcher } from './StatusSwitcher';
import { EditTaskModal } from './EditTaskModal';
import { deleteTask } from '../api/tasks';
import { useMutation, useQueryClient } from '@tanstack/react-query';
import { TaskDetailsModal } from './TaskDetailsModal';

interface TaskTableProps {
  tasks: Task[];
  clients: any[];
  users: any[];
  services: any[];
}

export const TaskTable: React.FC<TaskTableProps> = ({ tasks, clients, users, services }) => {
  const queryClient = useQueryClient();
  const [selectedTask, setSelectedTask] = React.useState<Task | null>(null);
  const [isEditModalOpen, setIsEditModalOpen] = React.useState(false);
  const [detailTaskId, setDetailTaskId] = React.useState<string | null>(null);

  const deleteMutation = useMutation({
    mutationFn: (id: string) => deleteTask(id),
    onSuccess: () => {
      queryClient.invalidateQueries({ queryKey: ['tasks'] });
      queryClient.invalidateQueries({ queryKey: ['dashboard'] });
    },
    onError: (err: any) => {
      alert(err?.response?.data?.message || 'Erreur lors de la suppression');
    }
  });

  const handleDelete = (task: Task) => {
    if (window.confirm(`Supprimer la tâche "${task.title}" ?`)) {
      deleteMutation.mutate(task.id);
    }
  };

  const handleEdit = (task: Task) => {
    setSelectedTask(task);
    setIsEditModalOpen(true);
  };

  const now = new Date();
  return (
    <div style={{
      backgroundColor: 'var(--surface-color)',
      borderRadius: '12px',
      boxShadow: '0 4px 6px -1px rgba(0, 0, 0, 0.05)',
      overflow: 'hidden'
    }}>
      <table style={{ width: '100%', borderCollapse: 'collapse', textAlign: 'left' }}>
        <thead>
          <tr style={{ backgroundColor: '#f9fafb', borderBottom: '2px solid var(--border-color)' }}>
            <th style={{ padding: '1rem', fontWeight: '600', color: 'var(--text-secondary)' }}>Titre</th>
            <th style={{ padding: '1rem', fontWeight: '600', color: 'var(--text-secondary)' }}>Service</th>
            <th style={{ padding: '1rem', fontWeight: '600', color: 'var(--text-secondary)' }}>Responsable</th>
            <th style={{ padding: '1rem', fontWeight: '600', color: 'var(--text-secondary)' }}>Client</th>
            <th style={{ padding: '1rem', fontWeight: '600', color: 'var(--text-secondary)' }}>Deadline</th>
            <th style={{ padding: '1rem', fontWeight: '600', color: 'var(--text-secondary)' }}>Statut</th>
            <th style={{ padding: '1rem', fontWeight: '600', color: 'var(--text-secondary)', textAlign: 'right' }}>Actions</th>
          </tr>
        </thead>
        <tbody>
          {tasks.map(task => {
            const deadline = new Date(task.deadline);
            const isLate = deadline < now && task.status !== 'Termine' && task.status !== 'Archive';
            const isDueSoon = (deadline.getTime() - now.getTime()) / (1000 * 60 * 60 * 24) < 7 && task.status !== 'Termine' && task.status !== 'Archive';
            return (
              <tr
                key={task.id}
                style={{
                  backgroundColor: isLate ? '#fef2f2' : 'transparent',
                  borderBottom: '1px solid var(--border-color)',
                  transition: 'background-color 0.2s'
                }}
              >
                <td style={{ padding: '1rem', fontWeight: '500' }}>
                  <span 
                    onClick={() => setDetailTaskId(task.id)}
                    style={{ 
                      cursor: 'pointer', 
                      color: 'var(--primary-color)', 
                      textDecoration: 'none',
                      transition: 'border-bottom 0.2s'
                    }}
                    onMouseOver={e => e.currentTarget.style.textDecoration = 'underline'}
                    onMouseOut={e => e.currentTarget.style.textDecoration = 'none'}
                  >
                    {task.title}
                  </span>
                </td>
                <td className="px-6 py-4 whitespace-nowrap text-sm text-gray-500">{task.services?.join(', ') || 'N/A'}</td>
                <td className="px-6 py-4 whitespace-nowrap text-sm text-gray-500" title={task.responsibleUserIds?.join(', ')}>
                  {task.responsibleUserNames?.join(', ') || 'N/A'}
                </td>
                <td className="px-6 py-4 whitespace-nowrap text-sm text-gray-900">{task.clientName || 'N/A'}</td>
                <td style={{ padding: '1rem', color: isDueSoon ? '#ef4444' : 'var(--text-secondary)', fontWeight: isDueSoon ? '600' : 'normal' }}>
                  {deadline.toLocaleDateString()}
                </td>
                <td style={{ padding: '1rem' }}>
                  <StatusSwitcher task={task} />
                </td>
                <td style={{ padding: '1rem', textAlign: 'right' }}>
                  <div style={{ display: 'flex', gap: '0.5rem', justifyContent: 'flex-end' }}>
                    <button 
                      onClick={() => handleEdit(task)}
                      title="Modifier"
                      style={{ background: 'none', border: 'none', cursor: 'pointer', color: 'var(--text-secondary)' }}
                    >
                      ✏️
                    </button>
                    <button 
                      onClick={() => handleDelete(task)}
                      disabled={deleteMutation.isPending}
                      title="Supprimer"
                      style={{ background: 'none', border: 'none', cursor: 'pointer', color: '#ef4444', opacity: deleteMutation.isPending ? 0.5 : 1 }}
                    >
                      🗑️
                    </button>
                  </div>
                </td>
              </tr>
            );
          })}
          {tasks.length === 0 && (
            <tr>
              <td colSpan={7} style={{ padding: '3rem 1rem', textAlign: 'center', color: 'var(--text-secondary)' }}>
                Aucune tâche trouvée
              </td>
            </tr>
          )}
        </tbody>
      </table>

      {isEditModalOpen && selectedTask && (
        <EditTaskModal
          task={selectedTask}
          clients={clients}
          users={users}
          services={services}
          onClose={() => {
            setIsEditModalOpen(false);
            setSelectedTask(null);
          }}
        />
      )}
    </div>
  );
};
