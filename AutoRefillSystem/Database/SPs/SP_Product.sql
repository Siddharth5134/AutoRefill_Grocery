USE BasicTraining;
GO

-- ──────────────────────────────────────────────────────────
-- PRODUCT STORED PROCEDURES
-- ──────────────────────────────────────────────────────────

IF OBJECT_ID('ars.SP_Product_Create') IS NOT NULL DROP PROCEDURE ars.SP_Product_Create;
GO
CREATE PROCEDURE ars.SP_Product_Create
    @VProductName NVARCHAR(200),
    @ICategoryID INT,
    @DVDefaultUnitPrice DECIMAL(10,2),
    @VUnit NVARCHAR(30),
    @ICreatedBy INT,
    @IUpdatedBy INT
AS
BEGIN
    SET NOCOUNT ON;
    BEGIN TRY
        INSERT INTO ars.Product (VProductName, ICategoryID, DVDefaultUnitPrice, VUnit, ICreatedBy, IUpdatedBy, DTCreatedDate, DTUpdatedDate, BIsActive)
        VALUES (@VProductName, @ICategoryID, @DVDefaultUnitPrice, @VUnit, @ICreatedBy, @IUpdatedBy, GETDATE(), GETDATE(), 1);
        
        SELECT SCOPE_IDENTITY();
    END TRY
    BEGIN CATCH
        THROW;
    END CATCH
END
GO

IF OBJECT_ID('ars.SP_Product_GetByID') IS NOT NULL DROP PROCEDURE ars.SP_Product_GetByID;
GO
CREATE PROCEDURE ars.SP_Product_GetByID
    @IProductID INT
AS
BEGIN
    SET NOCOUNT ON;
    SELECT p.IProductID, p.VProductName, p.VBrand, p.ICategoryID, c.VCategoryName, 
           p.VSubCategory, p.VFlavor, p.VPackSize, p.VUnit, p.DVDefaultUnitPrice, 
           p.BIsActive, p.DTCreatedDate, p.DTUpdatedDate, p.ICreatedBy, p.IUpdatedBy 
    FROM ars.Product p
    LEFT JOIN ars.Category c ON p.ICategoryID = c.ICategoryID
    WHERE p.IProductID = @IProductID;
END
GO

IF OBJECT_ID('ars.SP_Product_GetAll') IS NOT NULL DROP PROCEDURE ars.SP_Product_GetAll;
GO
CREATE PROCEDURE ars.SP_Product_GetAll
AS
BEGIN
    SET NOCOUNT ON;
    SELECT p.IProductID, p.VProductName, p.VBrand, p.ICategoryID, c.VCategoryName, 
           p.VSubCategory, p.VFlavor, p.VPackSize, p.VUnit, p.DVDefaultUnitPrice, 
           p.BIsActive, p.DTCreatedDate, p.DTUpdatedDate, p.ICreatedBy, p.IUpdatedBy 
    FROM ars.Product p
    LEFT JOIN ars.Category c ON p.ICategoryID = c.ICategoryID
    ORDER BY p.VProductName;
END
GO

IF OBJECT_ID('ars.SP_Product_SearchByName') IS NOT NULL DROP PROCEDURE ars.SP_Product_SearchByName;
GO
CREATE PROCEDURE ars.SP_Product_SearchByName
    @VProductName NVARCHAR(200)
AS
BEGIN
    SET NOCOUNT ON;
    SELECT p.IProductID, p.VProductName, p.VBrand, p.ICategoryID, c.VCategoryName, 
           p.VSubCategory, p.VFlavor, p.VPackSize, p.VUnit, p.DVDefaultUnitPrice, 
           p.BIsActive, p.DTCreatedDate, p.DTUpdatedDate, p.ICreatedBy, p.IUpdatedBy 
    FROM ars.Product p
    LEFT JOIN ars.Category c ON p.ICategoryID = c.ICategoryID
    WHERE p.VProductName LIKE @VProductName 
    ORDER BY p.VProductName;
END
GO

IF OBJECT_ID('ars.SP_Product_GetByCategory') IS NOT NULL DROP PROCEDURE ars.SP_Product_GetByCategory;
GO
CREATE PROCEDURE ars.SP_Product_GetByCategory
    @ICategoryID INT
AS
BEGIN
    SET NOCOUNT ON;
    SELECT p.IProductID, p.VProductName, p.VBrand, p.ICategoryID, c.VCategoryName, 
           p.VSubCategory, p.VFlavor, p.VPackSize, p.VUnit, p.DVDefaultUnitPrice, 
           p.BIsActive, p.DTCreatedDate, p.DTUpdatedDate, p.ICreatedBy, p.IUpdatedBy 
    FROM ars.Product p
    LEFT JOIN ars.Category c ON p.ICategoryID = c.ICategoryID
    WHERE p.ICategoryID = @ICategoryID 
    ORDER BY p.VProductName;
END
GO

IF OBJECT_ID('ars.SP_Product_Update') IS NOT NULL DROP PROCEDURE ars.SP_Product_Update;
GO
CREATE PROCEDURE ars.SP_Product_Update
    @IProductID INT,
    @VProductName NVARCHAR(200),
    @ICategoryID INT,
    @DVDefaultUnitPrice DECIMAL(10,2)
AS
BEGIN
    SET NOCOUNT ON;
    BEGIN TRY
        UPDATE ars.Product 
        SET VProductName = @VProductName, 
            ICategoryID = @ICategoryID, 
            DVDefaultUnitPrice = @DVDefaultUnitPrice, 
            DTUpdatedDate = GETDATE() 
        WHERE IProductID = @IProductID;
    END TRY
    BEGIN CATCH
        THROW;
    END CATCH
END
GO

IF OBJECT_ID('ars.SP_Product_Delete') IS NOT NULL DROP PROCEDURE ars.SP_Product_Delete;
GO
CREATE PROCEDURE ars.SP_Product_Delete
    @IProductID INT
AS
BEGIN
    SET NOCOUNT ON;
    BEGIN TRY
        DELETE FROM ars.Product WHERE IProductID = @IProductID;
    END TRY
    BEGIN CATCH
        THROW;
    END CATCH
END
GO

IF OBJECT_ID('ars.SP_Product_CheckExists') IS NOT NULL DROP PROCEDURE ars.SP_Product_CheckExists;
GO
CREATE PROCEDURE ars.SP_Product_CheckExists
    @VProductName NVARCHAR(200),
    @ICategoryID INT = NULL
AS
BEGIN
    SET NOCOUNT ON;
    SELECT COUNT(*) FROM ars.Product 
    WHERE VProductName = @VProductName 
    AND (@ICategoryID IS NULL OR ICategoryID = @ICategoryID);
END
GO

-- ──────────────────────────────────────────────────────────
-- CATEGORY STORED PROCEDURES
-- ──────────────────────────────────────────────────────────

IF OBJECT_ID('ars.SP_Category_Create') IS NOT NULL DROP PROCEDURE ars.SP_Category_Create;
GO
CREATE PROCEDURE ars.SP_Category_Create
    @VCategoryName NVARCHAR(150)
AS
BEGIN
    SET NOCOUNT ON;
    BEGIN TRY
        INSERT INTO ars.Category (VCategoryName, BIsActive, DTCreatedDate, DTUpdatedDate, ICreatedBy, IUpdatedBy)
        VALUES (@VCategoryName, 1, GETDATE(), GETDATE(), 1, 1);
        
        SELECT SCOPE_IDENTITY();
    END TRY
    BEGIN CATCH
        THROW;
    END CATCH
END
GO

IF OBJECT_ID('ars.SP_Category_GetAll') IS NOT NULL DROP PROCEDURE ars.SP_Category_GetAll;
GO
CREATE PROCEDURE ars.SP_Category_GetAll
AS
BEGIN
    SET NOCOUNT ON;
    SELECT ICategoryID, VCategoryName, BIsActive, DTCreatedDate, DTUpdatedDate, ICreatedBy, IUpdatedBy 
    FROM ars.Category 
    WHERE BIsActive = 1 
    ORDER BY VCategoryName;
END
GO

IF OBJECT_ID('ars.SP_Category_GetByID') IS NOT NULL DROP PROCEDURE ars.SP_Category_GetByID;
GO
CREATE PROCEDURE ars.SP_Category_GetByID
    @ICategoryID INT
AS
BEGIN
    SET NOCOUNT ON;
    SELECT ICategoryID, VCategoryName, BIsActive, DTCreatedDate, DTUpdatedDate, ICreatedBy, IUpdatedBy 
    FROM ars.Category 
    WHERE ICategoryID = @ICategoryID;
END
GO
