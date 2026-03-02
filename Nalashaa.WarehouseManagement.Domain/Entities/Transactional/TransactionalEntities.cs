namespace Nalashaa.WarehouseManagement.Domain.Entities.Transactional;

public class InternalTransferOrder
{
    public Guid Id { get; set; }
    public string OrderNumber { get; set; } = string.Empty;
    public Guid SourceFacilityId { get; set; }
    public Guid DestinationFacilityId { get; set; }
    public string Status { get; set; } = "Draft";
    public bool PartialDispatchAllowed { get; set; }
    public DateTime CreatedDate { get; set; }
    public DateTime? UpdatedDate { get; set; }
}

public class InternalTransferOrderItem
{
    public Guid Id { get; set; }
    public Guid TransferOrderId { get; set; }
    public Guid ProductId { get; set; }
    public decimal RequestedQty { get; set; }
    public decimal AllocatedQty { get; set; }
    public string Status { get; set; } = "Pending";
}

public class PickTask
{
    public Guid Id { get; set; }
    public Guid TransferOrderId { get; set; }
    public Guid? AssignedUserId { get; set; }
    public string Status { get; set; } = "Pending";
    public DateTime CreatedDate { get; set; }
}

public class PickTaskItem
{
    public Guid Id { get; set; }
    public Guid PickTaskId { get; set; }
    public Guid ProductId { get; set; }
    public Guid BinId { get; set; }
    public Guid RackId { get; set; }
    public string LotNumber { get; set; } = string.Empty;
    public decimal RequiredQty { get; set; }
    public decimal AllocatedQty { get; set; }
    public string Status { get; set; } = "Pending";
}

public class StockReservation
{
    public Guid Id { get; set; }
    public Guid ProductId { get; set; }
    public Guid BinId { get; set; }
    public string LotNumber { get; set; } = string.Empty;
    public decimal ReservedQty { get; set; }
    public string ReferenceType { get; set; } = "Transfer";
    public Guid ReferenceId { get; set; }
    public DateTime CreatedDate { get; set; }
}

public class DispatchDetail
{
    public Guid Id { get; set; }
    public Guid TransferOrderId { get; set; }
    public string DispatchNumber { get; set; } = string.Empty;
    public DateTime DispatchDate { get; set; }
    public string Status { get; set; } = "Draft";
}

public class StockLedger
{
    public Guid Id { get; set; }
    public Guid ProductId { get; set; }
    public Guid BinId { get; set; }
    public Guid RackId { get; set; }
    public string LotNumber { get; set; } = string.Empty;
    public decimal AvailableQty { get; set; }
    public decimal ReservedQty { get; set; }
    public decimal LockedQty { get; set; }
    public bool IsExpired { get; set; }
    public bool IsRecalled { get; set; }
    public bool IsDamaged { get; set; }
}

public class StockTransaction
{
    public Guid Id { get; set; }
    public Guid ProductId { get; set; }
    public Guid BinId { get; set; }
    public string LotNumber { get; set; } = string.Empty;
    public decimal Quantity { get; set; }
    public string TransactionType { get; set; } = string.Empty;
    public Guid ReferenceId { get; set; }
    public DateTime TransactionDate { get; set; }
}
