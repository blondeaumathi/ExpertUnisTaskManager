import axios from 'axios';

/**
 * Instance axios dédiée aux appels d'authentification (login, refresh, logout)
 * SANS l'intercepteur JWT pour éviter d'envoyer un token expiré
 */
export const authClient = axios.create({
  baseURL: 'http://localhost:8080/api',
  withCredentials: true,
  headers: {
    'Content-Type': 'application/json',
  },
});
