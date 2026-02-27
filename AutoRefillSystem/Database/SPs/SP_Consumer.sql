USE BasicTraining;
GO

IF OBJECT_ID('ars.SP_Consumer_Create') IS NOT NULL DROP PROCEDURE ars.SP_Consumer_Create;
GO
CREATE PROCEDURE ars.SP_Consumer_Create
    @IShopID INT,
    @VFirstName NVARCHAR(150),
    @VLastName NVARCHAR(150),
    @VPhone NVARCHAR(20),
    @BIsRegular BIT,
    @VNotes NVARCHAR(300),
    @DTCreatedDate DATETIME,
    @VCreatedBy NVARCHAR(100)
AS
BEGIN
    SET NOCOUNT ON;
    BEGIN TRY
        INSERT INTO ars.Consumer (IShopID, VFirstName, VLastName, VPhone, BIsRegular, VNotes, DTCreatedDate, VCreatedBy)
        VALUES (@IShopID, @VFirstName, @VLastName, @VPhone, @BIsRegular, @VNotes, @DTCreatedDate, @VCreatedBy);
        
        SELECT SCOPE_IDENTITY();
    END TRY
    BEGIN CATCH
        THROW;
    END CATCH
END
GO

IF OBJECT_ID('ars.SP_Consumer_GetByID') IS NOT NULL DROP PROCEDURE ars.SP_Consumer_GetByID;
GO
CREATE PROCEDURE ars.SP_Consumer_GetByID
    @IConsumerID INT
AS
BEGIN
    SET NOCOUNT ON;
    SELECT * FROM ars.Consumer WHERE IConsumerID = @IConsumerID;
END
GO

IF OBJECT_ID('ars.SP_Consumer_GetByShop') IS NOT NULL DROP PROCEDURE ars.SP_Consumer_GetByShop;
GO
CREATE PROCEDURE ars.SP_Consumer_GetByShop
    @IShopID INT
AS
BEGIN
    SET NOCOUNT ON;
    SELECT * FROM ars.Consumer WHERE IShopID = @IShopID ORDER BY VFirstName;
END
GO

IF OBJECT_ID('ars.SP_Consumer_Update') IS NOT NULL DROP PROCEDURE ars.SP_Consumer_Update;
GO
CREATE PROCEDURE ars.SP_Consumer_Update
    @IConsumerID INT,
    @VFirstName NVARCHAR(150),
    @VLastName NVARCHAR(150),
    @VPhone NVARCHAR(20),
    @BIsRegular BIT,
    @VNotes NVARCHAR(300)
AS
BEGIN
    SET NOCOUNT ON;
    BEGIN TRY
        UPDATE ars.Consumer SET 
            VFirstName = @VFirstName, 
            VLastName = @VLastName, 
            VPhone = @VPhone, 
            BIsRegular = @BIsRegular, 
            VNotes = @VNotes
        WHERE IConsumerID = @IConsumerID;
    END TRY
    BEGIN CATCH
        THROW;
    END CATCH
END
GO

IF OBJECT_ID('ars.SP_Consumer_Delete') IS NOT NULL DROP PROCEDURE ars.SP_Consumer_Delete;
GO
CREATE PROCEDURE ars.SP_Consumer_Delete
    @IConsumerID INT
AS
BEGIN
    SET NOCOUNT ON;
    BEGIN TRY
        DELETE FROM ars.Consumer WHERE IConsumerID = @IConsumerID;
    END TRY
    BEGIN CATCH
        THROW;
    END CATCH
END
GO
