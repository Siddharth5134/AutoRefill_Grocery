USE BasicTraining;
GO

-- ──────────────────────────────────────────────────────────
-- PRODUCT STORED PROCEDURES
-- ──────────────────────────────────────────────────────────

IF OBJECT_ID('ars.SP_CreateProduct') IS NOT NULL DROP PROCEDURE ars.SP_CreateProduct;
GO
CREATE PROCEDURE ars.SP_CreateProduct
    @VProductName NVARCHAR(200),
    @VBrand NVARCHAR(150),
    @ICategoryID INT,
    @VFlavor NVARCHAR(150),
    @VPackSize NVARCHAR(50),
    @DVDefaultUnitPrice DECIMAL(10,2),
    @VUnit NVARCHAR(30),
    @ICreatedBy INT,
    @IUpdatedBy INT
AS
BEGIN
    SET NOCOUNT ON;
    BEGIN TRY
        INSERT INTO ars.Product (VProductName, VBrand, ICategoryID, VFlavor, VPackSize, DVDefaultUnitPrice, VUnit, ICreatedBy, IUpdatedBy, DTCreatedDate, DTUpdatedDate, BIsActive)
        VALUES (@VProductName, @VBrand, @ICategoryID, @VFlavor, @VPackSize, @DVDefaultUnitPrice, @VUnit, @ICreatedBy, @IUpdatedBy, GETDATE(), GETDATE(), 1);
        
        SELECT SCOPE_IDENTITY();
    END TRY
    BEGIN CATCH
        THROW;
    END CATCH
END
GO

IF OBJECT_ID('ars.SP_GetProductById') IS NOT NULL DROP PROCEDURE ars.SP_GetProductById;
GO
CREATE PROCEDURE ars.SP_GetProductById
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

IF OBJECT_ID('ars.SP_GetAllProducts') IS NOT NULL DROP PROCEDURE ars.SP_GetAllProducts;
GO
CREATE PROCEDURE ars.SP_GetAllProducts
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

IF OBJECT_ID('ars.SP_SearchByName') IS NOT NULL DROP PROCEDURE ars.SP_SearchByName;
GO
CREATE PROCEDURE ars.SP_SearchByName
    @SearchTerm NVARCHAR(200)
AS
BEGIN
    SET NOCOUNT ON;
    SELECT p.IProductID, p.VProductName, p.VBrand, p.ICategoryID, c.VCategoryName, 
           p.VSubCategory, p.VFlavor, p.VPackSize, p.VUnit, p.DVDefaultUnitPrice, 
           p.BIsActive, p.DTCreatedDate, p.DTUpdatedDate, p.ICreatedBy, p.IUpdatedBy 
    FROM ars.Product p
    LEFT JOIN ars.Category c ON p.ICategoryID = c.ICategoryID
    WHERE p.VProductName LIKE '%' + @SearchTerm + '%' OR p.VBrand LIKE '%' + @SearchTerm + '%'
    ORDER BY p.VProductName;
END
GO

IF OBJECT_ID('ars.SP_GetByCategory') IS NOT NULL DROP PROCEDURE ars.SP_GetByCategory;
GO
CREATE PROCEDURE ars.SP_GetByCategory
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

IF OBJECT_ID('ars.SP_GetProductsPaged') IS NOT NULL DROP PROCEDURE ars.SP_GetProductsPaged;
GO
CREATE PROCEDURE ars.SP_GetProductsPaged
    @PageNumber INT = 1,
    @PageSize INT = 8,
    @SearchTerm NVARCHAR(200) = NULL,
    @CategoryID INT = NULL
AS
BEGIN
    SET NOCOUNT ON;
    DECLARE @Offset INT = (@PageNumber - 1) * @PageSize;

    SELECT p.*, c.VCategoryName, COUNT(*) OVER() as TotalCount
    FROM ars.Product p
    LEFT JOIN ars.Category c ON p.ICategoryID = c.ICategoryID
    WHERE (@SearchTerm IS NULL OR p.VProductName LIKE '%' + @SearchTerm + '%' OR p.VBrand LIKE '%' + @SearchTerm + '%')
      AND (@CategoryID IS NULL OR p.ICategoryID = @CategoryID)
    ORDER BY p.VProductName
    OFFSET @Offset ROWS FETCH NEXT @PageSize ROWS ONLY;
END
GO

IF OBJECT_ID('ars.SP_UpdateProduct') IS NOT NULL DROP PROCEDURE ars.SP_UpdateProduct;
GO
CREATE PROCEDURE ars.SP_UpdateProduct
    @IProductID INT,
    @VProductName NVARCHAR(200),
    @VBrand NVARCHAR(150),
    @ICategoryID INT,
    @VFlavor NVARCHAR(150),
    @VPackSize NVARCHAR(50),
    @DVDefaultUnitPrice DECIMAL(10,2),
    @VUnit NVARCHAR(30),
    @IUpdatedBy INT
AS
BEGIN
    SET NOCOUNT ON;
    BEGIN TRY
        UPDATE ars.Product 
        SET VProductName = @VProductName, 
            VBrand = @VBrand,
            ICategoryID = @ICategoryID, 
            VFlavor = @VFlavor,
            VPackSize = @VPackSize,
            DVDefaultUnitPrice = @DVDefaultUnitPrice,
            VUnit = @VUnit,
            IUpdatedBy = @IUpdatedBy,
            DTUpdatedDate = GETDATE() 
        WHERE IProductID = @IProductID;
    END TRY
    BEGIN CATCH
        THROW;
    END CATCH
END
GO

IF OBJECT_ID('ars.SP_DeleteProduct') IS NOT NULL DROP PROCEDURE ars.SP_DeleteProduct;
GO
CREATE PROCEDURE ars.SP_DeleteProduct
    @IProductID INT
AS
BEGIN
    SET NOCOUNT ON;
    BEGIN TRY
        UPDATE ars.Product SET BIsActive = 0 WHERE IProductID = @IProductID;
    END TRY
    BEGIN CATCH
        THROW;
    END CATCH
END
GO

IF OBJECT_ID('ars.SP_ProductExists') IS NOT NULL DROP PROCEDURE ars.SP_ProductExists;
GO
CREATE PROCEDURE ars.SP_ProductExists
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

IF OBJECT_ID('ars.SP_CreateCategory') IS NOT NULL DROP PROCEDURE ars.SP_CreateCategory;
GO
CREATE PROCEDURE ars.SP_CreateCategory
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

IF OBJECT_ID('ars.SP_GetAllCategories') IS NOT NULL DROP PROCEDURE ars.SP_GetAllCategories;
GO
CREATE PROCEDURE ars.SP_GetAllCategories
AS
BEGIN
    SET NOCOUNT ON;
    SELECT ICategoryID, VCategoryName, BIsActive, DTCreatedDate, DTUpdatedDate, ICreatedBy, IUpdatedBy 
    FROM ars.Category 
    WHERE BIsActive = 1 
    ORDER BY VCategoryName;
END
GO

IF OBJECT_ID('ars.SP_GetCategoryById') IS NOT NULL DROP PROCEDURE ars.SP_GetCategoryById;
GO
CREATE PROCEDURE ars.SP_GetCategoryById
    @ICategoryID INT
AS
BEGIN
    SET NOCOUNT ON;
    SELECT ICategoryID, VCategoryName, BIsActive, DTCreatedDate, DTUpdatedDate, ICreatedBy, IUpdatedBy 
    FROM ars.Category 
    WHERE ICategoryID = @ICategoryID;
END
GO
