import React from 'react';
import { Routes, Route, Navigate, Link } from 'react-router-dom';
import './App.css';

import { Dashboard } from './components/Dashboard';
import { ProtectedRoute } from './components/ProtectedRoute';
import { Login } from './components/Login';
import { Unauthorized } from './components/Unauthorized';
import { AdminUsers } from './components/AdminUsers';
import { ClientManagement } from './components/ClientManagement';
import { useUser } from './hooks/useUser';

// Simple error boundary to surface crashes
class ErrorBoundary extends React.Component {
  constructor(props) {
    super(props);
    this.state = { hasError: false, error: null };
  }
  static getDerivedStateFromError(error) {
    return { hasError: true, error };
  }
  componentDidCatch(error, info) {
    console.error('ErrorBoundary caught:', error, info);
  }
  render() {
    if (this.state.hasError) {
      return (
        <div style={{
          padding: '2rem',
          color: '#991b1b',
          background: '#fef2f2',
          border: '2px solid #fecaca',
          borderRadius: '12px',
          margin: '2rem',
          fontFamily: 'monospace',
        }}>
          <h2>⚠️ Erreur React</h2>
          <pre style={{ whiteSpace: 'pre-wrap', fontSize: '0.85rem' }}>
            {this.state.error?.message}
            {'\n\n'}
            {this.state.error?.stack}
          </pre>
          <button
            onClick={() => this.setState({ hasError: false, error: null })}
            style={{ marginTop: '1rem', padding: '0.5rem 1rem', cursor: 'pointer' }}
          >
            Réessayer
          </button>
        </div>
      );
    }
    return this.props.children;
  }
}

function App() {
  const { user } = useUser();

  return (
    <div style={{ minHeight: '100vh', display: 'flex', flexDirection: 'column' }}>
      {/* simple navigation so user can reach login from anywhere */}
      <header style={{
        padding: '1rem 2rem',
        backgroundColor: '#000000',
        color: 'white',
        display: 'flex',
        justifyContent: 'space-between',
        alignItems: 'center',
        boxShadow: '0 4px 6px -1px rgba(0, 0, 0, 0.1)'
      }}>
        <div style={{ display: 'flex', alignItems: 'center', gap: '0.75rem' }}>
          <img
            src="/logo.svg"
            alt="Les Experts Unis"
            style={{ width: '40px', height: '40px', borderRadius: '50%' }}
          />
          <span style={{ fontSize: '1.25rem', fontWeight: '700', letterSpacing: '0.5px' }}>Les Experts <span style={{ color: 'var(--primary-color)' }}>Unis</span></span>
        </div>
        <nav style={{ display: 'flex', gap: '1.5rem' }}>
          <Link to="/login" style={{ color: 'white', textDecoration: 'none', fontWeight: '500', transition: 'color 0.2s' }} onMouseEnter={e => e.target.style.color = 'var(--primary-color)'} onMouseLeave={e => e.target.style.color = 'white'}>Se connecter</Link>
          <Link to="/dashboard" style={{ color: 'white', textDecoration: 'none', fontWeight: '500', transition: 'color 0.2s' }} onMouseEnter={e => e.target.style.color = 'var(--primary-color)'} onMouseLeave={e => e.target.style.color = 'white'}>Tableau de bord</Link>
          {user?.role === 'Admin' && (
            <>
              <Link to="/admin/users" style={{ color: 'white', textDecoration: 'none', fontWeight: '500', transition: 'color 0.2s' }} onMouseEnter={e => e.target.style.color = 'var(--primary-color)'} onMouseLeave={e => e.target.style.color = 'white'}>Utilisateurs</Link>
              <Link to="/admin/clients" style={{ color: 'white', textDecoration: 'none', fontWeight: '500', transition: 'color 0.2s' }} onMouseEnter={e => e.target.style.color = 'var(--primary-color)'} onMouseLeave={e => e.target.style.color = 'white'}>Clients</Link>
            </>
          )}
        </nav>
      </header>

      <main style={{ flex: 1, padding: '2rem', maxWidth: '1200px', margin: '0 auto', width: '100%' }}>
        <ErrorBoundary>
          <Routes>
            <Route path="/login" element={<Login />} />

            <Route
              path="/dashboard"
              element={
                <ProtectedRoute>
                  <Dashboard />
                </ProtectedRoute>
              }
            />

            <Route
              path="/admin/users"
              element={
                <ProtectedRoute requiredRole="Admin">
                  <AdminUsers />
                </ProtectedRoute>
              }
            />

            <Route
              path="/admin/clients"
              element={
                <ProtectedRoute requiredRole="Admin">
                  <ClientManagement />
                </ProtectedRoute>
              }
            />

            {/* unauthorized page for role violations */}
            <Route path="/unauthorized" element={<Unauthorized />} />

            {/* redirect root to login; authentication is the entry point */}
            <Route path="/" element={<Navigate to="/login" replace />} />
            <Route
              path="*"
              element={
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
                  <div style={{
                    fontSize: '5rem',
                    lineHeight: 1,
                    color: 'var(--primary-color)',
                    fontWeight: '800'
                  }}>404</div>
                  <h2 style={{ margin: 0, fontSize: '1.5rem', color: 'var(--text-primary)' }}>Page non trouvée</h2>
                  <p style={{ margin: 0, color: 'var(--text-secondary)', maxWidth: '350px' }}>
                    La page que vous recherchez n&apos;existe pas ou a été déplacée.
                  </p>
                  <Link
                    to="/login"
                    style={{
                      display: 'inline-block',
                      padding: '0.75rem 2rem',
                      backgroundColor: 'var(--primary-color)',
                      color: 'white',
                      borderRadius: '10px',
                      textDecoration: 'none',
                      fontWeight: '600',
                      boxShadow: '0 4px 12px rgba(233, 84, 13, 0.3)'
                    }}
                    onMouseEnter={e => (e.currentTarget.style.backgroundColor = 'var(--primary-hover)')}
                    onMouseLeave={e => (e.currentTarget.style.backgroundColor = 'var(--primary-color)')}
                  >
                    ← Retour à la connexion
                  </Link>
                </div>
              }
            />
          </Routes>
        </ErrorBoundary>
      </main>
    </div>
  );
}

export default App;
