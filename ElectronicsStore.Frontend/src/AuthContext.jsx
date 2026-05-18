import React, { createContext, useContext, useMemo, useState } from 'react';
import { clearAuth, getStoredAuth, login, register } from './authService';

const AuthContext = createContext(null);

export function AuthProvider({ children }) {
  const [auth, setAuth] = useState(() => getStoredAuth());

  const value = useMemo(() => ({
    auth,
    user: auth ? {
      id: auth.userId,
      username: auth.username,
      email: auth.email,
      role: auth.role,
    } : null,
    async login(credentials) {
      const nextAuth = await login(credentials);
      setAuth(nextAuth);
      return nextAuth;
    },
    async register(profile) {
      const nextAuth = await register(profile);
      setAuth(nextAuth);
      return nextAuth;
    },
    logout() {
      clearAuth();
      setAuth(null);
    },
  }), [auth]);

  return <AuthContext.Provider value={value}>{children}</AuthContext.Provider>;
}

export function useAuth() {
  const context = useContext(AuthContext);

  if (!context) {
    throw new Error('useAuth must be used inside AuthProvider.');
  }

  return context;
}
