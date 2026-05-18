import React, { useEffect, useMemo, useState } from 'react';
import { createRoot } from 'react-dom/client';
import { AuthProvider, useAuth } from './AuthContext';
import { CartProvider, useCart } from './CartContext';
import { getAuthToken } from './authService';
import './styles.css';

const API_URL = import.meta.env.VITE_API_URL ?? '';
const PAGE_SIZE = 15;

const catalogCategories = [
  { id: 'all', name: 'Все товары', short: 'All', tone: 'cyan' },
  { id: 'phones', name: 'Смартфоны и гаджеты', short: '5G', tone: 'blue' },
  { id: 'computers', name: 'Ноутбуки и ПК', short: 'PC', tone: 'violet' },
  { id: 'tv', name: 'ТВ и аудио', short: '4K', tone: 'green' },
  { id: 'home', name: 'Техника для дома', short: 'Home', tone: 'orange' },
  { id: 'kitchen', name: 'Кухня', short: 'Chef', tone: 'yellow' },
  { id: 'furniture', name: 'Мебель', short: 'Room', tone: 'teal' },
];

const demoProducts = [
  { id: 1, name: 'Samsung Galaxy A56 5G 8/256GB', categoryId: 'phones', price: 389, oldPrice: 429, badge: 'Хит', stock: 14 },
  { id: 2, name: 'Apple iPhone 15 128GB', categoryId: 'phones', price: 789, oldPrice: 849, badge: 'Новинка', stock: 7 },
  { id: 3, name: 'Xiaomi Redmi Note 14 Pro 8/256GB', categoryId: 'phones', price: 299, oldPrice: 339, badge: 'Скидка', stock: 18 },
  { id: 4, name: 'Samsung Galaxy Watch 7 LTE', categoryId: 'phones', price: 279, oldPrice: 319, badge: 'Акция', stock: 9 },
  { id: 5, name: 'Apple AirPods Pro 2 USB-C', categoryId: 'phones', price: 239, oldPrice: 279, badge: 'Audio', stock: 16 },
  { id: 6, name: 'Lenovo IdeaPad Slim 5 Ryzen 7', categoryId: 'computers', price: 699, oldPrice: 769, badge: 'Хит', stock: 6 },
  { id: 7, name: 'ASUS Vivobook 15 OLED i5', categoryId: 'computers', price: 649, oldPrice: 719, badge: 'OLED', stock: 5 },
  { id: 8, name: 'HP Victus 16 RTX 4060', categoryId: 'computers', price: 1199, oldPrice: 1329, badge: 'Игровой', stock: 3 },
  { id: 9, name: 'Acer Aspire 3 15.6 Full HD', categoryId: 'computers', price: 419, oldPrice: 469, badge: 'В наличии', stock: 11 },
  { id: 10, name: 'Игровой ПК Ryzen 7 RTX 4070', categoryId: 'computers', price: 1599, oldPrice: 1749, badge: 'Мощный', stock: 2 },
  { id: 11, name: 'Монитор LG UltraGear 27" 165Hz', categoryId: 'computers', price: 329, oldPrice: 379, badge: '165Hz', stock: 10 },
  { id: 12, name: 'Logitech MX Keys S Combo', categoryId: 'computers', price: 179, oldPrice: 209, badge: 'Офис', stock: 21 },
  { id: 13, name: 'LG OLED evo C4 55"', categoryId: 'tv', price: 1299, oldPrice: 1499, badge: 'Premium', stock: 4 },
  { id: 14, name: 'Samsung Crystal UHD 50"', categoryId: 'tv', price: 499, oldPrice: 559, badge: '4K', stock: 10 },
  { id: 15, name: 'JBL Bar 500 Soundbar', categoryId: 'tv', price: 429, oldPrice: 489, badge: 'Cinema', stock: 8 },
  { id: 16, name: 'Sony WH-1000XM5', categoryId: 'tv', price: 349, oldPrice: 399, badge: 'Топ звук', stock: 12 },
  { id: 17, name: 'Bosch Serie 6 стиральная машина', categoryId: 'home', price: 599, oldPrice: 669, badge: 'Гарантия', stock: 5 },
  { id: 18, name: 'Samsung No Frost холодильник', categoryId: 'home', price: 729, oldPrice: 799, badge: 'No Frost', stock: 4 },
  { id: 19, name: 'Dyson V12 Detect Slim', categoryId: 'home', price: 649, oldPrice: 719, badge: 'Акция', stock: 6 },
  { id: 20, name: 'Gorenje электрическая плита', categoryId: 'home', price: 399, oldPrice: 459, badge: 'Дом', stock: 7 },
  { id: 21, name: 'Beko посудомоечная машина 60 см', categoryId: 'home', price: 489, oldPrice: 549, badge: 'Экономия', stock: 6 },
  { id: 22, name: 'Xiaomi Robot Vacuum X20+', categoryId: 'home', price: 499, oldPrice: 579, badge: 'Робот', stock: 9 },
  { id: 23, name: 'Hisense кондиционер 12 BTU', categoryId: 'home', price: 429, oldPrice: 499, badge: 'Лето', stock: 8 },
  { id: 24, name: 'Philips 5400 LatteGo', categoryId: 'kitchen', price: 699, oldPrice: 779, badge: 'Кофе', stock: 3 },
  { id: 25, name: 'Tefal OptiGrill Elite', categoryId: 'kitchen', price: 199, oldPrice: 239, badge: 'Гриль', stock: 13 },
  { id: 26, name: 'KitchenAid Artisan миксер', categoryId: 'kitchen', price: 549, oldPrice: 629, badge: 'Кухня', stock: 2 },
  { id: 27, name: 'Braun MultiQuick 9 блендер', categoryId: 'kitchen', price: 149, oldPrice: 179, badge: 'Скидка', stock: 16 },
  { id: 28, name: 'Диван Palermo угловой', categoryId: 'furniture', price: 799, oldPrice: 899, badge: 'Мебель', stock: 3 },
  { id: 29, name: 'Кресло офисное Ergo Pro', categoryId: 'furniture', price: 189, oldPrice: 229, badge: 'Комфорт', stock: 15 },
  { id: 30, name: 'Шкаф-купе Milano 220 см', categoryId: 'furniture', price: 549, oldPrice: 619, badge: 'Склад', stock: 4 },
];

const categoryAliases = {
  computers: 'computers',
  laptops: 'computers',
  components: 'computers',
  phones: 'phones',
  smartphones: 'phones',
  tv: 'tv',
  audio: 'tv',
  home: 'home',
  kitchen: 'kitchen',
  furniture: 'furniture',
  'ноутбуки и пк': 'computers',
  'смартфоны и гаджеты': 'phones',
  'тв и аудио': 'tv',
  'техника для дома': 'home',
  кухня: 'kitchen',
  мебель: 'furniture',
};

async function api(path, options = {}) {
  const token = getAuthToken();

  const response = await fetch(`${API_URL}${path}`, {
    headers: {
      'Content-Type': 'application/json',
      ...(token ? { Authorization: `Bearer ${token}` } : {}),
      ...(options.headers ?? {}),
    },
    ...options,
  });

  if (!response.ok) {
    const text = await response.text();
    throw new Error(text || `HTTP ${response.status}`);
  }

  if (response.status === 204) {
    return null;
  }

  return response.json();
}

function AuthScreen({ mode, onModeChange }) {
  const { login, register } = useAuth();
  const [form, setForm] = useState({
    username: '',
    email: '',
    password: '',
  });
  const [error, setError] = useState('');
  const [isSubmitting, setIsSubmitting] = useState(false);
  const isRegister = mode === 'register';

  function updateField(event) {
    setForm((current) => ({
      ...current,
      [event.target.name]: event.target.value,
    }));
  }

  async function handleSubmit(event) {
    event.preventDefault();
    setError('');
    setIsSubmitting(true);

    try {
      if (isRegister) {
        await register(form);
      } else {
        await login({
          email: form.email,
          password: form.password,
        });
      }
    } catch (authError) {
      setError(authError.message || 'Не удалось выполнить вход.');
    } finally {
      setIsSubmitting(false);
    }
  }

  return (
    <main className="auth-shell">
      <section className="auth-panel">
        <a className="brand" href="#" aria-label="Pochti-darom">
          <span className="brand-mark">PD</span>
          <span>
            <strong>Pochti-darom</strong>
            <small>secure catalog access</small>
          </span>
        </a>

        <div className="auth-copy">
          <p className="eyebrow">ElectronicsStore</p>
          <h1>{isRegister ? 'Создайте аккаунт' : 'Войдите в аккаунт'}</h1>
          <p>Каталог и API защищены JWT. После входа сессия сохранится после обновления страницы.</p>
        </div>

        <form className="auth-form" onSubmit={handleSubmit}>
          {isRegister && (
            <label>
              <span>Имя пользователя</span>
              <input
                name="username"
                value={form.username}
                onChange={updateField}
                minLength={3}
                maxLength={50}
                required
                autoComplete="username"
              />
            </label>
          )}

          <label>
            <span>Email</span>
            <input
              name="email"
              value={form.email}
              onChange={updateField}
              required
              type="email"
              autoComplete="email"
            />
          </label>

          <label>
            <span>Пароль</span>
            <input
              name="password"
              value={form.password}
              onChange={updateField}
              minLength={6}
              required
              type="password"
              autoComplete={isRegister ? 'new-password' : 'current-password'}
            />
          </label>

          {error && <div className="alert auth-alert">{error}</div>}

          <button className="primary-link auth-submit" type="submit" disabled={isSubmitting}>
            {isSubmitting ? 'Подождите...' : isRegister ? 'Зарегистрироваться' : 'Войти'}
          </button>
        </form>

        <button className="link-button" type="button" onClick={() => onModeChange(isRegister ? 'login' : 'register')}>
          {isRegister ? 'Уже есть аккаунт? Войти' : 'Нет аккаунта? Зарегистрироваться'}
        </button>
      </section>
    </main>
  );
}

function currency(value) {
  return new Intl.NumberFormat('ru-RU', {
    style: 'currency',
    currency: 'USD',
    maximumFractionDigits: 0,
  }).format(value ?? 0);
}

function toCategoryId(product, index, categories) {
  const candidates = [product.categoryName, product.categoryId]
    .filter((value) => value !== undefined && value !== null)
    .map((value) => String(value).toLowerCase());

  for (const rawCategory of candidates) {
    const byId = categories.find((category) => String(category.id).toLowerCase() === rawCategory);

    if (byId) {
      return byId.id;
    }

    if (categoryAliases[rawCategory]) {
      return categoryAliases[rawCategory];
    }
  }

  return categories[index % Math.max(categories.length, 1)]?.id ?? 'phones';
}

function normalizeProduct(product, index, categories) {
  const price = Number(product.price ?? 0);

  return {
    id: product.id ?? index + 1,
    name: product.name ?? 'Товар Pochti-darom',
    categoryId: toCategoryId(product, index, categories),
    price,
    oldPrice: Number(product.oldPrice ?? Math.round(price * 1.12)),
    badge: product.badge ?? (index % 3 === 0 ? 'Хит' : 'В наличии'),
    stock: product.stock ?? product.quantity ?? 5 + (index % 14),
  };
}

function ProductVisual({ product, categories }) {
  const category = categories.find((item) => String(item.id) === String(product.categoryId)) ?? catalogCategories[1];

  return (
    <div className={`product-visual product-visual-${category.tone}`} aria-hidden="true">
      <span>{category.short}</span>
    </div>
  );
}

function AdminPanel({ categories, onChanged }) {
  const firstCategory = categories.find((category) => category.id !== 'all');
  const [form, setForm] = useState({
    name: '',
    price: '',
    categoryId: firstCategory?.id ?? 1,
  });
  const [deleteId, setDeleteId] = useState('');
  const [message, setMessage] = useState('');
  const [error, setError] = useState('');
  const [isSubmitting, setIsSubmitting] = useState(false);

  useEffect(() => {
    if (firstCategory && !form.categoryId) {
      setForm((current) => ({ ...current, categoryId: firstCategory.id }));
    }
  }, [firstCategory, form.categoryId]);

  function updateField(event) {
    setForm((current) => ({
      ...current,
      [event.target.name]: event.target.value,
    }));
  }

  async function createProduct(event) {
    event.preventDefault();
    setMessage('');
    setError('');
    setIsSubmitting(true);

    try {
      const created = await api('/api/products', {
        method: 'POST',
        body: JSON.stringify({
          name: form.name.trim(),
          price: Number(form.price),
          categoryId: Number(form.categoryId),
        }),
      });

      setMessage(`Товар создан: ${created.name}`);
      setForm((current) => ({ ...current, name: '', price: '' }));
      await onChanged();
    } catch (adminError) {
      setError(adminError.message || 'Не удалось создать товар.');
    } finally {
      setIsSubmitting(false);
    }
  }

  async function deleteProduct(event) {
    event.preventDefault();
    setMessage('');
    setError('');

    try {
      await api(`/api/products/${deleteId}`, { method: 'DELETE' });
      setMessage(`Товар ${deleteId} удален.`);
      setDeleteId('');
      await onChanged();
    } catch (adminError) {
      setError(adminError.message || 'Не удалось удалить товар.');
    }
  }

  return (
    <section className="admin-panel" id="admin">
      <div className="section-title">
        <span>Admin</span>
        <strong>Управление товарами</strong>
      </div>

      <div className="admin-grid">
        <form className="admin-form" onSubmit={createProduct}>
          <label>
            <span>Название</span>
            <input name="name" value={form.name} onChange={updateField} required />
          </label>

          <label>
            <span>Цена</span>
            <input name="price" value={form.price} onChange={updateField} min="0.01" step="0.01" required type="number" />
          </label>

          <label>
            <span>Категория</span>
            <select name="categoryId" value={form.categoryId} onChange={updateField} required>
              {categories.filter((category) => category.id !== 'all').map((category) => (
                <option key={category.id} value={category.id}>{category.name}</option>
              ))}
            </select>
          </label>

          <button className="primary-link auth-submit" type="submit" disabled={isSubmitting}>
            {isSubmitting ? 'Сохранение...' : 'Создать товар'}
          </button>
        </form>

        <form className="admin-form" onSubmit={deleteProduct}>
          <label>
            <span>ID товара</span>
            <input value={deleteId} onChange={(event) => setDeleteId(event.target.value)} min="1" required type="number" />
          </label>

          <button className="logout-button admin-delete" type="submit">Удалить товар</button>
        </form>
      </div>

      {message && <div className="alert admin-success">{message}</div>}
      {error && <div className="alert auth-alert">{error}</div>}
    </section>
  );
}

function CartPanel({ onClose }) {
  const { cart, update, remove, clear, confirm, isLoading, error } = useCart();
  const [actionError, setActionError] = useState('');
  const [reservationMessage, setReservationMessage] = useState('');

  async function changeQuantity(item, nextQuantity) {
    setActionError('');

    try {
      if (nextQuantity <= 0) {
        await remove(item.id);
      } else {
        await update(item.id, nextQuantity);
      }
    } catch (cartError) {
      setActionError(cartError.message || 'Не удалось обновить корзину.');
    }
  }

  async function clearCurrentCart() {
    setActionError('');

    try {
      await clear();
    } catch (cartError) {
      setActionError(cartError.message || 'Не удалось очистить корзину.');
    }
  }

  async function confirmCurrentCart() {
    setActionError('');
    setReservationMessage('');

    try {
      const reservation = await confirm();
      setReservationMessage(`Резерв #${reservation.id} оформлен на ${currency(reservation.totalPrice)}.`);
    } catch (cartError) {
      setActionError(cartError.message || 'Не удалось подтвердить резерв.');
    }
  }

  return (
    <aside className="cart-drawer" aria-label="Корзина">
      <div className="cart-head">
        <div>
          <span>Shopping cart</span>
          <strong>Корзина</strong>
        </div>
        <button className="auth-close" type="button" onClick={onClose} aria-label="Закрыть">x</button>
      </div>

      {(error || actionError) && <div className="alert auth-alert">{actionError || error}</div>}
      {reservationMessage && <div className="alert admin-success">{reservationMessage}</div>}

      {cart.items.length === 0 ? (
        <div className="cart-empty">
          <strong>Корзина пуста</strong>
          <p>Добавьте товары из каталога, и они сохранятся в аккаунте.</p>
        </div>
      ) : (
        <>
          <div className="cart-items">
            {cart.items.map((item) => (
              <article className="cart-item" key={item.id}>
                <div className="cart-item-visual">{item.productImage ? <img src={item.productImage} alt="" /> : 'PD'}</div>
                <div>
                  <h3>{item.productName}</h3>
                  <span>{currency(item.price)}</span>
                  <div className="quantity-controls">
                    <button type="button" onClick={() => changeQuantity(item, item.quantity - 1)}>-</button>
                    <strong>{item.quantity}</strong>
                    <button type="button" onClick={() => changeQuantity(item, item.quantity + 1)}>+</button>
                    <button className="link-button" type="button" onClick={() => remove(item.id)}>Удалить</button>
                  </div>
                </div>
                <strong>{currency(item.totalPrice)}</strong>
              </article>
            ))}
          </div>

          <div className="cart-total">
            <span>Итого</span>
            <strong>{currency(cart.totalPrice)}</strong>
          </div>

          <button className="logout-button cart-clear" type="button" onClick={clearCurrentCart} disabled={isLoading}>
            Очистить корзину
          </button>
          <button className="confirm-button" type="button" onClick={confirmCurrentCart} disabled={isLoading}>
            Подтвердить и отправить в резерв
          </button>
        </>
      )}
    </aside>
  );
}

function App() {
  const { user, logout } = useAuth();
  const { itemCount, add } = useCart();
  const [authMode, setAuthMode] = useState(null);
  const [isCartOpen, setIsCartOpen] = useState(false);
  const [cartMessage, setCartMessage] = useState('');
  const [apiProducts, setApiProducts] = useState([]);
  const [apiCategories, setApiCategories] = useState([]);
  const [isLoading, setIsLoading] = useState(true);
  const [error, setError] = useState('');
  const [selectedCategory, setSelectedCategory] = useState('all');
  const [query, setQuery] = useState('');
  const [page, setPage] = useState(1);

  async function loadData() {
    setError('');
    setIsLoading(true);

    try {
      const [productPage, categoryList] = await Promise.all([
        api('/api/products?page=1&pageSize=30'),
        api('/api/categories'),
      ]);

      setApiProducts(productPage.items ?? []);
      setApiCategories(categoryList ?? []);
    } catch {
      setError('API сейчас не запущен, поэтому показана демо-витрина на 30 товаров.');
    } finally {
      setIsLoading(false);
    }
  }

  useEffect(() => {
    loadData();
  }, []);

  useEffect(() => {
    if (user) {
      setAuthMode(null);
    }
  }, [user]);

  const categories = useMemo(() => {
    const external = apiCategories
      .filter((category) => category.name && category.name.toLowerCase() !== 'все товары')
      .slice(0, 6)
      .map((category, index) => ({
        id: categoryAliases[category.name.toLowerCase()] ?? category.id,
        name: category.name,
        short: catalogCategories[(index + 1) % catalogCategories.length].short,
        tone: catalogCategories[(index + 1) % catalogCategories.length].tone,
      }));

    return external.length > 0 ? [{ ...catalogCategories[0] }, ...external] : catalogCategories;
  }, [apiCategories]);

  const products = useMemo(() => {
    const source = apiProducts.length >= 30 ? apiProducts.slice(0, 30) : demoProducts;
    return source.map((product, index) => normalizeProduct(product, index, categories.slice(1)));
  }, [apiProducts, categories]);

  const filteredProducts = useMemo(() => {
    const normalizedQuery = query.trim().toLowerCase();

    return products.filter((product) => {
      const categoryMatch = selectedCategory === 'all' || String(product.categoryId) === String(selectedCategory);
      const searchMatch = normalizedQuery.length === 0 || product.name.toLowerCase().includes(normalizedQuery);
      return categoryMatch && searchMatch;
    });
  }, [products, query, selectedCategory]);

  const pageCount = Math.max(1, Math.ceil(filteredProducts.length / PAGE_SIZE));
  const safePage = Math.min(page, pageCount);
  const visibleProducts = filteredProducts.slice((safePage - 1) * PAGE_SIZE, safePage * PAGE_SIZE);
  const hotProducts = products.filter((product) => product.oldPrice > product.price).length;
  const totalStock = products.reduce((sum, product) => sum + product.stock, 0);

  function selectCategory(categoryId) {
    setSelectedCategory(categoryId);
    setPage(1);
  }

  function handleSearch(event) {
    setQuery(event.target.value);
    setPage(1);
  }

  async function handleAddToCart(product) {
    setCartMessage('');

    if (!user) {
      setAuthMode('login');
      return;
    }

    try {
      await add(product.id, 1);
      setCartMessage(`${product.name} добавлен в корзину.`);
    } catch (cartError) {
      setCartMessage(cartError.message || 'Не удалось добавить товар в корзину.');
    }
  }

  return (
    <main className="store-shell">
      <header className="store-header">
        <div className="header-line">
          <a className="brand" href="#" aria-label="Pochti-darom">
            <span className="brand-mark">PD</span>
            <span>
              <strong>Pochti-darom</strong>
              <small>техника почти даром</small>
            </span>
          </a>

          <label className="search">
            <span>Поиск</span>
            <input value={query} onChange={handleSearch} placeholder="Введите название товара" />
          </label>

          <div className="header-actions">
            {user && <span className="user-chip">{user.username} · {user.role}</span>}
            <a href="tel:053393385">0 (533) 9-33-85</a>
            <a href="/swagger/index.html" target="_blank" rel="noreferrer">API</a>
            <button className="cart-button" type="button" onClick={() => setIsCartOpen(true)}>
              Cart <span>{itemCount}</span>
            </button>
            {user ? (
              <button className="logout-button" type="button" onClick={logout}>Выйти</button>
            ) : (
              <button className="login-button" type="button" onClick={() => setAuthMode('login')}>Войти</button>
            )}
          </div>
        </div>

        <nav className="nav-line" aria-label="Каталог">
          <button className="catalog-button" type="button">Каталог товаров</button>
          <a href="#products">Акции</a>
          <a href="#products">Новинки</a>
          <a href="#products">Доставка</a>
          <a href="#products">Магазины</a>
          {user?.role === 'Admin' && <a href="#admin">Admin panel</a>}
        </nav>
      </header>

      <section className="hero-section">
        <div className="hero-copy">
          <p className="eyebrow">Pochti-darom Store</p>
          <h1>Техника, гаджеты и мебель в одном каталоге</h1>
          <p>
            Витрина на 30 товаров с быстрым поиском, категориями и понятными карточками:
            цена, скидка, код товара и остаток на складе видны сразу.
          </p>
          <div className="hero-actions">
            <a href="#products" className="primary-link">Смотреть товары</a>
            <span>{isLoading ? 'Загрузка каталога...' : `${products.length} товаров доступно`}</span>
          </div>
        </div>

        <div className="promo-board" aria-label="Промо">
          <span className="promo-badge">-15%</span>
          <strong>Неделя умной техники</strong>
          <p>Смартфоны, ноутбуки, телевизоры, кухня и мебель с быстрым подбором по разделам.</p>
        </div>
      </section>

      {error && <div className="alert">{error}</div>}
      {cartMessage && <div className="alert admin-success">{cartMessage}</div>}

      <section className="quick-stats" aria-label="Статистика">
        <article>
          <span>Товаров</span>
          <strong>{products.length}</strong>
        </article>
        <article>
          <span>Со скидкой</span>
          <strong>{hotProducts}</strong>
        </article>
        <article>
          <span>На складе</span>
          <strong>{totalStock}</strong>
        </article>
      </section>

      <section className="catalog-layout" id="products">
        <aside className="category-panel" aria-label="Категории">
          <div className="section-title">
            <span>Разделы</span>
            <strong>Категории</strong>
          </div>

          <div className="category-list">
            {categories.map((category) => (
              <button
                className={String(selectedCategory) === String(category.id) ? 'active' : ''}
                key={category.id}
                type="button"
                onClick={() => selectCategory(category.id)}
              >
                <span className={`category-dot dot-${category.tone}`} />
                {category.name}
              </button>
            ))}
          </div>
        </aside>

        <section className="products-area">
          <div className="products-toolbar">
            <div>
              <span>Страница {safePage} из {pageCount}</span>
              <h2>{selectedCategory === 'all' ? 'Все товары' : categories.find((item) => String(item.id) === String(selectedCategory))?.name}</h2>
            </div>

            <div className="page-switcher" aria-label="Страницы каталога">
              {Array.from({ length: pageCount }, (_, index) => index + 1).map((pageNumber) => (
                <button
                  className={pageNumber === safePage ? 'active' : ''}
                  key={pageNumber}
                  type="button"
                  onClick={() => setPage(pageNumber)}
                >
                  {pageNumber}
                </button>
              ))}
            </div>
          </div>

          <div className="product-grid">
            {visibleProducts.map((product) => (
              <article className="product-card" key={product.id}>
                <div className="card-topline">
                  <span>{product.badge}</span>
                  <small>Код {String(product.id).padStart(4, '0')}</small>
                </div>
                <ProductVisual product={product} categories={categories} />
                <h3>{product.name}</h3>
                <div className="price-row">
                  <strong>{currency(product.price)}</strong>
                  {product.oldPrice > product.price && <span>{currency(product.oldPrice)}</span>}
                </div>
                <div className="stock-row">
                  <span>В наличии: {product.stock} шт.</span>
                  {user?.role === 'Admin' ? (
                    <button
                      className="danger-card-button"
                      type="button"
                      onClick={() => api(`/api/products/${product.id}`, { method: 'DELETE' }).then(loadData)}
                    >
                      Удалить
                    </button>
                  ) : (
                    <button type="button" onClick={() => handleAddToCart(product)}>В корзину</button>
                  )}
                </div>
              </article>
            ))}
          </div>

          {visibleProducts.length === 0 && (
            <div className="empty-state">По этому запросу товаров не найдено.</div>
          )}
        </section>
      </section>

      {user?.role === 'Admin' && <AdminPanel categories={categories} onChanged={loadData} />}

      {isCartOpen && <CartPanel onClose={() => setIsCartOpen(false)} />}

      {authMode && (
        <div className="auth-modal-backdrop" role="presentation">
          <div className="auth-modal">
            <button className="auth-close" type="button" onClick={() => setAuthMode(null)} aria-label="Закрыть">x</button>
            <AuthScreen mode={authMode} onModeChange={setAuthMode} />
          </div>
        </div>
      )}
    </main>
  );
}

createRoot(document.getElementById('root')).render(
  <AuthProvider>
    <CartProvider>
      <App />
    </CartProvider>
  </AuthProvider>
);
