USE BasicTraining;
GO

IF OBJECT_ID('ars.SP_PurchaseOrder_Create') IS NOT NULL DROP PROCEDURE ars.SP_PurchaseOrder_Create;
GO
CREATE PROCEDURE ars.SP_PurchaseOrder_Create
    @IShopID INT,
    @VStatus NVARCHAR(20),
    @DTGeneratedDate DATETIME,
    @VNotes NVARCHAR(500),
    @VGeneratedBy NVARCHAR(20),
    @DTCreatedDate DATETIME,
    @VCreatedBy NVARCHAR(100)
AS
BEGIN
    SET NOCOUNT ON;
    BEGIN TRY
        INSERT INTO ars.PurchaseOrder (IShopID, VStatus, DTGeneratedDate, VNotes, VGeneratedBy, DTCreatedDate, VCreatedBy) 
        VALUES (@IShopID, @VStatus, @DTGeneratedDate, @VNotes, @VGeneratedBy, @DTCreatedDate, @VCreatedBy);
        
        SELECT SCOPE_IDENTITY();
    END TRY
    BEGIN CATCH
        THROW;
    END CATCH
END
GO

IF OBJECT_ID('ars.SP_PurchaseOrder_GetByID') IS NOT NULL DROP PROCEDURE ars.SP_PurchaseOrder_GetByID;
GO
CREATE PROCEDURE ars.SP_PurchaseOrder_GetByID
    @IPOID INT
AS
BEGIN
    SET NOCOUNT ON;
    SELECT * FROM ars.PurchaseOrder WHERE IPOID = @IPOID;
END
GO

IF OBJECT_ID('ars.SP_PurchaseOrder_GetByShop') IS NOT NULL DROP PROCEDURE ars.SP_PurchaseOrder_GetByShop;
GO
CREATE PROCEDURE ars.SP_PurchaseOrder_GetByShop
    @IShopID INT
AS
BEGIN
    SET NOCOUNT ON;
    SELECT * FROM ars.PurchaseOrder WHERE IShopID = @IShopID ORDER BY DTCreatedDate DESC;
END
GO

IF OBJECT_ID('ars.SP_PurchaseOrder_UpdateStatus') IS NOT NULL DROP PROCEDURE ars.SP_PurchaseOrder_UpdateStatus;
GO
CREATE PROCEDURE ars.SP_PurchaseOrder_UpdateStatus
    @IPOID INT,
    @VStatus NVARCHAR(20)
AS
BEGIN
    SET NOCOUNT ON;
    BEGIN TRY
        UPDATE ars.PurchaseOrder SET 
            VStatus = @VStatus, 
            DTApprovedDate = CASE WHEN @VStatus = 'Approved' THEN GETDATE() ELSE DTApprovedDate END
        WHERE IPOID = @IPOID;
    END TRY
    BEGIN CATCH
        THROW;
    END CATCH
END
GO

IF OBJECT_ID('ars.SP_PurchaseOrder_Delete') IS NOT NULL DROP PROCEDURE ars.SP_PurchaseOrder_Delete;
GO
CREATE PROCEDURE ars.SP_PurchaseOrder_Delete
    @IPOID INT
AS
BEGIN
    SET NOCOUNT ON;
    BEGIN TRY
        -- Note: Should probably delete items first, but DB might have FK constraints.
        DELETE FROM ars.PurchaseOrderItem WHERE IPOID = @IPOID;
        DELETE FROM ars.PurchaseOrder WHERE IPOID = @IPOID;
    END TRY
    BEGIN CATCH
        THROW;
    END CATCH
END
GO

IF OBJECT_ID('ars.SP_PurchaseOrderItem_Create') IS NOT NULL DROP PROCEDURE ars.SP_PurchaseOrderItem_Create;
GO
CREATE PROCEDURE ars.SP_PurchaseOrderItem_Create
    @IPOID INT,
    @IProductID INT,
    @IShopProductID INT,
    @DCurrentStockSnapshot DECIMAL(10,2),
    @DReorderPointSnapshot DECIMAL(10,2),
    @DDAS_Snapshot DECIMAL(10,4),
    @ISuggestedQty INT,
    @IFinalQty INT,
    @DEstimatedCost DECIMAL(10,2),
    @VReasonTriggered NVARCHAR(100),
    @DTCreatedDate DATETIME
AS
BEGIN
    SET NOCOUNT ON;
    BEGIN TRY
        INSERT INTO ars.PurchaseOrderItem (IPOID, IProductID, IShopProductID, DCurrentStockSnapshot, DReorderPointSnapshot, DDAS_Snapshot, ISuggestedQty, IFinalQty, DEstimatedCost, VReasonTriggered, DTCreatedDate) 
        VALUES (@IPOID, @IProductID, @IShopProductID, @DCurrentStockSnapshot, @DReorderPointSnapshot, @DDAS_Snapshot, @ISuggestedQty, @IFinalQty, @DEstimatedCost, @VReasonTriggered, @DTCreatedDate);
        
        SELECT SCOPE_IDENTITY();
    END TRY
    BEGIN CATCH
        THROW;
    END CATCH
END
GO

IF OBJECT_ID('ars.SP_PurchaseOrderItem_GetByPOID') IS NOT NULL DROP PROCEDURE ars.SP_PurchaseOrderItem_GetByPOID;
GO
CREATE PROCEDURE ars.SP_PurchaseOrderItem_GetByPOID
    @IPOID INT
AS
BEGIN
    SET NOCOUNT ON;
    SELECT * FROM ars.PurchaseOrderItem WHERE IPOID = @IPOID;
END
GO
