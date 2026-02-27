USE BasicTraining;
GO

IF OBJECT_ID('ars.SP_SaleTransaction_Create') IS NOT NULL DROP PROCEDURE ars.SP_SaleTransaction_Create;
GO
CREATE PROCEDURE ars.SP_SaleTransaction_Create
    @IShopProductID INT,
    @IShopID INT,
    @IConsumerID INT,
    @DQuantitySold DECIMAL(10,2),
    @DSaleDate DATE,
    @DTEntryDateTime DATETIME,
    @IDayOfWeek TINYINT,
    @IWeekNumber TINYINT,
    @DUnitPrice DECIMAL(10,2),
    @DStockAfterSale DECIMAL(10,2),
    @VNotes NVARCHAR(200),
    @DTCreatedDate DATETIME
AS
BEGIN
    SET NOCOUNT ON;
    BEGIN TRY
        INSERT INTO ars.SaleTransaction (IShopProductID, IShopID, IConsumerID, DQuantitySold, DSaleDate, DTEntryDateTime, IDayOfWeek, IWeekNumber, DUnitPrice, DStockAfterSale, VNotes, DTCreatedDate)
        VALUES (@IShopProductID, @IShopID, @IConsumerID, @DQuantitySold, @DSaleDate, @DTEntryDateTime, @IDayOfWeek, @IWeekNumber, @DUnitPrice, @DStockAfterSale, @VNotes, @DTCreatedDate);
        
        -- Automatically deduct stock from ShopProduct
        UPDATE ars.ShopProduct 
        SET DCurrentStock = DCurrentStock - @DQuantitySold,
            DTUpdatedDate = GETDATE()
        WHERE IShopProductID = @IShopProductID;

        SELECT SCOPE_IDENTITY();
    END TRY
    BEGIN CATCH
        THROW;
    END CATCH
END
GO

IF OBJECT_ID('ars.SP_SaleTransaction_GetByID') IS NOT NULL DROP PROCEDURE ars.SP_SaleTransaction_GetByID;
GO
CREATE PROCEDURE ars.SP_SaleTransaction_GetByID
    @ISaleID BIGINT
AS
BEGIN
    SET NOCOUNT ON;
    SELECT * FROM ars.SaleTransaction WHERE ISaleID = @ISaleID;
END
GO

IF OBJECT_ID('ars.SP_SaleTransaction_GetByShopProduct') IS NOT NULL DROP PROCEDURE ars.SP_SaleTransaction_GetByShopProduct;
GO
CREATE PROCEDURE ars.SP_SaleTransaction_GetByShopProduct
    @IShopProductID INT,
    @Days INT
AS
BEGIN
    SET NOCOUNT ON;
    SELECT TOP (@Days) * FROM ars.SaleTransaction 
    WHERE IShopProductID = @IShopProductID 
    ORDER BY DSaleDate DESC;
END
GO

IF OBJECT_ID('ars.SP_SaleTransaction_GetByShop') IS NOT NULL DROP PROCEDURE ars.SP_SaleTransaction_GetByShop;
GO
CREATE PROCEDURE ars.SP_SaleTransaction_GetByShop
    @IShopID INT,
    @Limit INT
AS
BEGIN
    SET NOCOUNT ON;
    SELECT TOP (@Limit) * FROM ars.SaleTransaction 
    WHERE IShopID = @IShopID 
    ORDER BY DSaleDate DESC, DTEntryDateTime DESC;
END
GO

IF OBJECT_ID('ars.SP_SaleTransaction_GetByDateRange') IS NOT NULL DROP PROCEDURE ars.SP_SaleTransaction_GetByDateRange;
GO
CREATE PROCEDURE ars.SP_SaleTransaction_GetByDateRange
    @IShopID INT,
    @FromDate DATE,
    @ToDate DATE
AS
BEGIN
    SET NOCOUNT ON;
    SELECT * FROM ars.SaleTransaction 
    WHERE IShopID = @IShopID 
    AND DSaleDate >= @FromDate AND DSaleDate <= @ToDate 
    ORDER BY DSaleDate DESC;
END
GO

IF OBJECT_ID('ars.SP_SaleTransaction_GetTodayCount') IS NOT NULL DROP PROCEDURE ars.SP_SaleTransaction_GetTodayCount;
GO
CREATE PROCEDURE ars.SP_SaleTransaction_GetTodayCount
    @IShopID INT
AS
BEGIN
    SET NOCOUNT ON;
    SELECT COUNT(*) FROM ars.SaleTransaction 
    WHERE IShopID = @IShopID AND DSaleDate = CAST(GETDATE() AS DATE);
END
GO

IF OBJECT_ID('ars.SP_SaleTransaction_Delete') IS NOT NULL DROP PROCEDURE ars.SP_SaleTransaction_Delete;
GO
CREATE PROCEDURE ars.SP_SaleTransaction_Delete
    @ISaleID BIGINT
AS
BEGIN
    SET NOCOUNT ON;
    BEGIN TRY
        DELETE FROM ars.SaleTransaction WHERE ISaleID = @ISaleID;
    END TRY
    BEGIN CATCH
        THROW;
    END CATCH
END
GO
