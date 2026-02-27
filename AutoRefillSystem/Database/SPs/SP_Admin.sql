USE BasicTraining;
GO

IF OBJECT_ID('ars.SP_Admin_Create') IS NOT NULL DROP PROCEDURE ars.SP_Admin_Create;
GO
CREATE PROCEDURE ars.SP_Admin_Create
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

IF OBJECT_ID('ars.SP_Admin_GetByID') IS NOT NULL DROP PROCEDURE ars.SP_Admin_GetByID;
GO
CREATE PROCEDURE ars.SP_Admin_GetByID
    @IAdminID INT
AS
BEGIN
    SET NOCOUNT ON;
    SELECT IAdminID, VFirstName, VLastName, VEmail, VPasswordHash, DTCreatedDate, BIsActive, DTLastLoginDate
    FROM ars.Admin 
    WHERE IAdminID = @IAdminID;
END
GO

IF OBJECT_ID('ars.SP_Admin_GetByEmail') IS NOT NULL DROP PROCEDURE ars.SP_Admin_GetByEmail;
GO
CREATE PROCEDURE ars.SP_Admin_GetByEmail
    @VEmail NVARCHAR(200)
AS
BEGIN
    SET NOCOUNT ON;
    SELECT IAdminID, VFirstName, VLastName, VEmail, VPasswordHash, DTCreatedDate, BIsActive, DTLastLoginDate
    FROM ars.Admin 
    WHERE VEmail = @VEmail;
END
GO

IF OBJECT_ID('ars.SP_Admin_Update') IS NOT NULL DROP PROCEDURE ars.SP_Admin_Update;
GO
CREATE PROCEDURE ars.SP_Admin_Update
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

IF OBJECT_ID('ars.SP_Admin_Delete') IS NOT NULL DROP PROCEDURE ars.SP_Admin_Delete;
GO
CREATE PROCEDURE ars.SP_Admin_Delete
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

IF OBJECT_ID('ars.SP_Admin_UpdateLastLogin') IS NOT NULL DROP PROCEDURE ars.SP_Admin_UpdateLastLogin;
GO
CREATE PROCEDURE ars.SP_Admin_UpdateLastLogin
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

IF OBJECT_ID('ars.SP_Admin_UpdatePassword') IS NOT NULL DROP PROCEDURE ars.SP_Admin_UpdatePassword;
GO
CREATE PROCEDURE ars.SP_Admin_UpdatePassword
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
