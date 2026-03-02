using Dapper;
using Nalashaa.WarehouseManagement.Domain.Entities.Transactional;
using Nalashaa.WarehouseManagement.Domain.Repositories.Transactional;
using Nalashaa.WarehouseManagement.Infrastructure.Common;
using Nalashaa.WarehouseManagement.Infrastructure.Constants;

namespace Nalashaa.WarehouseManagement.Infrastructure.Repositories.Transactional;

public class InternalTransferRepository : IInternalTransferRepository
{
    private readonly IUnitOfWork _uow;

    public InternalTransferRepository(IUnitOfWork uow) => _uow = uow;

    public async Task<IEnumerable<InternalTransferOrder>> GetAllAsync()
        => await _uow.Connection.QueryAsync<InternalTransferOrder>(
               SqlConstants.Transfer_GetAll,
               transaction: _uow.Transaction);

    public async Task<IEnumerable<TransferOrderSummary>> GetAllSummaryAsync()
        => await _uow.Connection.QueryAsync<TransferOrderSummary>(
               SqlConstants.Transfer_GetAllSummary,
               transaction: _uow.Transaction);

    public async Task<InternalTransferOrder?> GetByIdAsync(Guid id)
        => await _uow.Connection.QuerySingleOrDefaultAsync<InternalTransferOrder>(
               SqlConstants.Transfer_GetById,
               new { Id = id },
               transaction: _uow.Transaction);

    public async Task<IEnumerable<InternalTransferOrderItem>> GetItemsByOrderIdAsync(Guid transferOrderId)
        => await _uow.Connection.QueryAsync<InternalTransferOrderItem>(
               SqlConstants.TransferItem_GetByOrderId,
               new { TransferOrderId = transferOrderId },
               transaction: _uow.Transaction);

    public async Task<Guid> CreateOrderAsync(InternalTransferOrder order)
    {
        await _uow.Connection.ExecuteAsync(
            SqlConstants.Transfer_Insert, order, _uow.Transaction);
        return order.Id;
    }

    public async Task AddOrderItemAsync(InternalTransferOrderItem item)
        => await _uow.Connection.ExecuteAsync(
               SqlConstants.TransferItem_Insert, item, _uow.Transaction);

    public async Task UpdateOrderStatusAsync(Guid id, string status)
        => await _uow.Connection.ExecuteAsync(
               SqlConstants.Transfer_UpdateStatus,
               new { Id = id, Status = status },
               transaction: _uow.Transaction);

    public async Task UpdateOrderItemAllocatedQtyAsync(Guid itemId, decimal allocatedQty, string status)
        => await _uow.Connection.ExecuteAsync(
               SqlConstants.TransferItem_UpdateAllocated,
               new { Id = itemId, AllocatedQty = allocatedQty, Status = status },
               transaction: _uow.Transaction);

    public async Task<IEnumerable<StockLedger>> GetEligibleStockAsync(Guid productId)
        => await _uow.Connection.QueryAsync<StockLedger>(
               SqlConstants.Stock_GetEligibleByProduct,
               new { ProductId = productId },
               transaction: _uow.Transaction);

    public async Task<IEnumerable<StockLedger>> GetEligibleStockFefoAsync(Guid productId)
        => await _uow.Connection.QueryAsync<StockLedger>(
               SqlConstants.Stock_GetEligibleByProductFefo,
               new { ProductId = productId },
               transaction: _uow.Transaction);

    public async Task LockStockAsync(Guid productId, Guid binId, string lotNumber, decimal qty)
        => await _uow.Connection.ExecuteAsync(
               SqlConstants.Stock_LockQty,
               new { ProductId = productId, BinId = binId, LotNumber = lotNumber, Qty = qty },
               transaction: _uow.Transaction);

    public async Task UnlockStockAsync(Guid productId, Guid binId, string lotNumber, decimal qty)
        => await _uow.Connection.ExecuteAsync(
               SqlConstants.Stock_UnlockQty,
               new { ProductId = productId, BinId = binId, LotNumber = lotNumber, Qty = qty },
               transaction: _uow.Transaction);

    public async Task ReduceStockAsync(Guid productId, Guid binId, string lotNumber, decimal qty)
        => await _uow.Connection.ExecuteAsync(
               SqlConstants.Stock_Reduce,
               new { ProductId = productId, BinId = binId, LotNumber = lotNumber, Qty = qty },
               transaction: _uow.Transaction);

    public async Task InsertStockTransactionAsync(StockTransaction txn)
        => await _uow.Connection.ExecuteAsync(
               SqlConstants.StockTransaction_Insert, txn, _uow.Transaction);

    public async Task<IEnumerable<BomExplosionRow>> ExplodeBomAsync(Guid productId)
        => await _uow.Connection.QueryAsync<BomExplosionRow>(
               SqlConstants.Bom_ExplodeByProduct,
               new { ProductId = productId },
               transaction: _uow.Transaction);
}
