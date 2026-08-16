-- ============================
-- Database: inventory_db
-- ============================
CREATE DATABASE inventory_db;
\c inventory_db;

-- ============================
-- Table: inventory_items
-- ============================
CREATE TABLE inventory_items (
    item_id UUID PRIMARY KEY DEFAULT gen_random_uuid(),
    item_name VARCHAR(150) NOT NULL,
    category VARCHAR(100),
    quantity INT NOT NULL CHECK (quantity >= 0),
    is_active BOOLEAN NOT NULL DEFAULT TRUE,
    created_at TIMESTAMP NOT NULL DEFAULT CURRENT_TIMESTAMP,
    updated_at TIMESTAMP
);

-- ============================
-- Indexes
-- ============================
CREATE INDEX idx_inventory_item_name ON inventory_items(item_name);
CREATE INDEX idx_inventory_is_active ON inventory_items(is_active);

-- gen_random_uuid() requires the pgcrypto extension on PostgreSQL < 13.
-- Uncomment if your server version needs it:
-- CREATE EXTENSION IF NOT EXISTS pgcrypto;
