import React, { ReactNode } from 'react';
import { Navigate } from 'react-router-dom';
import { useUser } from '../hooks/useUser';

interface ProtectedRouteProps {
  children: ReactNode;
  requiredRole?: 'Admin' | 'Collaborateur';
}

export const ProtectedRoute: React.FC<ProtectedRouteProps> = ({ children, requiredRole }) => {
  const { user, isLoading } = useUser();

  if (isLoading) return <div>Chargement...</div>;
  if (!user) return <Navigate to="/login" replace />;
  if (requiredRole && user.role !== requiredRole) return <Navigate to="/unauthorized" replace />;
  return <>{children}</>;
};
