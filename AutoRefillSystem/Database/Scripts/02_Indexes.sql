USE BasicTraining;

-- MANDATORY INDEX (From SRS - Critical for performance)
-- Very important for:
-- DAS calculation
-- 30-day sales analysis
-- Nightly job
CREATE INDEX IX_SaleTransaction_Product_Date ON SaleTransaction(IShopProductID, DTSaleDate DESC)
WITH (FILLFACTOR = 90);

-- FOREIGN KEY INDEXES
-- Very important for:
-- StockIn queries
-- SaleTransaction queries
CREATE INDEX IX_ShopProduct_ShopID ON ShopProduct(IShopID);
CREATE INDEX IX_StockIn_ShopProductID ON StockIn(IShopProductID);
CREATE INDEX IX_SaleTransaction_ShopProductID ON SaleTransaction(IShopProductID);
CREATE INDEX IX_ProductMetrics_ShopProductID ON ProductMetrics(IShopProductID);


-- LOGIN PERFORMANCE
-- Very important for:
-- Login process
CREATE UNIQUE INDEX UX_Admin_Email ON Admin(VEmail);

-- FOREIGN KEY LOOKUP
-- Very important for:
-- Consumer queries
-- Shop queries
-- PurchaseOrder queries
-- PurchaseOrderItem queries
CREATE INDEX IX_Consumer_ShopID ON Consumer(IShopID);
CREATE INDEX IX_Shop_AdminID ON Shop(IAdminID);
CREATE INDEX IX_PurchaseOrder_ShopID ON PurchaseOrder(IShopID);
CREATE INDEX IX_PurchaseOrderItem_POID ON PurchaseOrderItem(IPOID);

-- DATE-BASED SEARCHES
-- Very important for:
-- StockIn queries
-- SaleTransaction queries
CREATE INDEX IX_StockIn_StockInDate ON StockIn(DTStockInDate DESC);
CREATE INDEX IX_SaleTransaction_SaleDate ON SaleTransaction(DTSaleDate DESC);

PRINT 'All Indexes Created Successfully!'