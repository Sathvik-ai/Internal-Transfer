namespace Nalashaa.WarehouseManagement.InternalTransfer.Api.Models;

public class CreateTransferRequest
{
    public Guid SourceFacilityId { get; set; }
    public Guid DestinationFacilityId { get; set; }
    public bool PartialDispatchAllowed { get; set; }
    public List<TransferItemRequest> Items { get; set; } = new();
}

public class TransferItemRequest
{
    public Guid ProductId { get; set; }
    public decimal RequestedQty { get; set; }
}

public class GeneratePickRequest
{
    public Guid TransferOrderId { get; set; }
}

public class ScanBarcodeRequest
{
    public string ProductCode { get; set; } = string.Empty;
    public string LotNumber { get; set; } = string.Empty;
    public decimal ScannedQuantity { get; set; }
}

public class DispatchRequest
{
    public Guid TransferOrderId { get; set; }
}
