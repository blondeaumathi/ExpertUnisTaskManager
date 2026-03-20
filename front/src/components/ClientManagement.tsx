import React, { useState, useEffect, useMemo } from 'react';
import { axiosClient } from '../api/axiosClient';
import { useQueryClient } from '@tanstack/react-query';
import { useUser } from '../hooks/useUser';
import { Client } from '../models/Client';
import { CreateClientModal } from './CreateClientModal';
import { ClientDetailsModal } from './ClientDetailsModal';

export const ClientManagement: React.FC = () => {
    const queryClient = useQueryClient();
    const [clients, setClients] = useState<Client[]>([]);
    const [isLoading, setIsLoading] = useState(true);
    const [error, setError] = useState<string | null>(null);
    const [isCreateModalOpen, setIsCreateModalOpen] = useState(false);
    const [detailClientId, setDetailClientId] = useState<string | number | null>(null);
    const [searchTerm, setSearchTerm] = useState('');
    const [users, setUsers] = useState<any[]>([]);
    const [services, setServices] = useState<any[]>([]);
    const [onlyMyClients, setOnlyMyClients] = useState(false);
    const { user } = useUser();

    const handleDelete = async (clientId: string | number) => {
        if (window.confirm('Êtes-vous sûr de vouloir supprimer ce client ?')) {
            try {
                await axiosClient.delete(`/clients/${clientId}`);
                queryClient.invalidateQueries({ queryKey: ['clients'] });
                fetchData(searchTerm, onlyMyClients);
            } catch (err: any) {
                alert(err.response?.data?.message || 'Erreur lors de la suppression');
            }
        }
    };

    const fetchData = React.useCallback(async (term: string = '', mineOnly: boolean = false) => {
        try {
            setIsLoading(true);
            setError(null);
            
            let clientsUrl = '/clients';
            if (term) {
                clientsUrl = `/clients/search?term=${encodeURIComponent(term)}`;
            } else if (mineOnly && user?.id) {
                clientsUrl = `/clients/responsible/${user.id}`;
            }

            const [clientsRes, usersRes, servicesRes] = await Promise.all([
                axiosClient.get(clientsUrl),
                axiosClient.get('/users'),
                axiosClient.get('/services')
            ]);
            
            const getItems = (res: any) => {
                if (res.data?.success && Array.isArray(res.data.data)) return res.data.data;
                if (Array.isArray(res.data)) return res.data;
                return [];
            };

            setClients(getItems(clientsRes));
            setUsers(getItems(usersRes));
            setServices(getItems(servicesRes));
        } catch (err: any) {
            console.error('Fetch error:', err);
            setError('Impossible de charger les données.');
        } finally {
            setIsLoading(false);
        }
    }, [user?.id]);

    useEffect(() => {
        const timeoutId = setTimeout(() => {
            fetchData(searchTerm, onlyMyClients);
        }, 300);
        return () => clearTimeout(timeoutId);
    }, [searchTerm, onlyMyClients, fetchData]);

    const filteredClients = clients; // Now filtered by backend

    if (isLoading && clients.length === 0) {
        return <div style={{ textAlign: 'center', padding: '3rem' }}>Chargement...</div>;
    }

    return (
        <div style={{ padding: '0.5rem' }}>
            <div style={{ display: 'flex', justifyContent: 'space-between', alignItems: 'flex-start', marginBottom: '2.5rem' }}>
                <div>
                    <h1 style={{ margin: 0, fontSize: '2rem', fontWeight: '800', color: 'var(--text-primary)' }}>
                        Gestion des <span style={{ color: 'var(--primary-color)' }}>clients</span>
                    </h1>
                    <p style={{ margin: '0.5rem 0 0 0', color: 'var(--text-secondary)' }}>
                        Consultez et gérez la liste de vos clients ({clients.length})
                    </p>
                </div>
                <button
                    onClick={() => setIsCreateModalOpen(true)}
                    style={{
                        backgroundColor: 'var(--primary-color)',
                        color: 'white',
                        border: 'none',
                        padding: '0.85rem 1.75rem',
                        borderRadius: '12px',
                        fontWeight: '700',
                        cursor: 'pointer',
                        boxShadow: '0 10px 15px -3px rgba(233, 84, 13, 0.3)',
                    }}
                >
                    + Ajouter un client
                </button>
            </div>

            <div style={{ 
                backgroundColor: 'var(--surface-color)', 
                padding: '1.25rem', 
                borderRadius: '16px', 
                marginBottom: '2rem',
                border: '1px solid var(--border-color)'
            }}>
                <input
                    type="text"
                    placeholder="Rechercher par société, contact, email..."
                    value={searchTerm}
                    onChange={e => setSearchTerm(e.target.value)}
                    style={{ 
                        width: '100%', 
                        padding: '0.75rem 1rem', 
                        borderRadius: '10px', 
                        border: '1px solid var(--border-color)',
                        outline: 'none',
                        marginBottom: '1rem'
                    }}
                />
                <label style={{ display: 'flex', alignItems: 'center', gap: '0.5rem', cursor: 'pointer', fontSize: '0.9rem', fontWeight: '600' }}>
                    <input 
                        type="checkbox" 
                        checked={onlyMyClients} 
                        onChange={e => setOnlyMyClients(e.target.checked)}
                        style={{ width: '1.1rem', height: '1.1rem', cursor: 'pointer' }}
                    />
                    Afficher uniquement mes clients responsables
                </label>
            </div>

            <div style={{
                backgroundColor: 'var(--surface-color)',
                borderRadius: '16px',
                boxShadow: '0 4px 20px -5px rgba(0, 0, 0, 0.1)',
                overflow: 'hidden',
                border: '1px solid var(--border-color)'
            }}>
                <table style={{ width: '100%', borderCollapse: 'collapse', textAlign: 'left' }}>
                    <thead>
                        <tr style={{ backgroundColor: '#f9fafb', borderBottom: '1px solid var(--border-color)' }}>
                            <th style={{ padding: '1.25rem 1rem' }}>Société</th>
                            <th style={{ padding: '1.25rem 1rem' }}>Contact</th>
                            <th style={{ padding: '1.25rem 1rem' }}>Services</th>
                            <th style={{ padding: '1.25rem 1rem' }}>Responsables</th>
                            <th style={{ padding: '1.25rem 1rem', textAlign: 'right' }}>Actions</th>
                        </tr>
                    </thead>
                    <tbody>
                        {filteredClients.map(client => (
                            <tr key={client.id} style={{ borderBottom: '1px solid var(--border-color)' }}>
                                <td style={{ padding: '1.25rem 1rem', fontWeight: '700' }}>
                                    <span 
                                        onClick={() => setDetailClientId(client.id)}
                                        style={{ cursor: 'pointer', color: 'var(--primary-color)' }}
                                        onMouseOver={e => e.currentTarget.style.textDecoration = 'underline'}
                                        onMouseOut={e => e.currentTarget.style.textDecoration = 'none'}
                                    >
                                        {client.companyName}
                                    </span>
                                </td>
                                <td style={{ padding: '1.25rem 1rem' }}>
                                    <div style={{ fontWeight: '600' }}>{client.firstName} {client.lastName}</div>
                                    <div style={{ fontSize: '0.85rem', color: 'var(--text-secondary)' }}>{client.email}</div>
                                </td>
                                <td style={{ padding: '1.25rem 1rem' }}>
                                    <div style={{ display: 'flex', flexWrap: 'wrap', gap: '0.25rem' }}>
                                        {client.services?.map(s => (
                                            <span key={s} style={{ fontSize: '0.7rem', padding: '0.1rem 0.4rem', borderRadius: '4px', backgroundColor: '#f3f4f6' }}>{s}</span>
                                        ))}
                                    </div>
                                </td>
                                <td style={{ padding: '1.25rem 1rem', fontSize: '0.85rem' }}>
                                    {client.responsibleUserNames?.join(', ')}
                                </td>
                                <td style={{ padding: '1.25rem 1rem', textAlign: 'right' }}>
                                    <button
                                        onClick={() => handleDelete(client.id)}
                                        style={{ backgroundColor: '#fee2e2', color: '#991b1b', border: 'none', padding: '0.5rem', borderRadius: '8px', cursor: 'pointer' }}
                                    >
                                        Supprimer
                                    </button>
                                </td>
                            </tr>
                        ))}
                    </tbody>
                </table>
            </div>

            {isCreateModalOpen && (
                <CreateClientModal
                    users={users}
                    services={services}
                    onClose={() => {
                        setIsCreateModalOpen(false);
                        fetchData();
                    }}
                />
            )}

            {detailClientId && (
                <ClientDetailsModal
                    clientId={detailClientId}
                    onClose={() => setDetailClientId(null)}
                />
            )}
        </div>
    );
};
