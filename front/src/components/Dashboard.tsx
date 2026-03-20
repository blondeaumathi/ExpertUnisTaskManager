import React, { useState, useCallback } from 'react';
import { useQuery, keepPreviousData } from '@tanstack/react-query';
import { fetchTasks, fetchClients, fetchUsers, fetchServices, exportTasksToExcel } from '../api/tasks';
import { fetchDashboardStats, exportDashboardToExcel } from '../api/dashboard';
import { TaskTable } from './TaskTable';
import { FiltersBar } from './FiltersBar';
import { DashboardCharts } from './DashboardCharts';
import { axiosClient } from '../api/axiosClient';
import { CreateTaskModal } from './CreateTaskModal';
import { CreateClientModal } from './CreateClientModal';
import { useUser } from '../hooks/useUser';

export const Dashboard: React.FC = () => {
  const { user } = useUser();
  const [filters, setFilters] = useState<{ service?: string; responsibleUserId?: string; status?: string }>({});
  const [page, setPage] = useState(1);
  const [showCreateModal, setShowCreateModal] = useState(false);
  const [showCreateClientModal, setShowCreateClientModal] = useState(false);
  const [isServerHealthy, setIsServerHealthy] = useState<boolean | null>(null);
  const pageSize = 20;

  const handleFiltersChange = useCallback((newFilters: { service?: string; responsibleUserId?: string; status?: string }) => {
    setFilters(newFilters);
  }, []);

  const { data, isLoading } = useQuery({
    queryKey: ['tasks', filters, page],
    queryFn: () => fetchTasks(page, pageSize, filters),
    placeholderData: keepPreviousData
  });

  const { data: statsData, isLoading: statsLoading } = useQuery({
    queryKey: ['dashboard', user?.id],
    queryFn: () => fetchDashboardStats(user?.id),
    enabled: !!user
  });

  const { data: clientsList = [] } = useQuery({
    queryKey: ['clients'],
    queryFn: () => fetchClients().catch(() => []),
    staleTime: 30 * 1000,
  });

  const { data: usersList = [] } = useQuery({
    queryKey: ['users'],
    queryFn: () => fetchUsers().catch(() => []),
    staleTime: 30 * 1000,
  });

  const { data: servicesList = [] } = useQuery({
    queryKey: ['services'],
    queryFn: () => fetchServices().catch(() => []),
    staleTime: 300 * 1000,
  });

  React.useEffect(() => {
    setPage(1);
  }, [filters]);

  const tasks = data?.items ?? [];
  const totalCount = data?.totalCount ?? 0;

  React.useEffect(() => {
    axiosClient.get('/health')
      .then(() => setIsServerHealthy(true))
      .catch(() => setIsServerHealthy(false));
  }, []);

  if (isLoading || statsLoading) return (
    <div style={{ display: 'flex', justifyContent: 'center', alignItems: 'center', minHeight: '200px', color: 'var(--text-secondary)' }}>
      Chargement...
    </div>
  );

  return (
    <div style={{ padding: '0.5rem 0' }}>
      {/* Page header row */}
      <div style={{ display: 'flex', justifyContent: 'space-between', alignItems: 'center', marginBottom: '1.75rem' }}>
        <h1 style={{ fontSize: '1.875rem', fontWeight: '700', margin: 0 }}>Tableau de bord</h1>
        <div style={{ display: 'flex', gap: '0.75rem' }}>
          <button
            onClick={async () => {
              try {
                const blob = await exportDashboardToExcel();
                const url = window.URL.createObjectURL(blob);
                const a = document.createElement('a');
                a.href = url;
                a.download = `Dashboard_${new Date().toLocaleDateString()}.xlsx`;
                document.body.appendChild(a);
                a.click();
                window.URL.revokeObjectURL(url);
              } catch (err) {
                alert('Erreur lors de l\'export');
              }
            }}
            style={{
              padding: '0.75rem 1.25rem',
              background: 'white',
              color: 'var(--text-secondary)',
              border: '1px solid var(--border-color)',
              borderRadius: '10px',
              fontWeight: '600',
              fontSize: '0.95rem',
              cursor: 'pointer',
              display: 'flex',
              alignItems: 'center',
              gap: '0.5rem',
              fontFamily: 'inherit',
            }}
          >
            <svg width="18" height="18" viewBox="0 0 24 24" fill="none" stroke="currentColor" strokeWidth="2" strokeLinecap="round" strokeLinejoin="round"><path d="M21 15v4a2 2 0 0 1-2 2H5a2 2 0 0 1-2-2v-4"></path><polyline points="7 10 12 15 17 10"></polyline><line x1="12" y1="15" x2="12" y2="3"></line></svg>
            Exporter stats
          </button>
          <button
            onClick={() => setShowCreateClientModal(true)}
            style={{
              padding: '0.75rem 1.25rem',
              background: 'white',
              color: '#E9540D',
              border: '2px solid #E9540D',
              borderRadius: '10px',
              fontWeight: '700',
              fontSize: '0.95rem',
              cursor: 'pointer',
              display: 'flex',
              alignItems: 'center',
              gap: '0.5rem',
              fontFamily: 'inherit',
            }}
          >
            <span style={{ fontSize: '1.2rem' }}>+</span>
            Nouveau client
          </button>
          <button
            onClick={() => setShowCreateModal(true)}
            style={{
              padding: '0.75rem 1.5rem',
              background: 'linear-gradient(135deg, #E9540D, #E04511)',
              color: 'white',
              border: 'none',
              borderRadius: '10px',
              fontWeight: '700',
              fontSize: '0.95rem',
              cursor: 'pointer',
              display: 'flex',
              alignItems: 'center',
              gap: '0.5rem',
              boxShadow: '0 4px 12px rgba(233, 84, 13, 0.35)',
              fontFamily: 'inherit',
            }}
          >
            <span style={{ fontSize: '1.2rem' }}>+</span>
            Nouvelle tâche
          </button>
        </div>
      </div>

      <DashboardCharts />

      {/* Stats cards */}
      {statsData && (
        <div style={{ display: 'grid', gridTemplateColumns: 'repeat(auto-fit, minmax(250px, 1fr))', gap: '1.5rem', marginBottom: '2rem' }}>
          <div style={{
            backgroundColor: 'var(--surface-color)',
            padding: '1.5rem',
            borderRadius: '12px',
            boxShadow: '0 4px 6px -1px rgba(0, 0, 0, 0.05), 0 2px 4px -1px rgba(0, 0, 0, 0.03)',
            borderTop: '4px solid var(--primary-color)'
          }}>
            <div style={{ color: 'var(--text-secondary)', fontSize: '0.9rem', fontWeight: '600', textTransform: 'uppercase', letterSpacing: '0.5px' }}>En cours</div>
            <div style={{ fontSize: '2.5rem', fontWeight: '700', color: 'var(--primary-color)', marginTop: '0.5rem' }}>{statsData.totalTasksInProgress}</div>
          </div>

          <div
            onClick={() => setFilters({ ...filters, status: 'En retard' })}
            style={{
              backgroundColor: 'var(--surface-color)',
              padding: '1.5rem',
              borderRadius: '12px',
              boxShadow: '0 4px 6px -1px rgba(0, 0, 0, 0.05), 0 2px 4px -1px rgba(0, 0, 0, 0.03)',
              borderTop: '4px solid #ef4444',
              cursor: 'pointer',
              transition: 'transform 0.2s'
            }}
            onMouseOver={e => e.currentTarget.style.transform = 'translateY(-2px)'}
            onMouseOut={e => e.currentTarget.style.transform = 'translateY(0)'}
          >
            <div style={{ color: 'var(--text-secondary)', fontSize: '0.9rem', fontWeight: '600', textTransform: 'uppercase', letterSpacing: '0.5px' }}>En retard</div>
            <div style={{ fontSize: '2.5rem', fontWeight: '700', color: '#ef4444', marginTop: '0.5rem' }}>{statsData.overdueTasks}</div>
          </div>

          <div
            onClick={() => setFilters({ ...filters, status: 'Urgent' })}
            style={{
              backgroundColor: 'var(--surface-color)',
              padding: '1.5rem',
              borderRadius: '12px',
              boxShadow: '0 4px 6px -1px rgba(0, 0, 0, 0.05), 0 2px 4px -1px rgba(0, 0, 0, 0.03)',
              borderTop: '4px solid #f59e0b',
              cursor: 'pointer',
              transition: 'transform 0.2s'
            }}
            onMouseOver={e => e.currentTarget.style.transform = 'translateY(-2px)'}
            onMouseOut={e => e.currentTarget.style.transform = 'translateY(0)'}
          >
            <div style={{ color: 'var(--text-secondary)', fontSize: '0.9rem', fontWeight: '600', textTransform: 'uppercase', letterSpacing: '0.5px' }}>Échéance &lt; 7j</div>
            <div style={{ fontSize: '2.5rem', fontWeight: '700', color: '#f59e0b', marginTop: '0.5rem' }}>{statsData.tasksDueWithin7Days}</div>
          </div>
        </div>
      )}

      <div style={{ display: 'flex', justifyContent: 'space-between', alignItems: 'center', marginBottom: '1.5rem', gap: '1rem' }}>
        <div style={{ flex: 1 }}>
          <FiltersBar onChange={handleFiltersChange} services={servicesList} users={usersList} values={filters} />
        </div>
        <button
          onClick={async () => {
            try {
              const blob = await exportTasksToExcel(filters);
              const url = window.URL.createObjectURL(blob);
              const a = document.createElement('a');
              a.href = url;
              a.download = `Taches_${new Date().toLocaleDateString()}.xlsx`;
              document.body.appendChild(a);
              a.click();
              window.URL.revokeObjectURL(url);
            } catch (err) {
              console.error(err);
              alert('Erreur lors de l\'export');
            }
          }}
          style={{
            padding: '0.75rem 1.25rem',
            background: 'white',
            color: 'var(--primary-color)',
            border: '2px solid var(--primary-color)',
            borderRadius: '10px',
            fontWeight: '700',
            fontSize: '0.95rem',
            cursor: 'pointer',
            display: 'flex',
            alignItems: 'center',
            gap: '0.5rem',
            whiteSpace: 'nowrap'
          }}
        >
          <svg width="20" height="20" viewBox="0 0 24 24" fill="none" stroke="currentColor" strokeWidth="2.5" strokeLinecap="round" strokeLinejoin="round"><path d="M21 15v4a2 2 0 0 1-2 2H5a2 2 0 0 1-2-2v-4"></path><polyline points="7 10 12 15 17 10"></polyline><line x1="12" y1="15" x2="12" y2="3"></line></svg>
          Exporter tâches
        </button>
      </div>
      <TaskTable tasks={tasks} clients={clientsList} users={usersList} services={servicesList} />

      {/* Pagination */}
      <div style={{ marginTop: '1.5rem', display: 'flex', justifyContent: 'space-between', alignItems: 'center' }}>
        <button
          onClick={() => setPage(p => Math.max(p - 1, 1))}
          disabled={page === 1}
          style={{
            padding: '0.6rem 1.25rem',
            backgroundColor: page === 1 ? '#e5e7eb' : 'var(--primary-color)',
            color: page === 1 ? 'var(--text-secondary)' : 'white',
            border: 'none',
            borderRadius: '8px',
            cursor: page === 1 ? 'not-allowed' : 'pointer',
            fontWeight: '600',
          }}
        >
          ← Précédent
        </button>
        <span style={{ color: 'var(--text-secondary)', fontWeight: '500' }}>
          Page {page} / {Math.max(Math.ceil(totalCount / pageSize), 1)}
        </span>
        <button
          onClick={() => setPage(p => p + 1)}
          disabled={page * pageSize >= totalCount}
          style={{
            padding: '0.6rem 1.25rem',
            backgroundColor: page * pageSize >= totalCount ? '#e5e7eb' : 'var(--primary-color)',
            color: page * pageSize >= totalCount ? 'var(--text-secondary)' : 'white',
            border: 'none',
            borderRadius: '8px',
            cursor: page * pageSize >= totalCount ? 'not-allowed' : 'pointer',
            fontWeight: '600',
          }}
        >
          Suivant →
        </button>
      </div>

      {/* Create task modal */}
      {showCreateModal && (
        <CreateTaskModal
          clients={clientsList}
          users={usersList}
          services={servicesList}
          onClose={() => setShowCreateModal(false)}
        />
      )}

      {/* Create client modal */}
      {showCreateClientModal && (
        <CreateClientModal
          users={usersList}
          services={servicesList}
          onClose={() => setShowCreateClientModal(false)}
        />
      )}

      {/* Footer / Status */}
      <div style={{ marginTop: '3rem', paddingTop: '1.5rem', borderTop: '1px solid var(--border-color)', display: 'flex', justifyContent: 'space-between', alignItems: 'center' }}>
          <div style={{ fontSize: '0.8rem', color: 'var(--text-secondary)' }}>
              © 2026 Expert Unis - Gestion de tâches
          </div>
          <div style={{ display: 'flex', alignItems: 'center', gap: '0.5rem', fontSize: '0.75rem', fontWeight: '600' }}>
              Statut serveur: 
              <span style={{ 
                  display: 'inline-block', 
                  width: '8px', 
                  height: '8px', 
                  borderRadius: '50%', 
                  backgroundColor: isServerHealthy === true ? '#10b981' : isServerHealthy === false ? '#ef4444' : '#94a3b8' 
              }}></span>
              <span style={{ color: isServerHealthy === true ? '#10b981' : isServerHealthy === false ? '#ef4444' : 'var(--text-secondary)' }}>
                  {isServerHealthy === true ? 'Connecté' : isServerHealthy === false ? 'Déconnecté' : 'Vérification...'}
              </span>
          </div>
      </div>
    </div>
  );
};
