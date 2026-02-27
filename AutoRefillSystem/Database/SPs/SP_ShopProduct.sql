USE BasicTraining;
GO

IF OBJECT_ID('ars.SP_ShopProduct_Create') IS NOT NULL DROP PROCEDURE ars.SP_ShopProduct_Create;
GO
CREATE PROCEDURE ars.SP_ShopProduct_Create
    @IShopID INT,
    @IProductID INT,
    @ICurrentStock DECIMAL(10,2),
    @IReorderPoint DECIMAL(10,2),
    @IMinimumStock INT,
    @IMaximumStock INT
AS
BEGIN
    SET NOCOUNT ON;
    BEGIN TRY
        INSERT INTO ars.ShopProduct (IShopID, IProductID, DCurrentStock, DReorderPoint, IMinimumStock, IMaximumStock, BIsActive, DTCreatedDate)
        VALUES (@IShopID, @IProductID, @ICurrentStock, @IReorderPoint, @IMinimumStock, @IMaximumStock, 1, GETDATE());
        
        SELECT SCOPE_IDENTITY();
    END TRY
    BEGIN CATCH
        THROW;
    END CATCH
END
GO

IF OBJECT_ID('ars.SP_ShopProduct_GetByID') IS NOT NULL DROP PROCEDURE ars.SP_ShopProduct_GetByID;
GO
CREATE PROCEDURE ars.SP_ShopProduct_GetByID
    @IShopProductID INT
AS
BEGIN
    SET NOCOUNT ON;
    SELECT sp.IShopProductID, sp.IShopID, sp.IProductID, sp.DCurrentStock AS ICurrentStock, 
           sp.DReorderPoint AS IReorderPoint, sp.IMinimumStock, sp.IMaximumStock, 
           p.VProductName, c.VCategoryName AS VCategory, p.DVDefaultUnitPrice 
    FROM ars.ShopProduct sp 
    INNER JOIN ars.Product p ON p.IProductID = sp.IProductID 
    LEFT JOIN ars.Category c ON c.ICategoryID = p.ICategoryID 
    WHERE sp.IShopProductID = @IShopProductID;
END
GO

IF OBJECT_ID('ars.SP_ShopProduct_GetByShop') IS NOT NULL DROP PROCEDURE ars.SP_ShopProduct_GetByShop;
GO
CREATE PROCEDURE ars.SP_ShopProduct_GetByShop
    @IShopID INT
AS
BEGIN
    SET NOCOUNT ON;
    SELECT sp.IShopProductID, sp.IShopID, sp.IProductID, sp.DCurrentStock AS ICurrentStock, 
           sp.DReorderPoint AS IReorderPoint, sp.IMinimumStock, sp.IMaximumStock, 
           p.VProductName, c.VCategoryName AS VCategory, p.DVDefaultUnitPrice 
    FROM ars.ShopProduct sp 
    INNER JOIN ars.Product p ON p.IProductID = sp.IProductID 
    LEFT JOIN ars.Category c ON c.ICategoryID = p.ICategoryID 
    WHERE sp.IShopID = @IShopID AND sp.BIsActive = 1
    ORDER BY c.VCategoryName, p.VProductName;
END
GO

IF OBJECT_ID('ars.SP_ShopProduct_GetByShopAndProduct') IS NOT NULL DROP PROCEDURE ars.SP_ShopProduct_GetByShopAndProduct;
GO
CREATE PROCEDURE ars.SP_ShopProduct_GetByShopAndProduct
    @IShopID INT,
    @IProductID INT
AS
BEGIN
    SET NOCOUNT ON;
    SELECT sp.IShopProductID, sp.IShopID, sp.IProductID, sp.DCurrentStock AS ICurrentStock, 
           sp.DReorderPoint AS IReorderPoint, sp.IMinimumStock, sp.IMaximumStock, 
           p.VProductName, c.VCategoryName AS VCategory, p.DVDefaultUnitPrice 
    FROM ars.ShopProduct sp 
    INNER JOIN ars.Product p ON p.IProductID = sp.IProductID 
    LEFT JOIN ars.Category c ON c.ICategoryID = p.ICategoryID 
    WHERE sp.IShopID = @IShopID AND sp.IProductID = @IProductID;
END
GO

IF OBJECT_ID('ars.SP_ShopProduct_UpdateCurrentStock') IS NOT NULL DROP PROCEDURE ars.SP_ShopProduct_UpdateCurrentStock;
GO
CREATE PROCEDURE ars.SP_ShopProduct_UpdateCurrentStock
    @IShopProductID INT,
    @ICurrentStock DECIMAL(10,2)
AS
BEGIN
    SET NOCOUNT ON;
    BEGIN TRY
        UPDATE ars.ShopProduct SET DCurrentStock = @ICurrentStock, DTUpdatedDate = GETDATE()
        WHERE IShopProductID = @IShopProductID;
    END TRY
    BEGIN CATCH
        THROW;
    END CATCH
END
GO

IF OBJECT_ID('ars.SP_ShopProduct_Update') IS NOT NULL DROP PROCEDURE ars.SP_ShopProduct_Update;
GO
CREATE PROCEDURE ars.SP_ShopProduct_Update
    @IShopProductID INT,
    @ICurrentStock DECIMAL(10,2),
    @IReorderPoint DECIMAL(10,2),
    @IMinimumStock INT,
    @IMaximumStock INT
AS
BEGIN
    SET NOCOUNT ON;
    BEGIN TRY
        UPDATE ars.ShopProduct SET 
            DCurrentStock = @ICurrentStock, 
            DReorderPoint = @IReorderPoint, 
            IMinimumStock = @IMinimumStock, 
            IMaximumStock = @IMaximumStock,
            DTUpdatedDate = GETDATE()
        WHERE IShopProductID = @IShopProductID;
    END TRY
    BEGIN CATCH
        THROW;
    END CATCH
END
GO

IF OBJECT_ID('ars.SP_ShopProduct_Delete') IS NOT NULL DROP PROCEDURE ars.SP_ShopProduct_Delete;
GO
CREATE PROCEDURE ars.SP_ShopProduct_Delete
    @IShopProductID INT
AS
BEGIN
    SET NOCOUNT ON;
    BEGIN TRY
        DELETE FROM ars.ShopProduct WHERE IShopProductID = @IShopProductID;
    END TRY
    BEGIN CATCH
        THROW;
    END CATCH
END
GO

IF OBJECT_ID('ars.SP_ShopProduct_GetTotalCount') IS NOT NULL DROP PROCEDURE ars.SP_ShopProduct_GetTotalCount;
GO
CREATE PROCEDURE ars.SP_ShopProduct_GetTotalCount
    @IShopID INT
AS
BEGIN
    SET NOCOUNT ON;
    SELECT COUNT(*) FROM ars.ShopProduct WHERE IShopID = @IShopID AND BIsActive = 1;
END
GO

IF OBJECT_ID('ars.SP_ShopProduct_GetLowStockCount') IS NOT NULL DROP PROCEDURE ars.SP_ShopProduct_GetLowStockCount;
GO
CREATE PROCEDURE ars.SP_ShopProduct_GetLowStockCount
    @IShopID INT
AS
BEGIN
    SET NOCOUNT ON;
    SELECT COUNT(*) FROM ars.ShopProduct 
    WHERE IShopID = @IShopID AND BIsActive = 1 AND DCurrentStock <= DReorderPoint;
END
GO
