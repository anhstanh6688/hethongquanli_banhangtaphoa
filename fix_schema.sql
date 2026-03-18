USE grocery_store;

CREATE TABLE IF NOT EXISTS expense_transactions (
    id INT AUTO_INCREMENT PRIMARY KEY,
    transaction_date DATETIME NOT NULL,
    user_id INT NOT NULL,
    `type` VARCHAR(20) NOT NULL,
    amount DECIMAL(18,2) NOT NULL,
    description TEXT,
    FOREIGN KEY (user_id) REFERENCES users(id)
) ENGINE=InnoDB;

CREATE TABLE IF NOT EXISTS settings (
    key_name VARCHAR(100) NOT NULL PRIMARY KEY,
    setting_value TEXT,
    description VARCHAR(255)
) ENGINE=InnoDB;

INSERT IGNORE INTO settings (key_name, setting_value, description) VALUES
('store_name', 'Tạp Hóa Phúc Lan', 'Tên cửa hàng'),
('store_address', 'Số 12, Phố Vọng, Hà Nội', 'Địa chỉ'),
('store_phone', '0988.123.456', 'SĐT');

-- Drop if exist app_settings
DROP TABLE IF EXISTS app_settings;

-- Alter audit_logs
ALTER TABLE audit_logs 
  CHANGE COLUMN entity_type entity VARCHAR(50);

ALTER TABLE audit_logs 
  CHANGE COLUMN details description TEXT;
