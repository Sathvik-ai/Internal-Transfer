using Nalashaa.WarehouseManagement.Domain.Entities.Transactional;

namespace Nalashaa.WarehouseManagement.Domain.Repositories.Transactional;

public interface IInternalTransferRepository
{
    Task<IEnumerable<InternalTransferOrder>> GetAllAsync();
    Task<IEnumerable<TransferOrderSummary>> GetAllSummaryAsync();
    Task<InternalTransferOrder?> GetByIdAsync(Guid id);
    Task<IEnumerable<InternalTransferOrderItem>> GetItemsByOrderIdAsync(Guid transferOrderId);
    Task<Guid> CreateOrderAsync(InternalTransferOrder order);
    Task AddOrderItemAsync(InternalTransferOrderItem item);
    Task UpdateOrderStatusAsync(Guid id, string status);
    Task UpdateOrderItemAllocatedQtyAsync(Guid itemId, decimal allocatedQty, string status);
    Task<IEnumerable<StockLedger>> GetEligibleStockAsync(Guid productId);
    Task<IEnumerable<StockLedger>> GetEligibleStockFefoAsync(Guid productId);
    Task LockStockAsync(Guid productId, Guid binId, string lotNumber, decimal qty);
    Task UnlockStockAsync(Guid productId, Guid binId, string lotNumber, decimal qty);
    Task ReduceStockAsync(Guid productId, Guid binId, string lotNumber, decimal qty);
    Task InsertStockTransactionAsync(StockTransaction txn);
    Task<IEnumerable<BomExplosionRow>> ExplodeBomAsync(Guid productId);
}

public class BomExplosionRow
{
    public Guid ProductId { get; set; }
    public string Sku { get; set; } = string.Empty;
    public decimal QuantityRequired { get; set; }
    public int Level { get; set; }
}

public class TransferOrderSummary
{
    public Guid Id { get; set; }
    public string OrderNumber { get; set; } = string.Empty;
    public string Status { get; set; } = string.Empty;
    public int TotalProducts { get; set; }
}
