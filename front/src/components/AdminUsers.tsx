import React, { useState, useEffect, useMemo } from 'react';
import { axiosClient } from '../api/axiosClient';
import { useQueryClient } from '@tanstack/react-query';
import { User } from '../models/User';
import { CreateUserModal } from './CreateUserModal';
import { EditUserModal } from './EditUserModal';
import { ResetPasswordModal } from './ResetPasswordModal';

export const AdminUsers: React.FC = () => {
    const queryClient = useQueryClient();
    const [users, setUsers] = useState<User[]>([]);
    const [isLoading, setIsLoading] = useState(true);
    const [error, setError] = useState<string | null>(null);
    const [isModalOpen, setIsModalOpen] = useState(false);
    const [isEditModalOpen, setIsEditModalOpen] = useState(false);
    const [isResetModalOpen, setIsResetModalOpen] = useState(false);
    const [selectedUser, setSelectedUser] = useState<User | null>(null);
    const [searchTerm, setSearchTerm] = useState('');
    const [roleFilter, setRoleFilter] = useState('All');

    const fetchUsers = async () => {
        try {
            setIsLoading(true);
            setError(null);
            const response = await axiosClient.get('/users');
            if (response.data.success) {
                setUsers(response.data.data);
            } else {
                setError(response.data.message || 'Le serveur a renvoyé une erreur');
            }
        } catch (err: any) {
            console.error('Fetch users error:', err);
            const apiMessage = err.response?.data?.message || err.response?.data?.Message || err.message;
            setError(apiMessage || 'Impossible de contacter le serveur de gestion des utilisateurs');
        } finally {
            setIsLoading(false);
        }
    };

    const handleEdit = (user: User) => {
        setSelectedUser(user);
        setIsEditModalOpen(true);
    };

    const handleResetPassword = (user: User) => {
        setSelectedUser(user);
        setIsResetModalOpen(true);
    };

    const handleToggleStatus = async (user: User) => {
        try {
            const response = await axiosClient.put(`/users/${user.id}`, {
                Email: user.email,
                Name: user.name,
                Role: user.role,
                ServiceIds: user.serviceIds,
                IsActive: !user.isActive
            });
            if (response.data.success) {
                setUsers(users.map(u => u.id === user.id ? { ...u, isActive: !user.isActive } : u));
                queryClient.invalidateQueries({ queryKey: ['users'] });
            }
        } catch (err: any) {
            alert(err.response?.data?.message || 'Erreur lors du changement de statut');
        }
    };

    const handleDelete = async (userId: string) => {
        if (window.confirm('Êtes-vous sûr de vouloir supprimer ce compte ?')) {
            try {
                await axiosClient.delete(`/users/${userId}`);
                queryClient.invalidateQueries({ queryKey: ['users'] });
                fetchUsers();
            } catch (err: any) {
                alert(err.response?.data?.message || 'Erreur lors de la suppression');
            }
        }
    };

    useEffect(() => {
        fetchUsers();
    }, []);

    const filteredUsers = useMemo(() => {
        return users.filter(user => {
            const matchesSearch = (
                user.name?.toLowerCase().includes(searchTerm.toLowerCase()) ||
                user.userName.toLowerCase().includes(searchTerm.toLowerCase()) ||
                user.email.toLowerCase().includes(searchTerm.toLowerCase())
            );
            const matchesRole = roleFilter === 'All' || user.role === roleFilter;
            return matchesSearch && matchesRole;
        });
    }, [users, searchTerm, roleFilter]);

    if (isLoading && users.length === 0) {
        return (
            <div style={{ display: 'flex', justifyContent: 'center', alignItems: 'center', height: '60vh' }}>
                <div style={{ textAlign: 'center' }}>
                    <div style={{ width: '40px', height: '40px', border: '3px solid var(--border-color)', borderTopColor: 'var(--primary-color)', borderRadius: '50%', animation: 'spin 1s linear infinite', margin: '0 auto 1rem' }}></div>
                    <style>{`@keyframes spin { to { transform: rotate(360deg); } }`}</style>
                    <p style={{ color: 'var(--text-secondary)' }}>Chargement de l'équipe...</p>
                </div>
            </div>
        );
    }

    return (
        <div style={{ padding: '0.5rem' }}>
            {/* Header Section */}
            <div style={{ display: 'flex', justifyContent: 'space-between', alignItems: 'flex-start', marginBottom: '2.5rem' }}>
                <div>
                    <h1 style={{ margin: 0, fontSize: '2rem', fontWeight: '800', color: 'var(--text-primary)', letterSpacing: '-0.5px' }}>
                        Gestion des <span style={{ color: 'var(--primary-color)' }}>utilisateurs</span>
                    </h1>
                    <p style={{ margin: '0.5rem 0 0 0', color: 'var(--text-secondary)', fontSize: '1rem' }}>
                        Gérez les accès et les rôles de vos collaborateurs ({users.length} membres)
                    </p>
                </div>
                <button
                    onClick={() => setIsModalOpen(true)}
                    style={{
                        backgroundColor: 'var(--primary-color)',
                        color: 'white',
                        border: 'none',
                        padding: '0.85rem 1.75rem',
                        borderRadius: '12px',
                        fontWeight: '700',
                        cursor: 'pointer',
                        display: 'flex',
                        alignItems: 'center',
                        gap: '0.6rem',
                        boxShadow: '0 10px 15px -3px rgba(233, 84, 13, 0.3)',
                        transition: 'all 0.2s ease',
                    }}
                    onMouseOver={e => e.currentTarget.style.transform = 'translateY(-2px)'}
                    onMouseOut={e => e.currentTarget.style.transform = 'translateY(0)'}
                >
                    <svg width="20" height="20" viewBox="0 0 24 24" fill="none" stroke="currentColor" strokeWidth="2.5" strokeLinecap="round" strokeLinejoin="round"><path d="M16 21v-2a4 4 0 0 0-4-4H5a4 4 0 0 0-4 4v2"></path><circle cx="8.5" cy="7" r="4"></circle><line x1="20" y1="8" x2="20" y2="14"></line><line x1="17" y1="11" x2="23" y2="11"></line></svg>
                    Ajouter un collaborateur
                </button>
            </div>

            {/* Filters Section */}
            <div style={{ 
                backgroundColor: 'var(--surface-color)', 
                padding: '1.25rem', 
                borderRadius: '16px', 
                marginBottom: '2rem', 
                display: 'flex', 
                gap: '1rem',
                boxShadow: '0 4px 6px -1px rgba(0, 0, 0, 0.05)',
                border: '1px solid var(--border-color)'
            }}>
                <div style={{ flex: 1, position: 'relative' }}>
                    <input
                        type="text"
                        placeholder="Rechercher par nom, email, identifiant..."
                        value={searchTerm}
                        onChange={e => setSearchTerm(e.target.value)}
                        style={{ 
                            width: '100%', 
                            padding: '0.75rem 1rem 0.75rem 2.75rem', 
                            borderRadius: '10px', 
                            border: '1px solid var(--border-color)',
                            fontSize: '0.95rem',
                            outline: 'none',
                            transition: 'border-color 0.2s'
                        }}
                    />
                    <svg style={{ position: 'absolute', left: '1rem', top: '50%', transform: 'translateY(-50%)', color: 'var(--text-secondary)' }} width="18" height="18" viewBox="0 0 24 24" fill="none" stroke="currentColor" strokeWidth="2" strokeLinecap="round" strokeLinejoin="round"><circle cx="11" cy="11" r="8"></circle><line x1="21" y1="21" x2="16.65" y2="16.65"></line></svg>
                </div>
                <select
                    value={roleFilter}
                    onChange={e => setRoleFilter(e.target.value)}
                    style={{ 
                        padding: '0.75rem 1rem', 
                        borderRadius: '10px', 
                        border: '1px solid var(--border-color)',
                        backgroundColor: 'white',
                        fontWeight: '600',
                        cursor: 'pointer',
                        outline: 'none'
                    }}
                >
                    <option value="All">Tous les rôles</option>
                    <option value="Admin">Administrateurs</option>
                    <option value="Collaborateur">Collaborateurs</option>
                </select>
            </div>

            {error && (
                <div style={{
                    padding: '1rem 1.5rem',
                    backgroundColor: '#fef2f2',
                    color: '#991b1b',
                    borderRadius: '12px',
                    marginBottom: '1.5rem',
                    border: '1px solid #fee2e2',
                    display: 'flex',
                    alignItems: 'center',
                    gap: '0.75rem'
                }}>
                    <svg width="20" height="20" viewBox="0 0 24 24" fill="none" stroke="currentColor" strokeWidth="2" strokeLinecap="round" strokeLinejoin="round"><circle cx="12" cy="12" r="10"></circle><line x1="12" y1="8" x2="12" y2="12"></line><line x1="12" y1="16" x2="12.01" y2="16"></line></svg>
                    {error}
                </div>
            )}

            {/* Table Section */}
            <div style={{
                backgroundColor: 'var(--surface-color)',
                borderRadius: '16px',
                boxShadow: '0 4px 20px -5px rgba(0, 0, 0, 0.1)',
                overflow: 'hidden',
                border: '1px solid var(--border-color)'
            }}>
                <div style={{ overflowX: 'auto' }}>
                    <table style={{ width: '100%', borderCollapse: 'collapse', textAlign: 'left' }}>
                        <thead>
                            <tr style={{ backgroundColor: '#f9fafb', borderBottom: '1px solid var(--border-color)' }}>
                                <th style={{ padding: '1.25rem 1rem', fontWeight: '700', color: 'var(--text-secondary)', fontSize: '0.85rem', textTransform: 'uppercase', letterSpacing: '0.05em' }}>Collaborateur</th>
                                <th style={{ padding: '1.25rem 1rem', fontWeight: '700', color: 'var(--text-secondary)', fontSize: '0.85rem', textTransform: 'uppercase', letterSpacing: '0.05em' }}>Rôle / Services</th>
                                <th style={{ padding: '1.25rem 1rem', fontWeight: '700', color: 'var(--text-secondary)', fontSize: '0.85rem', textTransform: 'uppercase', letterSpacing: '0.05em' }}>Statut</th>
                                <th style={{ padding: '1.25rem 1rem', textAlign: 'right', fontWeight: '700', color: 'var(--text-secondary)', fontSize: '0.85rem', textTransform: 'uppercase', letterSpacing: '0.05em' }}>Actions</th>
                            </tr>
                        </thead>
                        <tbody>
                            {filteredUsers.length > 0 ? filteredUsers.map(user => (
                                <tr key={user.id} style={{ borderBottom: '1px solid var(--border-color)', transition: 'background-color 0.2s' }} onMouseOver={e => e.currentTarget.style.backgroundColor = '#f9fafb'} onMouseOut={e => e.currentTarget.style.backgroundColor = 'transparent'}>
                                    <td style={{ padding: '1.25rem 1rem' }}>
                                        <div style={{ display: 'flex', alignItems: 'center', gap: '1rem' }}>
                                            <div style={{ 
                                                width: '40px', 
                                                height: '40px', 
                                                borderRadius: '12px', 
                                                backgroundColor: user.role === 'Admin' ? '#fef2f2' : '#eff6ff', 
                                                color: user.role === 'Admin' ? '#991b1b' : '#1e40af',
                                                display: 'flex',
                                                alignItems: 'center',
                                                justifyContent: 'center',
                                                fontWeight: '700',
                                                fontSize: '1.1rem'
                                            }}>
                                                {(user.name || user.userName).charAt(0).toUpperCase()}
                                            </div>
                                            <div>
                                                <div style={{ fontWeight: '700', color: 'var(--text-primary)', fontSize: '1rem' }}>{user.name || '-'}</div>
                                                <div style={{ color: 'var(--text-secondary)', fontSize: '0.85rem' }}>{user.email}</div>
                                            </div>
                                        </div>
                                    </td>
                                    <td style={{ padding: '1.25rem 1rem' }}>
                                        <div style={{ display: 'flex', flexDirection: 'column', gap: '0.4rem' }}>
                                            <span style={{
                                                width: 'fit-content',
                                                padding: '0.2rem 0.6rem',
                                                borderRadius: '6px',
                                                fontSize: '0.75rem',
                                                fontWeight: '800',
                                                textTransform: 'uppercase',
                                                backgroundColor: user.role === 'Admin' ? '#fef2f2' : '#eff6ff',
                                                color: user.role === 'Admin' ? '#991b1b' : '#1e40af',
                                                border: `1px solid ${user.role === 'Admin' ? '#fecaca' : '#bfdbfe'}`
                                            }}>
                                                {user.role}
                                            </span>
                                            <span style={{ color: 'var(--text-secondary)', fontSize: '0.85rem' }}>
                                                {user.services && user.services.length > 0 ? user.services.join(', ') : 'Aucun service'}
                                            </span>
                                        </div>
                                    </td>
                                    <td style={{ padding: '1.25rem 1rem' }}>
                                        <div 
                                            onClick={() => handleToggleStatus(user)}
                                            style={{ 
                                                cursor: 'pointer',
                                                display: 'inline-flex',
                                                alignItems: 'center',
                                                padding: '0.4rem 0.75rem',
                                                borderRadius: '30px',
                                                backgroundColor: user.isActive ? '#f0fdf4' : '#f3f4f6',
                                                border: `1px solid ${user.isActive ? '#bbf7d0' : '#e5e7eb'}`,
                                                transition: 'all 0.2s'
                                            }}
                                            onMouseOver={e => e.currentTarget.style.boxShadow = '0 2px 4px rgba(0,0,0,0.05)'}
                                            onMouseOut={e => e.currentTarget.style.boxShadow = 'none'}
                                        >
                                            <span style={{
                                                width: '8px',
                                                height: '8px',
                                                borderRadius: '50%',
                                                backgroundColor: user.isActive ? '#22c55e' : '#9ca3af',
                                                marginRight: '0.5rem'
                                            }}></span>
                                            <span style={{ fontSize: '0.85rem', fontWeight: '600', color: user.isActive ? '#166534' : '#4b5563' }}>
                                                {user.isActive ? 'Actif' : 'Inactif'}
                                            </span>
                                        </div>
                                    </td>
                                    <td style={{ padding: '1.25rem 1rem', textAlign: 'right' }}>
                                        <div style={{ display: 'flex', gap: '0.5rem', justifyContent: 'flex-end' }}>
                                            <button
                                                onClick={() => handleResetPassword(user)}
                                                title="Réinitialiser le mot de passe"
                                                style={{
                                                    padding: '0.5rem',
                                                    borderRadius: '8px',
                                                    border: '1px solid var(--border-color)',
                                                    backgroundColor: 'white',
                                                    cursor: 'pointer',
                                                    color: 'var(--text-secondary)',
                                                    display: 'flex',
                                                    alignItems: 'center',
                                                    justifyContent: 'center',
                                                    transition: 'all 0.2s'
                                                }}
                                                onMouseOver={e => e.currentTarget.style.color = 'var(--primary-color)'}
                                                onMouseOut={e => e.currentTarget.style.color = 'var(--text-secondary)'}
                                            >
                                                <svg width="18" height="18" viewBox="0 0 24 24" fill="none" stroke="currentColor" strokeWidth="2" strokeLinecap="round" strokeLinejoin="round"><path d="M21 2l-2 2m-7.61 7.61a5.5 5.5 0 1 1-7.778 7.778 5.5 5.5 0 0 1 7.777-7.777zm0 0L15.5 7.5m0 0l3 3L22 7l-3-3L15.5 7.5z"></path></svg>
                                            </button>
                                            <button
                                                onClick={() => handleEdit(user)}
                                                style={{
                                                    padding: '0.5rem 1rem',
                                                    borderRadius: '8px',
                                                    border: '1px solid var(--border-color)',
                                                    backgroundColor: 'white',
                                                    fontSize: '0.85rem',
                                                    fontWeight: '700',
                                                    cursor: 'pointer',
                                                    color: 'var(--text-primary)',
                                                    transition: 'all 0.2s'
                                                }}
                                                onMouseOver={e => e.currentTarget.style.backgroundColor = '#f9fafb'}
                                                onMouseOut={e => e.currentTarget.style.backgroundColor = 'white'}
                                            >
                                                Modifier
                                            </button>
                                            <button
                                                onClick={() => handleDelete(user.id)}
                                                style={{
                                                    padding: '0.5rem',
                                                    borderRadius: '8px',
                                                    border: 'none',
                                                    backgroundColor: '#fee2e2',
                                                    color: '#991b1b',
                                                    cursor: 'pointer',
                                                    display: 'flex',
                                                    alignItems: 'center',
                                                    justifyContent: 'center',
                                                    transition: 'all 0.2s'
                                                }}
                                                onMouseOver={e => e.currentTarget.style.backgroundColor = '#fecaca'}
                                                onMouseOut={e => e.currentTarget.style.backgroundColor = '#fee2e2'}
                                            >
                                                <svg width="18" height="18" viewBox="0 0 24 24" fill="none" stroke="currentColor" strokeWidth="2" strokeLinecap="round" strokeLinejoin="round"><polyline points="3 6 5 6 21 6"></polyline><path d="M19 6v14a2 2 0 0 1-2 2H7a2 2 0 0 1-2-2V6m3 0V4a2 2 0 0 1 2-2h4a2 2 0 0 1 2 2v2"></path><line x1="10" y1="11" x2="10" y2="17"></line><line x1="14" y1="11" x2="14" y2="17"></line></svg>
                                            </button>
                                        </div>
                                    </td>
                                </tr>
                            )) : (
                                <tr>
                                    <td colSpan={4} style={{ padding: '4rem 2rem', textAlign: 'center' }}>
                                        <div style={{ color: 'var(--text-secondary)', fontSize: '1.1rem' }}>
                                            Aucun collaborateur ne correspond à votre recherche.
                                        </div>
                                        <button 
                                            onClick={() => { setSearchTerm(''); setRoleFilter('All'); }}
                                            style={{ marginTop: '1rem', background: 'none', border: 'none', color: 'var(--primary-color)', fontWeight: '600', cursor: 'pointer', textDecoration: 'underline' }}
                                        >
                                            Réinitialiser les filtres
                                        </button>
                                    </td>
                                </tr>
                            )}
                        </tbody>
                    </table>
                </div>
            </div>

            <CreateUserModal
                isOpen={isModalOpen}
                onClose={() => setIsModalOpen(false)}
                onSuccess={() => {
                    setIsModalOpen(false);
                    fetchUsers();
                }}
            />

            <EditUserModal
                isOpen={isEditModalOpen}
                onClose={() => setIsEditModalOpen(false)}
                user={selectedUser}
                onSuccess={() => {
                    setIsEditModalOpen(false);
                    fetchUsers();
                }}
            />

            <ResetPasswordModal 
                isOpen={isResetModalOpen}
                onClose={() => setIsResetModalOpen(false)}
                user={selectedUser}
            />
        </div>
    );
};
