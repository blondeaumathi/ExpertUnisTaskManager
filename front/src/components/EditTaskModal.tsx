import React, { useState, useEffect } from 'react';
import { useMutation, useQueryClient } from '@tanstack/react-query';
import { updateTask } from '../api/tasks';
import { Task, TaskStatus, UpdateTacheRequest } from '../models/Task';

interface EditTaskModalProps {
    task: Task;
    clients: any[];
    users: any[];
    services: Array<{ id: number; nom: string }>;
    onClose: () => void;
}

const inputStyle: React.CSSProperties = {
    width: '100%',
    padding: '0.75rem 1rem',
    border: '2px solid #e5e7eb',
    borderRadius: '10px',
    fontSize: '0.95rem',
    boxSizing: 'border-box',
};

export const EditTaskModal: React.FC<EditTaskModalProps> = ({ task, clients, users, services: servicesList, onClose }) => {
    const queryClient = useQueryClient();
    
    const [title, setTitle] = useState(task.title);
    const [clientId, setClientId] = useState(String(task.clientId));
    const [selectedServiceIds, setSelectedServiceIds] = useState<number[]>(task.serviceIds || []);
    const [selectedResponsibleUserIds, setSelectedResponsibleUserIds] = useState<string[]>(task.responsibleUserIds || []);
    const [deadline, setDeadline] = useState(task.deadline.split('T')[0]);
    const [priority, setPriority] = useState(task.priority);
    const [status, setStatus] = useState<TaskStatus>(task.status);
    const [internalComment, setInternalComment] = useState(task.internalComment || '');
    const [error, setError] = useState('');

    const mutation = useMutation({
        mutationFn: () => updateTask(task.id, {
            title,
            clientId,
            serviceIds: selectedServiceIds,
            responsibleUserIds: selectedResponsibleUserIds,
            deadline,
            priority,
            status,
            internalComment,
        }),
        onSuccess: () => {
            queryClient.invalidateQueries({ queryKey: ['tasks'] });
            onClose();
        },
        onError: (err: any) => {
            setError(err?.response?.data?.message || 'Erreur lors de la modification');
        }
    });

    const handleSubmit = (e: React.FormEvent) => {
        e.preventDefault();
        mutation.mutate();
    };

    return (
        <div onClick={onClose} style={{ position: 'fixed', inset: 0, backgroundColor: 'rgba(0,0,0,0.5)', zIndex: 1000, display: 'flex', alignItems: 'center', justifyContent: 'center' }}>
            <div onClick={e => e.stopPropagation()} style={{ backgroundColor: 'white', padding: '2rem', borderRadius: '16px', width: '100%', maxWidth: '600px', maxHeight: '90vh', overflowY: 'auto' }}>
                <h2 style={{ marginTop: 0 }}>Modifier la tâche</h2>
                {error && <div style={{ color: 'red', marginBottom: '1rem' }}>{error}</div>}
                
                <form onSubmit={handleSubmit}>
                    <div style={{ marginBottom: '1rem' }}>
                        <label style={{ display: 'block', marginBottom: '0.5rem' }}>Titre</label>
                        <input type="text" value={title} onChange={e => setTitle(e.target.value)} style={inputStyle} required />
                    </div>

                    <div style={{ display: 'grid', gridTemplateColumns: '1fr 1fr', gap: '1rem', marginBottom: '1rem' }}>
                        <div>
                            <label style={{ display: 'block', marginBottom: '0.5rem' }}>Client</label>
                            <select value={clientId} onChange={e => setClientId(e.target.value)} style={inputStyle}>
                                {clients.map(c => <option key={c.id} value={c.id}>{c.companyName || c.nomSociete}</option>)}
                            </select>
                        </div>
                        <div>
                            <label style={{ display: 'block', marginBottom: '0.5rem' }}>Date limite</label>
                            <input type="date" value={deadline} onChange={e => setDeadline(e.target.value)} style={inputStyle} required />
                        </div>
                    </div>

                    <div style={{ display: 'grid', gridTemplateColumns: '1fr 1fr', gap: '1rem', marginBottom: '1rem' }}>
                        <div>
                            <label style={{ display: 'block', marginBottom: '0.5rem' }}>Services</label>
                            <select multiple value={selectedServiceIds.map(String)} onChange={e => setSelectedServiceIds(Array.from(e.target.selectedOptions, o => Number(o.value)))} style={{ ...inputStyle, height: '100px' }}>
                                {servicesList.map(s => <option key={s.id} value={s.id}>{s.nom}</option>)}
                            </select>
                        </div>
                        <div>
                            <label style={{ display: 'block', marginBottom: '0.5rem' }}>Responsables</label>
                            <select multiple value={selectedResponsibleUserIds} onChange={e => setSelectedResponsibleUserIds(Array.from(e.target.selectedOptions, o => o.value))} style={{ ...inputStyle, height: '100px' }}>
                                {users.map(u => <option key={u.id} value={u.id}>{u.name || u.userName}</option>)}
                            </select>
                        </div>
                    </div>

                    <div style={{ display: 'grid', gridTemplateColumns: '1fr 1fr', gap: '1rem', marginBottom: '1rem' }}>
                        <div>
                            <label style={{ display: 'block', marginBottom: '0.5rem' }}>Priorité</label>
                            <select value={priority} onChange={e => setPriority(e.target.value)} style={inputStyle}>
                                <option value="Basse">🟢 Basse</option>
                                <option value="Normale">🟡 Normale</option>
                                <option value="Haute">🔴 Haute</option>
                            </select>
                        </div>
                        <div>
                            <label style={{ display: 'block', marginBottom: '0.5rem' }}>Statut</label>
                            <select value={status} onChange={e => setStatus(e.target.value as TaskStatus)} style={inputStyle}>
                                <option value="AFaire">À faire</option>
                                <option value="EnCours">En cours</option>
                                <option value="AttenteClient">En attente client</option>
                                <option value="Termine">Terminé</option>
                                <option value="Archive">Archivé</option>
                            </select>
                        </div>
                    </div>

                    <div style={{ marginBottom: '1.5rem' }}>
                        <label style={{ display: 'block', marginBottom: '0.5rem' }}>Notes</label>
                        <textarea value={internalComment} onChange={e => setInternalComment(e.target.value)} rows={3} style={{ ...inputStyle, resize: 'vertical' }} />
                    </div>

                    <div style={{ display: 'flex', gap: '1rem', justifyContent: 'flex-end' }}>
                        <button type="button" onClick={onClose} style={{ padding: '0.75rem 1.5rem', border: '1px solid #e5e7eb', borderRadius: '10px', background: 'none', cursor: 'pointer', color: '#111827' }}>Annuler</button>
                        <button type="submit" disabled={mutation.isPending} style={{ padding: '0.75rem 1.75rem', backgroundColor: 'var(--primary-color)', color: 'white', border: 'none', borderRadius: '10px', fontWeight: '700', cursor: 'pointer' }}>
                            {mutation.isPending ? 'Enregistrement...' : 'Enregistrer'}
                        </button>
                    </div>
                </form>
            </div>
        </div>
    );
};
