USE BasicTraining;
GO

IF OBJECT_ID('ars.SP_CreateShop') IS NOT NULL DROP PROCEDURE ars.SP_CreateShop;
GO
CREATE PROCEDURE ars.SP_CreateShop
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

IF OBJECT_ID('ars.SP_GetShopById') IS NOT NULL DROP PROCEDURE ars.SP_GetShopById;
GO
CREATE PROCEDURE ars.SP_GetShopById
    @IShopID INT
AS
BEGIN
    SET NOCOUNT ON;
    SELECT IShopID, VShopName, VOwnerName, VEmail, VPassword, VAddress, VCity, VPhone, VGSTNumber, DTCreatedDate, DTUpdatedDate, BIsActive
    FROM ars.Shop 
    WHERE IShopID = @IShopID;
END
GO

IF OBJECT_ID('ars.SP_GetShopByEmail') IS NOT NULL DROP PROCEDURE ars.SP_GetShopByEmail;
GO
CREATE PROCEDURE ars.SP_GetShopByEmail
    @VEmail NVARCHAR(200)
AS
BEGIN
    SET NOCOUNT ON;
    SELECT IShopID, VShopName, VOwnerName, VEmail, VPassword, VAddress, VCity, VPhone, VGSTNumber, DTCreatedDate, DTUpdatedDate, BIsActive
    FROM ars.Shop 
    WHERE VEmail = @VEmail;
END
GO

IF OBJECT_ID('ars.SP_UpdateShop') IS NOT NULL DROP PROCEDURE ars.SP_UpdateShop;
GO
CREATE PROCEDURE ars.SP_UpdateShop
    @IShopID INT,
    @VShopName NVARCHAR(200),
    @VOwnerName NVARCHAR(150),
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

IF OBJECT_ID('ars.SP_DeleteShop') IS NOT NULL DROP PROCEDURE ars.SP_DeleteShop;
GO
CREATE PROCEDURE ars.SP_DeleteShop
    @IShopID INT
AS
BEGIN
    SET NOCOUNT ON;
    BEGIN TRY
        DELETE FROM ars.Shop WHERE IShopID = @IShopID;
    END TRY
    BEGIN CATCH
        THROW;
    END CATCH
END
GO

IF OBJECT_ID('ars.SP_GetAllShops') IS NOT NULL DROP PROCEDURE ars.SP_GetAllShops;
GO
CREATE PROCEDURE ars.SP_GetAllShops
AS
BEGIN
    SET NOCOUNT ON;
    SELECT IShopID, VShopName, VOwnerName, VEmail, VPassword, VAddress, VCity, VPhone, VGSTNumber, DTCreatedDate, DTUpdatedDate, BIsActive
    FROM ars.Shop
    ORDER BY IShopID DESC;
END
GO

IF OBJECT_ID('ars.SP_GetShopsPaged') IS NOT NULL DROP PROCEDURE ars.SP_GetShopsPaged;
GO
CREATE PROCEDURE ars.SP_GetShopsPaged
    @PageNumber INT = 1,
    @PageSize INT = 10,
    @SearchTerm NVARCHAR(200) = NULL
AS
BEGIN
    SET NOCOUNT ON;
    DECLARE @Offset INT = (@PageNumber - 1) * @PageSize;

    SELECT *, COUNT(*) OVER() as TotalCount
    FROM ars.Shop
    WHERE (@SearchTerm IS NULL OR VShopName LIKE '%' + @SearchTerm + '%' OR VOwnerName LIKE '%' + @SearchTerm + '%' OR VEmail LIKE '%' + @SearchTerm + '%')
    ORDER BY IShopID DESC
    OFFSET @Offset ROWS FETCH NEXT @PageSize ROWS ONLY;
END
GO
