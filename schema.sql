-- 1. Создаем пользовательские типы данных (ENUMs)
CREATE TYPE user_role AS ENUM ('customer', 'admin');
CREATE TYPE unit_type AS ENUM ('kg', 'g', 'l', 'ml', 'pcs'); -- кг, граммы, литры, мл, штуки
CREATE TYPE order_status AS ENUM ('pending', 'paid', 'shipped', 'delivered', 'cancelled');

-- 2. Таблица пользователей (Покупатели и Админы)
CREATE TABLE users (
    id SERIAL PRIMARY KEY,
    email VARCHAR(255) UNIQUE NOT NULL,
    password_hash VARCHAR(255) NOT NULL,
    role user_role DEFAULT 'customer',
    first_name VARCHAR(100) NOT NULL,
    last_name VARCHAR(100),
    phone VARCHAR(20),
    created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP
);

-- 3. Таблица категорий товаров
CREATE TABLE categories (
    id SERIAL PRIMARY KEY,
    name VARCHAR(100) NOT NULL,
    description TEXT
);

-- 4. Таблица продуктов (ОДНА таблица для всех товаров)
CREATE TABLE products (
    id SERIAL PRIMARY KEY,
    category_id INTEGER REFERENCES categories(id) ON DELETE SET NULL,
    name VARCHAR(255) NOT NULL,
    description TEXT,
    price DECIMAL(10, 2) NOT NULL, -- DECIMAL для денег, чтобы не было ошибок округления
    stock_quantity INTEGER DEFAULT 0, -- количество на складе
    unit unit_type NOT NULL, -- тип измерения (кг, литры, штуки)
    unit_value DECIMAL(10, 2) NOT NULL, -- значение (например: 0.5 для 0.5 кг мяса или 1 для 1 литра молока)
    image_url VARCHAR(500),
    created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP
);

-- 5. Корзина (Связывает пользователя и товары)
-- Мы не создаем отдельную сущность "Корзина", мы храним элементы корзины (Cart Items)
CREATE TABLE cart_items (
    id SERIAL PRIMARY KEY,
    user_id INTEGER REFERENCES users(id) ON DELETE CASCADE,
    product_id INTEGER REFERENCES products(id) ON DELETE CASCADE,
    quantity INTEGER NOT NULL DEFAULT 1,
    added_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    UNIQUE(user_id, product_id) -- чтобы один и тот же товар не дублировался, а только менялось quantity
);

-- 6. Таблица Заказов
CREATE TABLE orders (
    id SERIAL PRIMARY KEY,
    user_id INTEGER REFERENCES users(id) ON DELETE CASCADE,
    total_amount DECIMAL(10, 2) NOT NULL,
    status order_status DEFAULT 'pending',
    shipping_address TEXT NOT NULL,
    created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP
);

-- 7. Детали заказа (Товары, которые были куплены)
-- Это нужно, т.к. цены на товары могут поменяться, а в истории заказов должна остаться цена на момент покупки
CREATE TABLE order_items (
    id SERIAL PRIMARY KEY,
    order_id INTEGER REFERENCES orders(id) ON DELETE CASCADE,
    product_id INTEGER REFERENCES products(id) ON DELETE SET NULL,
    quantity INTEGER NOT NULL,
    price_at_purchase DECIMAL(10, 2) NOT NULL 
);

-- 8. Таблица сохраненных рецептов от Нейросети (опционально)
-- Если пользователь сгенерировал рецепт по корзине и хочет его сохранить
CREATE TABLE saved_recipes (
    id SERIAL PRIMARY KEY,
    user_id INTEGER REFERENCES users(id) ON DELETE CASCADE,
    title VARCHAR(255) NOT NULL,
    ingredients TEXT NOT NULL, -- Можно использовать JSONB, если планируешь сложную структуру
    instructions TEXT NOT NULL,
    created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP
);