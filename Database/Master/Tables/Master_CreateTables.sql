-- ============================================================
-- Master Tables — Prerequisites for SyncPoint Module
-- Database : Final
-- Server   : sathvik-k
-- ============================================================

-- ============================================================
-- 1. FacilityTypes
-- ============================================================
IF OBJECT_ID('dbo.FacilityTypes', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.FacilityTypes
    (
        Id          UNIQUEIDENTIFIER    NOT NULL CONSTRAINT PK_FacilityTypes PRIMARY KEY,
        Code        NVARCHAR(50)        NOT NULL,
        Description NVARCHAR(200)       NULL
    );
END
GO

-- ============================================================
-- 2. Facilities
-- ============================================================
IF OBJECT_ID('dbo.Facilities', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.Facilities
    (
        Id              UNIQUEIDENTIFIER    NOT NULL CONSTRAINT PK_Facilities PRIMARY KEY,
        Name            NVARCHAR(100)       NOT NULL,
        FacilityTypeId  UNIQUEIDENTIFIER    NOT NULL CONSTRAINT FK_Facilities_FacilityType REFERENCES dbo.FacilityTypes(Id)
    );

    CREATE NONCLUSTERED INDEX IX_Facilities_FacilityTypeId ON dbo.Facilities (FacilityTypeId);
END
GO

-- ============================================================
-- 3. Uoms
-- ============================================================
IF OBJECT_ID('dbo.Uoms', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.Uoms
    (
        Id          UNIQUEIDENTIFIER    NOT NULL CONSTRAINT PK_Uoms PRIMARY KEY,
        Code        NVARCHAR(20)        NOT NULL,
        Description NVARCHAR(200)       NULL
    );
END
GO

-- ============================================================
-- 4. Products
-- ============================================================
IF OBJECT_ID('dbo.Products', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.Products
    (
        Id              UNIQUEIDENTIFIER    NOT NULL CONSTRAINT PK_Products PRIMARY KEY,
        Sku             NVARCHAR(100)       NOT NULL,
        UomId           UNIQUEIDENTIFIER    NOT NULL CONSTRAINT FK_Products_Uom REFERENCES dbo.Uoms(Id),
        SafetyThreshold INT                 NOT NULL CONSTRAINT DF_Products_Safety DEFAULT 0
    );

    CREATE NONCLUSTERED INDEX IX_Products_UomId ON dbo.Products (UomId);
END
GO

-- ============================================================
-- 5. Suppliers
-- ============================================================
IF OBJECT_ID('dbo.Suppliers', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.Suppliers
    (
        Id      UNIQUEIDENTIFIER    NOT NULL CONSTRAINT PK_Suppliers PRIMARY KEY,
        Name    NVARCHAR(100)       NOT NULL,
        Status  NVARCHAR(20)        NOT NULL CONSTRAINT DF_Suppliers_Status DEFAULT 'Active',

        CONSTRAINT CK_Suppliers_Status CHECK (Status IN ('Active','Inactive'))
    );
END
GO

-- ============================================================
-- 6. Racks
-- ============================================================
IF OBJECT_ID('dbo.Racks', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.Racks
    (
        Id          UNIQUEIDENTIFIER    NOT NULL CONSTRAINT PK_Racks PRIMARY KEY,
        FacilityId  UNIQUEIDENTIFIER    NOT NULL CONSTRAINT FK_Racks_Facility REFERENCES dbo.Facilities(Id),
        Code        NVARCHAR(50)        NOT NULL
    );

    CREATE NONCLUSTERED INDEX IX_Racks_FacilityId ON dbo.Racks (FacilityId);
END
GO

-- ============================================================
-- 7. Bins
-- ============================================================
IF OBJECT_ID('dbo.Bins', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.Bins
    (
        Id          UNIQUEIDENTIFIER    NOT NULL CONSTRAINT PK_Bins PRIMARY KEY,
        RackId      UNIQUEIDENTIFIER    NOT NULL CONSTRAINT FK_Bins_Rack REFERENCES dbo.Racks(Id),
        Code        NVARCHAR(50)        NOT NULL,
        Capacity    DECIMAL(18,4)       NOT NULL CONSTRAINT DF_Bins_Capacity DEFAULT 0
    );

    CREATE NONCLUSTERED INDEX IX_Bins_RackId ON dbo.Bins (RackId);
END
GO

-- ============================================================
-- 8. BomHeader
-- ============================================================
IF OBJECT_ID('dbo.BomHeader', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.BomHeader
    (
        Id          UNIQUEIDENTIFIER    NOT NULL CONSTRAINT PK_BomHeader PRIMARY KEY,
        ParentId    UNIQUEIDENTIFIER    NOT NULL CONSTRAINT FK_BomHeader_Parent REFERENCES dbo.Products(Id)
    );

    CREATE NONCLUSTERED INDEX IX_BomHeader_ParentId ON dbo.BomHeader (ParentId);
END
GO

-- ============================================================
-- 9. BomComponents
-- ============================================================
IF OBJECT_ID('dbo.BomComponents', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.BomComponents
    (
        Id                  UNIQUEIDENTIFIER    NOT NULL CONSTRAINT PK_BomComponents PRIMARY KEY,
        BomId               UNIQUEIDENTIFIER    NOT NULL CONSTRAINT FK_BomComponents_Bom   REFERENCES dbo.BomHeader(Id),
        ChildId             UNIQUEIDENTIFIER    NOT NULL CONSTRAINT FK_BomComponents_Child REFERENCES dbo.Products(Id),
        QuantityRequired    DECIMAL(18,4)       NOT NULL
    );

    CREATE NONCLUSTERED INDEX IX_BomComponents_BomId   ON dbo.BomComponents (BomId);
    CREATE NONCLUSTERED INDEX IX_BomComponents_ChildId ON dbo.BomComponents (ChildId);
END
GO

-- ============================================================
-- 10. ReasonCodes
-- ============================================================
IF OBJECT_ID('dbo.ReasonCodes', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.ReasonCodes
    (
        Id          UNIQUEIDENTIFIER    NOT NULL CONSTRAINT PK_ReasonCodes PRIMARY KEY,
        Code        NVARCHAR(50)        NOT NULL,
        Description NVARCHAR(200)       NOT NULL
    );
END
GO
