using Nalashaa.WarehouseManagement.Domain.Entities.Transactional;
using Nalashaa.WarehouseManagement.Domain.Repositories.Transactional;

namespace Nalashaa.WarehouseManagement.Service.Interfaces.InternalTransfer;

public interface IDispatchService
{
    Task<DispatchDetail?> GetByTransferOrderIdAsync(Guid transferOrderId);
    Task<IEnumerable<DispatchNoteRow>> GetDispatchNoteAsync(Guid transferOrderId);
    Task<Guid> DispatchAsync(Guid transferOrderId);
}
