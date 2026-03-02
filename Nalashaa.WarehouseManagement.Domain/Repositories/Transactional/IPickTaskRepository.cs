using Nalashaa.WarehouseManagement.Domain.Entities.Transactional;

namespace Nalashaa.WarehouseManagement.Domain.Repositories.Transactional;

public interface IPickTaskRepository
{
    Task<PickTask?> GetByIdAsync(Guid id);
    Task<PickTask?> GetByTransferOrderIdAsync(Guid transferOrderId);
    Task<IEnumerable<PickTaskItem>> GetItemsByPickTaskIdAsync(Guid pickTaskId);
    Task<PickTaskItem?> GetPickTaskItemByIdAsync(Guid id);
    Task<PickTaskItem?> GetPickTaskItemByMatchAsync(Guid pickTaskId, Guid productId, Guid binId, string lotNumber);
    Task<PickTaskItem?> GetPickTaskItemByProductAndLotAsync(Guid pickTaskId, Guid productId, string lotNumber);
    Task<Guid> CreatePickTaskAsync(PickTask task);
    Task AddPickTaskItemAsync(PickTaskItem item);
    Task UpdatePickTaskStatusAsync(Guid id, string status);
    Task UpdatePickTaskItemStatusAsync(Guid id, string status);
}
