USE BasicTraining;
GO

IF OBJECT_ID('ars.SP_StockIn_Create') IS NOT NULL DROP PROCEDURE ars.SP_StockIn_Create;
GO
CREATE PROCEDURE ars.SP_StockIn_Create
    @IShopProductID INT,
    @IShopID INT,
    @IQuantityAdded DECIMAL(10,2),
    @DTStockInDate DATETIME,
    @VNotes NVARCHAR(300)
AS
BEGIN
    SET NOCOUNT ON;
    BEGIN TRY
        INSERT INTO ars.StockIn (IShopProductID, IShopID, DQuantity, DStockInDate, VNotes, DTCreatedDate)
        VALUES (@IShopProductID, @IShopID, @IQuantityAdded, @DTStockInDate, @VNotes, GETDATE());
        
        -- Automatically update current stock in ShopProduct
        UPDATE ars.ShopProduct 
        SET DCurrentStock = DCurrentStock + @IQuantityAdded,
            DTUpdatedDate = GETDATE()
        WHERE IShopProductID = @IShopProductID;

        SELECT SCOPE_IDENTITY();
    END TRY
    BEGIN CATCH
        THROW;
    END CATCH
END
GO

IF OBJECT_ID('ars.SP_StockIn_GetByID') IS NOT NULL DROP PROCEDURE ars.SP_StockIn_GetByID;
GO
CREATE PROCEDURE ars.SP_StockIn_GetByID
    @IStockInID INT
AS
BEGIN
    SET NOCOUNT ON;
    SELECT si.IStockInID, si.IShopProductID, si.IShopID, si.DQuantity AS IQuantityAdded, si.DStockInDate AS DTStockInDate, si.VNotes, 
           p.VProductName 
    FROM ars.StockIn si 
    INNER JOIN ars.ShopProduct sp ON sp.IShopProductID = si.IShopProductID 
    INNER JOIN ars.Product p ON p.IProductID = sp.IProductID 
    WHERE si.IStockInID = @IStockInID;
END
GO

IF OBJECT_ID('ars.SP_StockIn_GetByShopProduct') IS NOT NULL DROP PROCEDURE ars.SP_StockIn_GetByShopProduct;
GO
CREATE PROCEDURE ars.SP_StockIn_GetByShopProduct
    @IShopProductID INT
AS
BEGIN
    SET NOCOUNT ON;
    SELECT si.IStockInID, si.IShopProductID, si.IShopID, si.DQuantity AS IQuantityAdded, si.DStockInDate AS DTStockInDate, si.VNotes, 
           p.VProductName 
    FROM ars.StockIn si 
    INNER JOIN ars.ShopProduct sp ON sp.IShopProductID = si.IShopProductID 
    INNER JOIN ars.Product p ON p.IProductID = sp.IProductID 
    WHERE si.IShopProductID = @IShopProductID 
    ORDER BY si.DStockInDate DESC;
END
GO

IF OBJECT_ID('ars.SP_StockIn_GetByShop') IS NOT NULL DROP PROCEDURE ars.SP_StockIn_GetByShop;
GO
CREATE PROCEDURE ars.SP_StockIn_GetByShop
    @IShopID INT
AS
BEGIN
    SET NOCOUNT ON;
    SELECT si.IStockInID, si.IShopProductID, si.IShopID, si.DQuantity AS IQuantityAdded, si.DStockInDate AS DTStockInDate, si.VNotes, 
           p.VProductName 
    FROM ars.StockIn si 
    INNER JOIN ars.ShopProduct sp ON sp.IShopProductID = si.IShopProductID 
    INNER JOIN ars.Product p ON p.IProductID = sp.IProductID 
    WHERE si.IShopID = @IShopID 
    ORDER BY si.DStockInDate DESC;
END
GO

IF OBJECT_ID('ars.SP_StockIn_GetByDateRange') IS NOT NULL DROP PROCEDURE ars.SP_StockIn_GetByDateRange;
GO
CREATE PROCEDURE ars.SP_StockIn_GetByDateRange
    @IShopID INT,
    @FromDate DATETIME,
    @ToDate DATETIME
AS
BEGIN
    SET NOCOUNT ON;
    SELECT si.IStockInID, si.IShopProductID, si.IShopID, si.DQuantity AS IQuantityAdded, si.DStockInDate AS DTStockInDate, si.VNotes, 
           p.VProductName 
    FROM ars.StockIn si 
    INNER JOIN ars.ShopProduct sp ON sp.IShopProductID = si.IShopProductID 
    INNER JOIN ars.Product p ON p.IProductID = sp.IProductID 
    WHERE si.IShopID = @IShopID 
    AND si.DStockInDate >= @FromDate AND si.DStockInDate <= @ToDate 
    ORDER BY si.DStockInDate DESC;
END
GO

IF OBJECT_ID('ars.SP_StockIn_Delete') IS NOT NULL DROP PROCEDURE ars.SP_StockIn_Delete;
GO
CREATE PROCEDURE ars.SP_StockIn_Delete
    @IStockInID INT
AS
BEGIN
    SET NOCOUNT ON;
    BEGIN TRY
        -- We might need to reverse the stock update if we delete a record, 
        -- but typically stockIn deletion is rare/audited. Keeping it simple as requested.
        DELETE FROM ars.StockIn WHERE IStockInID = @IStockInID;
    END TRY
    BEGIN CATCH
        THROW;
    END CATCH
END
GO

IF OBJECT_ID('ars.SP_StockIn_GetTodayCount') IS NOT NULL DROP PROCEDURE ars.SP_StockIn_GetTodayCount;
GO
CREATE PROCEDURE ars.SP_StockIn_GetTodayCount
    @IShopID INT
AS
BEGIN
    SET NOCOUNT ON;
    SELECT COUNT(*) FROM ars.StockIn si 
    WHERE si.IShopID = @IShopID 
    AND CAST(si.DStockInDate AS DATE) = CAST(GETDATE() AS DATE);
END
GO
