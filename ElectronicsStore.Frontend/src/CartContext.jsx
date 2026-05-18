import React, { createContext, useContext, useEffect, useMemo, useState } from 'react';
import { useAuth } from './AuthContext';
import * as cartService from './cartService';

const emptyCart = { items: [], totalPrice: 0 };
const CartContext = createContext(null);

export function CartProvider({ children }) {
  const { user } = useAuth();
  const [cart, setCart] = useState(emptyCart);
  const [error, setError] = useState('');
  const [isLoading, setIsLoading] = useState(false);

  async function refreshCart() {
    if (!user) {
      setCart(emptyCart);
      return emptyCart;
    }

    setIsLoading(true);
    setError('');

    try {
      const nextCart = await cartService.getCart();
      setCart(nextCart);
      return nextCart;
    } catch (cartError) {
      setError(cartError.message || 'Не удалось загрузить корзину.');
      throw cartError;
    } finally {
      setIsLoading(false);
    }
  }

  useEffect(() => {
    refreshCart().catch(() => {});
  }, [user?.id]);

  const value = useMemo(() => ({
    cart,
    error,
    isLoading,
    itemCount: cart.items.reduce((sum, item) => sum + item.quantity, 0),
    refreshCart,
    async add(productId, quantity = 1) {
      const nextCart = await cartService.addToCart(productId, quantity);
      setCart(nextCart);
      return nextCart;
    },
    async update(itemId, quantity) {
      const nextCart = await cartService.updateCartItem(itemId, quantity);
      setCart(nextCart);
      return nextCart;
    },
    async remove(itemId) {
      const nextCart = await cartService.removeCartItem(itemId);
      setCart(nextCart);
      return nextCart;
    },
    async clear() {
      const nextCart = await cartService.clearCart();
      setCart(nextCart);
      return nextCart;
    },
    async confirm() {
      const reservation = await cartService.confirmCart();
      setCart(emptyCart);
      return reservation;
    },
  }), [cart, error, isLoading]);

  return <CartContext.Provider value={value}>{children}</CartContext.Provider>;
}

export function useCart() {
  const context = useContext(CartContext);

  if (!context) {
    throw new Error('useCart must be used inside CartProvider.');
  }

  return context;
}
