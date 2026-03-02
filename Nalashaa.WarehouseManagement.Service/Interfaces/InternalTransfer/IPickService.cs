using Nalashaa.WarehouseManagement.Domain.Entities.Transactional;

namespace Nalashaa.WarehouseManagement.Service.Interfaces.InternalTransfer;

public interface IPickService
{
    Task<PickTask?> GetPickTaskByTransferOrderIdAsync(Guid transferOrderId);
    Task ScanItemAsync(Guid pickTaskId, string productCode, string lotNumber, decimal scannedQuantity);
    Task CompletePickTaskAsync(Guid pickTaskId);
}
