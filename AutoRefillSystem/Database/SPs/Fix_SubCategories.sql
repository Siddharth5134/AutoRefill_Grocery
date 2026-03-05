/* 
================================================================================
AUTO-REFILL SYSTEM - SUBCATEGORY DATABASE SCHEMA & PROCEDURE FIX
================================================================================
*/

USE BasicTraining;
GO

-- 1. Ensure SubCategory Table exists and has all columns
IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'SubCategory' AND schema_id = SCHEMA_ID('ars'))
BEGIN
    CREATE TABLE ars.SubCategory (
        ISubCategoryID INT PRIMARY KEY IDENTITY(1,1),
        ICategoryID INT NOT NULL,
        VSubCategoryName NVARCHAR(150) NOT NULL,
        BIsActive BIT DEFAULT 1,
        DTCreatedDate DATETIME DEFAULT GETDATE(),
        DTUpdatedDate DATETIME DEFAULT GETDATE(),
        FOREIGN KEY (ICategoryID) REFERENCES ars.Category(ICategoryID)
    );
END
ELSE
BEGIN
    IF NOT EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID('ars.SubCategory') AND name = 'BIsActive')
        ALTER TABLE ars.SubCategory ADD BIsActive BIT DEFAULT 1;

    IF NOT EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID('ars.SubCategory') AND name = 'DTCreatedDate')
        ALTER TABLE ars.SubCategory ADD DTCreatedDate DATETIME DEFAULT GETDATE();

    IF NOT EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID('ars.SubCategory') AND name = 'DTUpdatedDate')
        ALTER TABLE ars.SubCategory ADD DTUpdatedDate DATETIME DEFAULT GETDATE();
END
GO
UPDATE ars.SubCategory SET BIsActive = 1 WHERE BIsActive IS NULL;
GO

-- 2. Enhance Product Table Schema
IF NOT EXISTS (SELECT * FROM sys.columns WHERE object_id = OBJECT_ID('ars.Product') AND name = 'ISubCategoryID')
    ALTER TABLE ars.Product ADD ISubCategoryID INT;

IF NOT EXISTS (SELECT * FROM sys.columns WHERE object_id = OBJECT_ID('ars.Product') AND name = 'VSubCategory')
    ALTER TABLE ars.Product ADD VSubCategory NVARCHAR(150);
GO

-- 3. Populate SubCategories
DECLARE @SnacksID INT = (SELECT TOP 1 ICategoryID FROM ars.Category WHERE VCategoryName = 'Snacks');
DECLARE @BevID INT = (SELECT TOP 1 ICategoryID FROM ars.Category WHERE VCategoryName = 'Beverages');
DECLARE @FoodID INT = (SELECT TOP 1 ICategoryID FROM ars.Category WHERE VCategoryName = 'Food');
DECLARE @PCID INT = (SELECT TOP 1 ICategoryID FROM ars.Category WHERE VCategoryName LIKE 'Personal%');
DECLARE @DairyID INT = (SELECT TOP 1 ICategoryID FROM ars.Category WHERE VCategoryName = 'Dairy');
DECLARE @HouseID INT = (SELECT TOP 1 ICategoryID FROM ars.Category WHERE VCategoryName = 'Household');

-- SNACKS
IF @SnacksID IS NOT NULL AND NOT EXISTS (SELECT 1 FROM ars.SubCategory WHERE ICategoryID = @SnacksID AND VSubCategoryName = 'Chips') INSERT INTO ars.SubCategory (ICategoryID, VSubCategoryName, BIsActive) VALUES (@SnacksID, 'Chips', 1);
IF @SnacksID IS NOT NULL AND NOT EXISTS (SELECT 1 FROM ars.SubCategory WHERE ICategoryID = @SnacksID AND VSubCategoryName = 'Biscuits') INSERT INTO ars.SubCategory (ICategoryID, VSubCategoryName, BIsActive) VALUES (@SnacksID, 'Biscuits', 1);
IF @SnacksID IS NOT NULL AND NOT EXISTS (SELECT 1 FROM ars.SubCategory WHERE ICategoryID = @SnacksID AND VSubCategoryName = 'Namkeen') INSERT INTO ars.SubCategory (ICategoryID, VSubCategoryName, BIsActive) VALUES (@SnacksID, 'Namkeen', 1);
IF @SnacksID IS NOT NULL AND NOT EXISTS (SELECT 1 FROM ars.SubCategory WHERE ICategoryID = @SnacksID AND VSubCategoryName = 'Extruded Snacks') INSERT INTO ars.SubCategory (ICategoryID, VSubCategoryName, BIsActive) VALUES (@SnacksID, 'Extruded Snacks', 1);
IF @SnacksID IS NOT NULL AND NOT EXISTS (SELECT 1 FROM ars.SubCategory WHERE ICategoryID = @SnacksID AND VSubCategoryName = 'Popcorn') INSERT INTO ars.SubCategory (ICategoryID, VSubCategoryName, BIsActive) VALUES (@SnacksID, 'Popcorn', 1);

-- BEVERAGES
IF @BevID IS NOT NULL AND NOT EXISTS (SELECT 1 FROM ars.SubCategory WHERE ICategoryID = @BevID AND VSubCategoryName = 'Tea') INSERT INTO ars.SubCategory (ICategoryID, VSubCategoryName, BIsActive) VALUES (@BevID, 'Tea', 1);
IF @BevID IS NOT NULL AND NOT EXISTS (SELECT 1 FROM ars.SubCategory WHERE ICategoryID = @BevID AND VSubCategoryName = 'Cold Drinks') INSERT INTO ars.SubCategory (ICategoryID, VSubCategoryName, BIsActive) VALUES (@BevID, 'Cold Drinks', 1);
IF @BevID IS NOT NULL AND NOT EXISTS (SELECT 1 FROM ars.SubCategory WHERE ICategoryID = @BevID AND VSubCategoryName = 'Juice') INSERT INTO ars.SubCategory (ICategoryID, VSubCategoryName, BIsActive) VALUES (@BevID, 'Juice', 1);
IF @BevID IS NOT NULL AND NOT EXISTS (SELECT 1 FROM ars.SubCategory WHERE ICategoryID = @BevID AND VSubCategoryName = 'Coffee') INSERT INTO ars.SubCategory (ICategoryID, VSubCategoryName, BIsActive) VALUES (@BevID, 'Coffee', 1);
IF @BevID IS NOT NULL AND NOT EXISTS (SELECT 1 FROM ars.SubCategory WHERE ICategoryID = @BevID AND VSubCategoryName = 'Milk Drinks') INSERT INTO ars.SubCategory (ICategoryID, VSubCategoryName, BIsActive) VALUES (@BevID, 'Milk Drinks', 1);
IF @BevID IS NOT NULL AND NOT EXISTS (SELECT 1 FROM ars.SubCategory WHERE ICategoryID = @BevID AND VSubCategoryName = 'Energy Drinks') INSERT INTO ars.SubCategory (ICategoryID, VSubCategoryName, BIsActive) VALUES (@BevID, 'Energy Drinks', 1);
IF @BevID IS NOT NULL AND NOT EXISTS (SELECT 1 FROM ars.SubCategory WHERE ICategoryID = @BevID AND VSubCategoryName = 'Water') INSERT INTO ars.SubCategory (ICategoryID, VSubCategoryName, BIsActive) VALUES (@BevID, 'Water', 1);

-- FOOD
IF @FoodID IS NOT NULL AND NOT EXISTS (SELECT 1 FROM ars.SubCategory WHERE ICategoryID = @FoodID AND VSubCategoryName = 'Breakfast') INSERT INTO ars.SubCategory (ICategoryID, VSubCategoryName, BIsActive) VALUES (@FoodID, 'Breakfast', 1);
IF @FoodID IS NOT NULL AND NOT EXISTS (SELECT 1 FROM ars.SubCategory WHERE ICategoryID = @FoodID AND VSubCategoryName = 'Sauces & Condiments') INSERT INTO ars.SubCategory (ICategoryID, VSubCategoryName, BIsActive) VALUES (@FoodID, 'Sauces & Condiments', 1);
IF @FoodID IS NOT NULL AND NOT EXISTS (SELECT 1 FROM ars.SubCategory WHERE ICategoryID = @FoodID AND VSubCategoryName = 'Spices') INSERT INTO ars.SubCategory (ICategoryID, VSubCategoryName, BIsActive) VALUES (@FoodID, 'Spices', 1);
IF @FoodID IS NOT NULL AND NOT EXISTS (SELECT 1 FROM ars.SubCategory WHERE ICategoryID = @FoodID AND VSubCategoryName = 'Pasta') INSERT INTO ars.SubCategory (ICategoryID, VSubCategoryName, BIsActive) VALUES (@FoodID, 'Pasta', 1);
IF @FoodID IS NOT NULL AND NOT EXISTS (SELECT 1 FROM ars.SubCategory WHERE ICategoryID = @FoodID AND VSubCategoryName = 'Oil') INSERT INTO ars.SubCategory (ICategoryID, VSubCategoryName, BIsActive) VALUES (@FoodID, 'Oil', 1);
IF @FoodID IS NOT NULL AND NOT EXISTS (SELECT 1 FROM ars.SubCategory WHERE ICategoryID = @FoodID AND VSubCategoryName = 'Noodles') INSERT INTO ars.SubCategory (ICategoryID, VSubCategoryName, BIsActive) VALUES (@FoodID, 'Noodles', 1);
IF @FoodID IS NOT NULL AND NOT EXISTS (SELECT 1 FROM ars.SubCategory WHERE ICategoryID = @FoodID AND VSubCategoryName = 'Bread') INSERT INTO ars.SubCategory (ICategoryID, VSubCategoryName, BIsActive) VALUES (@FoodID, 'Bread', 1);
IF @FoodID IS NOT NULL AND NOT EXISTS (SELECT 1 FROM ars.SubCategory WHERE ICategoryID = @FoodID AND VSubCategoryName = 'Pulses') INSERT INTO ars.SubCategory (ICategoryID, VSubCategoryName, BIsActive) VALUES (@FoodID, 'Pulses', 1);
IF @FoodID IS NOT NULL AND NOT EXISTS (SELECT 1 FROM ars.SubCategory WHERE ICategoryID = @FoodID AND VSubCategoryName = 'Rice') INSERT INTO ars.SubCategory (ICategoryID, VSubCategoryName, BIsActive) VALUES (@FoodID, 'Rice', 1);
IF @FoodID IS NOT NULL AND NOT EXISTS (SELECT 1 FROM ars.SubCategory WHERE ICategoryID = @FoodID AND VSubCategoryName = 'Flour') INSERT INTO ars.SubCategory (ICategoryID, VSubCategoryName, BIsActive) VALUES (@FoodID, 'Flour', 1);
IF @FoodID IS NOT NULL AND NOT EXISTS (SELECT 1 FROM ars.SubCategory WHERE ICategoryID = @FoodID AND VSubCategoryName = 'Sugar & Salt') INSERT INTO ars.SubCategory (ICategoryID, VSubCategoryName, BIsActive) VALUES (@FoodID, 'Sugar & Salt', 1);

-- PERSONAL CARE
IF @PCID IS NOT NULL AND NOT EXISTS (SELECT 1 FROM ars.SubCategory WHERE ICategoryID = @PCID AND VSubCategoryName = 'Soap') INSERT INTO ars.SubCategory (ICategoryID, VSubCategoryName, BIsActive) VALUES (@PCID, 'Soap', 1);
IF @PCID IS NOT NULL AND NOT EXISTS (SELECT 1 FROM ars.SubCategory WHERE ICategoryID = @PCID AND VSubCategoryName = 'Shampoo') INSERT INTO ars.SubCategory (ICategoryID, VSubCategoryName, BIsActive) VALUES (@PCID, 'Shampoo', 1);
IF @PCID IS NOT NULL AND NOT EXISTS (SELECT 1 FROM ars.SubCategory WHERE ICategoryID = @PCID AND VSubCategoryName = 'Toothpaste') INSERT INTO ars.SubCategory (ICategoryID, VSubCategoryName, BIsActive) VALUES (@PCID, 'Toothpaste', 1);
IF @PCID IS NOT NULL AND NOT EXISTS (SELECT 1 FROM ars.SubCategory WHERE ICategoryID = @PCID AND VSubCategoryName = 'Deodorant') INSERT INTO ars.SubCategory (ICategoryID, VSubCategoryName, BIsActive) VALUES (@PCID, 'Deodorant', 1);

-- DAIRY
IF @DairyID IS NOT NULL AND NOT EXISTS (SELECT 1 FROM ars.SubCategory WHERE ICategoryID = @DairyID AND VSubCategoryName = 'Ice Cream') INSERT INTO ars.SubCategory (ICategoryID, VSubCategoryName, BIsActive) VALUES (@DairyID, 'Ice Cream', 1);
IF @DairyID IS NOT NULL AND NOT EXISTS (SELECT 1 FROM ars.SubCategory WHERE ICategoryID = @DairyID AND VSubCategoryName = 'Curd') INSERT INTO ars.SubCategory (ICategoryID, VSubCategoryName, BIsActive) VALUES (@DairyID, 'Curd', 1);
IF @DairyID IS NOT NULL AND NOT EXISTS (SELECT 1 FROM ars.SubCategory WHERE ICategoryID = @DairyID AND VSubCategoryName = 'Cheese') INSERT INTO ars.SubCategory (ICategoryID, VSubCategoryName, BIsActive) VALUES (@DairyID, 'Cheese', 1);
IF @DairyID IS NOT NULL AND NOT EXISTS (SELECT 1 FROM ars.SubCategory WHERE ICategoryID = @DairyID AND VSubCategoryName = 'Milk') INSERT INTO ars.SubCategory (ICategoryID, VSubCategoryName, BIsActive) VALUES (@DairyID, 'Milk', 1);
IF @DairyID IS NOT NULL AND NOT EXISTS (SELECT 1 FROM ars.SubCategory WHERE ICategoryID = @DairyID AND VSubCategoryName = 'Butter') INSERT INTO ars.SubCategory (ICategoryID, VSubCategoryName, BIsActive) VALUES (@DairyID, 'Butter', 1);
IF @DairyID IS NOT NULL AND NOT EXISTS (SELECT 1 FROM ars.SubCategory WHERE ICategoryID = @DairyID AND VSubCategoryName = 'Paneer') INSERT INTO ars.SubCategory (ICategoryID, VSubCategoryName, BIsActive) VALUES (@DairyID, 'Paneer', 1);

-- HOUSEHOLD
IF @HouseID IS NOT NULL AND NOT EXISTS (SELECT 1 FROM ars.SubCategory WHERE ICategoryID = @HouseID AND VSubCategoryName = 'Floor Cleaner') INSERT INTO ars.SubCategory (ICategoryID, VSubCategoryName, BIsActive) VALUES (@HouseID, 'Floor Cleaner', 1);
IF @HouseID IS NOT NULL AND NOT EXISTS (SELECT 1 FROM ars.SubCategory WHERE ICategoryID = @HouseID AND VSubCategoryName = 'Dishwash') INSERT INTO ars.SubCategory (ICategoryID, VSubCategoryName, BIsActive) VALUES (@HouseID, 'Dishwash', 1);
IF @HouseID IS NOT NULL AND NOT EXISTS (SELECT 1 FROM ars.SubCategory WHERE ICategoryID = @HouseID AND VSubCategoryName = 'Detergent') INSERT INTO ars.SubCategory (ICategoryID, VSubCategoryName, BIsActive) VALUES (@HouseID, 'Detergent', 1);
GO

-- 4. Create procedure to fetch SubCategories for dropdowns
IF OBJECT_ID('ars.SP_GetSubCategoriesByCategory') IS NOT NULL DROP PROCEDURE ars.SP_GetSubCategoriesByCategory;
GO
CREATE PROCEDURE ars.SP_GetSubCategoriesByCategory
    @ICategoryID INT
AS
BEGIN
    SET NOCOUNT ON;
    SELECT ISubCategoryID, VSubCategoryName, ICategoryID, BIsActive
    FROM ars.SubCategory
    WHERE ICategoryID = @ICategoryID AND BIsActive = 1
    ORDER BY VSubCategoryName;
END
GO

-- 5. Update Product Catalog SP to support SubCategory filtering
IF OBJECT_ID('ars.SP_GetProductsPaged') IS NOT NULL DROP PROCEDURE ars.SP_GetProductsPaged;
GO
CREATE PROCEDURE ars.SP_GetProductsPaged
    @PageNumber INT = 1,
    @PageSize INT = 8,
    @SearchTerm NVARCHAR(200) = NULL,
    @CategoryID INT = NULL,
    @SubCategoryID INT = NULL
AS
BEGIN
    SET NOCOUNT ON;
    DECLARE @Offset INT = (@PageNumber - 1) * @PageSize;

    SELECT p.IProductID, p.VProductName, p.VBrand, p.ICategoryID, c.VCategoryName, 
           p.ISubCategoryID, sc.VSubCategoryName, p.VSubCategory, p.VFlavor, p.VPackSize, 
           p.VUnit, p.DVDefaultUnitPrice, p.BIsActive, p.DTCreatedDate, p.DTUpdatedDate, 
           p.ICreatedBy, p.IUpdatedBy, COUNT(*) OVER() as TotalCount
    FROM ars.Product p
    LEFT JOIN ars.Category c ON p.ICategoryID = c.ICategoryID
    LEFT JOIN ars.SubCategory sc ON p.ISubCategoryID = sc.ISubCategoryID
    WHERE (@SearchTerm IS NULL OR p.VProductName LIKE '%' + @SearchTerm + '%' OR p.VBrand LIKE '%' + @SearchTerm + '%')
      AND (@CategoryID IS NULL OR p.ICategoryID = @CategoryID)
      AND (@SubCategoryID IS NULL OR p.ISubCategoryID = @SubCategoryID)
    ORDER BY p.VProductName
    OFFSET @Offset ROWS FETCH NEXT @PageSize ROWS ONLY;
END
GO

-- 6. Update GetProductById to fetch SubCategory fields
IF OBJECT_ID('ars.SP_GetProductById') IS NOT NULL DROP PROCEDURE ars.SP_GetProductById;
GO
CREATE PROCEDURE ars.SP_GetProductById
    @IProductID INT
AS
BEGIN
    SET NOCOUNT ON;
    SELECT p.IProductID, p.VProductName, p.VBrand, p.ICategoryID, c.VCategoryName, 
           p.ISubCategoryID, sc.VSubCategoryName,
           p.VSubCategory, p.VFlavor, p.VPackSize, p.VUnit, p.DVDefaultUnitPrice, 
           p.BIsActive, p.DTCreatedDate, p.DTUpdatedDate, p.ICreatedBy, p.IUpdatedBy 
    FROM ars.Product p
    LEFT JOIN ars.Category c ON p.ICategoryID = c.ICategoryID
    LEFT JOIN ars.SubCategory sc ON p.ISubCategoryID = sc.ISubCategoryID
    WHERE p.IProductID = @IProductID;
END
GO

-- 7. Update GetAllProducts to fetch SubCategory fields
IF OBJECT_ID('ars.SP_GetAllProducts') IS NOT NULL DROP PROCEDURE ars.SP_GetAllProducts;
GO
CREATE PROCEDURE ars.SP_GetAllProducts
AS
BEGIN
    SET NOCOUNT ON;
    SELECT p.IProductID, p.VProductName, p.VBrand, p.ICategoryID, c.VCategoryName, 
           p.ISubCategoryID, sc.VSubCategoryName,
           p.VSubCategory, p.VFlavor, p.VPackSize, p.VUnit, p.DVDefaultUnitPrice, 
           p.BIsActive, p.DTCreatedDate, p.DTUpdatedDate, p.ICreatedBy, p.IUpdatedBy 
    FROM ars.Product p
    LEFT JOIN ars.Category c ON p.ICategoryID = c.ICategoryID
    LEFT JOIN ars.SubCategory sc ON p.ISubCategoryID = sc.ISubCategoryID
    ORDER BY p.VProductName;
END
GO

-- 8. Update SP_CreateProduct to handle SubCategory ID
IF OBJECT_ID('ars.SP_CreateProduct') IS NOT NULL DROP PROCEDURE ars.SP_CreateProduct;
GO
CREATE PROCEDURE ars.SP_CreateProduct
    @VProductName NVARCHAR(200),
    @VBrand NVARCHAR(150),
    @ICategoryID INT = NULL,
    @ISubCategoryID INT = NULL,
    @VSubCategory NVARCHAR(150) = NULL,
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
        INSERT INTO ars.Product (VProductName, VBrand, ICategoryID, ISubCategoryID, VSubCategory, VFlavor, VPackSize, DVDefaultUnitPrice, VUnit, ICreatedBy, IUpdatedBy, DTCreatedDate, DTUpdatedDate, BIsActive)
        VALUES (@VProductName, @VBrand, @ICategoryID, @ISubCategoryID, @VSubCategory, @VFlavor, @VPackSize, @DVDefaultUnitPrice, @VUnit, @ICreatedBy, @IUpdatedBy, GETDATE(), GETDATE(), 1);
        
        SELECT SCOPE_IDENTITY();
    END TRY
    BEGIN CATCH
        THROW;
    END CATCH
END
GO

-- 9. Update SP_UpdateProduct to handle SubCategory ID
IF OBJECT_ID('ars.SP_UpdateProduct') IS NOT NULL DROP PROCEDURE ars.SP_UpdateProduct;
GO
CREATE PROCEDURE ars.SP_UpdateProduct
    @IProductID INT,
    @VProductName NVARCHAR(200),
    @VBrand NVARCHAR(150),
    @ICategoryID INT = NULL,
    @ISubCategoryID INT = NULL,
    @VSubCategory NVARCHAR(150) = NULL,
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
            ISubCategoryID = @ISubCategoryID,
            VSubCategory = @VSubCategory,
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
