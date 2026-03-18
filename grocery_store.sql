-- SQL Script for Grocery Store Management System
-- Character set: utf8mb4

CREATE DATABASE IF NOT EXISTS grocery_store CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci;
USE grocery_store;

-- 1. roles
CREATE TABLE IF NOT EXISTS roles (
    id INT AUTO_INCREMENT PRIMARY KEY,
    role_name VARCHAR(50) NOT NULL UNIQUE,
    description VARCHAR(255)
) ENGINE=InnoDB;

-- 2. users
CREATE TABLE IF NOT EXISTS users (
    id INT AUTO_INCREMENT PRIMARY KEY,
    username VARCHAR(50) NOT NULL UNIQUE,
    password_hash VARCHAR(255) NOT NULL,
    full_name VARCHAR(100) NOT NULL,
    role_id INT NOT NULL,
    is_active BOOLEAN DEFAULT TRUE,
    created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    updated_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP,
    FOREIGN KEY (role_id) REFERENCES roles(id)
) ENGINE=InnoDB;

-- 3. permissions and role_permissions (simplified)
CREATE TABLE IF NOT EXISTS permissions (
    id INT AUTO_INCREMENT PRIMARY KEY,
    permission_name VARCHAR(100) NOT NULL UNIQUE,
    description VARCHAR(255)
) ENGINE=InnoDB;

CREATE TABLE IF NOT EXISTS role_permissions (
    role_id INT NOT NULL,
    permission_id INT NOT NULL,
    PRIMARY KEY (role_id, permission_id),
    FOREIGN KEY (role_id) REFERENCES roles(id) ON DELETE CASCADE,
    FOREIGN KEY (permission_id) REFERENCES permissions(id) ON DELETE CASCADE
) ENGINE=InnoDB;

-- 4. categories
CREATE TABLE IF NOT EXISTS categories (
    id INT AUTO_INCREMENT PRIMARY KEY,
    name VARCHAR(100) NOT NULL,
    description VARCHAR(255),
    is_active BOOLEAN DEFAULT TRUE
) ENGINE=InnoDB;

-- 5. products
CREATE TABLE IF NOT EXISTS products (
    id INT AUTO_INCREMENT PRIMARY KEY,
    code VARCHAR(50) NOT NULL UNIQUE,
    barcode VARCHAR(50),
    name VARCHAR(255) NOT NULL,
    short_name VARCHAR(100),
    category_id INT NOT NULL,
    unit VARCHAR(20) NOT NULL, -- CAI, HOP, THUNG, KG
    import_price DECIMAL(18,2) NOT NULL DEFAULT 0,
    retail_price DECIMAL(18,2) NOT NULL DEFAULT 0,
    wholesale_price DECIMAL(18,2) DEFAULT 0,
    stock_quantity DECIMAL(18,2) NOT NULL DEFAULT 0,
    min_stock DECIMAL(18,2) NOT NULL DEFAULT 0,
    expiry_date DATE,
    location VARCHAR(100),
    status VARCHAR(20) DEFAULT 'ACTIVE', -- ACTIVE, INACTIVE
    image_path VARCHAR(255),
    notes TEXT,
    created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    updated_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP,
    FOREIGN KEY (category_id) REFERENCES categories(id)
) ENGINE=InnoDB;

-- 6. product_price_history
CREATE TABLE IF NOT EXISTS product_price_history (
    id INT AUTO_INCREMENT PRIMARY KEY,
    product_id INT NOT NULL,
    old_import_price DECIMAL(18,2),
    new_import_price DECIMAL(18,2),
    old_retail_price DECIMAL(18,2),
    new_retail_price DECIMAL(18,2),
    changed_by INT,
    changed_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    FOREIGN KEY (product_id) REFERENCES products(id),
    FOREIGN KEY (changed_by) REFERENCES users(id)
) ENGINE=InnoDB;

-- 7. suppliers
CREATE TABLE IF NOT EXISTS suppliers (
    id INT AUTO_INCREMENT PRIMARY KEY,
    code VARCHAR(50) NOT NULL UNIQUE,
    name VARCHAR(255) NOT NULL,
    phone VARCHAR(20),
    address VARCHAR(255),
    contact_person VARCHAR(100),
    total_debt DECIMAL(18,2) DEFAULT 0,
    notes TEXT,
    is_active BOOLEAN DEFAULT TRUE,
    created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    updated_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP
) ENGINE=InnoDB;

-- 8. customers
CREATE TABLE IF NOT EXISTS customers (
    id INT AUTO_INCREMENT PRIMARY KEY,
    code VARCHAR(50) NOT NULL UNIQUE,
    name VARCHAR(255) NOT NULL,
    phone VARCHAR(20),
    address VARCHAR(255),
    type VARCHAR(20) DEFAULT 'RETAIL', -- RETAIL, REGULAR, WHOLESALE
    points INT DEFAULT 0,
    total_debt DECIMAL(18,2) DEFAULT 0,
    total_spent DECIMAL(18,2) DEFAULT 0,
    last_purchase_date DATETIME,
    notes TEXT,
    is_active BOOLEAN DEFAULT TRUE,
    created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    updated_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP
) ENGINE=InnoDB;

-- 9. purchase_orders
CREATE TABLE IF NOT EXISTS purchase_orders (
    id INT AUTO_INCREMENT PRIMARY KEY,
    code VARCHAR(50) NOT NULL UNIQUE,
    order_date DATETIME NOT NULL,
    supplier_id INT NOT NULL,
    user_id INT NOT NULL,
    total_amount DECIMAL(18,2) NOT NULL DEFAULT 0,
    discount DECIMAL(18,2) DEFAULT 0,
    paid_amount DECIMAL(18,2) DEFAULT 0,
    debt_amount DECIMAL(18,2) DEFAULT 0,
    notes TEXT,
    status VARCHAR(20) DEFAULT 'COMPLETED', -- COMPLETED, CANCELLED
    created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    FOREIGN KEY (supplier_id) REFERENCES suppliers(id),
    FOREIGN KEY (user_id) REFERENCES users(id)
) ENGINE=InnoDB;

-- 10. purchase_order_details
CREATE TABLE IF NOT EXISTS purchase_order_details (
    id INT AUTO_INCREMENT PRIMARY KEY,
    purchase_order_id INT NOT NULL,
    product_id INT NOT NULL,
    quantity DECIMAL(18,2) NOT NULL,
    import_price DECIMAL(18,2) NOT NULL,
    total_price DECIMAL(18,2) NOT NULL,
    FOREIGN KEY (purchase_order_id) REFERENCES purchase_orders(id) ON DELETE CASCADE,
    FOREIGN KEY (product_id) REFERENCES products(id)
) ENGINE=InnoDB;

-- 11. sales_invoices
CREATE TABLE IF NOT EXISTS sales_invoices (
    id INT AUTO_INCREMENT PRIMARY KEY,
    code VARCHAR(50) NOT NULL UNIQUE,
    invoice_date DATETIME NOT NULL,
    user_id INT NOT NULL,
    customer_id INT, -- NULL for walk-in retail
    total_amount DECIMAL(18,2) NOT NULL DEFAULT 0,
    discount DECIMAL(18,2) DEFAULT 0,
    paid_amount DECIMAL(18,2) DEFAULT 0,
    debt_amount DECIMAL(18,2) DEFAULT 0,
    payment_method VARCHAR(20) DEFAULT 'CASH', -- CASH, TRANSFER, DEBT, MIXED
    status VARCHAR(20) DEFAULT 'COMPLETED', -- COMPLETED, CANCELLED
    notes TEXT,
    created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    FOREIGN KEY (user_id) REFERENCES users(id),
    FOREIGN KEY (customer_id) REFERENCES customers(id)
) ENGINE=InnoDB;

-- 12. sales_invoice_details
CREATE TABLE IF NOT EXISTS sales_invoice_details (
    id INT AUTO_INCREMENT PRIMARY KEY,
    invoice_id INT NOT NULL,
    product_id INT NOT NULL,
    quantity DECIMAL(18,2) NOT NULL,
    unit_price DECIMAL(18,2) NOT NULL,
    discount DECIMAL(18,2) DEFAULT 0,
    total_price DECIMAL(18,2) NOT NULL,
    FOREIGN KEY (invoice_id) REFERENCES sales_invoices(id) ON DELETE CASCADE,
    FOREIGN KEY (product_id) REFERENCES products(id)
) ENGINE=InnoDB;

-- 13. inventory_transactions
CREATE TABLE IF NOT EXISTS inventory_transactions (
    id INT AUTO_INCREMENT PRIMARY KEY,
    product_id INT NOT NULL,
    transaction_type VARCHAR(20) NOT NULL, -- IMPORT, SALE, ADJUST_UP, ADJUST_DOWN, RETURN
    reference_id INT, -- ID of the related order/invoice
    quantity_changed DECIMAL(18,2) NOT NULL,
    remaining_quantity DECIMAL(18,2) NOT NULL,
    created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    created_by INT,
    FOREIGN KEY (product_id) REFERENCES products(id),
    FOREIGN KEY (created_by) REFERENCES users(id)
) ENGINE=InnoDB;

-- 14. stock_adjustments
CREATE TABLE IF NOT EXISTS stock_adjustments (
    id INT AUTO_INCREMENT PRIMARY KEY,
    code VARCHAR(50) NOT NULL UNIQUE,
    adjustment_date DATETIME NOT NULL,
    user_id INT NOT NULL,
    reason TEXT,
    total_difference_value DECIMAL(18,2) DEFAULT 0,
    status VARCHAR(20) DEFAULT 'PENDING', -- PENDING, COMPLETED, CANCELLED
    created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    FOREIGN KEY (user_id) REFERENCES users(id)
) ENGINE=InnoDB;

-- 15. stock_adjustment_details
CREATE TABLE IF NOT EXISTS stock_adjustment_details (
    id INT AUTO_INCREMENT PRIMARY KEY,
    adjustment_id INT NOT NULL,
    product_id INT NOT NULL,
    system_quantity DECIMAL(18,2) NOT NULL,
    actual_quantity DECIMAL(18,2) NOT NULL,
    difference_quantity DECIMAL(18,2) NOT NULL,
    difference_value DECIMAL(18,2) NOT NULL,
    FOREIGN KEY (adjustment_id) REFERENCES stock_adjustments(id) ON DELETE CASCADE,
    FOREIGN KEY (product_id) REFERENCES products(id)
) ENGINE=InnoDB;

-- 16. stock_checks
CREATE TABLE IF NOT EXISTS stock_checks (
    id INT AUTO_INCREMENT PRIMARY KEY,
    code VARCHAR(50) NOT NULL UNIQUE,
    check_date DATETIME NOT NULL,
    user_id INT NOT NULL,
    notes TEXT,
    status VARCHAR(20) DEFAULT 'COMPLETED',
    created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    FOREIGN KEY (user_id) REFERENCES users(id)
) ENGINE=InnoDB;

-- 17. stock_check_details
CREATE TABLE IF NOT EXISTS stock_check_details (
    id INT AUTO_INCREMENT PRIMARY KEY,
    check_id INT NOT NULL,
    product_id INT NOT NULL,
    system_quantity DECIMAL(18,2) NOT NULL,
    actual_quantity DECIMAL(18,2) NOT NULL,
    difference DECIMAL(18,2) NOT NULL,
    notes TEXT,
    FOREIGN KEY (check_id) REFERENCES stock_checks(id) ON DELETE CASCADE,
    FOREIGN KEY (product_id) REFERENCES products(id)
) ENGINE=InnoDB;

-- 18. customer_debts
CREATE TABLE IF NOT EXISTS customer_debts (
    id INT AUTO_INCREMENT PRIMARY KEY,
    customer_id INT NOT NULL,
    reference_type VARCHAR(20) NOT NULL, -- SALE, PAYMENT
    reference_id INT NOT NULL,
    date DATETIME NOT NULL,
    amount_changed DECIMAL(18,2) NOT NULL, -- Positive for debt increase, Negative for payment
    remaining_debt DECIMAL(18,2) NOT NULL,
    notes TEXT,
    FOREIGN KEY (customer_id) REFERENCES customers(id)
) ENGINE=InnoDB;

-- 19. customer_debt_payments
CREATE TABLE IF NOT EXISTS customer_debt_payments (
    id INT AUTO_INCREMENT PRIMARY KEY,
    receipt_code VARCHAR(50) NOT NULL UNIQUE,
    customer_id INT NOT NULL,
    date DATETIME NOT NULL,
    amount DECIMAL(18,2) NOT NULL,
    user_id INT NOT NULL,
    notes TEXT,
    created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    FOREIGN KEY (customer_id) REFERENCES customers(id),
    FOREIGN KEY (user_id) REFERENCES users(id)
) ENGINE=InnoDB;

-- 20. supplier_debts
CREATE TABLE IF NOT EXISTS supplier_debts (
    id INT AUTO_INCREMENT PRIMARY KEY,
    supplier_id INT NOT NULL,
    reference_type VARCHAR(20) NOT NULL, -- PURCHASE, PAYMENT
    reference_id INT NOT NULL,
    date DATETIME NOT NULL,
    amount_changed DECIMAL(18,2) NOT NULL,
    remaining_debt DECIMAL(18,2) NOT NULL,
    notes TEXT,
    FOREIGN KEY (supplier_id) REFERENCES suppliers(id)
) ENGINE=InnoDB;

-- 21. supplier_debt_payments
CREATE TABLE IF NOT EXISTS supplier_debt_payments (
    id INT AUTO_INCREMENT PRIMARY KEY,
    payment_code VARCHAR(50) NOT NULL UNIQUE,
    supplier_id INT NOT NULL,
    date DATETIME NOT NULL,
    amount DECIMAL(18,2) NOT NULL,
    user_id INT NOT NULL,
    notes TEXT,
    created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    FOREIGN KEY (supplier_id) REFERENCES suppliers(id),
    FOREIGN KEY (user_id) REFERENCES users(id)
) ENGINE=InnoDB;

-- 22. expense_categories
CREATE TABLE IF NOT EXISTS expense_categories (
    id INT AUTO_INCREMENT PRIMARY KEY,
    name VARCHAR(100) NOT NULL,
    description VARCHAR(255),
    is_active BOOLEAN DEFAULT TRUE
) ENGINE=InnoDB;

-- 23. receipts (Phiếu thu khác)
CREATE TABLE IF NOT EXISTS receipts (
    id INT AUTO_INCREMENT PRIMARY KEY,
    code VARCHAR(50) NOT NULL UNIQUE,
    date DATETIME NOT NULL,
    receipt_type VARCHAR(50) NOT NULL, -- KHAC, v.v.
    amount DECIMAL(18,2) NOT NULL,
    content TEXT,
    user_id INT NOT NULL,
    notes TEXT,
    created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    FOREIGN KEY (user_id) REFERENCES users(id)
) ENGINE=InnoDB;

-- 24. payments (Phiếu chi)
CREATE TABLE IF NOT EXISTS payments (
    id INT AUTO_INCREMENT PRIMARY KEY,
    code VARCHAR(50) NOT NULL UNIQUE,
    date DATETIME NOT NULL,
    expense_category_id INT,
    amount DECIMAL(18,2) NOT NULL,
    content TEXT,
    user_id INT NOT NULL,
    notes TEXT,
    created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    FOREIGN KEY (user_id) REFERENCES users(id),
    FOREIGN KEY (expense_category_id) REFERENCES expense_categories(id)
) ENGINE=InnoDB;

-- 25. audit_logs
CREATE TABLE IF NOT EXISTS audit_logs (
    id INT AUTO_INCREMENT PRIMARY KEY,
    user_id INT NOT NULL,
    action VARCHAR(50) NOT NULL, -- CREATE, UPDATE, DELETE, LOGIN...
    entity_type VARCHAR(50), -- TABLE NAME
    entity_id INT,
    details TEXT,
    created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    FOREIGN KEY (user_id) REFERENCES users(id)
) ENGINE=InnoDB;

-- 26. app_settings
CREATE TABLE IF NOT EXISTS app_settings (
    id INT AUTO_INCREMENT PRIMARY KEY,
    setting_key VARCHAR(100) NOT NULL UNIQUE,
    setting_value TEXT,
    description VARCHAR(255),
    updated_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP
) ENGINE=InnoDB;

-- ==========================================
-- SEED DATA
-- ==========================================

-- Seed Roles
INSERT INTO roles (id, role_name, description) VALUES
(1, 'Admin', 'Chủ cửa hàng - Toàn quyền'),
(2, 'Manager', 'Quản lý cửa hàng'),
(3, 'Cashier', 'Nhân viên bán hàng (POS)'),
(4, 'InventoryStaff', 'Nhân viên kho');

-- Seed Users (Password is '123456' hashed if using simple hash, here assuming we handle login via plain or MD5 demo for simplicity. Will use plain or simple hash in C#. Let's use a dummy hash or plain '123456' handled by the app later). For now, save plain '123456' and we will hash it in C# if needed, or assume MD5('123456') = 'e10adc3949ba59abbe56e057f20f883e'
INSERT INTO users (username, password_hash, full_name, role_id) VALUES
('admin', 'e10adc3949ba59abbe56e057f20f883e', 'Nguyễn Chủ Shop', 1),
('quanly', 'e10adc3949ba59abbe56e057f20f883e', 'Trần Quản Lý', 2),
('nhanvien1', 'e10adc3949ba59abbe56e057f20f883e', 'Lê Bán Hàng 1', 3),
('thukho', 'e10adc3949ba59abbe56e057f20f883e', 'Phạm Thủ Kho', 4);

-- Seed Categories
INSERT INTO categories (id, name, description) VALUES
(1, 'Đồ uống', 'Nước ngọt, bia, sữa, nước suối'),
(2, 'Bánh kẹo', 'Bình bịch, kẹo dẻo, bánh quy'),
(3, 'Gia vị', 'Mắm, muối, mì chính, dầu ăn'),
(4, 'Mì gói', 'Mì tôm, miến, phở ăn liền'),
(5, 'Hóa mỹ phẩm', 'Dầu gội, sữa tắm, bột giặt'),
(6, 'Đông lạnh', 'Xúc xích, cá viên, kem'),
(7, 'Đồ gia dụng', 'Chổi, túi bóng, khăn giấy');

-- Seed Suppliers
INSERT INTO suppliers (code, name, phone, address, contact_person) VALUES
('NCC001', 'Đại lý Bia Nước Ngọt Hà Nội', '0912345678', 'Số 1, Phố Huế, HN', 'Anh Tùng'),
('NCC002', 'Nhà phân phối Unilever', '0987654321', 'KCN Từ Liêm, HN', 'Chị Mai'),
('NCC003', 'Đại lý Vinamilk', '0909090909', 'Cầu Giấy, HN', 'Anh Tuấn');

-- Seed Customers
INSERT INTO customers (code, name, phone, address, type, points) VALUES
('KH001', 'Chị Hoa Hàng Xóm', '0988776655', 'Số nhà 12 ngõ cạnh bên', 'REGULAR', 120),
('KH002', 'Bác Tiến Hưu Trí', '0977889900', 'Tổ dân phố 3', 'REGULAR', 50),
('KH003', 'Khách Lẻ Mặc Định', '', '', 'RETAIL', 0);

-- Seed Expense Categories
INSERT INTO expense_categories (name, description) VALUES
('Tiền điện', 'Tiền điện hàng tháng'),
('Tiền nước', 'Tiền nước hàng tháng'),
('Tiền rác', 'Phí vệ sinh môi trường'),
('Nhập bao bì', 'Mua túi nilon, túi giấy'),
('Chi phí khác', 'Chi phí lặt vặt');

-- Seed App Settings
INSERT INTO app_settings (setting_key, setting_value, description) VALUES
('store_name', 'Cửa Hàng Quang Thủy', 'Tên cửa hàng hiển thị trên hóa đơn'),
('store_address', 'Số 123, Đường Làng, Xưa, HN', 'Địa chỉ cửa hàng'),
('store_phone', '0988.123.456', 'SĐT cửa hàng'),
('allow_negative_stock', 'false', 'Cho phép bán hàng khi tồn kho âm'),
('default_min_stock', '5', 'Số lượng tồn kho tối thiểu mặc định để cảnh báo');

-- Seed Products (A few sample products)
INSERT INTO products (code, barcode, name, short_name, category_id, unit, import_price, retail_price, stock_quantity, min_stock) VALUES
('SP001', '8934567890123', 'Bia Tiger Thùng 24 lon', 'Tiger Thùng', 1, 'THUNG', 340000, 360000, 50, 10),
('SP002', '8934567890124', 'Bia Tiger Lon 330ml', 'Tiger Lon', 1, 'CÁI', 14500, 16000, 120, 24),
('SP003', '8935049500605', 'Sữa tươi Vinamilk có đường 180ml', 'Sữa VNM 180ml', 1, 'HỘP', 6500, 8000, 200, 48),
('SP004', '8934561230001', 'Nước mắm Nam Ngư 500ml', 'Mắm Nam Ngư', 3, 'CHAI', 25000, 30000, 30, 5),
('SP005', '8934661230002', 'Dầu ăn Simply 1L', 'Dầu Simply 1L', 3, 'CHAI', 55000, 65000, 20, 5),
('SP006', '8934761230003', 'Bột giặt OMO 3kg', 'OMO 3kg', 5, 'TÚI', 120000, 135000, 15, 3),
('SP007', '8934861230004', 'Mì Hảo Hảo Tôm Chua Cay', 'Mì Hảo Hảo', 4, 'GÓI', 3500, 4500, 500, 50);

