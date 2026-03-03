namespace Nalashaa.WarehouseManagement.Infrastructure.Constants;

public static class SqlConstants
{
    // FacilityTypes
    public const string FacilityType_Insert = "INSERT INTO [Master].[FacilityTypes] (Id, Name, Description) VALUES (@Id, @Name, @Description)";
    public const string FacilityType_Update = "UPDATE [Master].[FacilityTypes] SET Name = @Name, Description = @Description WHERE Id = @Id";

    // Facilities
    public const string Facility_Insert = "INSERT INTO [Master].[Facilities] (Id, Name, Code, CompanyId, FacilityTypeId, State, Country, Status) VALUES (@Id, @Name, @Code, @CompanyId, @FacilityTypeId, @State, @Country, @Status)";
    public const string Facility_Update = "UPDATE [Master].[Facilities] SET Name = @Name, Code = @Code, CompanyId = @CompanyId, FacilityTypeId = @FacilityTypeId, State = @State, Country = @Country, Status = @Status WHERE Id = @Id";

    public const string Facility_GetByType = @"
        SELECT f.Id, f.Name, f.Code, f.FacilityTypeId, f.State, f.Country, f.Status
        FROM   [Master].[Facilities] f
        INNER JOIN [Master].[FacilityTypes] ft ON f.FacilityTypeId = ft.Id
        WHERE  ft.Name = @Type";

    // Uoms
    public const string Uom_Insert = "INSERT INTO [Master].[Uoms] (Id, Code, Description) VALUES (@Id, @Code, @Description)";
    public const string Uom_Update = "UPDATE [Master].[Uoms] SET Code = @Code, Description = @Description WHERE Id = @Id";

    // Products
    public const string Product_Insert = "INSERT INTO [Master].[Products] (Id, Sku, Name, Category, UomId, FdaCompliance, LotTracked, Serialized, ReorderLevel, SafetyStock, MaxStockLevel, LeadTimeDays, PreferredSupplierId, UnitPrice) VALUES (@Id, @Sku, @Name, @Category, @UomId, @FdaCompliance, @LotTracked, @Serialized, @ReorderLevel, @SafetyStock, @MaxStockLevel, @LeadTimeDays, @PreferredSupplierId, @UnitPrice)";
    public const string Product_Update = "UPDATE [Master].[Products] SET Sku = @Sku, Name = @Name, Category = @Category, UomId = @UomId, FdaCompliance = @FdaCompliance, LotTracked = @LotTracked, Serialized = @Serialized, ReorderLevel = @ReorderLevel, SafetyStock = @SafetyStock, MaxStockLevel = @MaxStockLevel, LeadTimeDays = @LeadTimeDays, PreferredSupplierId = @PreferredSupplierId, UnitPrice = @UnitPrice WHERE Id = @Id";

    public const string Product_GetByCode = @"
        SELECT Id, Sku, Name, Category, UomId, FdaCompliance, LotTracked, Serialized,
               ReorderLevel, SafetyStock, MaxStockLevel, LeadTimeDays, PreferredSupplierId, UnitPrice
        FROM   [Master].[Products]
        WHERE  Sku = @Code";

    public const string Product_Search = @"
        SELECT p.Id, p.Sku, p.Name, p.Category, p.UomId
        FROM   [Master].[Products] p
        WHERE  p.Sku LIKE @Search";

    // Suppliers
    public const string Supplier_Insert = "INSERT INTO [Master].[Suppliers] (Id, Code, Name, FdaRegistered, ContactEmail, LeadTimeDays, QualityRating, Status) VALUES (@Id, @Code, @Name, @FdaRegistered, @ContactEmail, @LeadTimeDays, @QualityRating, @Status)";
    public const string Supplier_Update = "UPDATE [Master].[Suppliers] SET Code = @Code, Name = @Name, FdaRegistered = @FdaRegistered, ContactEmail = @ContactEmail, LeadTimeDays = @LeadTimeDays, QualityRating = @QualityRating, Status = @Status WHERE Id = @Id";

    // Racks
    public const string Rack_Insert = "INSERT INTO [Master].[Racks] (Id, FacilityId, Code) VALUES (@Id, @FacilityId, @Code)";
    public const string Rack_Update = "UPDATE [Master].[Racks] SET FacilityId = @FacilityId, Code = @Code WHERE Id = @Id";

    // Bins
    public const string Bin_Insert = "INSERT INTO [Master].[Bins] (Id, RackId, Code, Capacity) VALUES (@Id, @RackId, @Code, @Capacity)";
    public const string Bin_Update = "UPDATE [Master].[Bins] SET RackId = @RackId, Code = @Code, Capacity = @Capacity WHERE Id = @Id";

    // BomHeader
    public const string BomHeader_Insert = "INSERT INTO [Master].[BomHeader] (Id, BOM_Code, Finished_Good, Revision, Effective_Date, Status) VALUES (@Id, @BOM_Code, @Finished_Good, @Revision, @Effective_Date, @Status)";
    public const string BomHeader_Update = "UPDATE [Master].[BomHeader] SET BOM_Code = @BOM_Code, Finished_Good = @Finished_Good, Revision = @Revision, Effective_Date = @Effective_Date, Status = @Status WHERE Id = @Id";

    // BomComponents
    public const string BomComponent_Insert = "INSERT INTO [Master].[BomComponents] (Id, BomHeaderId, ComponentProductId, Qty_per_Unit, Scrap_Percentage, IsCritical) VALUES (@Id, @BomHeaderId, @ComponentProductId, @Qty_per_Unit, @Scrap_Percentage, @IsCritical)";
    public const string BomComponent_Update = "UPDATE [Master].[BomComponents] SET BomHeaderId = @BomHeaderId, ComponentProductId = @ComponentProductId, Qty_per_Unit = @Qty_per_Unit, Scrap_Percentage = @Scrap_Percentage, IsCritical = @IsCritical WHERE Id = @Id";
    public const string BomComponent_GetByBomHeaderId = @"
        SELECT bc.*, p.Sku AS Material_ID, p.Name AS Material_Name, u.Code AS UOM
        FROM   [Master].[BomComponents] bc
        JOIN   [Master].[Products] p ON bc.ComponentProductId = p.Id
        LEFT JOIN [Master].[Uoms]  u ON p.UomId = u.Id
        WHERE  bc.BomHeaderId = @BomHeaderId";

    // ReasonCodes
    public const string ReasonCode_Insert = "INSERT INTO [Master].[ReasonCodes] (Id, Code, Description) VALUES (@Id, @Code, @Description)";
    public const string ReasonCode_Update = "UPDATE [Master].[ReasonCodes] SET Code = @Code, Description = @Description WHERE Id = @Id";

    // ?? InternalTransferOrders ????????????????????????????????????????????????
    public const string Transfer_GetAll = @"
        SELECT Id, OrderNumber, SourceFacilityId, DestinationFacilityId, Status,
               PartialDispatchAllowed, CreatedDate, UpdatedDate
        FROM   InternalTransferOrders
        ORDER  BY CreatedDate DESC";

    public const string Transfer_GetAllSummary = @"
        SELECT o.Id,
               o.OrderNumber,
               o.Status,
               COUNT(i.Id) AS TotalProducts
        FROM   InternalTransferOrders o
        LEFT   JOIN InternalTransferOrderItems i ON i.TransferOrderId = o.Id
        GROUP  BY o.Id, o.OrderNumber, o.Status
        ORDER  BY o.Id";

    public const string Transfer_GetById = @"
        SELECT Id, OrderNumber, SourceFacilityId, DestinationFacilityId, Status,
               PartialDispatchAllowed, CreatedDate, UpdatedDate
        FROM   InternalTransferOrders
        WHERE  Id = @Id";

    public const string Transfer_Insert = @"
        INSERT INTO InternalTransferOrders
               (Id, OrderNumber, SourceFacilityId, DestinationFacilityId,
                Status, PartialDispatchAllowed, CreatedDate)
        VALUES (@Id, @OrderNumber, @SourceFacilityId, @DestinationFacilityId,
                @Status, @PartialDispatchAllowed, @CreatedDate)";

    public const string Transfer_UpdateStatus = @"
        UPDATE InternalTransferOrders
        SET    Status = @Status, UpdatedDate = GETUTCDATE()
        WHERE  Id = @Id";

    // ?? InternalTransferOrderItems ????????????????????????????????????????????
    public const string TransferItem_GetByOrderId = @"
        SELECT Id, TransferOrderId, ProductId, RequestedQty, AllocatedQty, Status
        FROM   InternalTransferOrderItems
        WHERE  TransferOrderId = @TransferOrderId";

    public const string TransferItem_Insert = @"
        INSERT INTO InternalTransferOrderItems
               (Id, TransferOrderId, ProductId, RequestedQty, AllocatedQty, Status)
        VALUES (@Id, @TransferOrderId, @ProductId, @RequestedQty, @AllocatedQty, @Status)";

    public const string TransferItem_UpdateAllocated = @"
        UPDATE InternalTransferOrderItems
        SET    AllocatedQty = @AllocatedQty, Status = @Status
        WHERE  Id = @Id";

    // ?? Stock Ledger (available stock query) ??????????????????????????????????
    public const string Stock_GetEligibleByProduct = @"
        SELECT sl.Id, sl.ProductId, sl.BinId, sl.RackId, sl.LotNumber,
               sl.AvailableQty, sl.ReservedQty, sl.LockedQty,
               sl.IsExpired, sl.IsRecalled, sl.IsDamaged
        FROM   StockLedger sl
        WHERE  sl.ProductId    = @ProductId
          AND  sl.IsExpired    = 0
          AND  sl.IsRecalled   = 0
          AND  sl.IsDamaged    = 0
          AND  (sl.AvailableQty - sl.ReservedQty - sl.LockedQty) > 0
        ORDER  BY (sl.AvailableQty - sl.ReservedQty - sl.LockedQty) ASC";

    /// <summary>
    /// FEFO: eligible stock ordered by lot expiry ascending (oldest lot first).
    /// StockLedger has no ExpiryDate column — we proxy via LotNumber ASC which
    /// matches the FEFO seeding convention (earlier lots have earlier lot codes).
    /// Replace ORDER BY with a real ExpiryDate column if one is added later.
    /// </summary>
    public const string Stock_GetEligibleByProductFefo = @"
        SELECT sl.Id, sl.ProductId, sl.BinId, sl.RackId, sl.LotNumber,
               sl.AvailableQty, sl.ReservedQty, sl.LockedQty,
               sl.IsExpired, sl.IsRecalled, sl.IsDamaged
        FROM   StockLedger sl
        WHERE  sl.ProductId    = @ProductId
          AND  sl.IsExpired    = 0
          AND  sl.IsRecalled   = 0
          AND  sl.IsDamaged    = 0
          AND  (sl.AvailableQty - sl.ReservedQty - sl.LockedQty) > 0
        ORDER  BY sl.LotNumber ASC,
                  (sl.AvailableQty - sl.ReservedQty - sl.LockedQty) ASC";

    public const string Stock_LockQty = @"
        UPDATE StockLedger
        SET    LockedQty = LockedQty + @Qty
        WHERE  ProductId  = @ProductId
          AND  BinId      = @BinId
          AND  LotNumber  = @LotNumber";

    public const string Stock_UnlockQty = @"
        UPDATE StockLedger
        SET    LockedQty = LockedQty - @Qty
        WHERE  ProductId  = @ProductId
          AND  BinId      = @BinId
          AND  LotNumber  = @LotNumber";

    public const string Stock_Reduce = @"
        UPDATE StockLedger
        SET    AvailableQty = AvailableQty - @Qty,
               ReservedQty  = CASE WHEN ReservedQty  >= @Qty THEN ReservedQty  - @Qty ELSE 0 END
        WHERE  ProductId  = @ProductId
          AND  BinId      = @BinId
          AND  LotNumber  = @LotNumber";

    // ?? StockTransactions ?????????????????????????????????????????????????????
    public const string StockTransaction_Insert = @"
        INSERT INTO StockTransactions
               (Id, ProductId, BinId, LotNumber, Quantity,
                TransactionType, ReferenceId, TransactionDate)
        VALUES (@Id, @ProductId, @BinId, @LotNumber, @Quantity,
                @TransactionType, @ReferenceId, @TransactionDate)";

    // ?? BOM Explosion (recursive CTE) — updated for new Master schema ?????????
    public const string Bom_ExplodeByProduct = @"
        WITH BomTree AS
        (
            SELECT bc.ComponentProductId                                AS ProductId,
                   p.Sku,
                   CAST(bc.Qty_per_Unit AS DECIMAL(18,4))               AS QuantityRequired,
                   1                                                    AS Level
            FROM   [Master].[BomHeader]     bh
            JOIN   [Master].[BomComponents] bc  ON bc.BomHeaderId    = bh.Id
            JOIN   [Master].[Products]      p   ON p.Id              = bc.ComponentProductId
            WHERE  bh.Finished_Good = @ProductId
              AND  bh.Status        = 'Active'

            UNION ALL

            SELECT bc2.ComponentProductId,
                   p2.Sku,
                   CAST(bt.QuantityRequired * bc2.Qty_per_Unit AS DECIMAL(18,4)),
                   bt.Level + 1
            FROM   BomTree                  bt
            JOIN   [Master].[BomHeader]     bh2 ON bh2.Finished_Good = bt.ProductId
                                                AND bh2.Status        = 'Active'
            JOIN   [Master].[BomComponents] bc2 ON bc2.BomHeaderId   = bh2.Id
            JOIN   [Master].[Products]      p2  ON p2.Id             = bc2.ComponentProductId
        )
        SELECT ProductId, Sku, QuantityRequired, Level
        FROM   BomTree
        OPTION (MAXRECURSION 20)";

    // ?? PickTasks ?????????????????????????????????????????????????????????????
    public const string PickTask_GetById = @"
        SELECT Id, TransferOrderId, AssignedUserId, Status, CreatedDate
        FROM   PickTasks
        WHERE  Id = @Id";

    public const string PickTask_GetByTransferOrderId = @"
        SELECT Id, TransferOrderId, AssignedUserId, Status, CreatedDate
        FROM   PickTasks
        WHERE  TransferOrderId = @TransferOrderId";

    public const string PickTask_Insert = @"
        INSERT INTO PickTasks (Id, TransferOrderId, AssignedUserId, Status, CreatedDate)
        VALUES (@Id, @TransferOrderId, @AssignedUserId, @Status, @CreatedDate)";

    public const string PickTask_UpdateStatus = @"
        UPDATE PickTasks SET Status = @Status WHERE Id = @Id";

    // ?? PickTaskItems ?????????????????????????????????????????????????????????
    public const string PickTaskItem_GetByPickTaskId = @"
        SELECT Id, PickTaskId, ProductId, BinId, RackId, LotNumber,
               RequiredQty, AllocatedQty, Status
        FROM   PickTaskItems
        WHERE  PickTaskId = @PickTaskId";

    public const string PickTaskItem_GetById = @"
        SELECT Id, PickTaskId, ProductId, BinId, RackId, LotNumber,
               RequiredQty, AllocatedQty, Status
        FROM   PickTaskItems
        WHERE  Id = @Id";

    public const string PickTaskItem_Insert = @"
        INSERT INTO PickTaskItems
               (Id, PickTaskId, ProductId, BinId, RackId, LotNumber,
                RequiredQty, AllocatedQty, Status)
        VALUES (@Id, @PickTaskId, @ProductId, @BinId, @RackId, @LotNumber,
                @RequiredQty, @AllocatedQty, @Status)";

    public const string PickTaskItem_UpdateStatus = @"
        UPDATE PickTaskItems SET Status = @Status WHERE Id = @Id";

    public const string PickTaskItem_GetByMatch = @"
        SELECT Id, PickTaskId, ProductId, BinId, RackId, LotNumber,
               RequiredQty, AllocatedQty, Status
        FROM   PickTaskItems
        WHERE  PickTaskId = @PickTaskId
          AND  ProductId  = @ProductId
          AND  BinId      = @BinId
          AND  LotNumber  = @LotNumber";

    public const string PickTaskItem_GetByProductAndLot = @"
        SELECT Id, PickTaskId, ProductId, BinId, RackId, LotNumber,
               RequiredQty, AllocatedQty, Status
        FROM   PickTaskItems
        WHERE  PickTaskId = @PickTaskId
          AND  ProductId  = @ProductId
          AND  LotNumber  = @LotNumber";

    // ?? StockReservations ?????????????????????????????????????????????????????
    public const string Reservation_GetByReferenceId = @"
        SELECT Id, ProductId, BinId, LotNumber, ReservedQty,
               ReferenceType, ReferenceId, CreatedDate
        FROM   StockReservations
        WHERE  ReferenceId = @ReferenceId";

    public const string Reservation_Insert = @"
        INSERT INTO StockReservations
               (Id, ProductId, BinId, LotNumber, ReservedQty,
                ReferenceType, ReferenceId, CreatedDate)
        VALUES (@Id, @ProductId, @BinId, @LotNumber, @ReservedQty,
                @ReferenceType, @ReferenceId, @CreatedDate)";

    public const string Reservation_DeleteByReferenceId = @"
        DELETE FROM StockReservations WHERE ReferenceId = @ReferenceId";

    public const string Reservation_GetTotalReservedQty = @"
        SELECT ISNULL(SUM(ReservedQty), 0)
        FROM   StockReservations
        WHERE  ProductId  = @ProductId
          AND  BinId      = @BinId
          AND  LotNumber  = @LotNumber";

    // ?? DispatchDetails ???????????????????????????????????????????????????????
    public const string Dispatch_GetByTransferOrderId = @"
        SELECT Id, TransferOrderId, DispatchNumber, DispatchDate, Status
        FROM   DispatchDetails
        WHERE  TransferOrderId = @TransferOrderId";

    public const string Dispatch_Insert = @"
        INSERT INTO DispatchDetails
               (Id, TransferOrderId, DispatchNumber, DispatchDate, Status)
        VALUES (@Id, @TransferOrderId, @DispatchNumber, @DispatchDate, @Status)";

    public const string Dispatch_UpdateStatus = @"
        UPDATE DispatchDetails SET Status = @Status WHERE Id = @Id";

    // ?? Dispatch Note (joined query for PDF) ?????????????????????????????????
    public const string DispatchNote_GetByTransferOrderId = @"
        SELECT
            o.Id              AS TransferOrderId,
            o.OrderNumber,
            dd.DispatchNumber,
            dd.DispatchDate,
            src.Name          AS SourceFacilityName,
            dst.Name          AS DestinationFacilityName,
            p.Sku             AS ProductCode,
            u.Code            AS Uom,
            pti.LotNumber,
            pti.AllocatedQty  AS DispatchedQty
        FROM   DispatchDetails dd
        INNER JOIN InternalTransferOrders   o   ON o.Id   = dd.TransferOrderId
        INNER JOIN [Master].[Facilities]    src ON src.Id = o.SourceFacilityId
        INNER JOIN [Master].[Facilities]    dst ON dst.Id = o.DestinationFacilityId
        INNER JOIN PickTasks                pt  ON pt.TransferOrderId = o.Id
        INNER JOIN PickTaskItems            pti ON pti.PickTaskId     = pt.Id
        INNER JOIN [Master].[Products]      p   ON p.Id  = pti.ProductId
        INNER JOIN [Master].[Uoms]          u   ON u.Id  = p.UomId
        WHERE  dd.TransferOrderId = @TransferOrderId";
}
