import React, { useState, useMemo } from 'react';
import { useMutation, useQueryClient } from '@tanstack/react-query';
import { createTask } from '../api/tasks';
import { TaskStatus } from '../models/Task';
import { useUser } from '../hooks/useUser';

interface CreateTaskModalProps {
    clients: Array<{ id: string | number; nomSociete?: string; companyName?: string; name?: string }>;
    users: Array<{ id: string; userName?: string; name?: string; email?: string }>;
    services: Array<{ id: number; nom: string }>;
    onClose: () => void;
}

const inputStyle: React.CSSProperties = {
    width: '100%',
    padding: '0.75rem 1rem',
    border: '2px solid #e5e7eb',
    borderRadius: '10px',
    fontSize: '0.95rem',
    fontFamily: 'inherit',
    boxSizing: 'border-box',
    backgroundColor: '#fff',
    color: '#111827',
};

const labelStyle: React.CSSProperties = {
    display: 'block',
    fontWeight: '600',
    fontSize: '0.82rem',
    color: '#6b7280',
    marginBottom: '0.4rem',
    textTransform: 'uppercase',
    letterSpacing: '0.4px',
};

export const CreateTaskModal: React.FC<CreateTaskModalProps> = ({ clients, users, services: servicesList, onClose }) => {
    const queryClient = useQueryClient();
    const { user } = useUser();
    
    // Services autorisés pour l'utilisateur
    const allowedServices = useMemo(() => {
        if (!user) return servicesList;
        
        // Extraire les services depuis le token JWT
        const token = localStorage.getItem('token') || sessionStorage.getItem('token');
        if (!token) return servicesList;
        
        try {
            const payload = JSON.parse(atob(token.split('.')[1]));
            const assignedServices = payload.assigned_services || '';
            const userServices = assignedServices.split(',').map((s: string) => s.trim().toUpperCase());
            
            if (userServices.length === 0) return servicesList;
            
            // Mapping des services de la base vers le format attendu par le token
            const serviceToTokenMapping: { [key: string]: string } = {
                'Compta': 'COMPTA',
                'Juridique': 'JURIDIQUE',
                'Fiscal': 'FISCAL',
                'Social': 'SOCIAL',
                'Conseil': 'CONSEIL',
                'Audit': 'AUDIT',
                'Paie': 'PAIE',
                'Autre': 'AUTRE'
            };
            
            // Filtrer les services autorisés
            return servicesList.filter(s => {
                const tokenRole = serviceToTokenMapping[s.nom];
                return tokenRole && userServices.includes(tokenRole);
            });
        } catch {
            return servicesList;
        }
    }, [user, servicesList]);
    
    const [title, setTitle] = useState('');
    const [clientId, setClientId] = useState('');
    const [selectedServiceIds, setSelectedServiceIds] = useState<number[]>([]);
    const [selectedResponsibleUserIds, setSelectedResponsibleUserIds] = useState<string[]>([]);
    const [deadline, setDeadline] = useState('');
    const [priority, setPriority] = useState<'Basse' | 'Normale' | 'Haute'>('Normale');
    const [status, setStatus] = useState<TaskStatus>('AFaire');
    const [internalComment, setInternalComment] = useState('');
    const [submitError, setSubmitError] = useState('');
    const [validationError, setValidationError] = useState('');

    const mutation = useMutation({
        mutationFn: () =>
            createTask({
                title,
                clientId: String(clientId),
                serviceIds: selectedServiceIds,
                responsibleUserIds: selectedResponsibleUserIds,
                deadline,
                priority: priority === 'Normale' ? 'Normal' : priority,
                internalComment,
            }),
        onSuccess: () => {
            queryClient.invalidateQueries({ queryKey: ['tasks'] });
            queryClient.invalidateQueries({ queryKey: ['dashboard'] });
            onClose();
        },
        onError: (err: any) => {
            setSubmitError(err?.response?.data?.message || 'Erreur lors de la création');
        },
    });

    const handleSubmit = (e: React.FormEvent) => {
        e.preventDefault();
        setValidationError('');
        setSubmitError('');
        if (!title.trim()) { setValidationError('Le titre est requis'); return; }
        if (!clientId) { setValidationError('Veuillez sélectionner un client'); return; }
        if (selectedServiceIds.length === 0) { setValidationError('Veuillez sélectionner au moins un service'); return; }
        if (selectedResponsibleUserIds.length === 0) { setValidationError('Veuillez sélectionner au moins un responsable'); return; }
        if (!deadline) { setValidationError('La date limite est requise'); return; }
        
        // Validation de la date
        const deadlineDate = new Date(deadline);
        const today = new Date();
        today.setHours(0, 0, 0, 0);
        if (deadlineDate < today) { 
            setValidationError('La date limite doit être dans le futur'); 
            return; 
        }
        
        mutation.mutate();
    };

    return (
        <div
            onClick={onClose}
            style={{
                position: 'fixed', inset: 0,
                backgroundColor: 'rgba(0,0,0,0.55)',
                backdropFilter: 'blur(4px)',
                zIndex: 1000,
                display: 'flex',
                alignItems: 'center',
                justifyContent: 'center',
                padding: '1rem',
            }}
        >
            <div
                onClick={e => e.stopPropagation()}
                style={{
                    backgroundColor: '#fff',
                    borderRadius: '16px',
                    padding: '2rem',
                    width: '100%',
                    maxWidth: '600px',
                    maxHeight: '90vh',
                    overflowY: 'auto',
                    boxShadow: '0 25px 60px rgba(0,0,0,0.25)',
                }}
            >
                {/* Header */}
                <div style={{ display: 'flex', justifyContent: 'space-between', alignItems: 'flex-start', marginBottom: '1.5rem' }}>
                    <div>
                        <h2 style={{ margin: 0, fontSize: '1.4rem', fontWeight: '700', color: '#111827' }}>Nouvelle tâche</h2>
                        <p style={{ margin: '0.25rem 0 0', color: '#6b7280', fontSize: '0.875rem' }}>
                            Remplissez les informations ci-dessous
                        </p>
                    </div>
                    <button
                        type="button"
                        onClick={onClose}
                        style={{ background: 'none', border: 'none', fontSize: '1.4rem', cursor: 'pointer', color: '#9ca3af', lineHeight: 1 }}
                    >
                        ✕
                    </button>
                </div>

                {(validationError || submitError) && (
                    <div style={{
                        backgroundColor: '#fef2f2', border: '1px solid #fecaca',
                        borderLeft: '4px solid #ef4444', borderRadius: '8px',
                        padding: '0.75rem 1rem', marginBottom: '1.25rem',
                        color: '#991b1b', fontSize: '0.875rem',
                    }}>
                        ⚠️ {validationError || submitError}
                    </div>
                )}

                <form onSubmit={handleSubmit}>
                    {/* Title */}
                    <div style={{ marginBottom: '1.25rem' }}>
                        <label style={labelStyle}>Titre *</label>
                        <input
                            type="text"
                            value={title}
                            onChange={e => setTitle(e.target.value)}
                            placeholder="Description de la tâche..."
                            style={inputStyle}
                        />
                    </div>

                    {/* Client + Service */}
                    <div style={{ display: 'grid', gridTemplateColumns: '1fr 1fr', gap: '1rem', marginBottom: '1.25rem' }}>
                        <div>
                            <label style={labelStyle}>Client *</label>
                            <select value={clientId} onChange={e => setClientId(e.target.value)} style={inputStyle}>
                                <option value="">— Sélectionner —</option>
                                {clients.map(c => (
                                    <option key={String(c.id)} value={String(c.id)}>
                                        {c.companyName || (c as any).CompanyName || c.nomSociete || (c as any).NomSociete || c.name || (c as any).Name || `Client ${c.id}`}
                                    </option>
                                ))}
                            </select>
                        </div>
                        <div>
                            <label style={labelStyle}>Services * (Maintenir Ctrl pour plusieurs)</label>
                            <select 
                                multiple 
                                value={selectedServiceIds.map(String)} 
                                onChange={e => setSelectedServiceIds(Array.from(e.target.selectedOptions, option => Number(option.value)))} 
                                style={{ ...inputStyle, height: '100px' }}
                            >
                                {allowedServices.map(s => <option key={s.id} value={s.id}>{s.nom || (s as any).Nom}</option>)}
                            </select>
                            {allowedServices.length < servicesList.length && (
                                <div style={{ fontSize: '0.75rem', color: '#f59e0b', marginTop: '0.25rem' }}>
                                    Seuls les services qui vous sont assignés sont disponibles
                                </div>
                            )}
                        </div>
                    </div>

                    {/* Responsible + Deadline */}
                    <div style={{ display: 'grid', gridTemplateColumns: '1fr 1fr', gap: '1rem', marginBottom: '1.25rem' }}>
                        <div>
                            <label style={labelStyle}>Responsables * (Maintenir Ctrl pour plusieurs)</label>
                            <select 
                                multiple 
                                value={selectedResponsibleUserIds} 
                                onChange={e => setSelectedResponsibleUserIds(Array.from(e.target.selectedOptions, option => option.value))} 
                                style={{ ...inputStyle, height: '100px' }}
                            >
                                {Array.from(new Map(users.map(user => [user.email || user.id, user])).values()).map(u => (
                                    <option key={u.id} value={u.id}>
                                        {u.name || (u as any).Name || u.userName || (u as any).UserName || u.email || (u as any).Email || 'Sans nom'}
                                    </option>
                                ))}
                            </select>
                        </div>
                        <div>
                            <label style={labelStyle}>Date limite *</label>
                            <input
                                type="date"
                                value={deadline}
                                onChange={e => setDeadline(e.target.value)}
                                min={new Date().toISOString().split('T')[0]}
                                style={inputStyle}
                            />
                        </div>
                    </div>

                    {/* Priority + Status */}
                    <div style={{ display: 'grid', gridTemplateColumns: '1fr 1fr', gap: '1rem', marginBottom: '1.25rem' }}>
                        <div>
                            <label style={labelStyle}>Priorité</label>
                            <select value={priority} onChange={e => setPriority(e.target.value as any)} style={inputStyle}>
                                <option value="Basse">🟢 Basse</option>
                                <option value="Normale">🟡 Normale</option>
                                <option value="Haute">🔴 Haute</option>
                            </select>
                        </div>
                        <div>
                            <label style={labelStyle}>Statut</label>
                            <select value={status} onChange={e => setStatus(e.target.value as any)} style={inputStyle}>
                                <option value="AFaire">À faire</option>
                                <option value="EnCours">En cours</option>
                                <option value="AttenteClient">En attente client</option>
                            </select>
                        </div>
                    </div>

                    {/* Internal comment */}
                    <div style={{ marginBottom: '1.5rem' }}>
                        <label style={labelStyle}>Commentaire interne</label>
                        <textarea
                            value={internalComment}
                            onChange={e => setInternalComment(e.target.value)}
                            placeholder="Notes internes (optionnel)..."
                            rows={3}
                            style={{ ...inputStyle, resize: 'vertical', minHeight: '80px' }}
                        />
                    </div>

                    {/* Buttons */}
                    <div style={{ display: 'flex', gap: '1rem', justifyContent: 'flex-end' }}>
                        <button
                            type="button"
                            onClick={onClose}
                            style={{
                                padding: '0.75rem 1.5rem',
                                background: 'none',
                                border: '2px solid #e5e7eb',
                                borderRadius: '10px',
                                color: '#111827',
                                fontWeight: '600',
                                cursor: 'pointer',
                                fontSize: '0.95rem',
                                fontFamily: 'inherit',
                            }}
                        >
                            Annuler
                        </button>
                        <button
                            type="submit"
                            disabled={mutation.isPending}
                            style={{
                                padding: '0.75rem 1.75rem',
                                background: mutation.isPending ? '#9ca3af' : 'linear-gradient(135deg, #E9540D, #E04511)',
                                color: 'white',
                                border: 'none',
                                borderRadius: '10px',
                                fontWeight: '700',
                                cursor: mutation.isPending ? 'not-allowed' : 'pointer',
                                fontSize: '0.95rem',
                                fontFamily: 'inherit',
                                boxShadow: mutation.isPending ? 'none' : '0 4px 12px rgba(233, 84, 13, 0.35)',
                            }}
                        >
                            {mutation.isPending ? '⏳ Création...' : '+ Créer la tâche'}
                        </button>
                    </div>
                </form>
            </div>
        </div>
    );
};
