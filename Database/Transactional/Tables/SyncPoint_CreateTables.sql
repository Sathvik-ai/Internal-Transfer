-- ============================================================
-- SyncPoint Module — SQL Table Creation Scripts
-- Database : Final
-- Server   : sathvik-k
-- ============================================================

-- ============================================================
-- 1. InternalTransferOrders
-- ============================================================
IF OBJECT_ID('dbo.InternalTransferOrders', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.InternalTransferOrders
    (
        Id                      UNIQUEIDENTIFIER    NOT NULL CONSTRAINT PK_InternalTransferOrders PRIMARY KEY,
        OrderNumber             NVARCHAR(50)        NOT NULL,
        SourceFacilityId        UNIQUEIDENTIFIER    NOT NULL CONSTRAINT FK_ITO_SourceFacility   REFERENCES dbo.Facilities(Id),
        DestinationFacilityId   UNIQUEIDENTIFIER    NOT NULL CONSTRAINT FK_ITO_DestFacility     REFERENCES dbo.Facilities(Id),
        Status                  NVARCHAR(30)        NOT NULL CONSTRAINT DF_ITO_Status DEFAULT 'Draft',
        PartialDispatchAllowed  BIT                 NOT NULL CONSTRAINT DF_ITO_Partial DEFAULT 0,
        CreatedDate             DATETIME2           NOT NULL CONSTRAINT DF_ITO_CreatedDate DEFAULT GETUTCDATE(),
        UpdatedDate             DATETIME2           NULL,

        CONSTRAINT CK_ITO_Status CHECK (Status IN ('Draft','Confirmed','PickGenerated','PickCompleted','Dispatched','Cancelled'))
    );

    CREATE NONCLUSTERED INDEX IX_ITO_SourceFacilityId      ON dbo.InternalTransferOrders (SourceFacilityId);
    CREATE NONCLUSTERED INDEX IX_ITO_DestinationFacilityId ON dbo.InternalTransferOrders (DestinationFacilityId);
    CREATE NONCLUSTERED INDEX IX_ITO_Status                ON dbo.InternalTransferOrders (Status);
END
GO

-- ============================================================
-- 2. InternalTransferOrderItems
-- ============================================================
IF OBJECT_ID('dbo.InternalTransferOrderItems', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.InternalTransferOrderItems
    (
        Id                  UNIQUEIDENTIFIER    NOT NULL CONSTRAINT PK_InternalTransferOrderItems PRIMARY KEY,
        TransferOrderId     UNIQUEIDENTIFIER    NOT NULL CONSTRAINT FK_ITOI_TransferOrder REFERENCES dbo.InternalTransferOrders(Id),
        ProductId           UNIQUEIDENTIFIER    NOT NULL CONSTRAINT FK_ITOI_Product       REFERENCES dbo.Products(Id),
        RequestedQty        DECIMAL(18,4)       NOT NULL,
        AllocatedQty        DECIMAL(18,4)       NOT NULL CONSTRAINT DF_ITOI_AllocatedQty DEFAULT 0,
        Status              NVARCHAR(30)        NOT NULL CONSTRAINT DF_ITOI_Status DEFAULT 'Pending',

        CONSTRAINT CK_ITOI_Status CHECK (Status IN ('Pending','Allocated','PartiallyAllocated','Completed'))
    );

    CREATE NONCLUSTERED INDEX IX_ITOI_TransferOrderId ON dbo.InternalTransferOrderItems (TransferOrderId);
    CREATE NONCLUSTERED INDEX IX_ITOI_ProductId       ON dbo.InternalTransferOrderItems (ProductId);
END
GO

-- ============================================================
-- 3. PickTasks
-- ============================================================
IF OBJECT_ID('dbo.PickTasks', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.PickTasks
    (
        Id                  UNIQUEIDENTIFIER    NOT NULL CONSTRAINT PK_PickTasks PRIMARY KEY,
        TransferOrderId     UNIQUEIDENTIFIER    NOT NULL CONSTRAINT FK_PT_TransferOrder REFERENCES dbo.InternalTransferOrders(Id),
        AssignedUserId      UNIQUEIDENTIFIER    NULL,
        Status              NVARCHAR(20)        NOT NULL CONSTRAINT DF_PT_Status DEFAULT 'Pending',
        CreatedDate         DATETIME2           NOT NULL CONSTRAINT DF_PT_CreatedDate DEFAULT GETUTCDATE(),

        CONSTRAINT CK_PT_Status CHECK (Status IN ('Pending','InProgress','Completed'))
    );

    CREATE NONCLUSTERED INDEX IX_PT_TransferOrderId ON dbo.PickTasks (TransferOrderId);
    CREATE NONCLUSTERED INDEX IX_PT_Status          ON dbo.PickTasks (Status);
END
GO

-- ============================================================
-- 4. PickTaskItems
-- ============================================================
IF OBJECT_ID('dbo.PickTaskItems', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.PickTaskItems
    (
        Id              UNIQUEIDENTIFIER    NOT NULL CONSTRAINT PK_PickTaskItems PRIMARY KEY,
        PickTaskId      UNIQUEIDENTIFIER    NOT NULL CONSTRAINT FK_PTI_PickTask  REFERENCES dbo.PickTasks(Id),
        ProductId       UNIQUEIDENTIFIER    NOT NULL CONSTRAINT FK_PTI_Product   REFERENCES dbo.Products(Id),
        BinId           UNIQUEIDENTIFIER    NOT NULL CONSTRAINT FK_PTI_Bin       REFERENCES dbo.Bins(Id),
        RackId          UNIQUEIDENTIFIER    NOT NULL CONSTRAINT FK_PTI_Rack      REFERENCES dbo.Racks(Id),
        LotNumber       NVARCHAR(50)        NOT NULL,
        RequiredQty     DECIMAL(18,4)       NOT NULL,
        AllocatedQty    DECIMAL(18,4)       NOT NULL CONSTRAINT DF_PTI_AllocatedQty DEFAULT 0,
        Status          NVARCHAR(20)        NOT NULL CONSTRAINT DF_PTI_Status DEFAULT 'Pending',

        CONSTRAINT CK_PTI_Status CHECK (Status IN ('Pending','Allocated','Completed'))
    );

    CREATE NONCLUSTERED INDEX IX_PTI_PickTaskId ON dbo.PickTaskItems (PickTaskId);
    CREATE NONCLUSTERED INDEX IX_PTI_ProductId  ON dbo.PickTaskItems (ProductId);
    CREATE NONCLUSTERED INDEX IX_PTI_BinId      ON dbo.PickTaskItems (BinId);
    CREATE NONCLUSTERED INDEX IX_PTI_RackId     ON dbo.PickTaskItems (RackId);
END
GO

-- ============================================================
-- 5. StockReservations
-- ============================================================
IF OBJECT_ID('dbo.StockReservations', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.StockReservations
    (
        Id              UNIQUEIDENTIFIER    NOT NULL CONSTRAINT PK_StockReservations PRIMARY KEY,
        ProductId       UNIQUEIDENTIFIER    NOT NULL CONSTRAINT FK_SR_Product REFERENCES dbo.Products(Id),
        BinId           UNIQUEIDENTIFIER    NOT NULL CONSTRAINT FK_SR_Bin     REFERENCES dbo.Bins(Id),
        LotNumber       NVARCHAR(50)        NOT NULL,
        ReservedQty     DECIMAL(18,4)       NOT NULL,
        ReferenceType   NVARCHAR(30)        NOT NULL CONSTRAINT DF_SR_ReferenceType DEFAULT 'Transfer',
        ReferenceId     UNIQUEIDENTIFIER    NOT NULL,
        CreatedDate     DATETIME2           NOT NULL CONSTRAINT DF_SR_CreatedDate DEFAULT GETUTCDATE(),

        CONSTRAINT CK_SR_ReferenceType CHECK (ReferenceType IN ('Transfer'))
    );

    CREATE NONCLUSTERED INDEX IX_SR_ProductId   ON dbo.StockReservations (ProductId);
    CREATE NONCLUSTERED INDEX IX_SR_BinId       ON dbo.StockReservations (BinId);
    CREATE NONCLUSTERED INDEX IX_SR_ReferenceId ON dbo.StockReservations (ReferenceId);
END
GO

-- ============================================================
-- 6. DispatchDetails
-- ============================================================
IF OBJECT_ID('dbo.DispatchDetails', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.DispatchDetails
    (
        Id                  UNIQUEIDENTIFIER    NOT NULL CONSTRAINT PK_DispatchDetails PRIMARY KEY,
        TransferOrderId     UNIQUEIDENTIFIER    NOT NULL CONSTRAINT FK_DD_TransferOrder REFERENCES dbo.InternalTransferOrders(Id),
        DispatchNumber      NVARCHAR(50)        NOT NULL,
        DispatchDate        DATETIME2           NOT NULL CONSTRAINT DF_DD_DispatchDate DEFAULT GETUTCDATE(),
        Status              NVARCHAR(20)        NOT NULL CONSTRAINT DF_DD_Status DEFAULT 'Draft',

        CONSTRAINT CK_DD_Status CHECK (Status IN ('Draft','Dispatched'))
    );

    CREATE NONCLUSTERED INDEX IX_DD_TransferOrderId ON dbo.DispatchDetails (TransferOrderId);
END
GO

-- ============================================================
-- 7. StockLedger  (referenced by allocation engine)
-- ============================================================
IF OBJECT_ID('dbo.StockLedger', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.StockLedger
    (
        Id              UNIQUEIDENTIFIER    NOT NULL CONSTRAINT PK_StockLedger PRIMARY KEY,
        ProductId       UNIQUEIDENTIFIER    NOT NULL CONSTRAINT FK_SL_Product REFERENCES dbo.Products(Id),
        BinId           UNIQUEIDENTIFIER    NOT NULL CONSTRAINT FK_SL_Bin     REFERENCES dbo.Bins(Id),
        RackId          UNIQUEIDENTIFIER    NOT NULL CONSTRAINT FK_SL_Rack    REFERENCES dbo.Racks(Id),
        LotNumber       NVARCHAR(50)        NOT NULL,
        AvailableQty    DECIMAL(18,4)       NOT NULL CONSTRAINT DF_SL_Available DEFAULT 0,
        ReservedQty     DECIMAL(18,4)       NOT NULL CONSTRAINT DF_SL_Reserved  DEFAULT 0,
        LockedQty       DECIMAL(18,4)       NOT NULL CONSTRAINT DF_SL_Locked    DEFAULT 0,
        IsExpired       BIT                 NOT NULL CONSTRAINT DF_SL_Expired   DEFAULT 0,
        IsRecalled      BIT                 NOT NULL CONSTRAINT DF_SL_Recalled  DEFAULT 0,
        IsDamaged       BIT                 NOT NULL CONSTRAINT DF_SL_Damaged   DEFAULT 0
    );

    CREATE NONCLUSTERED INDEX IX_SL_ProductId ON dbo.StockLedger (ProductId);
    CREATE NONCLUSTERED INDEX IX_SL_BinId     ON dbo.StockLedger (BinId);
    CREATE NONCLUSTERED INDEX IX_SL_RackId    ON dbo.StockLedger (RackId);
END
GO

-- ============================================================
-- 8. StockTransactions  (TRANSFER_OUT audit trail)
-- ============================================================
IF OBJECT_ID('dbo.StockTransactions', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.StockTransactions
    (
        Id                  UNIQUEIDENTIFIER    NOT NULL CONSTRAINT PK_StockTransactions PRIMARY KEY,
        ProductId           UNIQUEIDENTIFIER    NOT NULL CONSTRAINT FK_ST_Product REFERENCES dbo.Products(Id),
        BinId               UNIQUEIDENTIFIER    NOT NULL CONSTRAINT FK_ST_Bin     REFERENCES dbo.Bins(Id),
        LotNumber           NVARCHAR(50)        NOT NULL,
        Quantity            DECIMAL(18,4)       NOT NULL,
        TransactionType     NVARCHAR(30)        NOT NULL,
        ReferenceId         UNIQUEIDENTIFIER    NOT NULL,
        TransactionDate     DATETIME2           NOT NULL CONSTRAINT DF_ST_Date DEFAULT GETUTCDATE(),

        CONSTRAINT CK_ST_TransactionType CHECK (TransactionType IN ('TRANSFER_OUT','TRANSFER_IN','ADJUSTMENT','GRN'))
    );

    CREATE NONCLUSTERED INDEX IX_ST_ProductId       ON dbo.StockTransactions (ProductId);
    CREATE NONCLUSTERED INDEX IX_ST_BinId           ON dbo.StockTransactions (BinId);
    CREATE NONCLUSTERED INDEX IX_ST_ReferenceId     ON dbo.StockTransactions (ReferenceId);
    CREATE NONCLUSTERED INDEX IX_ST_TransactionType ON dbo.StockTransactions (TransactionType);
END
GO
