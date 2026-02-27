USE BasicTraining;
GO

IF OBJECT_ID('ars.SP_ProductMetrics_GetByShopProductID') IS NOT NULL DROP PROCEDURE ars.SP_ProductMetrics_GetByShopProductID;
GO
CREATE PROCEDURE ars.SP_ProductMetrics_GetByShopProductID
    @IShopProductID INT
AS
BEGIN
    SET NOCOUNT ON;
    SELECT * FROM ars.ProductMetrics WHERE IShopProductID = @IShopProductID;
END
GO

IF OBJECT_ID('ars.SP_ProductMetrics_GetByShop') IS NOT NULL DROP PROCEDURE ars.SP_ProductMetrics_GetByShop;
GO
CREATE PROCEDURE ars.SP_ProductMetrics_GetByShop
    @IShopID INT
AS
BEGIN
    SET NOCOUNT ON;
    SELECT * FROM ars.ProductMetrics WHERE IShopID = @IShopID;
END
GO

IF OBJECT_ID('ars.SP_ProductMetrics_Save') IS NOT NULL DROP PROCEDURE ars.SP_ProductMetrics_Save;
GO
CREATE PROCEDURE ars.SP_ProductMetrics_Save
    @IShopProductID INT,
    @IShopID INT,
    @DDAS_30 DECIMAL(10,4),
    @DDAS_7 DECIMAL(10,4),
    @DStdDev_30 DECIMAL(10,4),
    @DTotalSold_30 DECIMAL(10,2),
    @DTotalSold_7 DECIMAL(10,2),
    @IStockoutDays_30 INT,
    @VVelocityClass CHAR(1),
    @DForecastedDAS DECIMAL(10,4),
    @IDataDaysAvailable INT,
    @DTLastCalculated DATETIME,
    @DTUpdatedDate DATETIME = NULL
AS
BEGIN
    SET NOCOUNT ON;
    BEGIN TRY
        IF EXISTS (SELECT 1 FROM ars.ProductMetrics WHERE IShopProductID = @IShopProductID)
        BEGIN
            UPDATE ars.ProductMetrics SET 
                DDAS_30 = @DDAS_30, 
                DDAS_7 = @DDAS_7, 
                DStdDev_30 = @DStdDev_30, 
                DTotalSold_30 = @DTotalSold_30, 
                DTotalSold_7 = @DTotalSold_7, 
                IStockoutDays_30 = @IStockoutDays_30, 
                VVelocityClass = @VVelocityClass, 
                DForecastedDAS = @DForecastedDAS, 
                IDataDaysAvailable = @IDataDaysAvailable, 
                DTLastCalculated = @DTLastCalculated, 
                DTUpdatedDate = ISNULL(@DTUpdatedDate, GETDATE()) 
            WHERE IShopProductID = @IShopProductID;
        END
        ELSE
        BEGIN
            INSERT INTO ars.ProductMetrics (IShopProductID, IShopID, DDAS_30, DDAS_7, DStdDev_30, DTotalSold_30, DTotalSold_7, IStockoutDays_30, VVelocityClass, DForecastedDAS, IDataDaysAvailable, DTLastCalculated, DTUpdatedDate) 
            VALUES (@IShopProductID, @IShopID, @DDAS_30, @DDAS_7, @DStdDev_30, @DTotalSold_30, @DTotalSold_7, @IStockoutDays_30, @VVelocityClass, @DForecastedDAS, @IDataDaysAvailable, @DTLastCalculated, @DTUpdatedDate);
        END
    END TRY
    BEGIN CATCH
        THROW;
    END CATCH
END
GO

IF OBJECT_ID('ars.SP_ProductMetrics_Delete') IS NOT NULL DROP PROCEDURE ars.SP_ProductMetrics_Delete;
GO
CREATE PROCEDURE ars.SP_ProductMetrics_Delete
    @IShopProductID INT
AS
BEGIN
    SET NOCOUNT ON;
    BEGIN TRY
        DELETE FROM ars.ProductMetrics WHERE IShopProductID = @IShopProductID;
    END TRY
    BEGIN CATCH
        THROW;
    END CATCH
END
GO
