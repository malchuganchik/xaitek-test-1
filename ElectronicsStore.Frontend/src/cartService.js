import { getAuthToken } from './authService';

const API_URL = import.meta.env.VITE_API_URL ?? '';

async function cartRequest(path, options = {}) {
  const token = getAuthToken();

  if (!token) {
    throw new Error('Для корзины нужно войти в аккаунт.');
  }

  const response = await fetch(`${API_URL}${path}`, {
    headers: {
      'Content-Type': 'application/json',
      Authorization: `Bearer ${token}`,
      ...(options.headers ?? {}),
    },
    ...options,
  });

  if (!response.ok) {
    const text = await response.text();
    let message = text || `HTTP ${response.status}`;

    try {
      message = JSON.parse(text).message ?? message;
    } catch {
      // API can return plain text for unexpected errors.
    }

    throw new Error(message);
  }

  if (response.status === 204) {
    return { items: [], totalPrice: 0 };
  }

  return response.json();
}

export function getCart() {
  return cartRequest('/api/cart');
}

export function addToCart(productId, quantity = 1) {
  return cartRequest('/api/cart/add', {
    method: 'POST',
    body: JSON.stringify({ productId, quantity }),
  });
}

export function updateCartItem(itemId, quantity) {
  return cartRequest(`/api/cart/update/${itemId}`, {
    method: 'PUT',
    body: JSON.stringify({ quantity }),
  });
}

export function removeCartItem(itemId) {
  return cartRequest(`/api/cart/remove/${itemId}`, {
    method: 'DELETE',
  });
}

export function clearCart() {
  return cartRequest('/api/cart/clear', {
    method: 'DELETE',
  });
}

export function confirmCart() {
  return cartRequest('/api/cart/confirm', {
    method: 'POST',
  });
}
