using Dapper;
using Nalashaa.WarehouseManagement.Domain.Entities.Transactional;
using Nalashaa.WarehouseManagement.Domain.Repositories.Transactional;
using Nalashaa.WarehouseManagement.Infrastructure.Common;
using Nalashaa.WarehouseManagement.Infrastructure.Constants;

namespace Nalashaa.WarehouseManagement.Infrastructure.Repositories.Transactional;

public class DispatchRepository : IDispatchRepository
{
    private readonly IUnitOfWork _uow;

    public DispatchRepository(IUnitOfWork uow) => _uow = uow;

    public async Task<DispatchDetail?> GetByTransferOrderIdAsync(Guid transferOrderId)
        => await _uow.Connection.QuerySingleOrDefaultAsync<DispatchDetail>(
               SqlConstants.Dispatch_GetByTransferOrderId,
               new { TransferOrderId = transferOrderId },
               transaction: _uow.Transaction);

    public async Task<IEnumerable<DispatchNoteRow>> GetDispatchNoteRowsAsync(Guid transferOrderId)
        => await _uow.Connection.QueryAsync<DispatchNoteRow>(
               SqlConstants.DispatchNote_GetByTransferOrderId,
               new { TransferOrderId = transferOrderId },
               transaction: _uow.Transaction);

    public async Task<Guid> CreateAsync(DispatchDetail detail)
    {
        await _uow.Connection.ExecuteAsync(
            SqlConstants.Dispatch_Insert, detail, _uow.Transaction);
        return detail.Id;
    }

    public async Task UpdateStatusAsync(Guid id, string status)
        => await _uow.Connection.ExecuteAsync(
               SqlConstants.Dispatch_UpdateStatus,
               new { Id = id, Status = status },
               transaction: _uow.Transaction);
}
