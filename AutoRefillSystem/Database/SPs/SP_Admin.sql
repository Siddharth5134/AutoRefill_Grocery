USE BasicTraining;
GO

IF OBJECT_ID('ars.SP_CreateAdmin') IS NOT NULL DROP PROCEDURE ars.SP_CreateAdmin;
GO
CREATE PROCEDURE ars.SP_CreateAdmin
    @VFirstName NVARCHAR(150),
    @VLastName NVARCHAR(150),
    @VEmail NVARCHAR(200),
    @VPasswordHash NVARCHAR(256),
    @BIsActive BIT,
    @DTCreatedDate DATETIME
AS
BEGIN
    SET NOCOUNT ON;
    BEGIN TRY
        INSERT INTO ars.Admin (VFirstName, VLastName, VEmail, VPasswordHash, BIsActive, DTCreatedDate)
        VALUES (@VFirstName, @VLastName, @VEmail, @VPasswordHash, @BIsActive, @DTCreatedDate);
        
        SELECT SCOPE_IDENTITY();
    END TRY
    BEGIN CATCH
        THROW;
    END CATCH
END
GO

IF OBJECT_ID('ars.SP_GetAdminById') IS NOT NULL DROP PROCEDURE ars.SP_GetAdminById;
GO
CREATE PROCEDURE ars.SP_GetAdminById
    @IAdminID INT
AS
BEGIN
    SET NOCOUNT ON;
    SELECT IAdminID, VFirstName, VLastName, VEmail, VPasswordHash, DTCreatedDate, BIsActive, DTLastLoginDate
    FROM ars.Admin 
    WHERE IAdminID = @IAdminID;
END
GO

IF OBJECT_ID('ars.SP_GetAdminByEmail') IS NOT NULL DROP PROCEDURE ars.SP_GetAdminByEmail;
GO
CREATE PROCEDURE ars.SP_GetAdminByEmail
    @VEmail NVARCHAR(200)
AS
BEGIN
    SET NOCOUNT ON;
    SELECT IAdminID, VFirstName, VLastName, VEmail, VPasswordHash, DTCreatedDate, BIsActive, DTLastLoginDate
    FROM ars.Admin 
    WHERE VEmail = @VEmail;
END
GO

IF OBJECT_ID('ars.SP_UpdateAdmin') IS NOT NULL DROP PROCEDURE ars.SP_UpdateAdmin;
GO
CREATE PROCEDURE ars.SP_UpdateAdmin
    @IAdminID INT,
    @VFirstName NVARCHAR(150),
    @VLastName NVARCHAR(150),
    @VEmail NVARCHAR(200),
    @VPasswordHash NVARCHAR(256),
    @BIsActive BIT
AS
BEGIN
    SET NOCOUNT ON;
    BEGIN TRY
        UPDATE ars.Admin 
        SET VFirstName = @VFirstName, 
            VLastName = @VLastName, 
            VEmail = @VEmail, 
            VPasswordHash = @VPasswordHash, 
            BIsActive = @BIsActive
        WHERE IAdminID = @IAdminID;
    END TRY
    BEGIN CATCH
        THROW;
    END CATCH
END
GO

IF OBJECT_ID('ars.SP_DeleteAdmin') IS NOT NULL DROP PROCEDURE ars.SP_DeleteAdmin;
GO
CREATE PROCEDURE ars.SP_DeleteAdmin
    @IAdminID INT
AS
BEGIN
    SET NOCOUNT ON;
    BEGIN TRY
        DELETE FROM ars.Admin WHERE IAdminID = @IAdminID;
    END TRY
    BEGIN CATCH
        THROW;
    END CATCH
END
GO

IF OBJECT_ID('ars.SP_UpdateAdminLastLogin') IS NOT NULL DROP PROCEDURE ars.SP_UpdateAdminLastLogin;
GO
CREATE PROCEDURE ars.SP_UpdateAdminLastLogin
    @IAdminID INT
AS
BEGIN
    SET NOCOUNT ON;
    BEGIN TRY
        UPDATE ars.Admin SET DTLastLoginDate = GETDATE() WHERE IAdminID = @IAdminID;
    END TRY
    BEGIN CATCH
        THROW;
    END CATCH
END
GO

IF OBJECT_ID('ars.SP_UpdateAdminPassword') IS NOT NULL DROP PROCEDURE ars.SP_UpdateAdminPassword;
GO
CREATE PROCEDURE ars.SP_UpdateAdminPassword
    @IAdminID INT,
    @VPasswordHash NVARCHAR(256)
AS
BEGIN
    SET NOCOUNT ON;
    BEGIN TRY
        UPDATE ars.Admin SET VPasswordHash = @VPasswordHash WHERE IAdminID = @IAdminID;
    END TRY
    BEGIN CATCH
        THROW;
    END CATCH
END
GO
