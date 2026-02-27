USE BasicTraining;
GO

IF OBJECT_ID('ars.SP_Shop_Create') IS NOT NULL DROP PROCEDURE ars.SP_Shop_Create;
GO
CREATE PROCEDURE ars.SP_Shop_Create
    @VShopName NVARCHAR(200),
    @VOwnerName NVARCHAR(150),
    @VEmail NVARCHAR(200),
    @VPassword NVARCHAR(256),
    @VAddress NVARCHAR(500),
    @VCity NVARCHAR(100),
    @VPhone NVARCHAR(20),
    @VGSTNumber NVARCHAR(20),
    @DTCreatedDate DATETIME,
    @DTUpdatedDate DATETIME,
    @BIsActive BIT
AS
BEGIN
    SET NOCOUNT ON;
    BEGIN TRY
        INSERT INTO ars.Shop (VShopName, VOwnerName, VEmail, VPassword, VAddress, VCity, VPhone, VGSTNumber, DTCreatedDate, DTUpdatedDate, BIsActive)
        VALUES (@VShopName, @VOwnerName, @VEmail, @VPassword, @VAddress, @VCity, @VPhone, @VGSTNumber, @DTCreatedDate, @DTUpdatedDate, @BIsActive);
        
        SELECT SCOPE_IDENTITY();
    END TRY
    BEGIN CATCH
        THROW;
    END CATCH
END
GO

IF OBJECT_ID('ars.SP_Shop_GetByID') IS NOT NULL DROP PROCEDURE ars.SP_Shop_GetByID;
GO
CREATE PROCEDURE ars.SP_Shop_GetByID
    @IShopID INT
AS
BEGIN
    SET NOCOUNT ON;
    SELECT IShopID, VShopName, VOwnerName, VEmail, VPassword, VAddress, VCity, VPhone, VGSTNumber, DTCreatedDate, DTUpdatedDate, BIsActive
    FROM ars.Shop 
    WHERE IShopID = @IShopID AND BIsActive = 1;
END
GO

IF OBJECT_ID('ars.SP_Shop_GetByEmail') IS NOT NULL DROP PROCEDURE ars.SP_Shop_GetByEmail;
GO
CREATE PROCEDURE ars.SP_Shop_GetByEmail
    @VEmail NVARCHAR(200)
AS
BEGIN
    SET NOCOUNT ON;
    SELECT IShopID, VShopName, VOwnerName, VEmail, VPassword, VAddress, VCity, VPhone, VGSTNumber, DTCreatedDate, DTUpdatedDate, BIsActive
    FROM ars.Shop 
    WHERE VEmail = @VEmail AND BIsActive = 1;
END
GO

IF OBJECT_ID('ars.SP_Shop_Update') IS NOT NULL DROP PROCEDURE ars.SP_Shop_Update;
GO
CREATE PROCEDURE ars.SP_Shop_Update
    @IShopID INT,
    @VShopName NVARCHAR(200),
    @VOwnerName NVARCHAR(150),
    @VEmail NVARCHAR(200),
    @VPassword NVARCHAR(256),
    @VAddress NVARCHAR(500),
    @VCity NVARCHAR(100),
    @VPhone NVARCHAR(20),
    @VGSTNumber NVARCHAR(20),
    @DTUpdatedDate DATETIME
AS
BEGIN
    SET NOCOUNT ON;
    BEGIN TRY
        UPDATE ars.Shop 
        SET VShopName = @VShopName, 
            VOwnerName = @VOwnerName, 
            VEmail = @VEmail, 
            VPassword = @VPassword, 
            VAddress = @VAddress, 
            VCity = @VCity, 
            VPhone = @VPhone, 
            VGSTNumber = @VGSTNumber, 
            DTUpdatedDate = @DTUpdatedDate
        WHERE IShopID = @IShopID;
    END TRY
    BEGIN CATCH
        THROW;
    END CATCH
END
GO

IF OBJECT_ID('ars.SP_Shop_Delete') IS NOT NULL DROP PROCEDURE ars.SP_Shop_Delete;
GO
CREATE PROCEDURE ars.SP_Shop_Delete
    @IShopID INT
AS
BEGIN
    SET NOCOUNT ON;
    BEGIN TRY
        UPDATE ars.Shop SET BIsActive = 0 WHERE IShopID = @IShopID;
    END TRY
    BEGIN CATCH
        THROW;
    END CATCH
END
GO
