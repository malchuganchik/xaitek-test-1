const API_URL = import.meta.env.VITE_API_URL ?? '';
const AUTH_STORAGE_KEY = 'electronicsStoreAuth';

export function getStoredAuth() {
  const rawValue = localStorage.getItem(AUTH_STORAGE_KEY);

  if (!rawValue) {
    return null;
  }

  try {
    return JSON.parse(rawValue);
  } catch {
    localStorage.removeItem(AUTH_STORAGE_KEY);
    return null;
  }
}

export function getAuthToken() {
  return getStoredAuth()?.token ?? '';
}

export function saveAuth(auth) {
  localStorage.setItem(AUTH_STORAGE_KEY, JSON.stringify(auth));
}

export function clearAuth() {
  localStorage.removeItem(AUTH_STORAGE_KEY);
}

async function authRequest(path, payload) {
  const response = await fetch(`${API_URL}${path}`, {
    method: 'POST',
    headers: {
      'Content-Type': 'application/json',
    },
    body: JSON.stringify(payload),
  });

  if (!response.ok) {
    const text = await response.text();
    let message = text || `HTTP ${response.status}`;

    try {
      message = JSON.parse(text).message ?? message;
    } catch {
      // Some API errors are plain text; keep the original response.
    }

    throw new Error(message);
  }

  return response.json();
}

export async function login(credentials) {
  const auth = await authRequest('/api/auth/login', credentials);
  saveAuth(auth);
  return auth;
}

export async function register(profile) {
  const auth = await authRequest('/api/auth/register', profile);
  saveAuth(auth);
  return auth;
}
