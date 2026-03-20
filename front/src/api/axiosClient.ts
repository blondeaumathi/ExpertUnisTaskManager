import axios from 'axios';

// base axios instance configured for the .NET backend
export const axiosClient = axios.create({
  baseURL: '/api',
  withCredentials: true,
  headers: {
    'Content-Type': 'application/json',
  },
});

// stockage mémoire du JWT (plus sûr qu'un localStorage)
let jwtToken: string | null = null;
export const setJwtToken = (token: string | null) => { jwtToken = token; };
export const clearJwtToken = () => { jwtToken = null; };

// attach JWT automatically
axiosClient.interceptors.request.use(config => {
  if (jwtToken && config.headers) {
    config.headers['Authorization'] = `Bearer ${jwtToken}`;
  }
  return config;
});

// refresh on 401
import { refreshToken } from './auth';
axiosClient.interceptors.response.use(
  r => r,
  async error => {
    const originalRequest = error.config;
    if (error.response?.status === 401 && !originalRequest._retry) {
      originalRequest._retry = true;
      const newData = await refreshToken();
      if (newData) {
        originalRequest.headers['Authorization'] = `Bearer ${newData.token}`;
        return axiosClient(originalRequest);
      }
    }
    return Promise.reject(error);
  }
);


