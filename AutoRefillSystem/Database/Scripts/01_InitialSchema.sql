USE BasicTraining;

IF NOT EXISTS (SELECT * FROM sys.schemas WHERE name = 'ars')
BEGIN
    EXEC('CREATE SCHEMA ars');
END
GO

-- TABLE 1: ADMIN
CREATE TABLE ars.Admin
(
    IAdminID INT IDENTITY(1,1) PRIMARY KEY,
	VFirstName NVARCHAR(150) NOT NULL,
    VLastName NVARCHAR(150) NOT NULL,
	VEmail NVARCHAR(200) NOT NULL UNIQUE,
	VPasswordHash NVARCHAR(256) NOT NULL,
	BIsActive BIT NOT NULL DEFAULT 1,
	DTCreatedDate DATETIME NOT NULL DEFAULT GETDATE(),
);




-- TABLE 2: SHOP
CREATE TABLE ars.Shop
(
    IShopID INT IDENTITY(1,1) PRIMARY KEY,
    VShopName NVARCHAR(200) NOT NULL,
    VOwnerName NVARCHAR(150) NOT NULL,
    VAddress NVARCHAR(500) NULL,
    VCity NVARCHAR(100) NULL,
    VPhone NVARCHAR(20) NULL,
    VGSTNumber NVARCHAR(20) NULL,
	DTCreatedDate DATETIME NOT NULL DEFAULT GETDATE(),
    DTUpdatedDate DATETIME NOT NULL DEFAULT GETDATE(),
	BIsActive BIT NOT NULL DEFAULT 1
);




-- TABLE 3: MASTERPRODUCT
CREATE TABLE ars.Product
(
    IProductID INT IDENTITY(1,1) PRIMARY KEY,

    VProductName NVARCHAR(200) NOT NULL,
    VBrand NVARCHAR(100) NULL,
    VCategory NVARCHAR(100) NULL,
    VSubCategory NVARCHAR(100) NULL,
    VFlavor NVARCHAR(100) NULL,
    VPackSize NVARCHAR(50) NULL,

    VUnit NVARCHAR(30) NOT NULL DEFAULT 'Packet',

    BIsActive BIT NOT NULL DEFAULT 1,

    DTCreatedDate DATETIME NOT NULL DEFAULT GETDATE(),
    DTUpdatedDate DATETIME NOT NULL DEFAULT GETDATE(),

    ICreatedBy INT NOT NULL,
    IUpdatedBy INT NOT NULL,

    CONSTRAINT FK_Product_CreatedBy
        FOREIGN KEY (ICreatedBy) REFERENCES ars.Admin(IAdminID),

    CONSTRAINT FK_Product_UpdatedBy
        FOREIGN KEY (IUpdatedBy) REFERENCES ars.Admin(IAdminID)
);





-- TABLE 4: SHOPPRODUCT (CENTRAL TABLE)
CREATE TABLE ars.ShopProduct
(
    IShopProductID INT IDENTITY(1,1) PRIMARY KEY,

    IShopID INT NOT NULL,
    IProductID INT NOT NULL,

    DCurrentStock DECIMAL(10,2) NOT NULL DEFAULT 0,

    DCostPrice DECIMAL(10,2) NULL,
    DSellingPrice DECIMAL(10,2) NULL,

    ILeadTimeDays INT NOT NULL DEFAULT 2,
    IMOQ INT NOT NULL DEFAULT 1,
    ICoverageDays INT NOT NULL DEFAULT 7,

    DReorderPoint DECIMAL(10,2) NOT NULL DEFAULT 0,
    DSafetyStock DECIMAL(10,2) NOT NULL DEFAULT 0,
    DManualReorderPoint DECIMAL(10,2) NULL,

    BIsActive BIT NOT NULL DEFAULT 1,

    DTCreatedDate DATETIME NOT NULL DEFAULT GETDATE(),
    DTUpdatedDate DATETIME NULL,

    CONSTRAINT FK_ShopProduct_Shop
        FOREIGN KEY (IShopID) REFERENCES ars.Shop(IShopID),

    CONSTRAINT FK_ShopProduct_Product
        FOREIGN KEY (IProductID) REFERENCES ars.Product(IProductID),

    CONSTRAINT UQ_ShopProduct UNIQUE (IShopID, IProductID),

    CONSTRAINT CK_ShopProduct_CurrentStock CHECK (DCurrentStock >= 0)
);





-- TABLE 5: CONSUMER
CREATE TABLE ars.Consumer
(
    IConsumerID INT IDENTITY(1,1) PRIMARY KEY,

    IShopID INT NOT NULL,

    VFirstName NVARCHAR(150) NOT NULL,
    VLastName NVARCHAR(150) NULL,

    VPhone NVARCHAR(20) NULL,

    BIsRegular BIT NOT NULL DEFAULT 0,

    VNotes NVARCHAR(300) NULL,

    DTCreatedDate DATETIME NOT NULL DEFAULT GETDATE(),

    VCreatedBy NVARCHAR(100) NULL,

    CONSTRAINT FK_Consumer_Shop
        FOREIGN KEY (IShopID) REFERENCES ars.Shop(IShopID)
);





-- TABLE 6: STOCKIN
CREATE TABLE ars.StockIn
(
    IStockInID INT IDENTITY(1,1) PRIMARY KEY,

    IShopProductID INT NOT NULL,
    IShopID INT NOT NULL,  -- Denormalised for fast queries

    DQuantity DECIMAL(10,2) NOT NULL,

    DCostPrice DECIMAL(10,2) NULL,

    DStockInDate DATE NOT NULL DEFAULT GETDATE(),

    DTEntryDateTime DATETIME NOT NULL DEFAULT GETDATE(),

    VNotes NVARCHAR(300) NULL,

    DTCreatedDate DATETIME NOT NULL DEFAULT GETDATE(),

    CONSTRAINT FK_StockIn_ShopProduct
        FOREIGN KEY (IShopProductID) REFERENCES ars.ShopProduct(IShopProductID),

    CONSTRAINT FK_StockIn_Shop
        FOREIGN KEY (IShopID) REFERENCES ars.Shop(IShopID),

    CONSTRAINT CK_StockIn_Quantity CHECK (DQuantity > 0)
);






-- TABLE 7: SALETRANSACTION (MOST IMPORTANT)
CREATE TABLE ars.SaleTransaction
(
    ISaleID BIGINT IDENTITY(1,1) PRIMARY KEY,

    IShopProductID INT NOT NULL,
    IShopID INT NOT NULL, -- Denormalised

    IConsumerID INT NULL,

    DQuantitySold DECIMAL(10,2) NOT NULL,

    DSaleDate DATE NOT NULL,

    DTEntryDateTime DATETIME NOT NULL DEFAULT GETDATE(),

    IDayOfWeek TINYINT NOT NULL,
    IWeekNumber TINYINT NOT NULL,

    DUnitPrice DECIMAL(10,2) NULL,

    DStockAfterSale DECIMAL(10,2) NOT NULL,

    VNotes NVARCHAR(200) NULL,

    DTCreatedDate DATETIME NOT NULL DEFAULT GETDATE(),

    CONSTRAINT FK_SaleTransaction_ShopProduct
        FOREIGN KEY (IShopProductID) REFERENCES ars.ShopProduct(IShopProductID),

    CONSTRAINT FK_SaleTransaction_Shop
        FOREIGN KEY (IShopID) REFERENCES ars.Shop(IShopID),

    CONSTRAINT FK_SaleTransaction_Consumer
        FOREIGN KEY (IConsumerID) REFERENCES ars.Consumer(IConsumerID),

    CONSTRAINT CK_SaleTransaction_Quantity CHECK (DQuantitySold > 0),

    CONSTRAINT CK_SaleTransaction_DayOfWeek CHECK (IDayOfWeek BETWEEN 1 AND 7),

    CONSTRAINT CK_SaleTransaction_WeekNumber CHECK (IWeekNumber BETWEEN 1 AND 53)
);









-- TABLE 8: PRODUCTMETRICS (CACHE LAYER)
CREATE TABLE ars.ProductMetrics
(
    IMetricID INT IDENTITY(1,1) PRIMARY KEY,

    IShopProductID INT NOT NULL,
    IShopID INT NOT NULL,

    DDAS_30 DECIMAL(10,4) NOT NULL DEFAULT 0,
    DDAS_7 DECIMAL(10,4) NOT NULL DEFAULT 0,

    DStdDev_30 DECIMAL(10,4) NOT NULL DEFAULT 0,

    DTotalSold_30 DECIMAL(10,2) NOT NULL DEFAULT 0,
    DTotalSold_7 DECIMAL(10,2) NOT NULL DEFAULT 0,

    IStockoutDays_30 INT NOT NULL DEFAULT 0,

    VVelocityClass CHAR(1) NOT NULL DEFAULT 'C',

    DForecastedDAS DECIMAL(10,4) NULL,

    IDataDaysAvailable INT NOT NULL DEFAULT 0,

    DTLastCalculated DATETIME NOT NULL DEFAULT GETDATE(),

    DTUpdatedDate DATETIME NULL,

    CONSTRAINT FK_ProductMetrics_ShopProduct
        FOREIGN KEY (IShopProductID) REFERENCES ars.ShopProduct(IShopProductID),

    CONSTRAINT FK_ProductMetrics_Shop
        FOREIGN KEY (IShopID) REFERENCES ars.Shop(IShopID),

    CONSTRAINT UQ_ProductMetrics UNIQUE (IShopProductID),

    CONSTRAINT CK_ProductMetrics_VelocityClass
        CHECK (VVelocityClass IN ('A','B','C'))
);







-- TABLE 9: PURCHASEORDER
CREATE TABLE ars.PurchaseOrder
(
    IPOID INT IDENTITY(1,1) PRIMARY KEY,

    IShopID INT NOT NULL,

    VStatus NVARCHAR(20) NOT NULL DEFAULT 'Draft',

    DTGeneratedDate DATETIME NOT NULL DEFAULT GETDATE(),

    DTApprovedDate DATETIME NULL,

    DTotalAmount DECIMAL(12,2) NULL,

    VNotes NVARCHAR(500) NULL,

    VGeneratedBy NVARCHAR(20) NOT NULL DEFAULT 'System',

    DTCreatedDate DATETIME NOT NULL DEFAULT GETDATE(),

    VCreatedBy NVARCHAR(100) NULL,

    CONSTRAINT FK_PurchaseOrder_Shop
        FOREIGN KEY (IShopID) REFERENCES ars.Shop(IShopID),

    CONSTRAINT CK_PurchaseOrder_Status
        CHECK (VStatus IN ('Draft','Approved','Cancelled'))
);








-- TABLE 10: PURCHASEORDERITEM
CREATE TABLE ars.PurchaseOrderItem
(
    IPOItemID INT IDENTITY(1,1) PRIMARY KEY,

    IPOID INT NOT NULL,

    IProductID INT NOT NULL,
    IShopProductID INT NOT NULL,

    DCurrentStockSnapshot DECIMAL(10,2) NULL,
    DReorderPointSnapshot DECIMAL(10,2) NULL,
    DDAS_Snapshot DECIMAL(10,4) NULL,

    ISuggestedQty INT NOT NULL,
    IFinalQty INT NULL,

    DEstimatedCost DECIMAL(10,2) NULL,

    VReasonTriggered NVARCHAR(100) NULL,

    DTCreatedDate DATETIME NOT NULL DEFAULT GETDATE(),

    CONSTRAINT FK_POItem_PO
        FOREIGN KEY (IPOID) REFERENCES ars.PurchaseOrder(IPOID),

    CONSTRAINT FK_POItem_Product
        FOREIGN KEY (IProductID) REFERENCES ars.Product(IProductID),

    CONSTRAINT FK_POItem_ShopProduct
        FOREIGN KEY (IShopProductID) REFERENCES ars.ShopProduct(IShopProductID),

    CONSTRAINT CK_POItem_SuggestedQty CHECK (ISuggestedQty > 0),

    CONSTRAINT CK_POItem_FinalQty CHECK (IFinalQty IS NULL OR IFinalQty > 0)
);
PRINT 'Database Schema Created Successfully!'