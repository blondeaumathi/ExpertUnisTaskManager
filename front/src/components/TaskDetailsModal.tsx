import React from 'react';
import { useQuery } from '@tanstack/react-query';
import { getTaskById } from '../api/tasks';
import { Task } from '../models/Task';

interface TaskDetailsModalProps {
  taskId: string;
  onClose: () => void;
}

export const TaskDetailsModal: React.FC<TaskDetailsModalProps> = ({ taskId, onClose }) => {
  const { data: task, isLoading, error } = useQuery({
    queryKey: ['task', taskId],
    queryFn: () => getTaskById(taskId)
  });

  if (!taskId) return null;

  return (
    <div style={{
      position: 'fixed',
      top: 0,
      left: 0,
      right: 0,
      bottom: 0,
      backgroundColor: 'rgba(0, 0, 0, 0.6)',
      display: 'flex',
      justifyContent: 'center',
      alignItems: 'center',
      zIndex: 1100,
      backdropFilter: 'blur(4px)'
    }} onClick={onClose}>
      <div 
        style={{
          backgroundColor: 'white',
          padding: '2rem',
          borderRadius: '16px',
          width: '100%',
          maxWidth: '600px',
          maxHeight: '90vh',
          overflowY: 'auto',
          boxShadow: '0 20px 25px -5px rgba(0, 0, 0, 0.1)'
        }} 
        onClick={e => e.stopPropagation()}
      >
        <div style={{ display: 'flex', justifyContent: 'space-between', alignItems: 'flex-start', marginBottom: '1.5rem' }}>
          <h2 style={{ margin: 0, color: 'var(--text-primary)', fontSize: '1.5rem' }}>Détails de la tâche</h2>
          <button onClick={onClose} style={{ background: 'none', border: 'none', fontSize: '1.5rem', cursor: 'pointer', color: 'var(--text-secondary)' }}>&times;</button>
        </div>

        {isLoading && <p>Chargement des détails...</p>}
        {error && <p style={{ color: 'red' }}>Erreur lors du chargement</p>}

        {task && (
          <div style={{ display: 'flex', flexDirection: 'column', gap: '1.25rem' }}>
            <div>
              <label style={{ display: 'block', fontSize: '0.85rem', fontWeight: '600', color: 'var(--text-secondary)', marginBottom: '0.25rem' }}>Titre</label>
              <div style={{ fontSize: '1.1rem', fontWeight: '700' }}>{task.title}</div>
            </div>

            <div style={{ display: 'grid', gridTemplateColumns: '1fr 1fr', gap: '1rem' }}>
              <div>
                <label style={{ display: 'block', fontSize: '0.85rem', fontWeight: '600', color: 'var(--text-secondary)', marginBottom: '0.25rem' }}>Client</label>
                <div>{task.clientName || 'Inconnu'}</div>
              </div>
              <div>
                <label style={{ display: 'block', fontSize: '0.85rem', fontWeight: '600', color: 'var(--text-secondary)', marginBottom: '0.25rem' }}>Priorité</label>
                <span style={{
                    padding: '0.2rem 0.6rem',
                    borderRadius: '6px',
                    fontSize: '0.75rem',
                    fontWeight: '800',
                    backgroundColor: task.priority === 'High' ? '#fee2e2' : task.priority === 'Medium' ? '#fff7ed' : '#f0fdf4',
                    color: task.priority === 'High' ? '#991b1b' : task.priority === 'Medium' ? '#9a3412' : '#166534'
                }}>{task.priority}</span>
              </div>
            </div>

            <div>
              <label style={{ display: 'block', fontSize: '0.85rem', fontWeight: '600', color: 'var(--text-secondary)', marginBottom: '0.25rem' }}>Services</label>
              <div style={{ display: 'flex', flexWrap: 'wrap', gap: '0.5rem' }}>
                {task.services?.map(s => (
                  <span key={s} style={{ backgroundColor: '#f3f4f6', padding: '0.2rem 0.5rem', borderRadius: '4px', fontSize: '0.85rem' }}>{s}</span>
                ))}
              </div>
            </div>

            <div>
              <label style={{ display: 'block', fontSize: '0.85rem', fontWeight: '600', color: 'var(--text-secondary)', marginBottom: '0.25rem' }}>Responsables</label>
              <div style={{ fontSize: '0.9rem' }}>{task.responsibleUserNames?.join(', ') || 'Aucun'}</div>
            </div>

            <div>
              <label style={{ display: 'block', fontSize: '0.85rem', fontWeight: '600', color: 'var(--text-secondary)', marginBottom: '0.25rem' }}>Échéance</label>
              <div style={{ fontWeight: '600' }}>{new Date(task.deadline).toLocaleDateString()}</div>
            </div>

            {task.internalComment && (
              <div>
                <label style={{ display: 'block', fontSize: '0.85rem', fontWeight: '600', color: 'var(--text-secondary)', marginBottom: '0.25rem' }}>Commentaires internes</label>
                <div style={{ 
                  backgroundColor: '#f9fafb', 
                  padding: '1rem', 
                  borderRadius: '8px', 
                  fontSize: '0.9rem', 
                  lineHeight: '1.5',
                  border: '1px solid #e5e7eb',
                  whiteSpace: 'pre-wrap'
                }}>
                  {task.internalComment}
                </div>
              </div>
            )}
            
            <div style={{ marginTop: '1rem', paddingTop: '1rem', borderTop: '1px solid #eee', display: 'flex', justifyContent: 'flex-end' }}>
              <button 
                onClick={onClose}
                style={{
                  padding: '0.6rem 1.5rem',
                  backgroundColor: '#f3f4f6',
                  border: 'none',
                  borderRadius: '8px',
                  fontWeight: '600',
                  cursor: 'pointer',
                  color: '#111827'
                }}
              >
                Fermer
              </button>
            </div>
          </div>
        )}
      </div>
    </div>
  );
};
