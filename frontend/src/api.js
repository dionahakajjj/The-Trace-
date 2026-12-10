// Klienti i vetëm i API-t. Tokeni mbahet vetëm në sessionStorage (fshihet kur mbyllet skeda).
const BASE = import.meta.env.VITE_API_URL || 'http://localhost:5000';
const TOKEN_KEY = 'thetrace.token';

export function getToken() {
  try {
    return sessionStorage.getItem(TOKEN_KEY);
  } catch {
    return null;
  }
}

export function setToken(token) {
  try {
    if (token) sessionStorage.setItem(TOKEN_KEY, token);
    else sessionStorage.removeItem(TOKEN_KEY);
  } catch {
    /* storage i padisponueshëm */
  }
}

export class ApiError extends Error {
  constructor(message, status) {
    super(message);
    this.status = status;
  }
}

async function request(method, path, body) {
  const headers = { Accept: 'application/json' };
  if (body !== undefined) headers['Content-Type'] = 'application/json';
  const token = getToken();
  if (token) headers.Authorization = `Bearer ${token}`;

  let response;
  try {
    response = await fetch(`${BASE}${path}`, {
      method,
      headers,
      body: body === undefined ? undefined : JSON.stringify(body),
    });
  } catch {
    throw new ApiError('Nuk u lidh me serverin. Provoni përsëri.', 0);
  }

  if (response.status === 204) return null;

  let data = null;
  const text = await response.text();
  if (text) {
    try {
      data = JSON.parse(text);
    } catch {
      data = null;
    }
  }

  if (!response.ok) {
    let message = (data && data.error) || null;
    if (!message && data && data.errors) {
      message = Object.values(data.errors).flat().join(' ');
    }
    if (!message && response.status === 429) message = 'Shumë kërkesa. Prisni pak dhe provoni përsëri.';
    if (!message && response.status === 401) message = 'Duhet të hyni në llogari.';
    if (!message && response.status === 403) message = 'Nuk keni leje për këtë veprim.';
    throw new ApiError(message || 'Ndodhi një gabim.', response.status);
  }
  return data;
}

export const api = {
  get: (path) => request('GET', path),
  post: (path, body) => request('POST', path, body ?? {}),
  put: (path, body) => request('PUT', path, body ?? {}),
  del: (path) => request('DELETE', path),
};
