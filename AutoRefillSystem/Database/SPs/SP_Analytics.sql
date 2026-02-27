USE BasicTraining;
GO

-- 1. SP_Metrics_CalculateDAS: Calculates Daily Average Sales (Weighted: 70% 7-day, 30% 30-day)
IF OBJECT_ID('ars.SP_Metrics_CalculateDAS') IS NOT NULL DROP PROCEDURE ars.SP_Metrics_CalculateDAS;
GO
CREATE PROCEDURE ars.SP_Metrics_CalculateDAS
    @IShopProductID INT,
    @DDAS DECIMAL(10,4) OUTPUT
AS
BEGIN
    SET NOCOUNT ON;
    DECLARE @Total7Day DECIMAL(10,2) = 0;
    DECLARE @Total30Day DECIMAL(10,2) = 0;

    SELECT @Total7Day = ISNULL(SUM(DQuantitySold), 0) FROM ars.SaleTransaction WHERE IShopProductID = @IShopProductID AND DSaleDate >= DATEADD(DAY, -7, GETDATE());
    SELECT @Total30Day = ISNULL(SUM(DQuantitySold), 0) FROM ars.SaleTransaction WHERE IShopProductID = @IShopProductID AND DSaleDate >= DATEADD(DAY, -30, GETDATE());

    DECLARE @DAS7 DECIMAL(10,4) = @Total7Day / 7.0;
    DECLARE @DAS30 DECIMAL(10,4) = @Total30Day / 30.0;

    SET @DDAS = (@DAS7 * 0.7) + (@DAS30 * 0.3);
END
GO

-- 2. SP_Metrics_CalculateStdDev: Calculates standard deviation of daily sales over 30 days
IF OBJECT_ID('ars.SP_Metrics_CalculateStdDev') IS NOT NULL DROP PROCEDURE ars.SP_Metrics_CalculateStdDev;
GO
CREATE PROCEDURE ars.SP_Metrics_CalculateStdDev
    @IShopProductID INT,
    @DStdDev DECIMAL(10,4) OUTPUT
AS
BEGIN
    SET NOCOUNT ON;
    -- Aggregate by day first
    SELECT @DStdDev = ISNULL(STDEV(DailyQty), 0)
    FROM (
        SELECT SUM(DQuantitySold) as DailyQty 
        FROM ars.SaleTransaction 
        WHERE IShopProductID = @IShopProductID AND DSaleDate >= DATEADD(DAY, -30, GETDATE())
        GROUP BY DSaleDate
    ) t;
END
GO

-- 3. SP_Metrics_CalculateStockoutDays: Estimates days until stockout
IF OBJECT_ID('ars.SP_Metrics_CalculateStockoutDays') IS NOT NULL DROP PROCEDURE ars.SP_Metrics_CalculateStockoutDays;
GO
CREATE PROCEDURE ars.SP_Metrics_CalculateStockoutDays
    @IShopProductID INT,
    @DDAS DECIMAL(10,4),
    @IDaysUntilStockout INT OUTPUT
AS
BEGIN
    SET NOCOUNT ON;
    DECLARE @CurrentStock DECIMAL(10,2);
    SELECT @CurrentStock = DCurrentStock FROM ars.ShopProduct WHERE IShopProductID = @IShopProductID;

    IF @DDAS > 0
        SET @IDaysUntilStockout = CAST(@CurrentStock / @DDAS AS INT);
    ELSE
        SET @IDaysUntilStockout = 999; -- Never
END
GO

-- 4. SP_Metrics_CalculateABCVelocity: Classifies product by value (A=≥10000, B=≥5000, C=below)
IF OBJECT_ID('ars.SP_Metrics_CalculateABCVelocity') IS NOT NULL DROP PROCEDURE ars.SP_Metrics_CalculateABCVelocity;
GO
CREATE PROCEDURE ars.SP_Metrics_CalculateABCVelocity
    @IShopProductID INT,
    @VVelocityClass CHAR(1) OUTPUT
AS
BEGIN
    SET NOCOUNT ON;
    DECLARE @TotalValue DECIMAL(12,2);
    SELECT @TotalValue = SUM(DQuantitySold * ISNULL(DUnitPrice, 0)) 
    FROM ars.SaleTransaction 
    WHERE IShopProductID = @IShopProductID AND DSaleDate >= DATEADD(DAY, -30, GETDATE());

    SET @TotalValue = ISNULL(@TotalValue, 0);

    IF @TotalValue >= 10000 SET @VVelocityClass = 'A';
    ELSE IF @TotalValue >= 5000 SET @VVelocityClass = 'B';
    ELSE SET @VVelocityClass = 'C';
END
GO

-- 5. SP_Metrics_UpdateAll: Integration procedure to run all calculations for a Shop
IF OBJECT_ID('ars.SP_Metrics_UpdateAll') IS NOT NULL DROP PROCEDURE ars.SP_Metrics_UpdateAll;
GO
CREATE PROCEDURE ars.SP_Metrics_UpdateAll
    @IShopID INT
AS
BEGIN
    SET NOCOUNT ON;
    DECLARE @SPID INT;
    DECLARE ShopProductCursor CURSOR FOR 
        SELECT IShopProductID FROM ars.ShopProduct WHERE IShopID = @IShopID AND BIsActive = 1;

    OPEN ShopProductCursor;
    FETCH NEXT FROM ShopProductCursor INTO @SPID;

    WHILE @@FETCH_STATUS = 0
    BEGIN
        DECLARE @DAS DECIMAL(10,4), @SD DECIMAL(10,4), @StockoutDays INT, @ABC CHAR(1);
        DECLARE @Total7 DECIMAL(10,2), @Total30 DECIMAL(10,2);

        EXEC ars.SP_Metrics_CalculateDAS @SPID, @DAS OUTPUT;
        EXEC ars.SP_Metrics_CalculateStdDev @SPID, @SD OUTPUT;
        EXEC ars.SP_Metrics_CalculateStockoutDays @SPID, @DAS, @StockoutDays OUTPUT;
        EXEC ars.SP_Metrics_CalculateABCVelocity @SPID, @ABC OUTPUT;

        SELECT @Total7 = ISNULL(SUM(DQuantitySold), 0) FROM ars.SaleTransaction WHERE IShopProductID = @SPID AND DSaleDate >= DATEADD(DAY, -7, GETDATE());
        SELECT @Total30 = ISNULL(SUM(DQuantitySold), 0) FROM ars.SaleTransaction WHERE IShopProductID = @SPID AND DSaleDate >= DATEADD(DAY, -30, GETDATE());

        -- Upsert into Metrics
        EXEC ars.SP_ProductMetrics_Save 
            @IShopProductID = @SPID, 
            @IShopID = @IShopID, 
            @DDAS_30 = @DAS, -- Using weighted as 30-day representation
            @DDAS_7 = 0, -- Placeholder or actual if needed
            @DStdDev_30 = @SD,
            @DTotalSold_30 = @Total30,
            @DTotalSold_7 = @Total7,
            @IStockoutDays_30 = @StockoutDays,
            @VVelocityClass = @ABC,
            @DForecastedDAS = @DAS,
            @IDataDaysAvailable = 30,
            @DTLastCalculated = GETDATE();

        FETCH NEXT FROM ShopProductCursor INTO @SPID;
    END

    CLOSE ShopProductCursor;
    DEALLOCATE ShopProductCursor;
END
GO

-- 6. SP_PurchaseOrder_Generate: Generates draft PO for products below threshold
IF OBJECT_ID('ars.SP_PurchaseOrder_Generate') IS NOT NULL DROP PROCEDURE ars.SP_PurchaseOrder_Generate;
GO
CREATE PROCEDURE ars.SP_PurchaseOrder_Generate
    @IShopID INT,
    @VCreatedBy NVARCHAR(100) = 'System'
AS
BEGIN
    SET NOCOUNT ON;
    BEGIN TRY
        BEGIN TRANSACTION;

        -- Create PO Header
        DECLARE @POID INT;
        INSERT INTO ars.PurchaseOrder (IShopID, VStatus, DTGeneratedDate, VNotes, VGeneratedBy, DTCreatedDate, VCreatedBy)
        VALUES (@IShopID, 'Draft', GETDATE(), 'Automated replenishment generation', 'System', GETDATE(), @VCreatedBy);
        SET @POID = SCOPE_IDENTITY();

        -- Create PO Items for products below reorder point
        INSERT INTO ars.PurchaseOrderItem (IPOID, IProductID, IShopProductID, DCurrentStockSnapshot, DReorderPointSnapshot, DDAS_Snapshot, ISuggestedQty, IFinalQty, DEstimatedCost, VReasonTriggered, DTCreatedDate)
        SELECT 
            @POID, 
            sp.IProductID, 
            sp.IShopProductID, 
            sp.DCurrentStock, 
            sp.DReorderPoint, 
            m.DDAS_30, 
            CEILING(sp.IMaximumStock - sp.DCurrentStock), -- Suggested Qty
            CEILING(sp.IMaximumStock - sp.DCurrentStock), -- Final Qty (initially same)
            CEILING(sp.IMaximumStock - sp.DCurrentStock) * ISNULL(p.DVDefaultUnitPrice, 0),
            'Low Stock Alert',
            GETDATE()
        FROM ars.ShopProduct sp
        JOIN ars.Product p ON sp.IProductID = p.IProductID
        LEFT JOIN ars.ProductMetrics m ON sp.IShopProductID = m.IShopProductID
        WHERE sp.IShopID = @IShopID AND sp.BIsActive = 1 AND sp.DCurrentStock <= sp.DReorderPoint;

        IF @@ROWCOUNT = 0
        BEGIN
            -- Rollback if no items were added (no low stock found)
            ROLLBACK TRANSACTION;
            RETURN 0;
        END

        COMMIT TRANSACTION;
        SELECT @POID;
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0 ROLLBACK TRANSACTION;
        THROW;
    END CATCH
END
GO
