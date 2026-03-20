import React, { useState } from 'react';
import { useMutation, useQueryClient } from '@tanstack/react-query';
import { createClient } from '../api/tasks';

interface CreateClientModalProps {
    users: Array<{ id: string; userName?: string; name?: string; email?: string }>;
    services: Array<{ id: number; nom: string }>;
    onClose: () => void;
}

// SERVICES constant removed as we now use the services prop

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

export const CreateClientModal: React.FC<CreateClientModalProps> = ({ users, services: servicesList, onClose }) => {
    const queryClient = useQueryClient();

    const [companyName, setCompanyName] = useState('');
    const [firstName, setFirstName] = useState('');
    const [lastName, setLastName] = useState('');
    const [responsibleUserIds, setResponsibleUserIds] = useState<string[]>([]);
    const [serviceIds, setServiceIds] = useState<number[]>([]);
    const [email, setEmail] = useState('');
    const [number, setNumber] = useState('');
    const [notes, setNotes] = useState('');
    const [submitError, setSubmitError] = useState('');
    const [validationError, setValidationError] = useState('');

    const mutation = useMutation({
        mutationFn: () => createClient({
            companyName,
            firstName: firstName || undefined,
            lastName: lastName || undefined,
            responsibleUserIds,
            serviceIds,
            notes: notes || undefined,
            email: email || undefined,
            number: number || undefined,
        }),
        onSuccess: () => {
            queryClient.invalidateQueries({ queryKey: ['clients'] });
            onClose();
        },
        onError: (err: any) => {
            const msg =
                err?.response?.data?.message ||
                (err?.response?.data?.errors || []).join(', ') ||
                'Erreur lors de la création du client';
            setSubmitError(msg);
        },
    });

    const handleSubmit = (e: React.FormEvent) => {
        e.preventDefault();
        setValidationError('');
        setSubmitError('');
        if (!companyName.trim()) { setValidationError('Le nom de la société est requis'); return; }
        if (responsibleUserIds.length === 0) { setValidationError('Veuillez sélectionner au moins un responsable'); return; }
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
                    maxWidth: '560px',
                    maxHeight: '90vh',
                    overflowY: 'auto',
                    boxShadow: '0 25px 60px rgba(0,0,0,0.25)',
                }}
            >
                {/* Header */}
                <div style={{ display: 'flex', justifyContent: 'space-between', alignItems: 'flex-start', marginBottom: '1.5rem' }}>
                    <div>
                        <h2 style={{ margin: 0, fontSize: '1.4rem', fontWeight: '700', color: '#111827' }}>Nouveau client</h2>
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
                    {/* Société */}
                    <div style={{ marginBottom: '1.25rem' }}>
                        <label style={labelStyle}>Nom de la société *</label>
                        <input
                            type="text"
                            value={companyName}
                            onChange={e => setCompanyName(e.target.value)}
                            placeholder="Acme SARL, Cabinet Dupont..."
                            style={inputStyle}
                        />
                    </div>

                    {/* Email + Téléphone */}
                    <div style={{ display: 'grid', gridTemplateColumns: '1fr 1fr', gap: '1rem', marginBottom: '1.25rem' }}>
                        <div>
                            <label style={labelStyle}>Email</label>
                            <input
                                type="email"
                                value={email}
                                onChange={e => setEmail(e.target.value)}
                                placeholder="contact@client.com"
                                style={inputStyle}
                            />
                        </div>
                        <div>
                            <label style={labelStyle}>Téléphone</label>
                            <input
                                type="text"
                                value={number}
                                onChange={e => setNumber(e.target.value)}
                                placeholder="01 02 03 04 05"
                                style={inputStyle}
                            />
                        </div>
                    </div>

                    {/* Prénom + Nom contact */}
                    <div style={{ display: 'grid', gridTemplateColumns: '1fr 1fr', gap: '1rem', marginBottom: '1.25rem' }}>
                        <div>
                            <label style={labelStyle}>Prénom du contact</label>
                            <input
                                type="text"
                                value={firstName}
                                onChange={e => setFirstName(e.target.value)}
                                placeholder="Jean"
                                style={inputStyle}
                            />
                        </div>
                        <div>
                            <label style={labelStyle}>Nom du contact</label>
                            <input
                                type="text"
                                value={lastName}
                                onChange={e => setLastName(e.target.value)}
                                placeholder="Dupont"
                                style={inputStyle}
                            />
                        </div>
                    </div>

                    {/* Responsables */}
                    <div style={{ marginBottom: '1.25rem' }}>
                        <label style={labelStyle}>Responsables (collaborateurs) *</label>
                        <select 
                            multiple
                            value={responsibleUserIds} 
                            onChange={e => {
                                const values = Array.from(e.target.selectedOptions, option => option.value);
                                setResponsibleUserIds(values);
                            }} 
                            style={{ ...inputStyle, height: '100px' }}
                        >
                            {users.map(u => (
                                <option key={u.id} value={u.id}>
                                    {u.name || (u as any).Name || u.userName || (u as any).UserName || u.email || (u as any).Email || 'Sans nom'}
                                </option>
                            ))}
                        </select>
                        <p style={{ fontSize: '0.75rem', color: '#6b7280', marginTop: '0.25rem' }}>
                            Maintenez Ctrl (ou Cmd) pour sélectionner plusieurs responsables
                        </p>
                    </div>

                    {/* Services */}
                    <div style={{ marginBottom: '1.25rem' }}>
                        <label style={labelStyle}>Services</label>
                        <select 
                            multiple
                            value={serviceIds.map(String)} 
                            onChange={e => {
                                const values = Array.from(e.target.selectedOptions, option => parseInt(option.value));
                                setServiceIds(values);
                            }} 
                            style={{ ...inputStyle, height: '100px' }}
                        >
                            {servicesList.map(s => (
                                <option key={s.id} value={s.id}>
                                    {s.nom || (s as any).Nom || 'Service sans nom'}
                                </option>
                            ))}
                        </select>
                        <p style={{ fontSize: '0.75rem', color: '#6b7280', marginTop: '0.25rem' }}>
                            Maintenez Ctrl (ou Cmd) pour sélectionner plusieurs services
                        </p>
                    </div>

                    {/* Notes internes */}
                    <div style={{ marginBottom: '1.5rem' }}>
                        <label style={labelStyle}>Notes internes</label>
                        <textarea
                            value={notes}
                            onChange={e => setNotes(e.target.value)}
                            placeholder="Informations importantes sur ce client..."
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
                            {mutation.isPending ? '⏳ Création...' : '+ Créer le client'}
                        </button>
                    </div>
                </form>
            </div>
        </div>
    );
};
