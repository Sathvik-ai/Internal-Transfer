using Nalashaa.WarehouseManagement.Domain.Entities.Transactional;
using Nalashaa.WarehouseManagement.Domain.Repositories.Master;
using Nalashaa.WarehouseManagement.Domain.Repositories.Transactional;
using Nalashaa.WarehouseManagement.Infrastructure.Common;
using Nalashaa.WarehouseManagement.Service.Interfaces.InternalTransfer;

namespace Nalashaa.WarehouseManagement.Service.Services.InternalTransfer;

public class PickService : IPickService
{
    private readonly IPickTaskRepository _pickRepo;
    private readonly IProductRepository _productRepo;
    private readonly IUnitOfWork _uow;

    public PickService(IPickTaskRepository pickRepo, IProductRepository productRepo, IUnitOfWork uow)
    {
        _pickRepo = pickRepo;
        _productRepo = productRepo;
        _uow = uow;
    }

    public async Task<PickTask?> GetPickTaskByTransferOrderIdAsync(Guid transferOrderId)
        => await _pickRepo.GetByTransferOrderIdAsync(transferOrderId);

    public async Task ScanItemAsync(
        Guid pickTaskId, string productCode, string lotNumber, decimal scannedQuantity)
    {
        var task = await _pickRepo.GetByIdAsync(pickTaskId)
            ?? throw new InvalidOperationException($"Pick task {pickTaskId} not found.");

        if (task.Status == "Completed")
            throw new InvalidOperationException("Pick task is already completed.");

        var product = await _productRepo.GetByCodeAsync(productCode)
            ?? throw new InvalidOperationException($"Invalid product code: '{productCode}'.");

        var item = await _pickRepo.GetPickTaskItemByProductAndLotAsync(pickTaskId, product.Id, lotNumber)
            ?? throw new InvalidOperationException(
                $"No pick task item found for ProductCode='{productCode}', Lot='{lotNumber}' " +
                $"under pick task {pickTaskId}.");

        if (item.Status == "Completed")
            throw new InvalidOperationException(
                $"Pick task item for ProductCode='{productCode}', Lot='{lotNumber}' is already completed.");

        if (scannedQuantity <= 0)
            throw new InvalidOperationException("Scanned quantity must be greater than zero.");

        if (scannedQuantity > item.AllocatedQty)
            throw new InvalidOperationException(
                $"Scanned quantity {scannedQuantity} exceeds allocated quantity {item.AllocatedQty}.");

        try
        {
            _uow.BeginTransaction();
            await _pickRepo.UpdatePickTaskItemStatusAsync(item.Id, "Completed");
            _uow.Commit();
        }
        catch
        {
            _uow.Rollback();
            throw;
        }
    }

    public async Task CompletePickTaskAsync(Guid pickTaskId)
    {
        var task = await _pickRepo.GetByIdAsync(pickTaskId)
            ?? throw new InvalidOperationException($"Pick task {pickTaskId} not found.");

        if (task.Status == "Completed")
            throw new InvalidOperationException("Pick task is already completed.");

        var items = (await _pickRepo.GetItemsByPickTaskIdAsync(pickTaskId)).ToList();
        bool allScanned = items.All(i => i.Status == "Completed");
        if (!allScanned)
            throw new InvalidOperationException(
                "Not all pick task items have been scanned. Complete all scans before closing the task.");

        try
        {
            _uow.BeginTransaction();
            await _pickRepo.UpdatePickTaskStatusAsync(pickTaskId, "Completed");
            _uow.Commit();
        }
        catch
        {
            _uow.Rollback();
            throw;
        }
    }
}
