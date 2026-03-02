using Dapper;
using Nalashaa.WarehouseManagement.Domain.Entities.Transactional;
using Nalashaa.WarehouseManagement.Domain.Repositories.Transactional;
using Nalashaa.WarehouseManagement.Infrastructure.Common;
using Nalashaa.WarehouseManagement.Infrastructure.Constants;

namespace Nalashaa.WarehouseManagement.Infrastructure.Repositories.Transactional;

public class PickTaskRepository : IPickTaskRepository
{
    private readonly IUnitOfWork _uow;

    public PickTaskRepository(IUnitOfWork uow) => _uow = uow;

    public async Task<PickTask?> GetByIdAsync(Guid id)
        => await _uow.Connection.QuerySingleOrDefaultAsync<PickTask>(
               SqlConstants.PickTask_GetById,
               new { Id = id },
               transaction: _uow.Transaction);

    public async Task<PickTask?> GetByTransferOrderIdAsync(Guid transferOrderId)
        => await _uow.Connection.QuerySingleOrDefaultAsync<PickTask>(
               SqlConstants.PickTask_GetByTransferOrderId,
               new { TransferOrderId = transferOrderId },
               transaction: _uow.Transaction);

    public async Task<IEnumerable<PickTaskItem>> GetItemsByPickTaskIdAsync(Guid pickTaskId)
        => await _uow.Connection.QueryAsync<PickTaskItem>(
               SqlConstants.PickTaskItem_GetByPickTaskId,
               new { PickTaskId = pickTaskId },
               transaction: _uow.Transaction);

    public async Task<PickTaskItem?> GetPickTaskItemByIdAsync(Guid id)
        => await _uow.Connection.QuerySingleOrDefaultAsync<PickTaskItem>(
               SqlConstants.PickTaskItem_GetById,
               new { Id = id },
               transaction: _uow.Transaction);

    public async Task<PickTaskItem?> GetPickTaskItemByMatchAsync(
        Guid pickTaskId, Guid productId, Guid binId, string lotNumber)
        => await _uow.Connection.QuerySingleOrDefaultAsync<PickTaskItem>(
               SqlConstants.PickTaskItem_GetByMatch,
               new { PickTaskId = pickTaskId, ProductId = productId, BinId = binId, LotNumber = lotNumber },
               transaction: _uow.Transaction);

    public async Task<PickTaskItem?> GetPickTaskItemByProductAndLotAsync(
        Guid pickTaskId, Guid productId, string lotNumber)
        => await _uow.Connection.QuerySingleOrDefaultAsync<PickTaskItem>(
               SqlConstants.PickTaskItem_GetByProductAndLot,
               new { PickTaskId = pickTaskId, ProductId = productId, LotNumber = lotNumber },
               transaction: _uow.Transaction);

    public async Task<Guid> CreatePickTaskAsync(PickTask task)
    {
        await _uow.Connection.ExecuteAsync(
            SqlConstants.PickTask_Insert, task, _uow.Transaction);
        return task.Id;
    }

    public async Task AddPickTaskItemAsync(PickTaskItem item)
        => await _uow.Connection.ExecuteAsync(
               SqlConstants.PickTaskItem_Insert, item, _uow.Transaction);

    public async Task UpdatePickTaskStatusAsync(Guid id, string status)
        => await _uow.Connection.ExecuteAsync(
               SqlConstants.PickTask_UpdateStatus,
               new { Id = id, Status = status },
               transaction: _uow.Transaction);

    public async Task UpdatePickTaskItemStatusAsync(Guid id, string status)
        => await _uow.Connection.ExecuteAsync(
               SqlConstants.PickTaskItem_UpdateStatus,
               new { Id = id, Status = status },
               transaction: _uow.Transaction);
}
