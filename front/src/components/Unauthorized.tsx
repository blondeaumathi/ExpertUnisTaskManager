import React from 'react';
import { Link } from 'react-router-dom';

export const Unauthorized: React.FC = () => (
  <div style={{
    minHeight: '60vh',
    display: 'flex',
    flexDirection: 'column',
    justifyContent: 'center',
    alignItems: 'center',
    textAlign: 'center',
    padding: '2rem',
    gap: '1.5rem'
  }}>
    {/* Icon */}
    <div style={{
      width: '80px',
      height: '80px',
      backgroundColor: '#fef2f2',
      borderRadius: '50%',
      display: 'flex',
      alignItems: 'center',
      justifyContent: 'center',
      fontSize: '2rem',
      border: '2px solid #fecaca'
    }}>
      🔒
    </div>

    <div>
      <h1 style={{
        fontSize: '2rem',
        fontWeight: '700',
        color: 'var(--text-primary)',
        margin: '0 0 0.5rem'
      }}>
        Accès refusé
      </h1>
      <p style={{
        color: 'var(--text-secondary)',
        fontSize: '1rem',
        maxWidth: '400px',
        margin: '0 auto'
      }}>
        Vous n'avez pas les permissions nécessaires pour accéder à cette page.
      </p>
    </div>

    <Link
      to="/dashboard"
      style={{
        display: 'inline-block',
        padding: '0.75rem 2rem',
        backgroundColor: 'var(--primary-color)',
        color: 'white',
        borderRadius: '10px',
        textDecoration: 'none',
        fontWeight: '600',
        fontSize: '0.95rem',
        transition: 'background-color 0.2s, transform 0.1s',
        boxShadow: '0 4px 12px rgba(233, 84, 13, 0.3)'
      }}
      onMouseEnter={e => (e.currentTarget.style.backgroundColor = 'var(--primary-hover)')}
      onMouseLeave={e => (e.currentTarget.style.backgroundColor = 'var(--primary-color)')}
    >
      ← Retour au tableau de bord
    </Link>
  </div>
);
