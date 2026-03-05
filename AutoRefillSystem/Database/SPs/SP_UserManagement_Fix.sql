/* 
================================================================================
USER MANAGEMENT - ADMINISTRATIVE UPDATES
================================================================================
*/

-- 1. Modified UpdateShop to include BIsActive (for status control)
IF OBJECT_ID('ars.SP_UpdateShop', 'P') IS NOT NULL DROP PROCEDURE ars.SP_UpdateShop;
GO

CREATE PROCEDURE ars.SP_UpdateShop 
    @IShopID INT, 
    @VShopName NVARCHAR(200), 
    @VOwnerName NVARCHAR(150), 
    @VEmail NVARCHAR(200),
    @VPassword NVARCHAR(256),
    @VAddress NVARCHAR(500), 
    @VCity NVARCHAR(100), 
    @VPhone NVARCHAR(20), 
    @VGSTNumber NVARCHAR(20), 
    @BIsActive BIT,
    @DTUpdatedDate DATETIME 
AS 
BEGIN 
    UPDATE ars.Shop 
    SET VShopName=@VShopName, 
        VOwnerName=@VOwnerName, 
        VEmail=@VEmail,
        VPassword=@VPassword,
        VAddress=@VAddress, 
        VCity=@VCity, 
        VPhone=@VPhone, 
        VGSTNumber=@VGSTNumber, 
        BIsActive=@BIsActive,
        DTUpdatedDate=@DTUpdatedDate 
    WHERE IShopID=@IShopID; 
END
GO

-- 2. New procedure for secure password resets by Admin
IF OBJECT_ID('ars.SP_UpdateShopPassword', 'P') IS NOT NULL DROP PROCEDURE ars.SP_UpdateShopPassword;
GO

CREATE PROCEDURE ars.SP_UpdateShopPassword
    @IShopID INT,
    @VPassword NVARCHAR(256)
AS
BEGIN
    UPDATE ars.Shop
    SET VPassword = @VPassword,
        DTUpdatedDate = GETDATE()
    WHERE IShopID = @IShopID;
END
GO
