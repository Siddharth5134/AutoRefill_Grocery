-- MASTER SCRIPT TO CREATE ALL STORED PROCEDURES
-- RUN THIS IN SSMS (BasicTraining DATABASE)

PRINT '--------------------------------------------------';
PRINT 'STARTING STORED PROCEDURE MIGRATION';
PRINT '--------------------------------------------------';

:r ".\SP_Admin.sql"
PRINT 'Admin SPs created.';

:r ".\SP_Shop.sql"
PRINT 'Shop SPs created.';

:r ".\SP_Product.sql"
PRINT 'Product/Category SPs created.';

:r ".\SP_ShopProduct.sql"
PRINT 'ShopProduct SPs created.';

:r ".\SP_StockIn.sql"
PRINT 'StockIn SPs created.';

:r ".\SP_SaleTransaction.sql"
PRINT 'SaleTransaction SPs created.';

:r ".\SP_Consumer.sql"
PRINT 'Consumer SPs created.';

:r ".\SP_ProductMetrics.sql"
PRINT 'ProductMetrics SPs created.';

:r ".\SP_PurchaseOrder.sql"
PRINT 'PurchaseOrder SPs created.';

:r ".\SP_Analytics.sql"
PRINT 'Analytics/Intelligence SPs created.';

PRINT '--------------------------------------------------';
PRINT 'MIGRATION COMPLETE';
PRINT '--------------------------------------------------';
GO
