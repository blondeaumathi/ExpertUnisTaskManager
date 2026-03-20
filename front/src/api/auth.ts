import { authClient } from './authClient';
import { axiosClient, setJwtToken, clearJwtToken } from './axiosClient';
import { User } from '../models/User';

interface ApiResponse<T> {
  success: boolean;
  data?: T;
  message?: string;
  errors?: string[];
}

export interface LoginResponse {
  token: string;
  refreshToken: string;
  user: User;
}

export const login = async (email: string, password: string): Promise<LoginResponse> => {
  const { data } = await authClient.post<ApiResponse<LoginResponse>>('/auth/login', { email, password });
  if (!data.success || !data.data) {
    throw new Error(data.message || 'Erreur de connexion');
  }
  // conserver en mémoire uniquement
  setJwtToken(data.data.token);
  // refresh token est en cookie HttpOnly
  return data.data;
};

export const fetchMe = async (): Promise<User> => {
  const { data } = await axiosClient.get<ApiResponse<User>>('/auth/me');
  if (!data.success || !data.data) {
    throw new Error(data.message || 'Impossible de récupérer le profil');
  }
  return data.data;
};

export const logout = async (): Promise<void> => {
  await axiosClient.post('/auth/logout');
  clearJwtToken();
  // refreshToken cookie est supprimé par le serveur
};

export const refreshToken = async (): Promise<LoginResponse | null> => {
  // refreshToken cookie est envoyé automatiquement (HttpOnly)
  const { data } = await authClient.post<ApiResponse<LoginResponse>>('/auth/refresh');
  if (data.success && data.data) {
    setJwtToken(data.data.token);
    return data.data;
  }
  return null;
};
