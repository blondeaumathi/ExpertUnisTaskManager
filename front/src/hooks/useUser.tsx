import React, { createContext, ReactNode, useContext, useEffect, useState } from 'react';
import { User } from '../models/User';
import { fetchMe, login as loginApi, logout as logoutApi } from '../api/auth';

interface AuthContextType {
  user: User | null;
  isLoading: boolean;
  isAuthenticating: boolean;
  error: string | null;
  login: (email: string, password: string) => Promise<void>;
  logout: () => Promise<void>;
  clearError: () => void;
}

const AuthContext = createContext<AuthContextType | undefined>(undefined);

export const AuthProvider: React.FC<{ children: ReactNode }> = ({ children }) => {
  const [user, setUser] = useState<User | null>(null);
  const [isLoading, setIsLoading] = useState(true);
  const [isAuthenticating, setIsAuthenticating] = useState(false);
  const [error, setError] = useState<string | null>(null);

  useEffect(() => {
    const init = async () => {
      try {
        // ne reposons plus sur localStorage, l'auth se fait en mémoire
        const data = await fetchMe();
        setUser(data);
        setError(null);
      } catch (err: any) {
        if (err?.response?.status === 401 || err?.response?.status === 403) {
          setUser(null);
          setError(null);
        } else {
          console.error('Failed to fetch user:', err);
          setUser(null);
          setError('Erreur lors du chargement de vos données. Veuillez rafraîchir.');
        }
      } finally {
        setIsLoading(false);
      }
    };
    init();
  }, []);

  const login = async (email: string, password: string) => {
    setIsAuthenticating(true);
    setError(null);
    try {
      const data = await loginApi(email, password);
      setUser(data.user);
    } catch (err: any) {
      const msg = err?.response?.data?.message || 'Erreur lors de la connexion';
      setError(msg);
      throw err; // Rethrow so component can handle
    } finally {
      setIsAuthenticating(false);
    }
  };

  const logout = async () => {
    setIsAuthenticating(true);
    setError(null);
    try {
      await logoutApi();
      setUser(null);
    } catch (err: any) {
      const msg = err?.response?.data?.message || 'Erreur lors de la déconnexion';
      setError(msg);
      throw err;
    } finally {
      setIsAuthenticating(false);
    }
  };

  const clearError = () => setError(null);

  return (
    <AuthContext.Provider value={{ user, isLoading, isAuthenticating, error, login, logout, clearError }}>
      {children}
    </AuthContext.Provider>
  );
};

export const useUser = () => {
  const context = useContext(AuthContext);
  if (!context) throw new Error('useUser must be used within an AuthProvider');
  return context;
};
