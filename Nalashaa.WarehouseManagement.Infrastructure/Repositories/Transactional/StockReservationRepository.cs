using Dapper;
using Nalashaa.WarehouseManagement.Domain.Entities.Transactional;
using Nalashaa.WarehouseManagement.Domain.Repositories.Transactional;
using Nalashaa.WarehouseManagement.Infrastructure.Common;
using Nalashaa.WarehouseManagement.Infrastructure.Constants;

namespace Nalashaa.WarehouseManagement.Infrastructure.Repositories.Transactional;

public class StockReservationRepository : IStockReservationRepository
{
    private readonly IUnitOfWork _uow;

    public StockReservationRepository(IUnitOfWork uow) => _uow = uow;

    public async Task<IEnumerable<StockReservation>> GetByReferenceIdAsync(Guid referenceId)
        => await _uow.Connection.QueryAsync<StockReservation>(
               SqlConstants.Reservation_GetByReferenceId,
               new { ReferenceId = referenceId },
               transaction: _uow.Transaction);

    public async Task AddAsync(StockReservation reservation)
        => await _uow.Connection.ExecuteAsync(
               SqlConstants.Reservation_Insert, reservation, _uow.Transaction);

    public async Task ReleaseByReferenceIdAsync(Guid referenceId)
        => await _uow.Connection.ExecuteAsync(
               SqlConstants.Reservation_DeleteByReferenceId,
               new { ReferenceId = referenceId },
               transaction: _uow.Transaction);

    public async Task<decimal> GetTotalReservedQtyAsync(Guid productId, Guid binId, string lotNumber)
        => await _uow.Connection.ExecuteScalarAsync<decimal>(
               SqlConstants.Reservation_GetTotalReservedQty,
               new { ProductId = productId, BinId = binId, LotNumber = lotNumber },
               transaction: _uow.Transaction);
}
