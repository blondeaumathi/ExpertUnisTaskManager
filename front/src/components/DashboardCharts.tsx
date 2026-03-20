import React from 'react';
import { useQuery } from '@tanstack/react-query';
import { fetchTasksByService, fetchTasksByResponsible, fetchTasksByStatus } from '../api/dashboard';

export const DashboardCharts: React.FC = () => {
    const { data: byService = {} } = useQuery({ queryKey: ['statsByService'], queryFn: fetchTasksByService });
    const { data: byResponsible = {} } = useQuery({ queryKey: ['statsByResponsible'], queryFn: fetchTasksByResponsible });
    const { data: byStatus = {} } = useQuery({ queryKey: ['statsByStatus'], queryFn: fetchTasksByStatus });

    const ChartCard = ({ title, data, color }: { title: string, data: Record<string, number>, color: string }) => {
        const entries = Object.entries(data);
        const max = Math.max(...entries.map(([, v]) => v), 1);

        return (
            <div style={{
                backgroundColor: 'var(--surface-color)',
                padding: '1.5rem',
                borderRadius: '16px',
                boxShadow: '0 4px 20px -5px rgba(0, 0, 0, 0.08)',
                border: '1px solid var(--border-color)',
                display: 'flex',
                flexDirection: 'column',
                gap: '1rem'
            }}>
                <h3 style={{ margin: 0, fontSize: '1rem', fontWeight: '700', color: 'var(--text-primary)' }}>{title}</h3>
                <div style={{ display: 'flex', flexDirection: 'column', gap: '0.75rem' }}>
                    {entries.length === 0 ? (
                        <p style={{ color: 'var(--text-secondary)', fontSize: '0.9rem' }}>Aucune donnée</p>
                    ) : entries.map(([label, value]) => (
                        <div key={label}>
                            <div style={{ display: 'flex', justifyContent: 'space-between', fontSize: '0.85rem', marginBottom: '0.25rem' }}>
                                <span style={{ fontWeight: '500' }}>{label}</span>
                                <span style={{ fontWeight: '700' }}>{value}</span>
                            </div>
                            <div style={{ height: '8px', backgroundColor: '#f1f5f9', borderRadius: '4px', overflow: 'hidden' }}>
                                <div style={{ 
                                    height: '100%', 
                                    width: `${(value / max) * 100}%`, 
                                    background: color,
                                    borderRadius: '4px',
                                    transition: 'width 1s ease-out'
                                }}></div>
                            </div>
                        </div>
                    ))}
                </div>
            </div>
        );
    };

    return (
        <div style={{ 
            display: 'grid', 
            gridTemplateColumns: 'repeat(auto-fit, minmax(300px, 1fr))', 
            gap: '1.5rem',
            marginBottom: '2rem'
        }}>
            <ChartCard title="Tâches par Service" data={byService} color="linear-gradient(90deg, #E9540D, #ff7e3b)" />
            <ChartCard title="Charge par Responsable" data={byResponsible} color="linear-gradient(90deg, #3b82f6, #60a5fa)" />
            <ChartCard title="Répartition par Statut" data={byStatus} color="linear-gradient(90deg, #10b981, #34d399)" />
        </div>
    );
};
