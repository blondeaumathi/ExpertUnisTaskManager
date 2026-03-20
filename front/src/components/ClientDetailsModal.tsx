import React from 'react';
import { useQuery } from '@tanstack/react-query';
import { getClientById, getClientTasks } from '../api/tasks';
import { Client } from '../models/Client';
import { Task } from '../models/Task';

interface ClientDetailsModalProps {
  clientId: string | number;
  onClose: () => void;
}

export const ClientDetailsModal: React.FC<ClientDetailsModalProps> = ({ clientId, onClose }) => {
  const { data: client, isLoading: clientLoading } = useQuery({
    queryKey: ['client', clientId],
    queryFn: () => getClientById(String(clientId)),
    enabled: !!clientId
  });

  const { data: tasks = [], isLoading: tasksLoading } = useQuery({
    queryKey: ['clientTasks', clientId],
    queryFn: () => getClientTasks(clientId),
    enabled: !!clientId
  });

  if (!clientId) return null;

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
          maxWidth: '800px',
          maxHeight: '90vh',
          overflowY: 'auto',
          boxShadow: '0 20px 25px -5px rgba(0, 0, 0, 0.1)'
        }} 
        onClick={e => e.stopPropagation()}
      >
        <div style={{ display: 'flex', justifyContent: 'space-between', alignItems: 'flex-start', marginBottom: '2rem' }}>
          <div>
            <h2 style={{ margin: 0, color: 'var(--text-primary)', fontSize: '1.75rem', fontWeight: '800' }}>
                {client?.companyName || 'Détails du client'}
            </h2>
            <p style={{ margin: '0.25rem 0 0 0', color: 'var(--text-secondary)', fontSize: '0.95rem' }}>
                Fiche complète et historique des tâches
            </p>
          </div>
          <button onClick={onClose} style={{ background: 'none', border: 'none', fontSize: '1.5rem', cursor: 'pointer', color: 'var(--text-secondary)' }}>&times;</button>
        </div>

        {clientLoading ? (
            <p>Chargement des informations...</p>
        ) : client ? (
          <div style={{ display: 'grid', gridTemplateColumns: '1fr 2fr', gap: '2.5rem' }}>
            {/* Info Column */}
            <div style={{ display: 'flex', flexDirection: 'column', gap: '1.5rem' }}>
                <div>
                   <label style={{ display: 'block', fontSize: '0.8rem', fontWeight: '700', color: 'var(--text-secondary)', textTransform: 'uppercase', marginBottom: '0.5rem' }}>Contact Principal</label>
                   <div style={{ fontWeight: '700', fontSize: '1.1rem' }}>{client.firstName} {client.lastName}</div>
                   <div style={{ fontSize: '0.9rem', color: 'var(--text-secondary)' }}>{client.email}</div>
                </div>

                <div>
                   <label style={{ display: 'block', fontSize: '0.8rem', fontWeight: '700', color: 'var(--text-secondary)', textTransform: 'uppercase', marginBottom: '0.5rem' }}>Responsables</label>
                   <div style={{ fontSize: '0.95rem' }}>{client.responsibleUserNames?.join(', ') || 'Aucun'}</div>
                </div>

                <div>
                   <label style={{ display: 'block', fontSize: '0.8rem', fontWeight: '700', color: 'var(--text-secondary)', textTransform: 'uppercase', marginBottom: '0.5rem' }}>Services souscrits</label>
                   <div style={{ display: 'flex', flexWrap: 'wrap', gap: '0.4rem' }}>
                        {client.services?.map(s => (
                            <span key={s} style={{ backgroundColor: '#f3f4f6', padding: '0.25rem 0.6rem', borderRadius: '6px', fontSize: '0.85rem', fontWeight: '500' }}>{s}</span>
                        ))}
                   </div>
                </div>

                {client.notes && (
                    <div>
                        <label style={{ display: 'block', fontSize: '0.8rem', fontWeight: '700', color: 'var(--text-secondary)', textTransform: 'uppercase', marginBottom: '0.5rem' }}>Notes / Instructions</label>
                        <div style={{ fontSize: '0.9rem', color: 'var(--text-secondary)', backgroundColor: '#fffbeb', padding: '1rem', borderRadius: '8px', borderLeft: '4px solid #f59e0b', whiteSpace: 'pre-wrap' }}>
                            {client.notes}
                        </div>
                    </div>
                )}
            </div>

            {/* Tasks Column */}
            <div>
               <h3 style={{ margin: '0 0 1rem 0', fontSize: '1.1rem', fontWeight: '700' }}>Historique des tâches ({tasks.length})</h3>
               {tasksLoading ? <p>Chargement des tâches...</p> : tasks.length === 0 ? (
                   <div style={{ padding: '2rem', textAlign: 'center', backgroundColor: '#f9fafb', borderRadius: '12px', color: 'var(--text-secondary)' }}>
                       Aucune tâche pour ce client.
                   </div>
               ) : (
                   <div style={{ display: 'flex', flexDirection: 'column', gap: '0.75rem' }}>
                       {tasks.map(t => (
                           <div key={t.id} style={{ padding: '1rem', border: '1px solid #edf2f7', borderRadius: '10px', fontSize: '0.9rem' }}>
                               <div style={{ display: 'flex', justifyContent: 'space-between', marginBottom: '0.25rem' }}>
                                   <span style={{ fontWeight: '700' }}>{t.title}</span>
                                   <span style={{
                                        fontSize: '0.75rem',
                                        padding: '0.1rem 0.5rem',
                                        borderRadius: '4px',
                                        backgroundColor: t.status === 'Termine' ? '#dcfce7' : '#fef9c3',
                                        color: t.status === 'Termine' ? '#166534' : '#854d0e'
                                   }}>{t.status}</span>
                               </div>
                               <div style={{ color: 'var(--text-secondary)', fontSize: '0.85rem' }}>
                                   Échéance: {new Date(t.deadline).toLocaleDateString()}
                               </div>
                           </div>
                       ))}
                   </div>
               )}
            </div>
          </div>
        ) : <p>Impossible de trouver le client.</p>}
        
        <div style={{ marginTop: '2.5rem', paddingTop: '1.5rem', borderTop: '1px solid #eee', display: 'flex', justifyContent: 'flex-end' }}>
          <button 
            onClick={onClose}
            style={{
              padding: '0.75rem 2rem',
              background: 'linear-gradient(135deg, #1e293b, #0f172a)',
              color: 'white',
              border: 'none',
              borderRadius: '10px',
              fontWeight: '700',
              cursor: 'pointer'
            }}
          >
            Fermer la fiche
          </button>
        </div>
      </div>
    </div>
  );
};
