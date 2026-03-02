namespace Nalashaa.WarehouseManagement.Infrastructure.Constants;

public static class SqlConstants
{
    // FacilityTypes
    public const string FacilityType_Insert = "INSERT INTO FacilityTypes (Id, Code, Description) VALUES (@Id, @Code, @Description)";
    public const string FacilityType_Update = "UPDATE FacilityTypes SET Code = @Code, Description = @Description WHERE Id = @Id";
    
    // Facilities
    public const string Facility_Insert = "INSERT INTO Facilities (Id, Name, FacilityTypeId) VALUES (@Id, @Name, @FacilityTypeId)";
    public const string Facility_Update = "UPDATE Facilities SET Name = @Name, FacilityTypeId = @FacilityTypeId WHERE Id = @Id";

    public const string Facility_GetByType = @"
        SELECT f.Id, f.Name, f.FacilityTypeId
        FROM   Facilities f
        INNER JOIN FacilityTypes ft ON f.FacilityTypeId = ft.Id
        WHERE  ft.Code = @Type";

    // Uoms
    public const string Uom_Insert = "INSERT INTO Uoms (Id, Code, Description) VALUES (@Id, @Code, @Description)";
    public const string Uom_Update = "UPDATE Uoms SET Code = @Code, Description = @Description WHERE Id = @Id";

    // Products
    public const string Product_Insert = "INSERT INTO Products (Id, Sku, UomId, SafetyThreshold) VALUES (@Id, @Sku, @UomId, @SafetyThreshold)";
    public const string Product_Update = "UPDATE Products SET Sku = @Sku, UomId = @UomId, SafetyThreshold = @SafetyThreshold WHERE Id = @Id";

    public const string Product_GetByCode = @"
        SELECT Id, Sku, UomId, SafetyThreshold
        FROM   Products
        WHERE  Sku = @Code";

    public const string Product_Search = @"
        SELECT p.Id, p.Sku, p.UomId, p.SafetyThreshold
        FROM   Products p
        WHERE  p.Sku LIKE @Search";

    // Suppliers
    public const string Supplier_Insert = "INSERT INTO Suppliers (Id, Name, Status) VALUES (@Id, @Name, @Status)";
    public const string Supplier_Update = "UPDATE Suppliers SET Name = @Name, Status = @Status WHERE Id = @Id";

    // Racks
    public const string Rack_Insert = "INSERT INTO Racks (Id, FacilityId, Code) VALUES (@Id, @FacilityId, @Code)";
    public const string Rack_Update = "UPDATE Racks SET FacilityId = @FacilityId, Code = @Code WHERE Id = @Id";

    // Bins
    public const string Bin_Insert = "INSERT INTO Bins (Id, RackId, Code, Capacity) VALUES (@Id, @RackId, @Code, @Capacity)";
    public const string Bin_Update = "UPDATE Bins SET RackId = @RackId, Code = @Code, Capacity = @Capacity WHERE Id = @Id";

    // BomHeader
    public const string BomHeader_Insert = "INSERT INTO BomHeader (Id, ParentId) VALUES (@Id, @ParentId)";
    public const string BomHeader_Update = "UPDATE BomHeader SET ParentId = @ParentId WHERE Id = @Id";

    // BomComponents
    public const string BomComponent_Insert = "INSERT INTO BomComponents (Id, BomId, ChildId, QuantityRequired) VALUES (@Id, @BomId, @ChildId, @QuantityRequired)";
    public const string BomComponent_Update = "UPDATE BomComponents SET BomId = @BomId, ChildId = @ChildId, QuantityRequired = @QuantityRequired WHERE Id = @Id";

    // ReasonCodes
    public const string ReasonCode_Insert = "INSERT INTO ReasonCodes (Id, Code, Description) VALUES (@Id, @Code, @Description)";
    public const string ReasonCode_Update = "UPDATE ReasonCodes SET Code = @Code, Description = @Description WHERE Id = @Id";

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

    // ?? BOM Explosion (recursive CTE) ?????????????????????????????????????????
    public const string Bom_ExplodeByProduct = @"
        WITH BomTree AS
        (
            SELECT bc.ChildId                                       AS ProductId,
                   p.Sku,
                   CAST(bc.QuantityRequired AS DECIMAL(18,2))       AS QuantityRequired,
                   1                                                AS Level
            FROM   BomHeader     bh
            JOIN   BomComponents bc  ON bc.BomId  = bh.Id
            JOIN   Products      p   ON p.Id      = bc.ChildId
            WHERE  bh.ParentId = @ProductId

            UNION ALL

            SELECT bc2.ChildId,
                   p2.Sku,
                   CAST(bt.QuantityRequired * bc2.QuantityRequired AS DECIMAL(18,2)),
                   bt.Level + 1
            FROM   BomTree       bt
            JOIN   BomHeader     bh2 ON bh2.ParentId = bt.ProductId
            JOIN   BomComponents bc2 ON bc2.BomId    = bh2.Id
            JOIN   Products      p2  ON p2.Id        = bc2.ChildId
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
        INNER JOIN InternalTransferOrders        o   ON o.Id   = dd.TransferOrderId
        INNER JOIN Facilities                    src ON src.Id = o.SourceFacilityId
        INNER JOIN Facilities                    dst ON dst.Id = o.DestinationFacilityId
        INNER JOIN PickTasks                     pt  ON pt.TransferOrderId = o.Id
        INNER JOIN PickTaskItems                 pti ON pti.PickTaskId     = pt.Id
        INNER JOIN Products                      p   ON p.Id  = pti.ProductId
        INNER JOIN Uoms                          u   ON u.Id  = p.UomId
        WHERE  dd.TransferOrderId = @TransferOrderId";
}
