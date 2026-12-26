BEGIN;

-- Роли
INSERT INTO roles (name) VALUES
('Администратор'),
('Менеджер'),
('Клиент'),
('Курьер'),
('Бухгалтер');

-- Пользователи (демонстрационный пароль для всех: TechShop123!)
INSERT INTO users (role_id, email, full_name, password_hash, phone, created_at)
SELECT r.id, v.email, v.full_name, v.password_hash, v.phone, LOCALTIMESTAMP - v.created_ago
FROM (VALUES
    ('Администратор', 'admin@techshop.ru', 'Администратор TechShop', 'AQAAAAEAAYagAAAAEAMAm/D5bDdT/cYUmQ7LTljFDiWoltU9WX4Q0w9Fy42/gtiNqhNtkRyGE86IA5Sljg==', '+7 900 000-00-01', INTERVAL '90 days'),
    ('Менеджер', 'manager@techshop.ru', 'Иванов Сергей Петрович', 'AQAAAAEAAYagAAAAEAMAm/D5bDdT/cYUmQ7LTljFDiWoltU9WX4Q0w9Fy42/gtiNqhNtkRyGE86IA5Sljg==', '+7 900 000-00-02', INTERVAL '85 days'),
    ('Клиент', 'anna.client@example.com', 'Смирнова Анна Игоревна', 'AQAAAAEAAYagAAAAEAMAm/D5bDdT/cYUmQ7LTljFDiWoltU9WX4Q0w9Fy42/gtiNqhNtkRyGE86IA5Sljg==', '+7 900 111-11-11', INTERVAL '80 days'),
    ('Клиент', 'dmitry.client@example.com', 'Кузнецов Дмитрий Олегович', 'AQAAAAEAAYagAAAAEAMAm/D5bDdT/cYUmQ7LTljFDiWoltU9WX4Q0w9Fy42/gtiNqhNtkRyGE86IA5Sljg==', '+7 900 222-22-22', INTERVAL '75 days'),
    ('Клиент', 'elena.client@example.com', 'Попова Елена Сергеевна', 'AQAAAAEAAYagAAAAEAMAm/D5bDdT/cYUmQ7LTljFDiWoltU9WX4Q0w9Fy42/gtiNqhNtkRyGE86IA5Sljg==', '+7 900 333-33-33', INTERVAL '70 days'),
    ('Курьер', 'courier@techshop.ru', 'Орлов Павел Николаевич', 'AQAAAAEAAYagAAAAEAMAm/D5bDdT/cYUmQ7LTljFDiWoltU9WX4Q0w9Fy42/gtiNqhNtkRyGE86IA5Sljg==', '+7 900 444-44-44', INTERVAL '65 days'),
    ('Бухгалтер', 'accountant@techshop.ru', 'Фёдорова Мария Александровна', 'AQAAAAEAAYagAAAAEAMAm/D5bDdT/cYUmQ7LTljFDiWoltU9WX4Q0w9Fy42/gtiNqhNtkRyGE86IA5Sljg==', '+7 900 555-55-55', INTERVAL '60 days')
) AS v(role_name, email, full_name, password_hash, phone, created_ago)
JOIN roles r ON r.name = v.role_name;

-- Адреса доставки
INSERT INTO addresses (user_id, city, street, building, apartment, postal_code)
SELECT u.id, v.city, v.street, v.building, v.apartment, v.postal_code
FROM (VALUES
    ('anna.client@example.com', 'Москва', 'ул. Тверская', '12', '45', '125009'),
    ('dmitry.client@example.com', 'Санкт-Петербург', 'Невский пр-т', '88', '12', '191025'),
    ('elena.client@example.com', 'Казань', 'ул. Баумана', '15', '7', '420111'),
    ('dmitry.client@example.com', 'Москва', 'Ленинский пр-т', '42', '101', '119334'),
    ('elena.client@example.com', 'Екатеринбург', 'ул. Ленина', '25', '3', '620014'),
    ('anna.client@example.com', 'Новосибирск', 'Красный пр-т', '100', '60', '630004')
) AS v(email, city, street, building, apartment, postal_code)
JOIN users u ON u.email = v.email;

-- Категории (иерархия: Электроника -> подкатегории)
INSERT INTO categories (name, parent_id) VALUES ('Электроника', NULL);

INSERT INTO categories (name, parent_id)
SELECT v.name, p.id
FROM (VALUES ('Смартфоны'), ('Ноутбуки'), ('Телевизоры'), ('Аудиотехника'), ('Аксессуары'), ('Планшеты')) AS v(name)
CROSS JOIN (SELECT id FROM categories WHERE name = 'Электроника') p
ON CONFLICT (name) DO UPDATE SET parent_id = EXCLUDED.parent_id;

INSERT INTO categories (name, parent_id)
SELECT 'Наушники', id FROM categories WHERE name = 'Аудиотехника'
ON CONFLICT (name) DO UPDATE SET parent_id = EXCLUDED.parent_id;

-- Бренды
INSERT INTO brands (name, country) VALUES
('Apple', 'США'),
('Samsung', 'Южная Корея'),
('Xiaomi', 'Китай'),
('ASUS', 'Тайвань'),
('LG', 'Южная Корея'),
('Sony', 'Япония'),
('Lenovo', 'Китай');

-- Поставщики
INSERT INTO suppliers (name, contact_email, phone) VALUES
('ООО «ТехноИмпорт»', 'sales@technoimport.ru', '+7 495 100-10-01'),
('ООО «ДиджиталТрейд»', 'info@digitaltrade.ru', '+7 495 100-10-02'),
('АО «ЭлектроОпт»', 'opt@electroopt.ru', '+7 812 200-20-03'),
('ИП Смирнов А.В.', 'smirnov.supply@mail.ru', '+7 903 300-30-04'),
('ООО «Глобал Электроникс»', 'hello@globalelectronics.ru', '+7 495 400-40-05');

-- Товары
INSERT INTO products (category_id, brand_id, supplier_id, sku, name, description, price, created_at)
SELECT c.id, b.id, s.id, v.sku, v.name, v.description, v.price, LOCALTIMESTAMP - v.created_ago
FROM (VALUES
    ('Смартфоны', 'Apple', 'ООО «ДиджиталТрейд»', 'APL-IP15P-256', 'Apple iPhone 15 Pro 256 ГБ',
     'Флагманский смартфон в титановом корпусе. Дисплей Super Retina XDR 6.1", процессор A17 Pro, тройная камера 48 Мп, разъём USB-C.',
     119990.00, INTERVAL '60 days'),
    ('Смартфоны', 'Samsung', 'ООО «ТехноИмпорт»', 'SAM-GS24U-512', 'Samsung Galaxy S24 Ultra 512 ГБ',
     'Флагман с большим дисплеем Dynamic AMOLED 2X 6.8", встроенным стилусом S Pen, камерой 200 Мп и процессором Snapdragon 8 Gen 3.',
     129990.00, INTERVAL '58 days'),
    ('Смартфоны', 'Xiaomi', 'ООО «ТехноИмпорт»', 'XIA-MI14-256', 'Xiaomi 14 256 ГБ',
     'Компактный флагман с камерой Leica, дисплеем AMOLED 120 Гц и быстрой зарядкой 90 Вт.',
     69990.00, INTERVAL '50 days'),
    ('Ноутбуки', 'Apple', 'ООО «ДиджиталТрейд»', 'APL-MBA13-M3', 'Apple MacBook Air 13 M3 8/256 ГБ',
     'Лёгкий ноутбук с чипом Apple M3, дисплеем Liquid Retina 13.6", до 18 часов автономной работы и корпусом из переработанного алюминия.',
     109990.00, INTERVAL '45 days'),
    ('Ноутбуки', 'ASUS', 'АО «ЭлектроОпт»', 'ASUS-ROG-G16', 'ASUS ROG Strix G16 2024',
     'Игровой ноутбук с экраном 16" 165 Гц, видеокартой GeForce RTX 4060, процессором Intel Core i7 и подсветкой Aura Sync.',
     149990.00, INTERVAL '40 days'),
    ('Ноутбуки', 'Lenovo', 'АО «ЭлектроОпт»', 'LEN-IPS3-15', 'Lenovo IdeaPad Slim 3 15',
     'Универсальный ноутбук для работы и учёбы: 15.6" Full HD, Ryzen 5, 16 ГБ ОЗУ и быстрый SSD на 512 ГБ.',
     44990.00, INTERVAL '35 days'),
    ('Телевизоры', 'LG', 'ООО «Глобал Электроникс»', 'LG-OLED55C4', 'LG OLED evo C4 55"',
     'OLED-телевизор 55" с разрешением 4K, частотой 120 Гц, процессором α9 и поддержкой Dolby Vision и Dolby Atmos.',
     139990.00, INTERVAL '30 days'),
    ('Телевизоры', 'Samsung', 'ООО «Глобал Электроникс»', 'SAM-QN85D-65', 'Samsung Neo QLED QN85D 65"',
     'Телевизор 65" с матрицей Neo QLED, Mini LED подсветкой, 4K 120 Гц и технологией Quantum Matrix.',
     159990.00, INTERVAL '28 days'),
    ('Наушники', 'Sony', 'ООО «ДиджиталТрейд»', 'SONY-WH1000XM5', 'Sony WH-1000XM5',
     'Беспроводные полноразмерные наушники с лучшим в классе шумоподавлением, до 30 часов работы и кодеком LDAC.',
     34990.00, INTERVAL '25 days'),
    ('Наушники', 'Apple', 'ООО «ДиджиталТрейд»', 'APL-APP2-USBC', 'Apple AirPods Pro 2 (USB-C)',
     'Беспроводные наушники с активным шумоподавлением, адаптивным звуком и зарядным кейсом с разъёмом USB-C.',
     22990.00, INTERVAL '22 days'),
    ('Планшеты', 'Xiaomi', 'ООО «ТехноИмпорт»', 'XIA-PAD6-256', 'Xiaomi Pad 6 8/256 ГБ',
     'Планшет с экраном 11" 144 Гц, процессором Snapdragon 870, четырьмя динамиками и батареей 8840 мА·ч.',
     31990.00, INTERVAL '20 days'),
    ('Аксессуары', 'Samsung', 'ООО «ТехноИмпорт»', 'SAM-EP-T4510', 'Samsung 45W Power Adapter',
     'Сетевой адаптер USB-C мощностью 45 Вт с поддержкой Super Fast Charging 2.0. Кабель в комплект не входит.',
     3490.00, INTERVAL '18 days')
) AS v(category_name, brand_name, supplier_name, sku, name, description, price, created_ago)
JOIN categories c ON c.name = v.category_name
JOIN brands b ON b.name = v.brand_name
JOIN suppliers s ON s.name = v.supplier_name;

-- Изображения товаров (BYTEA)
INSERT INTO product_images (product_id, image_data, mime_type, is_main)
SELECT id, decode('__IMG_IPHONE__', 'base64'), 'image/png', TRUE FROM products WHERE sku = 'APL-IP15P-256';
INSERT INTO product_images (product_id, image_data, mime_type, is_main)
SELECT id, decode('__IMG_IPHONE2__', 'base64'), 'image/png', FALSE FROM products WHERE sku = 'APL-IP15P-256';

INSERT INTO product_images (product_id, image_data, mime_type, is_main)
SELECT id, decode('__IMG_GALAXY__', 'base64'), 'image/png', TRUE FROM products WHERE sku = 'SAM-GS24U-512';
INSERT INTO product_images (product_id, image_data, mime_type, is_main)
SELECT id, decode('__IMG_GALAXY2__', 'base64'), 'image/png', FALSE FROM products WHERE sku = 'SAM-GS24U-512';

INSERT INTO product_images (product_id, image_data, mime_type, is_main)
SELECT id, decode('__IMG_XIAOMI14__', 'base64'), 'image/png', TRUE FROM products WHERE sku = 'XIA-MI14-256';
INSERT INTO product_images (product_id, image_data, mime_type, is_main)
SELECT id, decode('__IMG_MACBOOK__', 'base64'), 'image/png', TRUE FROM products WHERE sku = 'APL-MBA13-M3';
INSERT INTO product_images (product_id, image_data, mime_type, is_main)
SELECT id, decode('__IMG_ROG__', 'base64'), 'image/png', TRUE FROM products WHERE sku = 'ASUS-ROG-G16';
INSERT INTO product_images (product_id, image_data, mime_type, is_main)
SELECT id, decode('__IMG_LENOVO__', 'base64'), 'image/png', TRUE FROM products WHERE sku = 'LEN-IPS3-15';
INSERT INTO product_images (product_id, image_data, mime_type, is_main)
SELECT id, decode('__IMG_LGOLED__', 'base64'), 'image/png', TRUE FROM products WHERE sku = 'LG-OLED55C4';
INSERT INTO product_images (product_id, image_data, mime_type, is_main)
SELECT id, decode('__IMG_SAMSUNGTV__', 'base64'), 'image/png', TRUE FROM products WHERE sku = 'SAM-QN85D-65';
INSERT INTO product_images (product_id, image_data, mime_type, is_main)
SELECT id, decode('__IMG_SONY__', 'base64'), 'image/png', TRUE FROM products WHERE sku = 'SONY-WH1000XM5';
INSERT INTO product_images (product_id, image_data, mime_type, is_main)
SELECT id, decode('__IMG_AIRPODS__', 'base64'), 'image/png', TRUE FROM products WHERE sku = 'APL-APP2-USBC';
INSERT INTO product_images (product_id, image_data, mime_type, is_main)
SELECT id, decode('__IMG_PAD__', 'base64'), 'image/png', TRUE FROM products WHERE sku = 'XIA-PAD6-256';
INSERT INTO product_images (product_id, image_data, mime_type, is_main)
SELECT id, decode('__IMG_ADAPTER__', 'base64'), 'image/png', TRUE FROM products WHERE sku = 'SAM-EP-T4510';

-- Склады
INSERT INTO warehouses (name, city, address) VALUES
('Склад «Москва-Юг»', 'Москва', 'ул. Складочная, 1, стр. 2'),
('Склад «Санкт-Петербург»', 'Санкт-Петербург', 'Шоссе Революции, 88'),
('Склад «Казань»', 'Казань', 'ул. Техническая, 14'),
('Склад «Екатеринбург»', 'Екатеринбург', 'ул. Черняховского, 86'),
('Склад «Новосибирск»', 'Новосибирск', 'ул. Станционная, 60');

-- Остатки на складах (у Samsung Neo QLED остаток 0 — для демонстрации «нет в наличии»)
INSERT INTO stocks (product_id, warehouse_id, quantity)
SELECT p.id, w.id, v.quantity
FROM (VALUES
    ('APL-IP15P-256', 'Склад «Москва-Юг»', 12),
    ('APL-IP15P-256', 'Склад «Санкт-Петербург»', 5),
    ('SAM-GS24U-512', 'Склад «Москва-Юг»', 8),
    ('SAM-GS24U-512', 'Склад «Казань»', 4),
    ('XIA-MI14-256', 'Склад «Москва-Юг»', 20),
    ('XIA-MI14-256', 'Склад «Новосибирск»', 7),
    ('APL-MBA13-M3', 'Склад «Москва-Юг»', 6),
    ('APL-MBA13-M3', 'Склад «Санкт-Петербург»', 3),
    ('ASUS-ROG-G16', 'Склад «Москва-Юг»', 4),
    ('ASUS-ROG-G16', 'Склад «Екатеринбург»', 2),
    ('LEN-IPS3-15', 'Склад «Москва-Юг»', 15),
    ('LEN-IPS3-15', 'Склад «Казань»', 6),
    ('LG-OLED55C4', 'Склад «Москва-Юг»', 3),
    ('LG-OLED55C4', 'Склад «Санкт-Петербург»', 2),
    ('SAM-QN85D-65', 'Склад «Москва-Юг»', 0),
    ('SONY-WH1000XM5', 'Склад «Москва-Юг»', 18),
    ('SONY-WH1000XM5', 'Склад «Екатеринбург»', 5),
    ('APL-APP2-USBC', 'Склад «Москва-Юг»', 25),
    ('APL-APP2-USBC', 'Склад «Новосибирск»', 10),
    ('XIA-PAD6-256', 'Склад «Москва-Юг»', 10),
    ('XIA-PAD6-256', 'Склад «Казань»', 3),
    ('SAM-EP-T4510', 'Склад «Москва-Юг»', 40),
    ('SAM-EP-T4510', 'Склад «Санкт-Петербург»', 20)
) AS v(sku, warehouse_name, quantity)
JOIN products p ON p.sku = v.sku
JOIN warehouses w ON w.name = v.warehouse_name;

-- Заказы
INSERT INTO orders (user_id, address_id, status, total_amount, created_at)
SELECT u.id, a.id, v.status, 0, LOCALTIMESTAMP - v.created_ago
FROM (VALUES
    ('anna.client@example.com', 'Москва', 'ул. Тверская', 'DELIVERED', INTERVAL '20 days'),
    ('dmitry.client@example.com', 'Санкт-Петербург', 'Невский пр-т', 'DELIVERED', INTERVAL '15 days'),
    ('elena.client@example.com', 'Казань', 'ул. Баумана', 'SHIPPED', INTERVAL '5 days'),
    ('anna.client@example.com', 'Москва', 'ул. Тверская', 'PAID', INTERVAL '2 days'),
    ('dmitry.client@example.com', 'Москва', 'Ленинский пр-т', 'PROCESSING', INTERVAL '1 day'),
    ('elena.client@example.com', 'Екатеринбург', 'ул. Ленина', 'NEW', INTERVAL '6 hours'),
    ('anna.client@example.com', 'Новосибирск', 'Красный пр-т', 'CANCELLED', INTERVAL '10 days')
) AS v(email, city, street, status, created_ago)
JOIN users u ON u.email = v.email
JOIN addresses a ON a.user_id = u.id AND a.city = v.city AND a.street = v.street;

-- Позиции заказов
INSERT INTO order_items (order_id, product_id, quantity, unit_price)
SELECT o.id, p.id, v.quantity, p.price
FROM (VALUES
    ('anna.client@example.com', 'DELIVERED', 'APL-IP15P-256', 1),
    ('anna.client@example.com', 'DELIVERED', 'APL-APP2-USBC', 1),
    ('anna.client@example.com', 'DELIVERED', 'SAM-EP-T4510', 2),
    ('dmitry.client@example.com', 'DELIVERED', 'ASUS-ROG-G16', 1),
    ('dmitry.client@example.com', 'DELIVERED', 'SONY-WH1000XM5', 1),
    ('elena.client@example.com', 'SHIPPED', 'XIA-MI14-256', 1),
    ('elena.client@example.com', 'SHIPPED', 'XIA-PAD6-256', 1),
    ('anna.client@example.com', 'PAID', 'LG-OLED55C4', 1),
    ('dmitry.client@example.com', 'PROCESSING', 'APL-MBA13-M3', 1),
    ('dmitry.client@example.com', 'PROCESSING', 'SAM-EP-T4510', 1),
    ('elena.client@example.com', 'NEW', 'SAM-GS24U-512', 1),
    ('elena.client@example.com', 'NEW', 'APL-APP2-USBC', 1),
    ('anna.client@example.com', 'CANCELLED', 'LEN-IPS3-15', 1)
) AS v(email, order_status, sku, quantity)
JOIN users u ON u.email = v.email
JOIN orders o ON o.user_id = u.id AND o.status = v.order_status
JOIN products p ON p.sku = v.sku;

UPDATE orders o
SET total_amount = COALESCE((
    SELECT SUM(oi.quantity * oi.unit_price)
    FROM order_items oi
    WHERE oi.order_id = o.id
), 0);

-- Платежи
INSERT INTO payments (order_id, amount, method, status, paid_at)
SELECT o.id, o.total_amount, v.method, v.payment_status,
       CASE WHEN v.paid_offset IS NOT NULL THEN o.created_at + v.paid_offset ELSE NULL END
FROM (VALUES
    ('anna.client@example.com', 'DELIVERED', 'Карта', 'SUCCESS', INTERVAL '5 minutes'),
    ('dmitry.client@example.com', 'DELIVERED', 'СБП', 'SUCCESS', INTERVAL '10 minutes'),
    ('elena.client@example.com', 'SHIPPED', 'Карта', 'SUCCESS', INTERVAL '3 minutes'),
    ('anna.client@example.com', 'PAID', 'Онлайн-банк', 'SUCCESS', INTERVAL '2 minutes'),
    ('dmitry.client@example.com', 'PROCESSING', 'Карта', 'PENDING', CAST(NULL AS interval)),
    ('anna.client@example.com', 'CANCELLED', 'Карта', 'FAILED', CAST(NULL AS interval))
) AS v(email, order_status, method, payment_status, paid_offset)
JOIN users u ON u.email = v.email
JOIN orders o ON o.user_id = u.id AND o.status = v.order_status;

-- Отзывы
INSERT INTO reviews (product_id, user_id, rating, comment, created_at)
SELECT p.id, u.id, v.rating, v.comment, LOCALTIMESTAMP - v.created_ago
FROM (VALUES
    ('APL-IP15P-256', 'anna.client@example.com', 5, 'Отличный смартфон: батарея держит целый день, камера супер.', INTERVAL '18 days'),
    ('APL-IP15P-256', 'dmitry.client@example.com', 4, 'Телефон хороший, но цена высоковата.', INTERVAL '12 days'),
    ('ASUS-ROG-G16', 'dmitry.client@example.com', 5, 'Мощный ноутбук, игры идут на максималках, немного шумит под нагрузкой.', INTERVAL '10 days'),
    ('XIA-MI14-256', 'elena.client@example.com', 5, 'Отличный флагман за свои деньги, быстрая зарядка.', INTERVAL '4 days'),
    ('XIA-PAD6-256', 'elena.client@example.com', 4, 'Хороший планшет для фильмов и учёбы.', INTERVAL '4 days'),
    ('APL-MBA13-M3', 'dmitry.client@example.com', 5, 'Тонкий и тихий, хватает на весь рабочий день.', INTERVAL '20 hours'),
    ('APL-APP2-USBC', 'anna.client@example.com', 5, 'Звук и шумоподавление на высоте.', INTERVAL '14 days'),
    ('SONY-WH1000XM5', 'dmitry.client@example.com', 5, 'Лучшие наушники, которые у меня были.', INTERVAL '13 days'),
    ('SAM-GS24U-512', 'elena.client@example.com', 4, 'Большой экран и отличный стилус, но тяжеловат.', INTERVAL '5 hours')
) AS v(sku, email, rating, comment, created_ago)
JOIN products p ON p.sku = v.sku
JOIN users u ON u.email = v.email;

-- Сброс SERIAL-последовательностей
SELECT setval(pg_get_serial_sequence('roles', 'id'), COALESCE(MAX(id), 1), MAX(id) IS NOT NULL) FROM roles;
SELECT setval(pg_get_serial_sequence('users', 'id'), COALESCE(MAX(id), 1), MAX(id) IS NOT NULL) FROM users;
SELECT setval(pg_get_serial_sequence('addresses', 'id'), COALESCE(MAX(id), 1), MAX(id) IS NOT NULL) FROM addresses;
SELECT setval(pg_get_serial_sequence('categories', 'id'), COALESCE(MAX(id), 1), MAX(id) IS NOT NULL) FROM categories;
SELECT setval(pg_get_serial_sequence('brands', 'id'), COALESCE(MAX(id), 1), MAX(id) IS NOT NULL) FROM brands;
SELECT setval(pg_get_serial_sequence('suppliers', 'id'), COALESCE(MAX(id), 1), MAX(id) IS NOT NULL) FROM suppliers;
SELECT setval(pg_get_serial_sequence('products', 'id'), COALESCE(MAX(id), 1), MAX(id) IS NOT NULL) FROM products;
SELECT setval(pg_get_serial_sequence('product_images', 'id'), COALESCE(MAX(id), 1), MAX(id) IS NOT NULL) FROM product_images;
SELECT setval(pg_get_serial_sequence('warehouses', 'id'), COALESCE(MAX(id), 1), MAX(id) IS NOT NULL) FROM warehouses;
SELECT setval(pg_get_serial_sequence('stocks', 'id'), COALESCE(MAX(id), 1), MAX(id) IS NOT NULL) FROM stocks;
SELECT setval(pg_get_serial_sequence('orders', 'id'), COALESCE(MAX(id), 1), MAX(id) IS NOT NULL) FROM orders;
SELECT setval(pg_get_serial_sequence('order_items', 'id'), COALESCE(MAX(id), 1), MAX(id) IS NOT NULL) FROM order_items;
SELECT setval(pg_get_serial_sequence('payments', 'id'), COALESCE(MAX(id), 1), MAX(id) IS NOT NULL) FROM payments;
SELECT setval(pg_get_serial_sequence('reviews', 'id'), COALESCE(MAX(id), 1), MAX(id) IS NOT NULL) FROM reviews;

COMMIT;
