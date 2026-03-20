import React, { useState } from 'react';
import { useNavigate } from 'react-router-dom';
import { useUser } from '../hooks/useUser';
import './Login.css';

export const Login: React.FC = () => {
  const { login, isAuthenticating } = useUser();
  const [email, setEmail] = useState('');
  const [password, setPassword] = useState('');
  const [error, setError] = useState('');
  const navigate = useNavigate();

  const handleSubmit = async (e: React.FormEvent) => {
    e.preventDefault();
    setError('');
    try {
      await login(email, password);
      navigate('/dashboard');
    } catch (err: any) {
      setError(err.response?.data?.message || 'Échec de l\'authentification');
    }
  };

  return (
    <div className="login-container">
      {/* LEFT SIDE - Branding */}
      <div className="login-left">
        <div style={{ textAlign: 'center', maxWidth: '420px', position: 'relative', zIndex: 1 }}>
          {/* Full Logo Container */}
          <div className="login-logo-container-full">
            <img
              src="/logo.jpg"
              alt="Les Experts Unis"
              className="login-logo-img-full"
            />
          </div>

          <p style={{ fontSize: '1.05rem', opacity: 0.85, lineHeight: '1.7', marginBottom: '2.5rem' }}>
            Gérez vos dossiers clients, suivez vos tâches et collaborez avec votre équipe d'experts en temps réel.
          </p>

          <div style={{
            backgroundColor: 'rgba(255, 255, 255, 0.15)',
            backdropFilter: 'blur(8px)',
            borderRadius: '12px',
            padding: '1.5rem',
            textAlign: 'left',
            border: '1px solid rgba(255,255,255,0.2)'
          }}>
            {[
              {
                icon: '✓', title: 'Suivi en temps réel', desc: "Suivez l'avancement de vos dossiers"
              },
              { icon: '✓', title: 'Gestion des tâches', desc: 'Assignez et priorisez facilement' },
              { icon: '✓', title: 'Accès sécurisé', desc: 'Vos données sont protégées et chiffrées' },
            ].map((item, i) => (
              <div key={i} style={{ display: 'flex', gap: '1rem', marginBottom: i < 2 ? '1rem' : 0 }}>
                <span style={{
                  fontSize: '1.1rem',
                  backgroundColor: 'rgba(255,255,255,0.25)',
                  borderRadius: '50%',
                  width: '28px',
                  height: '28px',
                  display: 'flex',
                  alignItems: 'center',
                  justifyContent: 'center',
                  flexShrink: 0
                }}>{item.icon}</span>
                <div>
                  <div style={{ fontWeight: '700', fontSize: '0.95rem' }}>{item.title}</div>
                  <div style={{ fontSize: '0.82rem', opacity: 0.85, marginTop: '2px' }}>{item.desc}</div>
                </div>
              </div>
            ))}
          </div>
        </div>
      </div>

      {/* RIGHT SIDE - Form */}
      <div className="login-right">
        <form onSubmit={handleSubmit} className="login-form">
          <div style={{ marginBottom: '3rem' }}>
            <h2 style={{
              fontSize: '2rem',
              fontWeight: 'bold',
              color: '#1a1a1a',
              marginBottom: '0.5rem'
            }}>
              Bienvenue
            </h2>
            <p style={{
              color: '#666',
              fontSize: '0.95rem'
            }}>
              Connectez-vous à votre compte pour accéder à votre tableau de bord
            </p>
          </div>

          {error && (
            <div className="error-box">
              ⚠️ {error}
            </div>
          )}

          <div style={{ marginBottom: '1.5rem' }}>
            <label className="form-label" htmlFor="email">
              Email
            </label>
            <input
              id="email"
              type="email"
              value={email}
              onChange={e => setEmail(e.target.value)}
              required
              placeholder="vous@exemple.com"
              className="form-input"
            />
          </div>

          <div style={{ marginBottom: '2rem' }}>
            <label className="form-label" htmlFor="password">
              Mot de passe
            </label>
            <input
              id="password"
              type="password"
              value={password}
              onChange={e => setPassword(e.target.value)}
              required
              placeholder="••••••••"
              className="form-input"
            />
          </div>

          <button
            type="submit"
            disabled={isAuthenticating}
            className="form-button"
          >
            {isAuthenticating ? '⏳ Connexion...' : 'Se connecter'}
          </button>

          <p style={{
            textAlign: 'center',
            fontSize: '0.8rem',
            color: '#999',
            marginTop: '2rem'
          }}>
            Connexion sécurisée • Votre vie privée est protégée
          </p>
        </form>
      </div>
    </div>
  );
};
